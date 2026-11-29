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
        public MainForm()
        {
            InitializeComponent();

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
    }
}
