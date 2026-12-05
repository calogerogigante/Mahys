using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Mahys.Core;

namespace Mahys.App
{
    /// <summary>
    /// Le tableau de l'onglet « Lire un appareil » : un point du profil par ligne.
    /// </summary>
    internal sealed class ReadGrid : DataGridView
    {
        private const int ColStatus = 0;
        private const int ColAddress = 1;
        private const int ColForm = 2;
        private const int ColKind = 3;
        private const int ColValue = 4;
        private const int ColAtScan = 5;
        private const int ColDescription = 6;

        // Retrouver la ligne d'un point du profil.
        private readonly Dictionary<ProfilePoint, DataGridViewRow> rowsByPoint
            = new Dictionary<ProfilePoint, DataGridViewRow>();

        // Le dernier contrôle fait sur chaque point (vide tant qu'on n'a pas lu).
        private readonly Dictionary<ProfilePoint, PointCheck> checksByPoint
            = new Dictionary<ProfilePoint, PointCheck>();

        public ReadGrid()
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

            AddColumn("colStatus", 110, 0, false);
            AddColumn("colAddress", 80, 0, true);
            AddColumn("colForm", 120, 0, false);
            AddColumn("colKind", 110, 0, false);
            AddColumn("colValue", 140, 100, true);
            AddColumn("colAtScan", 140, 100, true);
            AddColumn("colDescription", 200, 160, false);
        }

        public void ApplyTexts()
        {
            Columns["colStatus"].HeaderText = Strings.Col_Status;
            Columns["colAddress"].HeaderText = Strings.Grid_Address;
            Columns["colForm"].HeaderText = Strings.Col_Form;
            Columns["colKind"].HeaderText = Strings.Col_Type;
            Columns["colValue"].HeaderText = Strings.Grid_Value;
            Columns["colAtScan"].HeaderText = Strings.Col_AtScan;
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
            rowsByPoint.Clear();
            checksByPoint.Clear();
        }

        /// <summary>Remplit le tableau avec les points d'un profil (sans lecture : état et valeur vides).</summary>
        public void Load(ScanProfile profile)
        {
            Clear();
            List<DataGridViewRow> newRows = new List<DataGridViewRow>();

            foreach (ProfileRead read in profile.Reads)
            {
                foreach (ProfilePoint point in read.Points)
                {
                    DataGridViewRow row = new DataGridViewRow();
                    row.CreateCells(this);
                    row.Tag = point;

                    row.Cells[ColAddress].Value = point.Address.ToString();
                    row.Cells[ColForm].Value = MainForm.FormLabel(read.Form);
                    row.Cells[ColAtScan].Value = (point.Values.Length == 0)
                        ? ValueFormatter.Dash
                        : ValueFormatter.Format(point.Kind, point.Values, point.WordOrder);
                    row.Cells[ColDescription].Value = point.Description;

                    rowsByPoint[point] = row;
                    newRows.Add(row);
                }
            }

            // Adresses croissantes (tri stable : à adresse égale, l'ordre du profil est conservé).
            Rows.AddRange(newRows.OrderBy(r => ((ProfilePoint)r.Tag).Address).ToArray());

            foreach (DataGridViewRow row in Rows)
            {
                RefreshRow(row);
            }
        }

        /// <summary>Efface les résultats de lecture (les points du profil restent affichés).</summary>
        public void ResetChecks()
        {
            checksByPoint.Clear();
            foreach (DataGridViewRow row in Rows)
            {
                RefreshRow(row);
            }
        }

        /// <summary>Affiche les contrôles faits par la lecture.</summary>
        public void ShowChecks(IEnumerable<PointCheck> checks)
        {
            foreach (PointCheck check in checks)
            {
                checksByPoint[check.Expected] = check;

                DataGridViewRow row;
                if (rowsByPoint.TryGetValue(check.Expected, out row))
                {
                    RefreshRow(row);
                }
            }
        }

        // Recalcule les cellules qui dépendent de la langue ou de la lecture : type, état, valeur.
        private void RefreshRow(DataGridViewRow row)
        {
            ProfilePoint point = (ProfilePoint)row.Tag;
            row.Cells[ColKind].Value = ReportOption.KindText(point.Kind);

            PointCheck check;
            if (!checksByPoint.TryGetValue(point, out check))
            {
                row.Cells[ColStatus].Value = ValueFormatter.Dash;
                row.Cells[ColStatus].Style.ForeColor = Color.Empty;
                row.Cells[ColValue].Value = "";
                return;
            }

            switch (check.Status)
            {
                case PointStatus.Responds:
                    row.Cells[ColStatus].Value = Strings.Point_Responds;
                    row.Cells[ColStatus].Style.ForeColor = Color.Empty;
                    row.Cells[ColValue].Value = ValueFormatter.Format(
                        point.Kind, check.Result.Values.ToArray(), point.WordOrder);
                    break;

                case PointStatus.Missing:
                    row.Cells[ColStatus].Value = Strings.Point_Missing;
                    row.Cells[ColStatus].Style.ForeColor = Color.Gray;
                    row.Cells[ColValue].Value = ValueFormatter.Dash;
                    break;

                default:
                    row.Cells[ColStatus].Value = Strings.Point_Anomaly;
                    row.Cells[ColStatus].Style.ForeColor = Color.Firebrick;
                    row.Cells[ColValue].Value = ValueFormatter.Dash;
                    break;
            }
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
