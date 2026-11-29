using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mahys.App
{
    public partial class RangeRow : UserControl
    {
        public event EventHandler RemoveClicked;

        public RangeRow()
        {
            InitializeComponent();
        }

        public bool Used
        {
            get { return chkUse.Checked; }
            set { chkUse.Checked = value; }
        }

        public int Start
        {
            get { return (int)nudStart.Value; }
            set { nudStart.Value = value; }
        }

        public int End
        {
            get { return (int)nudEnd.Value; }
            set { nudEnd.Value = value; }
        }

        public bool CanRemove
        {
            get { return btnRemove.Visible; }
            set { btnRemove.Visible = value; }
        }

        public void ApplyTexts()
        {
            lblFrom.Text = Strings.Range_From;
            lblTo.Text = Strings.Range_To;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            RemoveClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
