using Mahys.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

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

    /// <summary>Un choix du combobox « Mettre les lignes cochées en » : une forme de lecture et un type.</summary>
    internal sealed class BulkChoice
    {
        public ReadForm Form { get; private set; }
        public ValueKind Kind { get; private set; }

        public BulkChoice(ReadForm form, ValueKind kind)
        {
            Form = form;
            Kind = kind;
        }

        // Même texte que dans la liste de chaque ligne, par exemple « FC03 ×2 · Float 32 ».
        public override string ToString()
        {
            return MainForm.FormLabel(Form) + " · " + ReportOption.KindText(Kind);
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

        private WordOrder defaultOrder = WordOrder.HighWordFirst;
        private bool updating;

        private int sortState;      // 0 = regroupé par fonction, 1 = adresse croissante, 2 = adresse décroissante
        private bool bulk;          // vrai pendant un « Tout cocher / Tout décocher »

        /// <summary>Levé quand le nombre de points gardés a pu changer.</summary>
        public event EventHandler KeptChanged;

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

            Columns[ColAddress].SortMode = DataGridViewColumnSortMode.Programmatic;

            EditMode = DataGridViewEditMode.EditOnEnter;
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
            ResetSort();
            Rows.Clear();
            RaiseKeptChanged();
        }

        /// <summary>Coche ou décoche la case Garder de toutes les lignes.</summary>
        public void SetAllKept(bool kept)
        {
            EndEdit();
            bulk = true;
            try
            {
                foreach (DataGridViewRow row in Rows)
                {
                    row.Cells[ColKeep].Value = kept;
                }
            }
            finally
            {
                bulk = false;
            }
            RaiseKeptChanged();
        }

        /// <summary>
        /// Remplit le tableau à partir d'un rapport de scan : une ligne par adresse trouvée, pour chaque
        /// fonction, avec toutes les interprétations possibles (formes qui ont trouvé l'adresse x types permis).
        /// </summary>
        public void Load(ScanReport report, WordOrder defaultOrder_)
        {
            defaultOrder = defaultOrder_;
            ResetSort();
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
                    newRows.Add(CreateRow(pair.Key, pair.Value));
                }
            }

            Rows.AddRange(newRows.ToArray());
            RaiseKeptChanged();
        }

        private DataGridViewRow CreateRow(ushort address, List<ReportOption> options)
        {
            ReportOption first = options[0];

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

            row.Cells[ColDescription].Value = string.Format(Strings.Report_DefaultDescription,
                address, "FC" + ((int)first.Form.Function).ToString("D2"));

            RefreshRow(row);
            return row;
        }

        // Un choix dans une liste est pris en compte tout de suite, sans quitter la cellule.
        protected override void OnCurrentCellDirtyStateChanged(EventArgs e)
        {
            base.OnCurrentCellDirtyStateChanged(e);
            if (IsCurrentCellDirty
                && (CurrentCell is DataGridViewComboBoxCell || CurrentCell is DataGridViewCheckBoxCell))
            {
                CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        protected override void OnCellValueChanged(DataGridViewCellEventArgs e)
        {
            base.OnCellValueChanged(e);
            if (bulk || e.RowIndex < 0)
            {
                return;
            }

            if (e.ColumnIndex == ColKeep)
            {
                RaiseKeptChanged();
            }
            else if (!updating && (e.ColumnIndex == ColKind || e.ColumnIndex == ColWordOrder))
            {
                RefreshRow(Rows[e.RowIndex]);
            }
        }

        // Une cellule de liste rend le TEXTE choisi, pas l'objet : on retrouve l'objet par son texte.
        private static ReportOption FindOption(DataGridViewRow row, object value)
        {
            ReportOption option = value as ReportOption;
            if (option != null)
            {
                return option;
            }

            string text = value as string;
            List<ReportOption> options = row.Tag as List<ReportOption>;
            if (text == null || options == null)
            {
                return null;
            }
            return options.FirstOrDefault(o => o.ToString() == text);
        }

        private static WordChoice FindChoice(object value)
        {
            WordChoice choice = value as WordChoice;
            if (choice != null)
            {
                return choice;
            }

            string text = value as string;
            if (text == WordChoice.High.ToString())
            {
                return WordChoice.High;
            }
            if (text == WordChoice.Low.ToString())
            {
                return WordChoice.Low;
            }
            return null;
        }

        /// <summary>
        /// Remet une ligne d'aplomb après un changement d'interprétation ou d'ordre des mots :
        /// ordre des mots actif (ou grisé), valeur et binaire recalculés.
        /// </summary>
        private void RefreshRow(DataGridViewRow row)
        {
            ReportOption option = FindOption(row, row.Cells[ColKind].Value);
            if (option == null)
            {
                return;
            }

            updating = true;
            try
            {
                // On remet l'objet dans la cellule (elle contient le texte après un choix).
                if (!(row.Cells[ColKind].Value is ReportOption))
                {
                    row.Cells[ColKind].Value = option;
                }

                DataGridViewComboBoxCell orderCell = (DataGridViewComboBoxCell)row.Cells[ColWordOrder];
                bool multi = ValueKinds.NeedsWordOrder(option.Form);
                orderCell.ReadOnly = !multi;
                orderCell.Style.BackColor = multi ? Color.Empty : Color.FromArgb(240, 240, 240);

                WordChoice choice = FindChoice(orderCell.Value);
                if (!multi)
                {
                    orderCell.Value = null;
                    choice = null;
                }
                else if (choice == null)
                {
                    choice = WordChoice.For(defaultOrder);
                    orderCell.Value = choice;
                }
                else if (!(orderCell.Value is WordChoice))
                {
                    orderCell.Value = choice;
                }

                WordOrder order = (choice != null) ? choice.Order : defaultOrder;
                ushort[] words = option.Result.Values.ToArray();

                row.Cells[ColValue].Value = ValueFormatter.Format(option.Kind, words, order);
                row.Cells[ColBinary].Value = (option.Kind == ValueKind.Bit)
                    ? ValueFormatter.Dash
                    : ValueInterpreter.ToBinary(words);
            }
            finally
            {
                updating = false;
            }
        }

        /// <summary>
        /// Met toutes les lignes cochées dans l'interprétation demandée, quand elle est possible pour
        /// leur adresse ; les autres lignes cochées restent telles quelles.
        /// </summary>
        public void ApplyToKept(ReadForm form, ValueKind kind, out int applied, out int skipped)
        {
            EndEdit();
            applied = 0;
            skipped = 0;

            foreach (DataGridViewRow row in Rows)
            {
                if ((row.Cells[ColKeep].Value as bool?) != true)
                {
                    continue;
                }

                List<ReportOption> options = row.Tag as List<ReportOption>;
                ReportOption match = (options == null)
                    ? null
                    : options.FirstOrDefault(o => o.Form.Equals(form) && o.Kind == kind);

                if (match == null)
                {
                    skipped++;
                    continue;
                }

                // Le changement de valeur recalcule la ligne (ordre des mots, valeur, binaire).
                row.Cells[ColKind].Value = match;
                applied++;
            }
        }

        /// <summary>Le nombre de lignes dont la case Garder est cochée.</summary>
        public int KeptCount
        {
            get
            {
                int count = 0;
                foreach (DataGridViewRow row in Rows)
                {
                    if ((row.Cells[ColKeep].Value as bool?) == true)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        /// <summary>
        /// Les points gardés, regroupés par forme de lecture (triées par fonction puis par nombre de points),
        /// avec le type, l'ordre des mots et la description de chacun.
        /// </summary>
        public List<ProfileRead> GetKeptReads()
        {
            EndEdit();
            Dictionary<ReadForm, ProfileRead> reads = new Dictionary<ReadForm, ProfileRead>();

            foreach (DataGridViewRow row in Rows)
            {
                if ((row.Cells[ColKeep].Value as bool?) != true)
                {
                    continue;
                }

                ReportOption option = FindOption(row, row.Cells[ColKind].Value);
                if (option == null)
                {
                    continue;
                }

                WordChoice choice = FindChoice(row.Cells[ColWordOrder].Value);

                ProfilePoint point = new ProfilePoint();
                point.Address = option.Result.Address;
                point.Values = option.Result.Values.ToArray();
                point.Kind = option.Kind;
                point.WordOrder = (choice != null && ValueKinds.NeedsWordOrder(option.Form))
                    ? choice.Order
                    : WordOrder.HighWordFirst;
                point.Description = Convert.ToString(row.Cells[ColDescription].Value) ?? "";

                ProfileRead read;
                if (!reads.TryGetValue(option.Form, out read))
                {
                    read = new ProfileRead(option.Form);
                    reads[option.Form] = read;
                }
                read.Points.Add(point);
            }

            foreach (ProfileRead read in reads.Values)
            {
                read.Points.Sort((a, b) => a.Address.CompareTo(b.Address));
            }

            return reads.Values
                .OrderBy(r => (int)r.Form.Function)
                .ThenBy(r => r.Form.Count)
                .ToList();
        }

        private void RaiseKeptChanged()
        {
            EventHandler handler = KeptChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        // Un clic sur « Adresse » : regroupé par fonction -> adresse croissante -> adresse décroissante -> ...
        protected override void OnColumnHeaderMouseClick(DataGridViewCellMouseEventArgs e)
        {
            base.OnColumnHeaderMouseClick(e);
            if (e.ColumnIndex != ColAddress || Rows.Count == 0)
            {
                return;
            }

            EndEdit();
            sortState = (sortState + 1) % 3;
            ApplySort();
        }

        private void ApplySort()
        {
            switch (sortState)
            {
                case 1:
                    Sort(new RowComparer(true, true));
                    Columns[ColAddress].HeaderCell.SortGlyphDirection = SortOrder.Ascending;
                    break;
                case 2:
                    Sort(new RowComparer(true, false));
                    Columns[ColAddress].HeaderCell.SortGlyphDirection = SortOrder.Descending;
                    break;
                default:
                    Sort(new RowComparer(false, true));
                    Columns[ColAddress].HeaderCell.SortGlyphDirection = SortOrder.None;
                    break;
            }
        }

        private void ResetSort()
        {
            sortState = 0;
            Columns[ColAddress].HeaderCell.SortGlyphDirection = SortOrder.None;
        }

        private static int AddressOf(DataGridViewRow row)
        {
            return ((List<ReportOption>)row.Tag)[0].Result.Address;
        }

        private static int FunctionOf(DataGridViewRow row)
        {
            return (int)((List<ReportOption>)row.Tag)[0].Form.Function;
        }

        // Compare deux lignes : par adresse (puis fonction), ou par fonction (puis adresse) pour l'ordre d'origine.
        private sealed class RowComparer : IComparer
        {
            private readonly bool byAddress;
            private readonly int sign;

            public RowComparer(bool byAddress, bool ascending)
            {
                this.byAddress = byAddress;
                sign = ascending ? 1 : -1;
            }

            public int Compare(object x, object y)
            {
                DataGridViewRow a = (DataGridViewRow)x;
                DataGridViewRow b = (DataGridViewRow)y;
                int byAddr = AddressOf(a).CompareTo(AddressOf(b));
                int byFunc = FunctionOf(a).CompareTo(FunctionOf(b));

                if (byAddress)
                {
                    return sign * (byAddr != 0 ? byAddr : byFunc);
                }
                return byFunc != 0 ? byFunc : byAddr;
            }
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
