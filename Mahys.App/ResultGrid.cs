using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Mahys.Core;

namespace Mahys.App
{
    /// <summary>
    /// Le tableau des résultats d'une forme de lecture (mode virtuel : les cellules
    /// sont calculées à la demande, à partir des registres bruts).
    /// </summary>
    internal sealed class ResultGrid : DataGridView
    {
        private const double TinyFloat = 1e-30;
        private const double TinyDouble = 1e-100;
        private const string Dash = "–";

        private readonly ReadForm form;
        private IReadOnlyList<ProbeResult> rows = new ProbeResult[0];
        private WordOrder wordOrder = WordOrder.HighWordFirst;

        public ResultGrid(ReadForm form)
        {
            this.form = form;

            Dock = DockStyle.Fill;
            ReadOnly = true;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            RowHeadersVisible = false;
            VirtualMode = true;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            BackgroundColor = SystemColors.Window;
            BorderStyle = BorderStyle.None;

            AddColumn("colIndex", 50, 0, true);
            AddColumn("colAddress", 80, 0, true);

            bool isBits = form.Function == ModbusFunction.ReadCoils
                          || form.Function == ModbusFunction.ReadDiscreteInputs;
            if (isBits)
            {
                AddColumn("colValue", 80, 100, true);
            }
            else
            {
                int chars = 17 * form.Count - 1;
                DataGridViewTextBoxColumn binary = AddColumn("colBinary", chars * 8 + 20, 60 * form.Count, false);
                binary.DefaultCellStyle.Font = new Font("Consolas", 9F);
                AddColumn("colUnsigned", 100, 100, true);
                AddColumn("colSigned", 100, 100, true);
                if (form.Count == 2 || form.Count == 4)
                {
                    AddColumn("colFloat", 100, 100, true);
                }
            }
        }

        /// <summary>Remplace les lignes affichées.</summary>
        public void Fill(IReadOnlyList<ProbeResult> found)
        {
            rows = found;
            RowCount = 0;
            RowCount = found.Count;
            Invalidate();
        }

        /// <summary>L'ordre des mots utilisé pour l'affichage (les registres bruts ne changent jamais).</summary>
        public WordOrder WordOrder
        {
            get { return wordOrder; }
            set
            {
                wordOrder = value;
                Invalidate();
            }
        }

        public void ApplyTexts()
        {
            Columns["colIndex"].HeaderText = "#";
            Columns["colAddress"].HeaderText = Strings.Grid_Address;
            if (Columns.Contains("colValue"))
            {
                Columns["colValue"].HeaderText = Strings.Grid_Value;
            }
            if (Columns.Contains("colBinary"))
            {
                Columns["colBinary"].HeaderText = string.Format(Strings.Grid_Binary, 16 * form.Count);
                Columns["colUnsigned"].HeaderText = Strings.Grid_Unsigned;
                Columns["colSigned"].HeaderText = Strings.Grid_Signed;
            }
            if (Columns.Contains("colFloat"))
            {
                Columns["colFloat"].HeaderText = "Float " + (16 * form.Count);
            }
        }

        protected override void OnCellValueNeeded(DataGridViewCellValueEventArgs e)
        {
            base.OnCellValueNeeded(e);

            if (e.RowIndex < 0 || e.RowIndex >= rows.Count)
            {
                return;
            }

            ProbeResult result = rows[e.RowIndex];
            ushort[] words = result.Values.ToArray();

            switch (Columns[e.ColumnIndex].Name)
            {
                case "colIndex":
                    e.Value = (e.RowIndex + 1).ToString();
                    break;
                case "colAddress":
                    e.Value = result.Address.ToString();
                    break;
                case "colValue":
                    e.Value = result.Value.ToString();
                    break;
                case "colBinary":
                    e.Value = ValueInterpreter.ToBinary(words);
                    break;
                case "colUnsigned":
                    e.Value = ValueInterpreter.ToUnsigned(words, wordOrder).ToString("N0");
                    break;
                case "colSigned":
                    e.Value = ValueInterpreter.ToSigned(words, wordOrder).ToString("N0");
                    break;
                case "colFloat":
                    e.Value = FloatText(words);
                    break;
            }
        }

        private string FloatText(ushort[] words)
        {
            bool isDouble = (words.Length == 4);
            double value = isDouble
                ? ValueInterpreter.ToDouble(words, wordOrder)
                : ValueInterpreter.ToFloat(words, wordOrder);
            double tiny = isDouble ? TinyDouble : TinyFloat;

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return Dash;
            }
            if (value != 0 && Math.Abs(value) < tiny)
            {
                return Dash;
            }
            return isDouble ? value.ToString("G15") : ((float)value).ToString("G7");
        }

        /// <summary>Applique la couleur de fond, avec un texte noir ou blanc selon la luminosité.</summary>
        public void ApplyColors(Color back, bool stripes)
        {
            bool dark = IsDark(back);
            Color text = dark ? Color.White : Color.Black;

            BackgroundColor = back;
            GridColor = dark ? Color.DimGray : SystemColors.ControlDark;
            DefaultCellStyle.BackColor = back;
            DefaultCellStyle.ForeColor = text;
            AlternatingRowsDefaultCellStyle.BackColor = stripes ? Shade(back) : back;
            AlternatingRowsDefaultCellStyle.ForeColor = text;
            Invalidate();
        }

        private static bool IsDark(Color color)
        {
            double luminance = 0.299 * color.R + 0.587 * color.G + 0.114 * color.B;
            return luminance < 128;
        }

        // Une teinte voisine : un peu plus sombre pour un fond clair, un peu plus claire pour un fond foncé.
        private static Color Shade(Color color)
        {
            if (IsDark(color))
            {
                return Color.FromArgb(Math.Min(255, color.R + 22), Math.Min(255, color.G + 22), Math.Min(255, color.B + 22));
            }
            return Color.FromArgb((int)(color.R * 0.94), (int)(color.G * 0.94), (int)(color.B * 0.94));
        }

        private DataGridViewTextBoxColumn AddColumn(string name, int width, float fillWeight, bool alignRight)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            if (fillWeight > 0)
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                column.FillWeight = fillWeight;
                column.MinimumWidth = width;
            }
            else
            {
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                column.Width = width;
            }
            if (alignRight)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            Columns.Add(column);
            return column;
        }
    }
}
