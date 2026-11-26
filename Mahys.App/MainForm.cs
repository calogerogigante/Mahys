using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
            ApplyTexts();
        }

        private void ApplyTexts()
        {
            Text = Strings.MainForm_Title;
            menuLanguage.Text = Strings.Menu_Language;
        }

        private void ChangeLanguage(string cultureName)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureName);
            ApplyTexts();
        }

        private void menuLanguageEnglish_Click(object sender, EventArgs e)
        {
            ChangeLanguage("en");
        }

        private void menuLanguageFrench_Click(object sender, EventArgs e)
        {
            ChangeLanguage("fr");
        }
    }
}
