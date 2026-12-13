using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.IO.Ports;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using Mahys.Core;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace Mahys.App
{
    public partial class MainForm : Form
    {
        private const int MaxRanges = 10;
        private const int RangeRowHeight = 32;
        private readonly List<RangeRow> rangeRows = new List<RangeRow>();

        private bool scanning;

        // Interrupteur de développement : à true, un fichier de débogage est écrit à côté de l'exécutable
        // à la fin de chaque scan (Mahys-debug-AAAAMMJJ-HHMMSS.txt). À remettre à false avant une release.
        private const bool WriteDebugFile = false;

        private readonly ToolTip tipComm = new ToolTip();

        private CancellationTokenSource scanCts;
        private ScanReport lastReport;
        private List<ReadForm> scanForms = new List<ReadForm>();
        private readonly Dictionary<ReadForm, int> foundByForm = new Dictionary<ReadForm, int>();

        private static readonly ReadForm[] AllForms =
        {
            new ReadForm(ModbusFunction.ReadCoils, 1),
            new ReadForm(ModbusFunction.ReadDiscreteInputs, 1),
            new ReadForm(ModbusFunction.ReadHoldingRegisters, 1),
            new ReadForm(ModbusFunction.ReadInputRegisters, 1),
            new ReadForm(ModbusFunction.ReadHoldingRegisters, 2),
            new ReadForm(ModbusFunction.ReadInputRegisters, 2),
            new ReadForm(ModbusFunction.ReadHoldingRegisters, 4),
            new ReadForm(ModbusFunction.ReadInputRegisters, 4)
        };

        private readonly Dictionary<ReadForm, ResultGrid> grids = new Dictionary<ReadForm, ResultGrid>();
        private const string ProjectUrl = "https://github.com/calogerogigante/Mahys";

        private ReportGrid reportGrid;
        private DeviceInfo lastDevice;
        private ScanRangeSet lastRanges;
        private DateTime lastScanDate;

        private ReadGrid readGrid;
        private WriteGrid writeGrid;
        private ScanProfile readProfile;
        private string readFileName;
        private TabPage busyTab;

        private volatile int autoIntervalMs = 5000;
        private bool autoRunning;
        private bool settingAuto;

        // La ProgressBar de Windows n'accepte que 3 couleurs : vert, rouge, jaune.
        private const int PBM_SETSTATE = 0x0410;
        private const int PBST_NORMAL = 1;
        private const int PBST_PAUSED = 3;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        // Vert pour un scan, jaune pour une lecture.
        private void SetProgressColor(bool forRead)
        {
            SendMessage(progScan.Handle, PBM_SETSTATE,
                        (IntPtr)(forRead ? PBST_PAUSED : PBST_NORMAL), IntPtr.Zero);
        }

        //################################################################################################
        public MainForm()
        {
            InitializeComponent();
            InitLinkSettings();
            InitRanges();
            BuildFormTabs();
            BuildReportTab();
            BuildReadTab();
            BuildWriteTab();

            menuViewTableColor.Click += menuViewTableColor_Click;
            menuViewStripes.Click += menuViewStripes_Click;
            menuViewResetColors.Click += menuViewResetColors_Click;
            menuFileExit.Click += menuFileExit_Click;
            BuildFileMenu();
            menuHelpAbout.Click += menuHelpAbout_Click;
            menuHelpProject.Click += menuHelpProject_Click;
            menuViewReadColor.Click += menuViewReadColor_Click;
            ApplyTableColors();

            radHighWord.CheckedChanged += radWordOrder_CheckedChanged;
            radLowWord.CheckedChanged += radWordOrder_CheckedChanged;

            tabForms.SelectedIndexChanged += tabForms_SelectedIndexChanged;

            string savedLanguage = Properties.Settings.Default.Language;
            if (!string.IsNullOrEmpty(savedLanguage))
            {
                try
                {
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo(savedLanguage);
                }
                catch (CultureNotFoundException)
                {
                    // Valeur invalide dans user.config : on garde la langue de Windows.
                }
            }

            btnRefreshPorts.Click += btnRefreshPorts_Click;
            ApplyTexts();
            RefreshPorts();
            SetScanning(false);
        }

        //################################################################################################
        private void ApplyTexts()
        {
            Text = Strings.MainForm_Title;
            menuLanguage.Text = Strings.Menu_Language;

            string current = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            menuLanguageFrench.Checked = (current == "fr");
            menuLanguageEnglish.Checked = (current != "fr");
            grpCommunication.Text = Strings.Comm_Title;
            lblPort.Text = Strings.Comm_Port;
            btnRefreshPorts.Text = Strings.Comm_Refresh;

            tabScan.Text = Strings.Tab_Scan;
            tabReport.Text = Strings.Tab_Report;
            tabRead.Text = Strings.Tab_Read;
            tabWrite.Text = Strings.Tab_Write;

            lblSlaveId.Text = Strings.Comm_SlaveId;
            lblBaud.Text = Strings.Comm_Baud;
            lblParity.Text = Strings.Comm_Parity;
            lblDataBits.Text = Strings.Comm_DataBits;
            lblStopBits.Text = Strings.Comm_StopBits;
            lblPause.Text = Strings.Comm_Pause;
            lblTimeout.Text = Strings.Comm_Timeout;
            tipComm.SetToolTip(nudPause, Strings.Tip_Pause);
            tipComm.SetToolTip(nudTimeout, Strings.Tip_Timeout);
            FillParity();

            grpRanges.Text = Strings.Ranges_Title;
            btnAddRange.Text = Strings.Range_Add;
            foreach (RangeRow row in rangeRows)
            {
                row.ApplyTexts();
            }
            grpForms.Text = Strings.Forms_Title;
            lblFormsHelp.Text = Strings.Forms_Help;

            grpScan.Text = Strings.Scan_Title;
            btnStart.Text = Strings.Scan_Start;
            btnStop.Text = Strings.Scan_Stop;
            lblScanNote.Text = Strings.Scan_LockNote;

            lblWordOrder.Text = Strings.Word_Title;
            radHighWord.Text = Strings.Word_High;
            radLowWord.Text = Strings.Word_Low;
            lblWordNote.Text = Strings.Word_Note;

            foreach (ResultGrid grid in grids.Values)
            {
                grid.ApplyTexts();
            }
            UpdateGridNote();

            menuView.Text = Strings.Menu_View;
            menuViewTableColor.Text = Strings.Menu_TableColor;
            menuViewReadColor.Text = Strings.Menu_ReadColor;
            menuViewStripes.Text = Strings.Menu_Stripes;
            menuViewResetColors.Text = Strings.Menu_ResetColors;

            menuFile.Text = Strings.Menu_File;
            menuFileExit.Text = Strings.Menu_FileExit;
            menuFileOpenProfile.Text = Strings.Menu_FileOpenProfile;
            menuFileSaveProfile.Text = Strings.Menu_FileSaveProfile;
            menuHelp.Text = Strings.Menu_Help;
            menuHelpAbout.Text = Strings.Menu_HelpAbout;
            menuHelpProject.Text = Strings.Menu_HelpProject;

            lblBrand.Text = Strings.Report_Brand;
            lblModel.Text = Strings.Report_Model;
            btnSaveProfile.Text = Strings.Report_Save;
            lblReportHint.Text = Strings.Report_Hint;
            btnCheckAll.Text = Strings.Report_CheckAll;
            btnUncheckAll.Text = Strings.Report_UncheckAll;
            lblBulkKind.Text = Strings.Report_BulkLabel;
            btnBulkGo.Text = Strings.Report_BulkGo;
            FillBulkChoices();
            reportGrid.ApplyTexts();

            UpdateKeptLabel();

            btnOpenProfile.Text = Strings.Read_Open;
            lblReadBanner.Text = Strings.Read_Banner;
            chkAutoRefresh.Text = Strings.Read_Auto;
            lblSeconds.Text = Strings.Read_Seconds;
            readGrid.ApplyTexts();
            btnReadNow.Text = Strings.Read_Now;
            btnReadStop.Text = Strings.Read_Stop;
            UpdateReadInfo();

            lblWriteNotice.Text = Strings.Write_Notice;
            chkConfirmWrite.Text = Strings.Write_Confirm;
            chkUseMultiple.Text = Strings.Write_UseMultiple;
            writeGrid.ApplyTexts();
            UpdateWriteInfo();
        }

        //################################################################################################
        private void ChangeLanguage(string cultureName)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureName);

            Properties.Settings.Default.Language = cultureName;
            Properties.Settings.Default.Save();

            ApplyTexts();
        }

        //################################################################################################
        private void btnRefreshPorts_Click(object sender, EventArgs e)
        {
            RefreshPorts();
        }

        //################################################################################################
        // Nom du port choisi (par exemple COM14), sans la description affichée dans la liste.
        private string SelectedPortName
        {
            get
            {
                PortItem item = cmbPort.SelectedItem as PortItem;
                return item != null ? item.Name : cmbPort.Text;
            }
        }

        //################################################################################################
        private void RefreshPorts()
        {
            string previous = SelectedPortName;

            string[] names;
            try
            {
                names = SerialPort.GetPortNames();
            }
            catch (Exception)
            {
                // Liste illisible : on démarre quand même, avec une liste vide.
                names = new string[0];
            }
            Array.Sort(names, (a, b) => PortNumber(a).CompareTo(PortNumber(b)));

            // Descriptions lues auprès de Windows ; vides si indisponibles.
            Dictionary<string, string> descriptions = PortItem.ReadDescriptions();

            cmbPort.Items.Clear();
            int selected = -1;
            for (int i = 0; i < names.Length; i++)
            {
                string description;
                descriptions.TryGetValue(names[i], out description);
                cmbPort.Items.Add(new PortItem(names[i], description));

                if (names[i] == previous)
                {
                    selected = i;
                }
            }

            // On garde le port choisi s'il existe toujours, sinon on prend le premier.
            if (selected >= 0)
            {
                cmbPort.SelectedIndex = selected;
            }
            else if (names.Length > 0)
            {
                cmbPort.SelectedIndex = 0;
            }
        }

        //################################################################################################
        private void InitLinkSettings()
        {
            nudSlaveId.Minimum = 1;
            nudSlaveId.Maximum = 247;
            nudSlaveId.Value = 1;

            cmbBaud.Items.AddRange(new object[] { "1200", "2400", "4800", "9600", "19200", "38400", "57600", "115200" });
            cmbBaud.SelectedItem = "38400";

            cmbDataBits.Items.AddRange(new object[] { "7", "8" });
            cmbDataBits.SelectedItem = "8";

            cmbStopBits.Items.AddRange(new object[] { "1", "2" });
            cmbStopBits.SelectedItem = "1";
        }

        //################################################################################################
        private void FillParity()
        {
            int index = cmbParity.SelectedIndex;
            if (index < 0)
            {
                index = 0;
            }
            cmbParity.Items.Clear();
            cmbParity.Items.AddRange(new object[] { Strings.Parity_None, Strings.Parity_Odd, Strings.Parity_Even });
            cmbParity.SelectedIndex = index;
        }

        //################################################################################################
        private void InitRanges()
        {
            AddRangeRow();
        }

        //################################################################################################
        private void btnAddRange_Click(object sender, EventArgs e)
        {
            AddRangeRow();
        }

        //################################################################################################
        private void AddRangeRow()
        {
            if (rangeRows.Count >= MaxRanges)
            {
                return;
            }
            RangeRow row = new RangeRow();
            row.ApplyTexts();
            row.RemoveClicked += RangeRow_RemoveClicked;
            rangeRows.Add(row);
            panRanges.Controls.Add(row);
            UpdateRangesLayout();
            panRanges.ScrollControlIntoView(row);
        }

        //################################################################################################
        private void RangeRow_RemoveClicked(object sender, EventArgs e)
        {
            RangeRow row = (RangeRow)sender;
            rangeRows.Remove(row);
            panRanges.Controls.Remove(row);
            row.Dispose();
            UpdateRangesLayout();
        }

        //################################################################################################
        private void UpdateRangesLayout()
        {
            panRanges.AutoScrollPosition = new Point(0, 0);
            for (int i = 0; i < rangeRows.Count; i++)
            {
                rangeRows[i].Location = new Point(0, i * RangeRowHeight);
                rangeRows[i].CanRemove = (i > 0);
            }
            btnAddRange.Enabled = (rangeRows.Count < MaxRanges);
        }

        //################################################################################################
        // "COM12" donne 12, pour trier COM2 avant COM10.
        private static int PortNumber(string name)
        {
            int number;
            if (name.Length > 3 && int.TryParse(name.Substring(3), out number))
            {
                return number;
            }
            return int.MaxValue;
        }

        //################################################################################################
        private void menuLanguageEnglish_Click(object sender, EventArgs e)
        {
            ChangeLanguage("en");
        }

        //################################################################################################
        private void menuLanguageFrench_Click(object sender, EventArgs e)
        {
            ChangeLanguage("fr");
        }

        //################################################################################################
        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        //################################################################################################
        private void grpCommunication_Enter(object sender, EventArgs e)
        {

        }

        //################################################################################################
        private async void btnStart_Click(object sender, EventArgs e)
        {
            string portName = SelectedPortName;
            if (string.IsNullOrEmpty(portName))
            {
                ShowMessage(Strings.Msg_NoPort);
                return;
            }

            List<ScanRange> ranges = new List<ScanRange>();
            foreach (RangeRow row in rangeRows)
            {
                if (row.Used)
                {
                    ranges.Add(new ScanRange((ushort)row.Start, (ushort)row.End));
                }
            }
            if (ranges.Count == 0)
            {
                ShowMessage(Strings.Msg_NoRange);
                return;
            }
            ScanRangeSet rangeSet = new ScanRangeSet(ranges);

            List<ReadForm> forms = GetSelectedForms();
            if (forms.Count == 0)
            {
                ShowMessage(Strings.Msg_NoForm);
                return;
            }

            DeviceInfo device = GetDeviceInfo();

            int timeoutMs = (int)nudTimeout.Value;
            int pauseMs = (int)nudPause.Value;

            scanForms = forms;
            foundByForm.Clear();
            scanCts = new CancellationTokenSource();
            CancellationToken token = scanCts.Token;
            Progress<ScanProgress> progress = new Progress<ScanProgress>(OnScanProgress);

            progScan.Maximum = 1000;
            progScan.Value = 0;
            lblScanStatus.Text = string.Empty;
            ResetFormTabs();
            FillGrids(null);
            reportGrid.Clear();
            UpdateReportButtons();
            lastReport = null;
            UpdateGridNote();

            SetProgressColor(false);
            busyTab = tabScan;
            SetScanning(true);

            ScanReport report = null;
            string error = null;
            try
            {
                report = await Task.Run(() =>
                {
                    using (SerialModbusConnection connection =
                        SerialModbusConnection.Open(portName, device, timeoutMs, pauseMs))
                    {
                        ModbusScanner scanner = new ModbusScanner(connection.CreateProbe(device.SlaveId));
                        return scanner.ScanForms(forms, rangeSet, progress, token);
                    }
                });
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            bool stopped = token.IsCancellationRequested;
            scanCts.Dispose();
            scanCts = null;
            SetScanning(false);

            if (error != null)
            {
                ShowMessage(string.Format(Strings.Msg_ScanError, error));
                return;
            }

            lastReport = report;
            lastDevice = device;
            lastRanges = rangeSet;
            lastScanDate = DateTime.Now;
            if (WriteDebugFile)
            {
                SaveDebugFile(portName);
            }
            UpdateFormTabs(report);
            FillGrids(report);
            UpdateGridNote();
            reportGrid.Load(report, radHighWord.Checked ? WordOrder.HighWordFirst : WordOrder.LowWordFirst);
            UpdateReportButtons();
            string format = stopped ? Strings.Status_Stopped : Strings.Status_Done;
            lblScanStatus.Text = string.Format(format, report.TotalFound);
            lblScanStatus.Visible = true;
        }

        //################################################################################################
        // Écrit un fichier texte de débogage à côté de l'exécutable, avec tout ce que le dernier scan a obtenu.
        private void SaveDebugFile(string portName)
        {
            string fileName = "Mahys-debug-"
                + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) + ".txt";
            string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);

            try
            {
                string content = DebugReport.Build(lastReport, lastDevice, lastRanges, lastScanDate,
                                                   scanForms, portName, (int)nudTimeout.Value, radHighWord.Checked);
                System.IO.File.WriteAllText(path, content, new System.Text.UTF8Encoding(true));
            }
            catch (Exception ex)
            {
                ShowMessage("Debug file: " + ex.Message);
            }
        }

        //################################################################################################
        private void btnStop_Click(object sender, EventArgs e)
        {
            if (scanCts != null)
            {
                scanCts.Cancel();
                btnStop.Enabled = false;
            }
        }

        //################################################################################################
        private void OnScanProgress(ScanProgress p)
        {
            if (!scanning)
            {
                return;
            }

            foundByForm[p.Form] = p.Found;

            // Affichage en direct : les nouvelles lectures valides rejoignent le tableau de leur forme,
            // et le compteur de l'onglet suit.
            grids[p.Form].Append(p.NewResults);
            int tabIndex = Array.IndexOf(AllForms, p.Form);
            if (tabIndex >= 0)
            {
                tabForms.TabPages[tabIndex].Text = FormLabel(p.Form) + " [ " + p.Found + " ]";
            }

            int index = scanForms.IndexOf(p.Form);
            double inForm = (p.Total == 0) ? 1.0 : (double)p.Done / p.Total;
            double fraction = (index + inForm) / scanForms.Count;
            progScan.Value = Math.Min(progScan.Maximum, (int)(fraction * progScan.Maximum));

            lblScanStatus.Text = string.Format(Strings.Status_Progress,
                index + 1, scanForms.Count, FormLabel(p.Form), p.Done, p.Total,
                foundByForm.Values.Sum());
        }

        //################################################################################################
        private DeviceInfo GetDeviceInfo()
        {
            DeviceInfo device = new DeviceInfo();
            device.SlaveId = (byte)nudSlaveId.Value;
            device.BaudRate = int.Parse(cmbBaud.Text);
            string[] parities = { "None", "Odd", "Even" };
            device.Parity = parities[cmbParity.SelectedIndex];
            device.DataBits = int.Parse(cmbDataBits.Text);
            device.StopBits = (cmbStopBits.Text == "2") ? "Two" : "One";
            device.PauseMs = (int)nudPause.Value;
            device.TimeoutMs = (int)nudTimeout.Value;
            return device;
        }

        //################################################################################################
        private List<ReadForm> GetSelectedForms()
        {
            List<ReadForm> forms = new List<ReadForm>();
            AddFormIfChecked(forms, chkFc01, ModbusFunction.ReadCoils, 1);
            AddFormIfChecked(forms, chkFc02, ModbusFunction.ReadDiscreteInputs, 1);
            AddFormIfChecked(forms, chkFc03, ModbusFunction.ReadHoldingRegisters, 1);
            AddFormIfChecked(forms, chkFc04, ModbusFunction.ReadInputRegisters, 1);
            AddFormIfChecked(forms, chkFc03x2, ModbusFunction.ReadHoldingRegisters, 2);
            AddFormIfChecked(forms, chkFc04x2, ModbusFunction.ReadInputRegisters, 2);
            AddFormIfChecked(forms, chkFc03x4, ModbusFunction.ReadHoldingRegisters, 4);
            AddFormIfChecked(forms, chkFc04x4, ModbusFunction.ReadInputRegisters, 4);
            return forms;
        }

        //################################################################################################
        private static void AddFormIfChecked(List<ReadForm> forms, CheckBox box,
                                             ModbusFunction function, int count)
        {
            if (box.Checked)
            {
                forms.Add(new ReadForm(function, count));
            }
        }

        //################################################################################################
        internal static string FormLabel(ReadForm form)
        {
            string text = "FC" + ((int)form.Function).ToString("D2");
            if (form.Count > 1)
            {
                text += " ×" + form.Count;
            }
            return text;
        }

        //################################################################################################
        private void BuildFormTabs()
        {
            // Les titres des onglets sont en gras (police du TabControl),
            // le contenu des pages reprend la police normale de la fenêtre.
            Font pageFont = new Font(Font, FontStyle.Regular);

            tabForms.TabPages.Clear();
            foreach (ReadForm form in AllForms)
            {
                TabPage page = new TabPage();
                page.Font = pageFont;
                ResultGrid grid = new ResultGrid(form);
                page.Controls.Add(grid);
                grids[form] = grid;
                tabForms.TabPages.Add(page);
            }
            ResetFormTabs();
        }

        //################################################################################################
        private void BuildReportTab()
        {
            reportGrid = new ReportGrid();
            tabReport.Controls.Add(reportGrid);
            reportGrid.BringToFront();
            btnSaveProfile.Enabled = false;
            btnCheckAll.Click += btnCheckAll_Click;
            btnUncheckAll.Click += btnUncheckAll_Click;
            btnBulkGo.Click += btnBulkGo_Click;

            reportGrid.KeptChanged += reportGrid_KeptChanged;
            btnSaveProfile.Click += btnSaveProfile_Click;
            UpdateReportButtons();
        }

        //################################################################################################
        private void btnCheckAll_Click(object sender, EventArgs e)
        {
            reportGrid.SetAllKept(true);
        }

        //################################################################################################
        private void btnUncheckAll_Click(object sender, EventArgs e)
        {
            reportGrid.SetAllKept(false);
        }

        //################################################################################################
        // Les 24 choix du combobox : chaque forme de lecture avec chacun de ses types permis.
        // On le remplit à chaque changement de langue pour que les textes suivent.
        private void FillBulkChoices()
        {
            int index = cmbBulkKind.SelectedIndex;
            cmbBulkKind.Items.Clear();
            foreach (ReadForm form in AllForms)
            {
                foreach (ValueKind kind in ValueKinds.AllowedFor(form))
                {
                    cmbBulkKind.Items.Add(new BulkChoice(form, kind));
                }
            }
            cmbBulkKind.SelectedIndex = index;
        }

        //################################################################################################
        private void btnBulkGo_Click(object sender, EventArgs e)
        {
            BulkChoice choice = cmbBulkKind.SelectedItem as BulkChoice;
            if (choice == null)
            {
                return;
            }

            int applied;
            int skipped;
            reportGrid.ApplyToKept(choice.Form, choice.Kind, out applied, out skipped);

            lblScanStatus.Text = string.Format(Strings.Status_BulkDone, applied, skipped);
            lblScanStatus.Visible = true;
        }

        //################################################################################################
        private void UpdateReportButtons()
        {
            bool any = reportGrid.RowCount > 0;
            btnCheckAll.Enabled = any;
            btnUncheckAll.Enabled = any;
            cmbBulkKind.Enabled = any;
            btnBulkGo.Enabled = any;
            btnSaveProfile.Enabled = (lastReport != null && reportGrid.KeptCount > 0);
            UpdateFileMenu();
        }

        //################################################################################################
        private void reportGrid_KeptChanged(object sender, EventArgs e)
        {
            UpdateKeptLabel();
            UpdateReportButtons();
        }

        //################################################################################################
        private void UpdateKeptLabel()
        {
            lblReportKept.Text = string.Format(Strings.Report_Kept, reportGrid.KeptCount);
        }

        //################################################################################################
        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            if (lastReport == null || reportGrid.KeptCount == 0)
            {
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = Strings.Report_SaveTitle;
                dialog.Filter = Strings.Report_FileFilter;
                dialog.DefaultExt = "xml";
                dialog.AddExtension = true;
                dialog.FileName = SuggestProfileName();

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                int count = reportGrid.KeptCount;
                try
                {
                    lastDevice.Brand = txtBrand.Text.Trim();
                    lastDevice.Model = txtModel.Text.Trim();

                    // Les plages, la connexion et les anomalies viennent du scan ; les points, du rapport.
                    ScanProfile profile = ScanProfile.FromReport(lastDevice, lastRanges, lastReport, lastScanDate);
                    profile.Reads.Clear();
                    profile.Reads.AddRange(reportGrid.GetKeptReads());

                    ProfileXmlWriter.Save(dialog.FileName, profile);

                    // Vérification : le lecteur strict doit pouvoir relire le fichier.
                    ProfileXmlReader.Load(dialog.FileName);
                }
                catch (Exception ex)
                {
                    ShowMessage(string.Format(Strings.Msg_SaveError, ex.Message));
                    return;
                }

                ShowMessage(string.Format(Strings.Msg_Saved, count, dialog.FileName));
            }
        }

        //################################################################################################
        private string SuggestProfileName()
        {
            string name = (txtBrand.Text.Trim() + "_" + txtModel.Text.Trim()).Trim('_').Replace(' ', '_');
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c.ToString(), "");
            }
            if (name.Length == 0)
            {
                name = "mahys-profile";
            }
            return name + ".xml";
        }

        //################################################################################################
        private void BuildReadTab()
        {
            readGrid = new ReadGrid();
            tabRead.Controls.Add(readGrid);
            readGrid.BringToFront();
            lblReadBanner.BackColor = Color.LightYellow;
            lblReadBanner.Visible = false;
            btnOpenProfile.Click += btnOpenProfile_Click;

            lblProfileName.Font = new Font(lblProfileName.Font.FontFamily, lblProfileName.Font.Size + 1, FontStyle.Bold);
            btnReadNow.Click += btnReadNow_Click;
            btnReadStop.Click += btnStop_Click;

            nudInterval.Minimum = 1;
            nudInterval.Maximum = 3600;
            nudInterval.Value = 5;
            autoIntervalMs = 5000;
            nudInterval.ValueChanged += nudInterval_ValueChanged;
            chkAutoRefresh.CheckedChanged += chkAutoRefresh_CheckedChanged;
        }

        //################################################################################################
        private void btnOpenProfile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = Strings.Read_OpenTitle;
                dialog.Filter = Strings.Report_FileFilter;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                ScanProfile profile;
                try
                {
                    profile = ProfileXmlReader.Load(dialog.FileName);
                }
                catch (Exception ex)
                {
                    ShowMessage(string.Format(Strings.Msg_BadProfile, ex.Message));
                    return;
                }

                readProfile = profile;
                readFileName = dialog.FileName;
                ApplyDeviceToCommunication(profile.Device);
                readGrid.Load(profile);
                writeGrid.Load(profile);
                UpdateWriteInfo();
                UpdateReadButtons();
                lblReadBanner.Visible = true;
                UpdateReadInfo();
            }
        }

        //################################################################################################
        // Remplit le cadre Communication avec les réglages du profil (le port COM reste au choix de l'utilisateur).
        private void ApplyDeviceToCommunication(DeviceInfo device)
        {
            nudSlaveId.Value = device.SlaveId;
            SelectOrAdd(cmbBaud, device.BaudRate.ToString());
            cmbParity.SelectedIndex = (device.Parity == "Odd") ? 1 : (device.Parity == "Even") ? 2 : 0;
            cmbDataBits.SelectedItem = device.DataBits.ToString();
            cmbStopBits.SelectedItem = (device.StopBits == "Two") ? "2" : "1";
            nudPause.Value = device.PauseMs;
            nudTimeout.Value = device.TimeoutMs;
        }

        //################################################################################################
        private static void SelectOrAdd(ComboBox box, string text)
        {
            int index = box.Items.IndexOf(text);
            if (index < 0)
            {
                index = box.Items.Add(text);
            }
            box.SelectedIndex = index;
        }

        //################################################################################################
        private string GetProfileName()
        {
            string name = (readProfile.Device.Brand + " " + readProfile.Device.Model).Trim();
            if (name.Length == 0)
            {
                name = Path.GetFileName(readFileName);
            }
            return name;
        }

        //################################################################################################
        private void UpdateReadInfo()
        {
            if (readProfile == null)
            {
                lblProfileName.Text = "";
                lblProfileInfo.Text = Strings.Read_NoProfile;
                return;
            }

            int count = readProfile.Reads.Sum(r => r.Points.Count);
            lblProfileName.Text = GetProfileName();
            lblProfileInfo.Text = string.Format(Strings.Read_Info, count, readProfile.ScanDate);
        }

        //################################################################################################
        private void UpdateWriteInfo()
        {
            if (readProfile == null)
            {
                lblWriteInfo.Text = string.Empty;
                return;
            }

            int count = readProfile.Reads.Sum(r => r.Points.Count);
            lblWriteInfo.Text = string.Format(Strings.Write_Info, GetProfileName(), count, writeGrid.WritableCount);
        }

        //################################################################################################
        private void BuildWriteTab()
        {
            writeGrid = new WriteGrid();
            tabWrite.Controls.Add(writeGrid);
            writeGrid.BringToFront();
            lblWriteNotice.BackColor = Color.MistyRose;
            chkConfirmWrite.Checked = true;
            writeGrid.ValueRejected += writeGrid_ValueRejected;
            writeGrid.ValueAccepted += writeGrid_ValueAccepted;
        }

        //################################################################################################
        private void writeGrid_ValueRejected(object sender, ValueRejectedEventArgs e)
        {
            string reason;
            switch (e.Result.Error)
            {
                case EncodeError.NotABit:
                    reason = Strings.Enc_NotABit;
                    break;
                case EncodeError.NotBinary:
                    reason = Strings.Enc_NotBinary;
                    break;
                case EncodeError.WrongBinaryLength:
                    reason = string.Format(Strings.Enc_WrongBinaryLength, e.Result.ExpectedBits);
                    break;
                case EncodeError.NotAnInteger:
                    reason = Strings.Enc_NotAnInteger;
                    break;
                case EncodeError.NotANumber:
                    reason = Strings.Enc_NotANumber;
                    break;
                case EncodeError.NotFinite:
                    reason = Strings.Enc_NotFinite;
                    break;
                case EncodeError.OutOfRange:
                    reason = string.Format(Strings.Enc_OutOfRange, e.Result.Minimum, e.Result.Maximum);
                    break;
                default:
                    reason = e.Result.Error.ToString();
                    break;
            }

            string title = string.Format(Strings.Write_BadValue,
                                         e.Target.Point.Address, ReportOption.KindText(e.Target.Point.Kind));
            ShowMessage(title + Environment.NewLine + Environment.NewLine + reason);
        }

        //################################################################################################
        // Quelle fonction Modbus partira : FC05/FC06 pour un seul point, FC16 pour plusieurs registres,
        // FC15/FC16 si la case « même pour un seul point » est cochée.
        private static int WriteFunctionCode(WriteTarget target, int wordCount, bool useMultiple)
        {
            if (target.Form.Function == ModbusFunction.ReadCoils)
            {
                return useMultiple ? 15 : 5;
            }
            return (wordCount == 1 && !useMultiple) ? 6 : 16;
        }

        //################################################################################################
        private static string WriteFailureText(WriteResult result)
        {
            switch (result.Outcome)
            {
                case ProbeOutcome.IllegalAddress:
                    return Strings.Write_Err_IllegalAddress;
                case ProbeOutcome.OtherException:
                    return (result.ExceptionCode == 1)
                           ? Strings.Write_Err_IllegalFunction
                           : string.Format(Strings.Write_Err_Exception, result.ExceptionCode);
                case ProbeOutcome.BadResponse:
                    return Strings.Write_Err_BadResponse;
                default:
                    return Strings.Write_Err_NoResponse;
            }
        }

        //################################################################################################
        // Une valeur valide a été saisie : on la confirme (si demandé), puis on l'écrit dans l'appareil.
        private async void writeGrid_ValueAccepted(object sender, ValueAcceptedEventArgs e)
        {
            WriteTarget target = e.Target;
            ushort address = target.Point.Address;
            ushort[] words = e.Words;
            bool useMultiple = chkUseMultiple.Checked;
            int functionCode = WriteFunctionCode(target, words.Length, useMultiple);

            // Une opération est déjà en cours : on n'en lance pas une deuxième.
            if (scanning)
            {
                writeGrid.ClearEntry(e.RowIndex);
                return;
            }

            string portName = SelectedPortName;
            if (string.IsNullOrEmpty(portName))
            {
                writeGrid.ClearEntry(e.RowIndex);
                ShowMessage(Strings.Msg_NoPort);
                return;
            }

            if (chkConfirmWrite.Checked)
            {
                string question = string.Format(Strings.Write_ConfirmText,
                                                address, ReportOption.KindText(target.Point.Kind),
                                                e.Text, string.Join(" ", words),
                                                Environment.NewLine, functionCode);
                DialogResult answer = MessageBox.Show(this, question, Strings.MainForm_Title,
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                                                      MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes)
                {
                    writeGrid.ClearEntry(e.RowIndex);
                    return;
                }
            }

            DeviceInfo device = GetDeviceInfo();

            int timeoutMs = (int)nudTimeout.Value;
            int pauseMs = (int)nudPause.Value;

            scanCts = new CancellationTokenSource();
            lblScanStatus.Text = Strings.Status_Writing;
            busyTab = tabWrite;
            SetScanning(true);

            WriteResult result = null;
            ProbeResult readBack = null;
            string error = null;
            try
            {
                result = await Task.Run(() =>
                {
                    using (SerialModbusConnection connection =
                        SerialModbusConnection.Open(portName, device, timeoutMs, pauseMs))
                    {
                        ModbusWriter writer = connection.CreateWriter(device.SlaveId);
                        WriteResult written;
                        if (target.Form.Function == ModbusFunction.ReadCoils)
                        {
                            written = writer.WriteCoil(address, words[0] != 0, useMultiple);
                        }
                        else
                        {
                            written = writer.WriteRegisters(address, words, useMultiple);
                        }

                        // Écriture acceptée : on relit le même point, sur la même connexion.
                        if (written.Succeeded)
                        {
                            ModbusProbe probe = connection.CreateProbe(device.SlaveId);
                            readBack = probe.Probe(target.Form.Function, address, target.Form.Count);
                        }
                        return written;
                    }
                });
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            scanCts.Dispose();
            scanCts = null;
            SetScanning(false);

            if (error != null)
            {
                writeGrid.ClearEntry(e.RowIndex);
                ShowMessage(string.Format(Strings.Msg_WriteException, error));
                return;
            }

            if (!result.Succeeded)
            {
                writeGrid.ClearEntry(e.RowIndex);
                ShowMessage(string.Format(Strings.Msg_WriteFailed, address)
                            + Environment.NewLine + Environment.NewLine + WriteFailureText(result));
                return;
            }

            bool matches = readBack != null && readBack.Exists
                           && readBack.Values.Count == words.Length
                           && readBack.Values.SequenceEqual(words);
            writeGrid.ShowReadBack(e.RowIndex, readBack, matches);

            string statusFormat = (readBack == null || !readBack.Exists) ? Strings.Status_WriteNoReadBack
                                : matches ? Strings.Status_WriteVerified
                                : Strings.Status_WriteDiffers;
            lblScanStatus.Text = string.Format(statusFormat,
                                               DateTime.Now.ToLongTimeString(), address, result.FunctionCode);
            lblScanStatus.Visible = true;
        }

        //################################################################################################
        private void UpdateReadButtons()
        {
            btnOpenProfile.Enabled = !scanning;
            btnReadNow.Enabled = !scanning && readProfile != null;
            btnReadStop.Enabled = scanning && busyTab == tabRead;
            chkAutoRefresh.Enabled = readProfile != null && (!scanning || autoRunning);
            UpdateFileMenu();
        }

        //################################################################################################
        private async void btnReadNow_Click(object sender, EventArgs e)
        {
            await StartRead(false);
        }

        //################################################################################################
        private async void chkAutoRefresh_CheckedChanged(object sender, EventArgs e)
        {
            if (settingAuto)
            {
                return;
            }

            if (chkAutoRefresh.Checked)
            {
                await StartRead(true);
            }
            else if (scanCts != null)
            {
                // Décocher = arrêter (la lecture s'interrompt entre deux points).
                scanCts.Cancel();
            }
        }

        //################################################################################################
        private void nudInterval_ValueChanged(object sender, EventArgs e)
        {
            autoIntervalMs = (int)nudInterval.Value * 1000;
        }

        //################################################################################################
        // Coche ou décoche la case sans déclencher son événement.
        private void SetAutoChecked(bool value)
        {
            settingAuto = true;
            chkAutoRefresh.Checked = value;
            settingAuto = false;
        }

        //################################################################################################
        // Lit les points du profil : une fois, ou en boucle toutes les N secondes si repeat est vrai.
        private async Task StartRead(bool repeat)
        {
            if (readProfile == null)
            {
                SetAutoChecked(false);
                return;
            }

            string portName = SelectedPortName;
            if (string.IsNullOrEmpty(portName))
            {
                SetAutoChecked(false);
                ShowMessage(Strings.Msg_NoPort);
                return;
            }

            ScanProfile profile = readProfile;
            DeviceInfo device = GetDeviceInfo();

            int timeoutMs = (int)nudTimeout.Value;
            int pauseMs = (int)nudPause.Value;

            int total = profile.Reads.Sum(r => r.Points.Count);

            scanCts = new CancellationTokenSource();
            CancellationToken token = scanCts.Token;
            Progress<ScanProgress> progress = new Progress<ScanProgress>(OnReadProgress);
            //Progress<List<PointCheck>> cycle = new Progress<List<PointCheck>>(OnReadCycle);
            IProgress<List<PointCheck>> cycle = new Progress<List<PointCheck>>(OnReadCycle);

            progScan.Maximum = 1000;
            progScan.Value = 0;
            lblScanStatus.Text = string.Empty;
            readGrid.ResetChecks();
            SetProgressColor(false);  // remise à false
            busyTab = tabRead;
            autoRunning = repeat;
            SetScanning(true);

            List<PointCheck> checks = null;
            string error = null;
            try
            {
                checks = await Task.Run(() =>
                {
                    using (SerialModbusConnection connection =
                        SerialModbusConnection.Open(portName, device, timeoutMs, pauseMs))
                    {
                        ProfileRescanner rescanner = new ProfileRescanner(connection.CreateProbe(device.SlaveId));

                        while (true)
                        {
                            Stopwatch watch = Stopwatch.StartNew();
                            List<PointCheck> last = rescanner.Rescan(profile, progress, token);
                            cycle.Report(last);

                            if (!repeat || token.IsCancellationRequested)
                            {
                                return last;
                            }

                            // On attend le reste de l'intervalle ; l'attente s'interrompt si on arrête.
                            int wait = autoIntervalMs - (int)watch.ElapsedMilliseconds;
                            if (wait > 0 && token.WaitHandle.WaitOne(wait))
                            {
                                return last;
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            bool stopped = token.IsCancellationRequested;
            scanCts.Dispose();
            scanCts = null;
            autoRunning = false;
            SetAutoChecked(false);
            SetScanning(false);

            if (error != null)
            {
                ShowMessage(string.Format(Strings.Msg_ReadError, error));
                return;
            }

            if (repeat)
            {
                lblScanStatus.Text = Strings.Status_AutoStopped;
            }
            else if (stopped)
            {
                lblScanStatus.Text = string.Format(Strings.Status_ReadStopped, checks.Count, total);
            }
            else
            {
                lblScanStatus.Text = string.Format(Strings.Status_ReadDone,
                    checks.Count(c => c.Status == PointStatus.Responds),
                    checks.Count(c => c.Status == PointStatus.Missing),
                    checks.Count(c => c.Status == PointStatus.Anomaly));
            }
            lblScanStatus.Visible = true;
        }

        //################################################################################################
        // Une salve de lecture est terminée : on met le tableau à jour (sur place, sans le vider).
        private void OnReadCycle(List<PointCheck> checks)
        {
            readGrid.ShowChecks(checks);

            if (autoRunning)
            {
                progScan.Value = 0;
                lblScanStatus.Text = string.Format(Strings.Status_AutoDone,
                    DateTime.Now.ToLongTimeString(),
                    checks.Count(c => c.Status == PointStatus.Responds),
                    checks.Count(c => c.Status == PointStatus.Missing),
                    checks.Count(c => c.Status == PointStatus.Anomaly));
            }
        }

        //################################################################################################
        private void OnReadProgress(ScanProgress p)
        {
            if (!scanning)
            {
                return;
            }

            progScan.Value = Math.Min(progScan.Maximum, p.Done * progScan.Maximum / Math.Max(1, p.Total));
            lblScanStatus.Text = string.Format(Strings.Status_ReadProgress, p.Done, p.Total, p.Found);
        }

        //################################################################################################
        private void ResetFormTabs()
        {
            for (int i = 0; i < AllForms.Length; i++)
            {
                tabForms.TabPages[i].Text = FormLabel(AllForms[i]);
            }
        }

        //################################################################################################
        private void UpdateFormTabs(ScanReport report)
        {
            for (int i = 0; i < AllForms.Length; i++)
            {
                ReadForm form = AllForms[i];
                string count = report.Forms.Contains(form) ? report.GetFound(form).Count.ToString() : "–";
                tabForms.TabPages[i].Text = FormLabel(form) + " [ " + count + " ]";
            }
        }

        //################################################################################################
        private void FillGrids(ScanReport report)
        {
            foreach (ReadForm form in AllForms)
            {
                if (report == null)
                {
                    grids[form].Fill(new ProbeResult[0]);
                }
                else
                {
                    grids[form].Fill(report.GetFound(form));
                }
            }
        }

        //################################################################################################
        private void radWordOrder_CheckedChanged(object sender, EventArgs e)
        {
            WordOrder order = radHighWord.Checked ? WordOrder.HighWordFirst : WordOrder.LowWordFirst;
            foreach (ResultGrid grid in grids.Values)
            {
                grid.WordOrder = order;
            }
        }

        //################################################################################################
        private void tabForms_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateGridNote();
        }

        //################################################################################################
        private void UpdateGridNote()
        {
            if (lastReport == null || tabForms.SelectedIndex < 0)
            {
                lblGridNote.Text = string.Empty;
                return;
            }

            ReadForm form = AllForms[tabForms.SelectedIndex];
            string text = string.Format(Strings.Note_Results, grids[form].RowCount, FormLabel(form));
            if (form.Count == 2 || form.Count == 4)
            {
                text += " " + Strings.Note_Dash;
            }
            lblGridNote.Text = text;
        }

        //################################################################################################
        // Une couleur enregistrée au format "#RRGGBB", ou le défaut du programme si rien n'est enregistré.
        private static Color ParseColor(string saved, Color fallback)
        {
            if (string.IsNullOrEmpty(saved))
            {
                return fallback;
            }
            try
            {
                return ColorTranslator.FromHtml(saved);
            }
            catch (Exception)
            {
                return fallback;
            }
        }

        //################################################################################################
        private void ApplyTableColors()
        {
            Color scanBack = ParseColor(Properties.Settings.Default.TableBackColor, TableColors.DefaultScanBack);
            Color readBack = ParseColor(Properties.Settings.Default.ReadTableBackColor, TableColors.DefaultReadBack);
            bool stripes = Properties.Settings.Default.TableStripes;

            foreach (ResultGrid grid in grids.Values)
            {
                grid.ApplyColors(scanBack, stripes);
            }
            readGrid.ApplyColors(readBack, stripes);
            menuViewStripes.Checked = stripes;
            writeGrid.ApplyColors(readBack, stripes);
        }

        //################################################################################################
        // Ouvre le sélecteur de couleur ; retourne null si l'utilisateur annule.
        private Color? AskColor(Color current)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.Color = current;
                dialog.FullOpen = true;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    return dialog.Color;
                }
            }
            return null;
        }

        //################################################################################################
        private void menuViewTableColor_Click(object sender, EventArgs e)
        {
            Color current = ParseColor(Properties.Settings.Default.TableBackColor, TableColors.DefaultScanBack);
            Color? chosen = AskColor(current);
            if (chosen == null)
            {
                return;
            }
            Properties.Settings.Default.TableBackColor = ColorTranslator.ToHtml(chosen.Value);
            Properties.Settings.Default.Save();
            ApplyTableColors();
        }

        //################################################################################################
        private void menuViewReadColor_Click(object sender, EventArgs e)
        {
            Color current = ParseColor(Properties.Settings.Default.ReadTableBackColor, TableColors.DefaultReadBack);
            Color? chosen = AskColor(current);
            if (chosen == null)
            {
                return;
            }
            Properties.Settings.Default.ReadTableBackColor = ColorTranslator.ToHtml(chosen.Value);
            Properties.Settings.Default.Save();
            ApplyTableColors();
        }

        //################################################################################################
        private void menuViewStripes_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.TableStripes = !Properties.Settings.Default.TableStripes;
            Properties.Settings.Default.Save();
            ApplyTableColors();
        }

        //################################################################################################
        private void menuViewResetColors_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.TableBackColor = string.Empty;
            Properties.Settings.Default.ReadTableBackColor = string.Empty;
            Properties.Settings.Default.TableStripes = false;
            Properties.Settings.Default.Save();
            ApplyTableColors();
        }

        //################################################################################################
        private void menuFileExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        //################################################################################################
        private ToolStripMenuItem menuFileOpenProfile;
        private ToolStripMenuItem menuFileSaveProfile;

        //################################################################################################
        // Ajoute « Ouvrir un profil » et « Enregistrer le profil » au menu Fichier, avant « Quitter ».
        private void BuildFileMenu()
        {
            menuFileOpenProfile = new ToolStripMenuItem();
            menuFileOpenProfile.ShortcutKeys = Keys.Control | Keys.O;
            menuFileOpenProfile.Click += menuFileOpenProfile_Click;

            menuFileSaveProfile = new ToolStripMenuItem();
            menuFileSaveProfile.ShortcutKeys = Keys.Control | Keys.S;
            menuFileSaveProfile.Enabled = false;
            menuFileSaveProfile.Click += menuFileSaveProfile_Click;

            menuFile.DropDownItems.Insert(0, menuFileOpenProfile);
            menuFile.DropDownItems.Insert(1, menuFileSaveProfile);
            menuFile.DropDownItems.Insert(2, new ToolStripSeparator());
        }

        //################################################################################################
        // Active ou grise les entrées du menu Fichier selon l'état du programme.
        private void UpdateFileMenu()
        {
            if (menuFileOpenProfile == null)
            {
                return;
            }

            menuFileOpenProfile.Enabled = !scanning;
            menuFileSaveProfile.Enabled = !scanning && lastReport != null && reportGrid.KeptCount > 0;
        }

        //################################################################################################
        private void menuFileOpenProfile_Click(object sender, EventArgs e)
        {
            ScanProfile before = readProfile;
            btnOpenProfile_Click(sender, e);

            // Si un profil a bien été chargé (et pas seulement annulé), on montre l'onglet de lecture.
            if (readProfile != before)
            {
                tabMain.SelectedTab = tabRead;
            }
        }

        //################################################################################################
        private void menuFileSaveProfile_Click(object sender, EventArgs e)
        {
            btnSaveProfile_Click(sender, e);
        }

        //################################################################################################
        private void menuHelpAbout_Click(object sender, EventArgs e)
        {
            string text = "Mahys " + Application.ProductVersion + Environment.NewLine
                + "Modbus Adresses HYper Scanner" + Environment.NewLine + Environment.NewLine
                + Strings.About_Author + Environment.NewLine
                + Strings.About_License + Environment.NewLine
                + ProjectUrl;
            ShowMessage(text);
        }

        //################################################################################################
        private void menuHelpProject_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(ProjectUrl);
            }
            catch (Exception)
            {
                ShowMessage(ProjectUrl);
            }
        }

        //################################################################################################
        private void ShowMessage(string text)
        {
            MessageBox.Show(this, text, Strings.MainForm_Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //################################################################################################
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (scanning)
            {
                e.Cancel = true;
                ShowMessage(Strings.Msg_ScanRunning);
                return;
            }

            // Fermeture demandée par l'utilisateur (croix, Alt+F4, menu Quitter) : on confirme.
            // Pas pour l'arrêt de Windows, qu'on ne doit pas retarder.
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult answer = MessageBox.Show(this, Strings.Msg_ConfirmClose, Strings.MainForm_Title,
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                                      MessageBoxDefaultButton.Button2);
                if (answer != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }

            base.OnFormClosing(e);
        }

        //################################################################################################
        private void tabMain_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (scanning && e.TabPage != busyTab)
            {
                e.Cancel = true;
                return;
            }

            // L'onglet d'écriture ne s'ouvre qu'avec un profil chargé.
            if (e.TabPage == tabWrite && readProfile == null)
            {
                e.Cancel = true;
                ShowMessage(Strings.Msg_WriteNeedsProfile);
            }
        }

        //################################################################################################
        private void SetScanning(bool value)
        {
            scanning = value;
            grpCommunication.Enabled = !value;
            grpRanges.Enabled = !value;
            grpForms.Enabled = !value;
            btnStart.Enabled = !value;
            btnStop.Enabled = value;
            if (!value)
            {
                // Remise à zéro pendant que la barre est cachée : Windows anime les changements
                // de valeur, et on ne veut pas voir la barre pleine redescendre au prochain départ.
                progScan.Value = 0;
            }
            progScan.Visible = value;

            lblScanStatus.Visible = value;
            UpdateReadButtons();
        }

        //################################################################################################
        private void lblProfileName_Click(object sender, EventArgs e)
        {

        }

        private void nudTimeout_ValueChanged(object sender, EventArgs e)
        {

        }
        //################################################################################################
    }
}
