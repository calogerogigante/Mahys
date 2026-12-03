using System.Drawing;
using System.Windows.Forms;

namespace Mahys.App
{
    /// <summary>
    /// Le tableau de l'onglet « Create a report » : une ligne par adresse trouvée,
    /// avec la case Garder, l'interprétation choisie, l'ordre des mots, la valeur,
    /// le binaire et la description saisie à la main.
    /// </summary>
    internal sealed class ReportGrid : DataGridView
    {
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
