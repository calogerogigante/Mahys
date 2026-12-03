using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Mahys.Core;

namespace Mahys.App
{
    /// <summary>Une interprétation possible d'une adresse : une forme de lecture et un type.</summary>
    internal sealed class ReportOption
    {
        public ReadForm Form { get; private set; }
        public ValueKind Kind { get; private set; }
        public ProbeResult Result { get; private set; }

        public ReportOption(ReadForm form, ValueKind kind, ProbeResult result)
        {
            Form = form;
            Kind = kind;
            Result = result;
        }

        public static string KindText(ValueKind kind)
        {
            switch (kind)
            {
                case ValueKind.Binary: return Strings.Kind_Binary;
                case ValueKind.Unsigned: return Strings.Kind_Unsigned;
                case ValueKind.Signed: return Strings.Kind_Signed;
                case ValueKind.Float32: return "Float 32";
                case ValueKind.Float64: return "Float 64";
                default: return "Bit";
            }
        }

        // Le texte affiché dans la liste : calculé à chaque affichage, donc toujours dans la langue courante.
        public override string ToString()
        {
            return MainForm.FormLabel(Form) + " · " + KindText(Kind);
        }
    }

    /// <summary>
    /// Le tableau de l'onglet « Create a report » : une ligne par adresse trouvée,
    /// avec la case Garder, l'interprétation choisie, l'ordre des mots, la valeur,
    /// le binaire et la description saisie à la main.
    /// </summary>
    internal sealed class ReportGrid : DataGridView
    {
        private const int ColKeep = 0;
        private const int ColAddress = 1;
        private const int ColKind = 2;
        private const int ColWordOrder = 3;
        private const int ColValue = 4;
        private const int ColBinary = 5;
        private const int ColDescription = 6;

        // Les deux choix de la liste « Ordre des mots », avec un texte toujours dans la langue courante.
        private sealed class WordChoice
        {
            public static readonly WordChoice High = new WordChoice(WordOrder.HighWordFirst);
            public static readonly WordChoice Low = new WordChoice(WordOrder.LowWordFirst);

            public WordOrder Order { get; private set; }

            private WordChoice(WordOrder order)
            {
                Order = order;
            }

            public static WordChoice For(WordOrder order)
            {
                return order == WordOrder.HighWordFirst ? High : Low;
            }

            public override string ToString()
            {
                return Order == WordOrder.HighWordFirst ? Strings.Word_High : Strings.Word_Low;
            }
        }

        public ReportGrid()
        {
            Dock = DockStyle.Fill;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            RowHeadersVisible = false;
            BackgroundColor = SystemColors.Window;
            BorderStyle = BorderStyle.None;

            DataGridViewCheckBoxColumn keep = new DataGridViewCheckBoxColumn();
            keep.Name = "colKeep";
            keep.Width = 60;
            keep.SortMode = DataGridViewColumnSortMode.NotSortable;
            Columns.Add(keep);

            AddTextColumn("colAddress", 80, 0, true, true);
            AddComboColumn("colKind", 230);
            AddComboColumn("colWordOrder", 160);
            AddTextColumn("colValue", 120, 60, true, true);
            DataGridViewTextBoxColumn binary = AddTextColumn("colBinary", 150, 100, false, true);
            binary.DefaultCellStyle.Font = new Font("Consolas", 9F);
            AddTextColumn("colDescription", 150, 100, false, false);

            DataError += OnDataError;
        }

        public void ApplyTexts()
        {
            Columns["colKeep"].HeaderText = Strings.Col_Keep;
            Columns["colAddress"].HeaderText = Strings.Grid_Address;
            Columns["colKind"].HeaderText = Strings.Col_Interpretation;
            Columns["colWordOrder"].HeaderText = Strings.Word_Title;
            Columns["colValue"].HeaderText = Strings.Grid_Value;
            Columns["colBinary"].HeaderText = Strings.Col_Binary;
            Columns["colDescription"].HeaderText = Strings.Col_Description;
            Invalidate();
        }

        public void Clear()
        {
            Rows.Clear();
        }

        /// <summary>Coche ou décoche la case Garder de toutes les lignes.</summary>
        public void SetAllKept(bool kept)
        {
            EndEdit();
            foreach (DataGridViewRow row in Rows)
            {
                row.Cells[ColKeep].Value = kept;
            }
        }

        /// <summary>
        /// Remplit le tableau à partir d'un rapport de scan : une ligne par adresse trouvée, pour chaque
        /// fonction, avec toutes les interprétations possibles (formes qui ont trouvé l'adresse x types permis).
        /// </summary>
        public void Load(ScanReport report, WordOrder defaultOrder)
        {
            Rows.Clear();
            List<DataGridViewRow> newRows = new List<DataGridViewRow>();

            foreach (ModbusFunction function in report.Functions)
            {
                SortedDictionary<ushort, List<ReportOption>> byAddress
                    = new SortedDictionary<ushort, List<ReportOption>>();

                foreach (ReadForm form in report.Forms.Where(f => f.Function == function))
                {
                    foreach (ProbeResult result in report.GetFound(form))
                    {
                        List<ReportOption> options;
                        if (!byAddress.TryGetValue(result.Address, out options))
                        {
                            options = new List<ReportOption>();
                            byAddress[result.Address] = options;
                        }
                        foreach (ValueKind kind in ValueKinds.AllowedFor(form))
                        {
                            options.Add(new ReportOption(form, kind, result));
                        }
                    }
                }

                foreach (KeyValuePair<ushort, List<ReportOption>> pair in byAddress)
                {
                    newRows.Add(CreateRow(pair.Key, pair.Value, defaultOrder));
                }
            }

            Rows.AddRange(newRows.ToArray());
        }

        private DataGridViewRow CreateRow(ushort address, List<ReportOption> options, WordOrder order)
        {
            ReportOption first = options[0];
            ushort[] words = first.Result.Values.ToArray();

            DataGridViewRow row = new DataGridViewRow();
            row.CreateCells(this);
            row.Tag = options;

            row.Cells[ColKeep].Value = false;
            row.Cells[ColAddress].Value = address.ToString();

            DataGridViewComboBoxCell kindCell = (DataGridViewComboBoxCell)row.Cells[ColKind];
            kindCell.Items.AddRange(options.Cast<object>().ToArray());
            kindCell.Value = first;

            DataGridViewComboBoxCell orderCell = (DataGridViewComboBoxCell)row.Cells[ColWordOrder];
            orderCell.Items.Add(WordChoice.High);
            orderCell.Items.Add(WordChoice.Low);
            orderCell.Value = ValueKinds.NeedsWordOrder(first.Form) ? WordChoice.For(order) : null;

            row.Cells[ColValue].Value = ValueFormatter.Format(first.Kind, words, order);
            row.Cells[ColBinary].Value = (first.Kind == ValueKind.Bit)
                ? ValueFormatter.Dash
                : ValueInterpreter.ToBinary(words);
            row.Cells[ColDescription].Value = string.Format(Strings.Report_DefaultDescription,
                address, "FC" + ((int)first.Form.Function).ToString("D2"));

            return row;
        }

        private void OnDataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        private DataGridViewTextBoxColumn AddTextColumn(string name, int width, float fillWeight,
                                                        bool alignRight, bool readOnly)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.ReadOnly = readOnly;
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

        private void AddComboColumn(string name, int width)
        {
            DataGridViewComboBoxColumn column = new DataGridViewComboBoxColumn();
            column.Name = name;
            column.Width = width;
            column.FlatStyle = FlatStyle.Flat;
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
            Columns.Add(column);
        }
    }
}
