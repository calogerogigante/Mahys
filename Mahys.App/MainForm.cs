using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;

namespace Mahys.App
{
    public partial class MainForm : Form
    {
        private const int MaxRanges = 10;
        private const int RangeRowHeight = 32;
        private readonly List<RangeRow> rangeRows = new List<RangeRow>();

        private bool scanning;

        public MainForm()
        {
            InitializeComponent();
            InitLinkSettings();
            InitRanges();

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

            ApplyTexts();
            RefreshPorts();
            SetScanning(false);
        }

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

            lblSlaveId.Text = Strings.Comm_SlaveId;
            lblBaud.Text = Strings.Comm_Baud;
            lblParity.Text = Strings.Comm_Parity;
            lblDataBits.Text = Strings.Comm_DataBits;
            lblStopBits.Text = Strings.Comm_StopBits;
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
        }

        private void ChangeLanguage(string cultureName)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureName);

            Properties.Settings.Default.Language = cultureName;
            Properties.Settings.Default.Save();

            ApplyTexts();
        }
        private void btnRefreshPorts_Click(object sender, EventArgs e)
        {
            RefreshPorts();
        }

        private void RefreshPorts()
        {
            string previous = cmbPort.Text;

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

            cmbPort.Items.Clear();
            cmbPort.Items.AddRange(names);

            // On garde le port choisi s'il existe toujours, sinon on prend le premier.
            int index = Array.IndexOf(names, previous);
            if (index >= 0)
            {
                cmbPort.SelectedIndex = index;
            }
            else if (names.Length > 0)
            {
                cmbPort.SelectedIndex = 0;
            }
        }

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

        private void InitRanges()
        {
            AddRangeRow();
        }

        private void btnAddRange_Click(object sender, EventArgs e)
        {
            AddRangeRow();
        }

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

        private void RangeRow_RemoveClicked(object sender, EventArgs e)
        {
            RangeRow row = (RangeRow)sender;
            rangeRows.Remove(row);
            panRanges.Controls.Remove(row);
            row.Dispose();
            UpdateRangesLayout();
        }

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

        private void menuLanguageEnglish_Click(object sender, EventArgs e)
        {
            ChangeLanguage("en");
        }

        private void menuLanguageFrench_Click(object sender, EventArgs e)
        {
            ChangeLanguage("fr");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void grpCommunication_Enter(object sender, EventArgs e)
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            // PROVISOIRE : simulation, le vrai scan viendra à l'étape suivante
            progScan.Value = 0;
            lblScanStatus.Text = string.Empty;
            SetScanning(true);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            SetScanning(false);
        }

        private void tabMain_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (scanning && e.TabPage != tabScan)
            {
                e.Cancel = true;
            }
        }

        private void SetScanning(bool value)
        {
            scanning = value;
            grpCommunication.Enabled = !value;
            grpRanges.Enabled = !value;
            grpForms.Enabled = !value;
            btnStart.Enabled = !value;
            btnStop.Enabled = value;
            progScan.Visible = value;
            lblScanStatus.Visible = value;
        }
    }
}
