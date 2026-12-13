using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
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

    /// <summary>Une valeur saisie a été refusée par l'encodeur.</summary>
    internal sealed class ValueRejectedEventArgs : EventArgs
    {
        public WriteTarget Target { get; private set; }
        public EncodeResult Result { get; private set; }

        public ValueRejectedEventArgs(WriteTarget target, EncodeResult result)
        {
            Target = target;
            Result = result;
        }
    }

    /// <summary>Une valeur saisie est acceptée : elle peut être envoyée à l'appareil.</summary>
    internal sealed class ValueAcceptedEventArgs : EventArgs
    {
        public int RowIndex { get; private set; }
        public WriteTarget Target { get; private set; }
        public ushort[] Words { get; private set; }

        /// <summary>La valeur telle qu'elle est affichée dans la cellule (forme normalisée).</summary>
        public string Text { get; private set; }

        public ValueAcceptedEventArgs(int rowIndex, WriteTarget target, ushort[] words, string text)
        {
            RowIndex = rowIndex;
            Target = target;
            Words = words;
            Text = text;
        }
    }

    /// <summary>
    /// Le tableau de l'onglet « Écrire dans un appareil » : un point du profil par ligne.
    /// On y saisit la nouvelle valeur ; elle est vérifiée avec le type du point.
    /// </summary>
    internal sealed class WriteGrid : DataGridView
    {
        private const int ColAddress = 0;
        private const int ColForm = 1;
        private const int ColKind = 2;
        private const int ColAccess = 3;
        private const int ColAtScan = 4;
        private const int ColNewValue = 5;
        private const int ColToSend = 6;
        private const int ColReadBack = 7;
        private const int ColDescription = 8;

        // Couleur des cellules modifiables, calculée à partir de la couleur du tableau.
        private Color editableBack = Color.White;

        /// <summary>Combien de points du profil peuvent être écrits (FC01 et FC03).</summary>
        public int WritableCount { get; private set; }

        /// <summary>Une valeur saisie est refusée : c'est à la fenêtre d'en dire la raison.</summary>
        public event EventHandler<ValueRejectedEventArgs> ValueRejected;

        /// <summary>Une valeur saisie est acceptée : c'est à la fenêtre de l'envoyer.</summary>
        public event EventHandler<ValueAcceptedEventArgs> ValueAccepted;

        public WriteGrid()
        {
            Dock = DockStyle.Fill;
            ReadOnly = false;
            EditMode = DataGridViewEditMode.EditOnEnter;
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
            AddColumn("colToSend", 140, 100, true);
            AddColumn("colReadBack", 140, 100, true);
            AddColumn("colDescription", 200, 160, false);

            // Seule la colonne « Nouvelle valeur » s'édite (et pas pour les points en lecture seule).
            Columns[ColNewValue].ReadOnly = false;

            CellEndEdit += OnCellEndEdit;
        }

        public void ApplyTexts()
        {
            Columns["colAddress"].HeaderText = Strings.Grid_Address;
            Columns["colForm"].HeaderText = Strings.Col_Form;
            Columns["colKind"].HeaderText = Strings.Col_Type;
            Columns["colAccess"].HeaderText = Strings.Col_Access;
            Columns["colAtScan"].HeaderText = Strings.Col_AtScan;
            Columns["colNewValue"].HeaderText = Strings.Col_NewValue;
            Columns["colToSend"].HeaderText = Strings.Col_ToSend;
            Columns["colReadBack"].HeaderText = Strings.Col_ReadBack;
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
            editableBack = TableColors.EditableBack(back);
            ApplyEditableColors();
        }


        // Colorie la cellule « Nouvelle valeur » des points inscriptibles ; les autres gardent la couleur normale.
        private void ApplyEditableColors()
        {
            foreach (DataGridViewRow row in Rows)
            {
                WriteTarget target = row.Tag as WriteTarget;
                bool editable = (target != null) && target.Writable;
                row.Cells[ColNewValue].Style.BackColor = editable ? editableBack : Color.Empty;
            }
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
                    row.Cells[ColToSend].Value = "";
                    row.Cells[ColReadBack].Value = "";
                    row.Cells[ColDescription].Value = point.Description;

                    if (!target.Writable)
                    {
                        row.DefaultCellStyle.ForeColor = SystemColors.GrayText;
                        row.Cells[ColNewValue].ReadOnly = true;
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
            ApplyEditableColors();
        }

        // Les cellules qui dépendent de la langue : le type et l'accès.
        private void RefreshRow(DataGridViewRow row)
        {
            WriteTarget target = (WriteTarget)row.Tag;
            row.Cells[ColKind].Value = ReportOption.KindText(target.Point.Kind);
            row.Cells[ColAccess].Value = target.Writable ? Strings.Access_ReadWrite : Strings.Access_ReadOnly;
        }

        // La saisie d'une cellule « Nouvelle valeur » est terminée : on la vérifie.
        private void OnCellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != ColNewValue || e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = Rows[e.RowIndex];
            WriteTarget target = (WriteTarget)row.Tag;
            row.Cells[ColReadBack].Value = "";
            string text = Convert.ToString(row.Cells[ColNewValue].Value, CultureInfo.CurrentCulture);
            text = (text ?? "").Trim();

            if (text.Length == 0)
            {
                ClearEntry(row);
                return;
            }

            // Les nombres suivent les réglages régionaux de Windows, comme l'affichage des lectures.
            EncodeResult result = ValueEncoder.Encode(target.Form, target.Point.Kind,
                                                      target.Point.WordOrder, text, CultureInfo.CurrentCulture);
            if (!result.Succeeded)
            {
                ClearEntry(row);

                // Le message est affiché après la fin de l'édition, pour ne pas gêner le tableau.
                BeginInvoke(new Action(() => OnValueRejected(new ValueRejectedEventArgs(target, result))));
                return;
            }

            // La cellule reprend la forme normalisée (comme à la lecture), sauf si elle s'afficherait
            // en tiret (float minuscule) : on garde alors le texte saisi.
            string shown = ValueFormatter.Format(target.Point.Kind, result.Words, target.Point.WordOrder);
            string text2 = (shown == ValueFormatter.Dash) ? text : shown;
            row.Cells[ColNewValue].Value = text2;
            row.Cells[ColToSend].Value = string.Join(" ", result.Words);

            // L'envoi (avec sa question éventuelle) se fait après la fin de l'édition.
            int rowIndex = e.RowIndex;
            ushort[] words = result.Words;
            BeginInvoke(new Action(() => OnValueAccepted(new ValueAcceptedEventArgs(rowIndex, target, words, text2))));
        }

        /// <summary>Vide la saisie d'une ligne (nouvelle valeur et registres à envoyer).</summary>
        public void ClearEntry(int rowIndex)
        {
            ClearEntry(Rows[rowIndex]);
        }

        private void ClearEntry(DataGridViewRow row)
        {
            row.Cells[ColNewValue].Value = "";
            row.Cells[ColToSend].Value = "";
        }

        /// <summary>Affiche ce que l'appareil contient après l'écriture : vert si identique, rouge sinon.</summary>
        public void ShowReadBack(int rowIndex, ProbeResult readBack, bool matches)
        {
            DataGridViewRow row = Rows[rowIndex];
            WriteTarget target = (WriteTarget)row.Tag;
            DataGridViewCell cell = row.Cells[ColReadBack];

            if (readBack == null || !readBack.Exists)
            {
                cell.Value = ValueFormatter.Dash;
                cell.Style.ForeColor = Color.Firebrick;
                return;
            }

            cell.Value = ValueFormatter.Format(target.Point.Kind, readBack.Values.ToArray(), target.Point.WordOrder);
            cell.Style.ForeColor = matches ? Color.SeaGreen : Color.Firebrick;
        }

        private void OnValueAccepted(ValueAcceptedEventArgs e)
        {
            EventHandler<ValueAcceptedEventArgs> handler = ValueAccepted;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        private void OnValueRejected(ValueRejectedEventArgs e)
        {
            EventHandler<ValueRejectedEventArgs> handler = ValueRejected;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        private void AddColumn(string name, int width, float fillWeight, bool alignRight)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.Name = name;
            column.ReadOnly = true;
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
