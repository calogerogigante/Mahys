using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Mahys.Core;

namespace Mahys.App
{
    /// <summary>Ce qu'une ligne du tableau d'écriture représente : un point du profil, et sa forme de lecture.</summary>
    internal sealed class WriteTarget
    {
        public ReadForm Form { get; private set; }
        public ProfilePoint Point { get; private set; }

        /// <summary>Faux pour FC02 et FC04 : Modbus ne permet pas de les écrire.</summary>
        public bool Writable { get; private set; }

        public WriteTarget(ReadForm form, ProfilePoint point)
        {
            Form = form;
            Point = point;
            Writable = ValueKinds.IsWritable(form);
        }
    }

    /// <summary>
    /// Le tableau de l'onglet « Écrire dans un appareil » : un point du profil par ligne.
    /// </summary>
    internal sealed class WriteGrid : DataGridView
    {
        private const int ColAddress = 0;
        private const int ColForm = 1;
        private const int ColKind = 2;
        private const int ColAccess = 3;
        private const int ColAtScan = 4;
        private const int ColNewValue = 5;
        private const int ColDescription = 6;

        /// <summary>Combien de points du profil peuvent être écrits (FC01 et FC03).</summary>
        public int WritableCount { get; private set; }

        public WriteGrid()
        {
            Dock = DockStyle.Fill;
            ReadOnly = true;
            AllowUserToAddRows = false;
            AllowUserToDeleteRows = false;
            AllowUserToResizeRows = false;
            RowHeadersVisible = false;
            SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            BackgroundColor = SystemColors.Window;
            BorderStyle = BorderStyle.None;

            AddColumn("colAddress", 80, 0, true);
            AddColumn("colForm", 120, 0, false);
            AddColumn("colKind", 110, 0, false);
            AddColumn("colAccess", 130, 0, false);
            AddColumn("colAtScan", 140, 100, true);
            AddColumn("colNewValue", 140, 100, true);
            AddColumn("colDescription", 200, 160, false);
        }

        public void ApplyTexts()
        {
            Columns["colAddress"].HeaderText = Strings.Grid_Address;
            Columns["colForm"].HeaderText = Strings.Col_Form;
            Columns["colKind"].HeaderText = Strings.Col_Type;
            Columns["colAccess"].HeaderText = Strings.Col_Access;
            Columns["colAtScan"].HeaderText = Strings.Col_AtScan;
            Columns["colNewValue"].HeaderText = Strings.Col_NewValue;
            Columns["colDescription"].HeaderText = Strings.Col_Description;

            foreach (DataGridViewRow row in Rows)
            {
                RefreshRow(row);
            }
            Invalidate();
        }

        public void ApplyColors(Color back, bool stripes)
        {
            TableColors.Apply(this, back, stripes);
        }

        public void Clear()
        {
            Rows.Clear();
            WritableCount = 0;
        }

        /// <summary>Remplit le tableau avec les points d'un profil, par adresse croissante.</summary>
        public void Load(ScanProfile profile)
        {
            Clear();
            List<DataGridViewRow> newRows = new List<DataGridViewRow>();

            foreach (ProfileRead read in profile.Reads)
            {
                foreach (ProfilePoint point in read.Points)
                {
                    WriteTarget target = new WriteTarget(read.Form, point);
                    if (target.Writable)
                    {
                        WritableCount++;
                    }

                    DataGridViewRow row = new DataGridViewRow();
                    row.CreateCells(this);
                    row.Tag = target;

                    row.Cells[ColAddress].Value = point.Address.ToString();
                    row.Cells[ColForm].Value = MainForm.FormLabel(read.Form);
                    row.Cells[ColAtScan].Value = (point.Values.Length == 0)
                        ? ValueFormatter.Dash
                        : ValueFormatter.Format(point.Kind, point.Values, point.WordOrder);
                    row.Cells[ColNewValue].Value = "";
                    row.Cells[ColDescription].Value = point.Description;

                    if (!target.Writable)
                    {
                        row.DefaultCellStyle.ForeColor = SystemColors.GrayText;
                    }

                    newRows.Add(row);
                }
            }

            // Adresses croissantes (tri stable : à adresse égale, l'ordre du profil est conservé).
            Rows.AddRange(newRows.OrderBy(r => ((WriteTarget)r.Tag).Point.Address).ToArray());

            foreach (DataGridViewRow row in Rows)
            {
                RefreshRow(row);
            }
        }

        // Les cellules qui dépendent de la langue : le type et l'accès.
        private void RefreshRow(DataGridViewRow row)
        {
            WriteTarget target = (WriteTarget)row.Tag;
            row.Cells[ColKind].Value = ReportOption.KindText(target.Point.Kind);
            row.Cells[ColAccess].Value = target.Writable ? Strings.Access_ReadWrite : Strings.Access_ReadOnly;
        }

        private void AddColumn(string name, int width, float fillWeight, bool alignRight)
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
        }
    }
}
