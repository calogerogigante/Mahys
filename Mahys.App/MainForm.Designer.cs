namespace Mahys.App
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.mainMenu = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFileExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLanguage = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLanguageEnglish = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLanguageFrench = new System.Windows.Forms.ToolStripMenuItem();
            this.menuView = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewTableColor = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewReadColor = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewStripes = new System.Windows.Forms.ToolStripMenuItem();
            this.menuViewResetColors = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelpAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelpProject = new System.Windows.Forms.ToolStripMenuItem();
            this.panTop = new System.Windows.Forms.Panel();
            this.lblScanStatus = new System.Windows.Forms.Label();
            this.progScan = new System.Windows.Forms.ProgressBar();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.grpCommunication = new System.Windows.Forms.GroupBox();
            this.nudTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblTimeout = new System.Windows.Forms.Label();
            this.nudPause = new System.Windows.Forms.NumericUpDown();
            this.lblPause = new System.Windows.Forms.Label();
            this.lblStopBits = new System.Windows.Forms.Label();
            this.cmbStopBits = new System.Windows.Forms.ComboBox();
            this.lblDataBits = new System.Windows.Forms.Label();
            this.cmbDataBits = new System.Windows.Forms.ComboBox();
            this.lblParity = new System.Windows.Forms.Label();
            this.cmbParity = new System.Windows.Forms.ComboBox();
            this.lblBaud = new System.Windows.Forms.Label();
            this.cmbBaud = new System.Windows.Forms.ComboBox();
            this.lblSlaveId = new System.Windows.Forms.Label();
            this.nudSlaveId = new System.Windows.Forms.NumericUpDown();
            this.btnRefreshPorts = new System.Windows.Forms.Button();
            this.cmbPort = new System.Windows.Forms.ComboBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabScan = new System.Windows.Forms.TabPage();
            this.tabForms = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lblGridNote = new System.Windows.Forms.Label();
            this.panWord = new System.Windows.Forms.Panel();
            this.lblWordNote = new System.Windows.Forms.Label();
            this.radLowWord = new System.Windows.Forms.RadioButton();
            this.radHighWord = new System.Windows.Forms.RadioButton();
            this.lblWordOrder = new System.Windows.Forms.Label();
            this.panScanTop = new System.Windows.Forms.Panel();
            this.grpScan = new System.Windows.Forms.GroupBox();
            this.lblScanNote = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.grpForms = new System.Windows.Forms.GroupBox();
            this.lblFormsHelp = new System.Windows.Forms.Label();
            this.chkFc04x4 = new System.Windows.Forms.CheckBox();
            this.chkFc03x4 = new System.Windows.Forms.CheckBox();
            this.chkFc04x2 = new System.Windows.Forms.CheckBox();
            this.chkFc03x2 = new System.Windows.Forms.CheckBox();
            this.chkFc04 = new System.Windows.Forms.CheckBox();
            this.chkFc03 = new System.Windows.Forms.CheckBox();
            this.chkFc02 = new System.Windows.Forms.CheckBox();
            this.chkFc01 = new System.Windows.Forms.CheckBox();
            this.grpRanges = new System.Windows.Forms.GroupBox();
            this.btnAddRange = new System.Windows.Forms.Button();
            this.panRanges = new System.Windows.Forms.Panel();
            this.tabReport = new System.Windows.Forms.TabPage();
            this.panReportTop = new System.Windows.Forms.Panel();
            this.lblReportKept = new System.Windows.Forms.Label();
            this.btnUncheckAll = new System.Windows.Forms.Button();
            this.btnCheckAll = new System.Windows.Forms.Button();
            this.lblReportHint = new System.Windows.Forms.Label();
            this.btnSaveProfile = new System.Windows.Forms.Button();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.tabRead = new System.Windows.Forms.TabPage();
            this.panReadTop = new System.Windows.Forms.Panel();
            this.lblSeconds = new System.Windows.Forms.Label();
            this.nudInterval = new System.Windows.Forms.NumericUpDown();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.btnReadStop = new System.Windows.Forms.Button();
            this.btnReadNow = new System.Windows.Forms.Button();
            this.lblProfileName = new System.Windows.Forms.Label();
            this.lblReadBanner = new System.Windows.Forms.Label();
            this.lblProfileInfo = new System.Windows.Forms.Label();
            this.btnOpenProfile = new System.Windows.Forms.Button();
            this.tabWrite = new System.Windows.Forms.TabPage();
            this.panWriteTop = new System.Windows.Forms.Panel();
            this.chkUseMultiple = new System.Windows.Forms.CheckBox();
            this.chkConfirmWrite = new System.Windows.Forms.CheckBox();
            this.lblWriteInfo = new System.Windows.Forms.Label();
            this.lblWriteNotice = new System.Windows.Forms.Label();
            this.lblBulkKind = new System.Windows.Forms.Label();
            this.cmbBulkKind = new System.Windows.Forms.ComboBox();
            this.btnBulkGo = new System.Windows.Forms.Button();
            this.mainMenu.SuspendLayout();
            this.panTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.grpCommunication.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPause)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSlaveId)).BeginInit();
            this.tabMain.SuspendLayout();
            this.tabScan.SuspendLayout();
            this.tabForms.SuspendLayout();
            this.panWord.SuspendLayout();
            this.panScanTop.SuspendLayout();
            this.grpScan.SuspendLayout();
            this.grpForms.SuspendLayout();
            this.grpRanges.SuspendLayout();
            this.tabReport.SuspendLayout();
            this.panReportTop.SuspendLayout();
            this.tabRead.SuspendLayout();
            this.panReadTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).BeginInit();
            this.tabWrite.SuspendLayout();
            this.panWriteTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMenu
            // 
            this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuLanguage,
            this.menuView,
            this.menuHelp});
            this.mainMenu.Location = new System.Drawing.Point(0, 0);
            this.mainMenu.Name = "mainMenu";
            this.mainMenu.Size = new System.Drawing.Size(1274, 24);
            this.mainMenu.TabIndex = 0;
            this.mainMenu.Text = "menuStrip1";
            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFileExit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(37, 20);
            this.menuFile.Text = "File";
            // 
            // menuFileExit
            // 
            this.menuFileExit.Name = "menuFileExit";
            this.menuFileExit.Size = new System.Drawing.Size(93, 22);
            this.menuFileExit.Text = "Exit";
            // 
            // menuLanguage
            // 
            this.menuLanguage.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuLanguageEnglish,
            this.menuLanguageFrench});
            this.menuLanguage.Name = "menuLanguage";
            this.menuLanguage.Size = new System.Drawing.Size(71, 20);
            this.menuLanguage.Text = "Language";
            // 
            // menuLanguageEnglish
            // 
            this.menuLanguageEnglish.Name = "menuLanguageEnglish";
            this.menuLanguageEnglish.Size = new System.Drawing.Size(117, 22);
            this.menuLanguageEnglish.Text = "English";
            this.menuLanguageEnglish.Click += new System.EventHandler(this.menuLanguageEnglish_Click);
            // 
            // menuLanguageFrench
            // 
            this.menuLanguageFrench.Name = "menuLanguageFrench";
            this.menuLanguageFrench.Size = new System.Drawing.Size(117, 22);
            this.menuLanguageFrench.Text = "Français";
            this.menuLanguageFrench.Click += new System.EventHandler(this.menuLanguageFrench_Click);
            // 
            // menuView
            // 
            this.menuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuViewTableColor,
            this.menuViewReadColor,
            this.menuViewStripes,
            this.menuViewResetColors});
            this.menuView.Name = "menuView";
            this.menuView.Size = new System.Drawing.Size(44, 20);
            this.menuView.Text = "View";
            // 
            // menuViewTableColor
            // 
            this.menuViewTableColor.Name = "menuViewTableColor";
            this.menuViewTableColor.Size = new System.Drawing.Size(200, 22);
            this.menuViewTableColor.Text = "Table Background Color";
            // 
            // menuViewReadColor
            // 
            this.menuViewReadColor.Name = "menuViewReadColor";
            this.menuViewReadColor.Size = new System.Drawing.Size(200, 22);
            this.menuViewReadColor.Text = "Read Table Color";
            // 
            // menuViewStripes
            // 
            this.menuViewStripes.Name = "menuViewStripes";
            this.menuViewStripes.Size = new System.Drawing.Size(200, 22);
            this.menuViewStripes.Text = "Alternate Row Shading";
            // 
            // menuViewResetColors
            // 
            this.menuViewResetColors.Name = "menuViewResetColors";
            this.menuViewResetColors.Size = new System.Drawing.Size(200, 22);
            this.menuViewResetColors.Text = "Reset Table Color";
            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHelpAbout,
            this.menuHelpProject});
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Size = new System.Drawing.Size(44, 20);
            this.menuHelp.Text = "Help";
            // 
            // menuHelpAbout
            // 
            this.menuHelpAbout.Name = "menuHelpAbout";
            this.menuHelpAbout.Size = new System.Drawing.Size(110, 22);
            this.menuHelpAbout.Text = "About";
            // 
            // menuHelpProject
            // 
            this.menuHelpProject.Name = "menuHelpProject";
            this.menuHelpProject.Size = new System.Drawing.Size(110, 22);
            this.menuHelpProject.Text = "Github";
            // 
            // panTop
            // 
            this.panTop.Controls.Add(this.lblScanStatus);
            this.panTop.Controls.Add(this.progScan);
            this.panTop.Controls.Add(this.picLogo);
            this.panTop.Controls.Add(this.grpCommunication);
            this.panTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panTop.Location = new System.Drawing.Point(0, 24);
            this.panTop.Name = "panTop";
            this.panTop.Size = new System.Drawing.Size(1274, 108);
            this.panTop.TabIndex = 3;
            // 
            // lblScanStatus
            // 
            this.lblScanStatus.AutoSize = true;
            this.lblScanStatus.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblScanStatus.Location = new System.Drawing.Point(12, 86);
            this.lblScanStatus.Name = "lblScanStatus";
            this.lblScanStatus.Size = new System.Drawing.Size(165, 13);
            this.lblScanStatus.TabIndex = 6;
            this.lblScanStatus.Text = "Ceci est un texte de test 45 / 263";
            this.lblScanStatus.Visible = false;
            // 
            // progScan
            // 
            this.progScan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.progScan.Location = new System.Drawing.Point(12, 73);
            this.progScan.Name = "progScan";
            this.progScan.Size = new System.Drawing.Size(1250, 7);
            this.progScan.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progScan.TabIndex = 5;
            this.progScan.Visible = false;
            // 
            // picLogo
            // 
            this.picLogo.Image = global::Mahys.App.Properties.Resources.LOGO;
            this.picLogo.Location = new System.Drawing.Point(3, 3);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(61, 61);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 4;
            this.picLogo.TabStop = false;
            // 
            // grpCommunication
            // 
            this.grpCommunication.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCommunication.Controls.Add(this.nudTimeout);
            this.grpCommunication.Controls.Add(this.lblTimeout);
            this.grpCommunication.Controls.Add(this.nudPause);
            this.grpCommunication.Controls.Add(this.lblPause);
            this.grpCommunication.Controls.Add(this.lblStopBits);
            this.grpCommunication.Controls.Add(this.cmbStopBits);
            this.grpCommunication.Controls.Add(this.lblDataBits);
            this.grpCommunication.Controls.Add(this.cmbDataBits);
            this.grpCommunication.Controls.Add(this.lblParity);
            this.grpCommunication.Controls.Add(this.cmbParity);
            this.grpCommunication.Controls.Add(this.lblBaud);
            this.grpCommunication.Controls.Add(this.cmbBaud);
            this.grpCommunication.Controls.Add(this.lblSlaveId);
            this.grpCommunication.Controls.Add(this.nudSlaveId);
            this.grpCommunication.Controls.Add(this.btnRefreshPorts);
            this.grpCommunication.Controls.Add(this.cmbPort);
            this.grpCommunication.Controls.Add(this.lblPort);
            this.grpCommunication.Location = new System.Drawing.Point(70, 1);
            this.grpCommunication.Name = "grpCommunication";
            this.grpCommunication.Size = new System.Drawing.Size(1192, 66);
            this.grpCommunication.TabIndex = 3;
            this.grpCommunication.TabStop = false;
            this.grpCommunication.Text = "Communication";
            this.grpCommunication.Enter += new System.EventHandler(this.grpCommunication_Enter);
            // 
            // nudTimeout
            // 
            this.nudTimeout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nudTimeout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.nudTimeout.Location = new System.Drawing.Point(1095, 35);
            this.nudTimeout.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudTimeout.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudTimeout.Name = "nudTimeout";
            this.nudTimeout.Size = new System.Drawing.Size(84, 20);
            this.nudTimeout.TabIndex = 16;
            this.nudTimeout.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudTimeout.ValueChanged += new System.EventHandler(this.nudTimeout_ValueChanged);
            // 
            // lblTimeout
            // 
            this.lblTimeout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTimeout.AutoSize = true;
            this.lblTimeout.Location = new System.Drawing.Point(1092, 18);
            this.lblTimeout.Name = "lblTimeout";
            this.lblTimeout.Size = new System.Drawing.Size(45, 13);
            this.lblTimeout.TabIndex = 15;
            this.lblTimeout.Text = "Timeout";
            // 
            // nudPause
            // 
            this.nudPause.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.nudPause.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.nudPause.Location = new System.Drawing.Point(986, 35);
            this.nudPause.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudPause.Name = "nudPause";
            this.nudPause.Size = new System.Drawing.Size(84, 20);
            this.nudPause.TabIndex = 14;
            this.nudPause.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lblPause
            // 
            this.lblPause.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPause.AutoSize = true;
            this.lblPause.Location = new System.Drawing.Point(983, 18);
            this.lblPause.Name = "lblPause";
            this.lblPause.Size = new System.Drawing.Size(37, 13);
            this.lblPause.TabIndex = 13;
            this.lblPause.Text = "Pause";
            // 
            // lblStopBits
            // 
            this.lblStopBits.AutoSize = true;
            this.lblStopBits.Location = new System.Drawing.Point(790, 18);
            this.lblStopBits.Name = "lblStopBits";
            this.lblStopBits.Size = new System.Drawing.Size(56, 13);
            this.lblStopBits.TabIndex = 12;
            this.lblStopBits.Text = "Bits d\'arrêt";
            // 
            // cmbStopBits
            // 
            this.cmbStopBits.FormattingEnabled = true;
            this.cmbStopBits.Location = new System.Drawing.Point(793, 34);
            this.cmbStopBits.Name = "cmbStopBits";
            this.cmbStopBits.Size = new System.Drawing.Size(73, 21);
            this.cmbStopBits.TabIndex = 11;
            // 
            // lblDataBits
            // 
            this.lblDataBits.AutoSize = true;
            this.lblDataBits.Location = new System.Drawing.Point(688, 18);
            this.lblDataBits.Name = "lblDataBits";
            this.lblDataBits.Size = new System.Drawing.Size(83, 13);
            this.lblDataBits.TabIndex = 10;
            this.lblDataBits.Text = "Bits de données";
            // 
            // cmbDataBits
            // 
            this.cmbDataBits.FormattingEnabled = true;
            this.cmbDataBits.Location = new System.Drawing.Point(691, 34);
            this.cmbDataBits.Name = "cmbDataBits";
            this.cmbDataBits.Size = new System.Drawing.Size(85, 21);
            this.cmbDataBits.TabIndex = 9;
            // 
            // lblParity
            // 
            this.lblParity.AutoSize = true;
            this.lblParity.Location = new System.Drawing.Point(566, 18);
            this.lblParity.Name = "lblParity";
            this.lblParity.Size = new System.Drawing.Size(33, 13);
            this.lblParity.TabIndex = 8;
            this.lblParity.Text = "Parity";
            // 
            // cmbParity
            // 
            this.cmbParity.FormattingEnabled = true;
            this.cmbParity.Location = new System.Drawing.Point(569, 34);
            this.cmbParity.Name = "cmbParity";
            this.cmbParity.Size = new System.Drawing.Size(106, 21);
            this.cmbParity.TabIndex = 7;
            // 
            // lblBaud
            // 
            this.lblBaud.AutoSize = true;
            this.lblBaud.Location = new System.Drawing.Point(427, 18);
            this.lblBaud.Name = "lblBaud";
            this.lblBaud.Size = new System.Drawing.Size(79, 13);
            this.lblBaud.TabIndex = 6;
            this.lblBaud.Text = "Vitesse (bauds)";
            // 
            // cmbBaud
            // 
            this.cmbBaud.FormattingEnabled = true;
            this.cmbBaud.Location = new System.Drawing.Point(430, 34);
            this.cmbBaud.Name = "cmbBaud";
            this.cmbBaud.Size = new System.Drawing.Size(121, 21);
            this.cmbBaud.TabIndex = 5;
            // 
            // lblSlaveId
            // 
            this.lblSlaveId.AutoSize = true;
            this.lblSlaveId.Location = new System.Drawing.Point(339, 18);
            this.lblSlaveId.Name = "lblSlaveId";
            this.lblSlaveId.Size = new System.Drawing.Size(48, 13);
            this.lblSlaveId.TabIndex = 4;
            this.lblSlaveId.Text = "Slave ID";
            // 
            // nudSlaveId
            // 
            this.nudSlaveId.BackColor = System.Drawing.Color.LemonChiffon;
            this.nudSlaveId.Location = new System.Drawing.Point(342, 35);
            this.nudSlaveId.Name = "nudSlaveId";
            this.nudSlaveId.Size = new System.Drawing.Size(72, 20);
            this.nudSlaveId.TabIndex = 3;
            // 
            // btnRefreshPorts
            // 
            this.btnRefreshPorts.Location = new System.Drawing.Point(232, 32);
            this.btnRefreshPorts.Name = "btnRefreshPorts";
            this.btnRefreshPorts.Size = new System.Drawing.Size(86, 23);
            this.btnRefreshPorts.TabIndex = 2;
            this.btnRefreshPorts.Text = "Refresh";
            this.btnRefreshPorts.UseVisualStyleBackColor = true;
            // 
            // cmbPort
            // 
            this.cmbPort.FormattingEnabled = true;
            this.cmbPort.Location = new System.Drawing.Point(21, 34);
            this.cmbPort.Name = "cmbPort";
            this.cmbPort.Size = new System.Drawing.Size(205, 21);
            this.cmbPort.TabIndex = 1;
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(18, 18);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(53, 13);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "COM Port";
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabScan);
            this.tabMain.Controls.Add(this.tabReport);
            this.tabMain.Controls.Add(this.tabRead);
            this.tabMain.Controls.Add(this.tabWrite);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 132);
            this.tabMain.Name = "tabMain";
            this.tabMain.Padding = new System.Drawing.Point(18, 5);
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1274, 679);
            this.tabMain.TabIndex = 4;
            this.tabMain.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.tabMain_Selecting);
            // 
            // tabScan
            // 
            this.tabScan.Controls.Add(this.tabForms);
            this.tabScan.Controls.Add(this.lblGridNote);
            this.tabScan.Controls.Add(this.panWord);
            this.tabScan.Controls.Add(this.panScanTop);
            this.tabScan.Location = new System.Drawing.Point(4, 26);
            this.tabScan.Name = "tabScan";
            this.tabScan.Padding = new System.Windows.Forms.Padding(3);
            this.tabScan.Size = new System.Drawing.Size(1266, 649);
            this.tabScan.TabIndex = 0;
            this.tabScan.Text = "Scan a device";
            this.tabScan.UseVisualStyleBackColor = true;
            // 
            // tabForms
            // 
            this.tabForms.Controls.Add(this.tabPage1);
            this.tabForms.Controls.Add(this.tabPage2);
            this.tabForms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabForms.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabForms.Location = new System.Drawing.Point(3, 210);
            this.tabForms.Name = "tabForms";
            this.tabForms.Padding = new System.Drawing.Point(18, 5);
            this.tabForms.SelectedIndex = 0;
            this.tabForms.Size = new System.Drawing.Size(1260, 396);
            this.tabForms.TabIndex = 2;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 26);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1252, 366);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 26);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1252, 366);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // lblGridNote
            // 
            this.lblGridNote.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblGridNote.Location = new System.Drawing.Point(3, 606);
            this.lblGridNote.Name = "lblGridNote";
            this.lblGridNote.Size = new System.Drawing.Size(1260, 40);
            this.lblGridNote.TabIndex = 3;
            this.lblGridNote.Text = "label1";
            this.lblGridNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panWord
            // 
            this.panWord.Controls.Add(this.lblWordNote);
            this.panWord.Controls.Add(this.radLowWord);
            this.panWord.Controls.Add(this.radHighWord);
            this.panWord.Controls.Add(this.lblWordOrder);
            this.panWord.Dock = System.Windows.Forms.DockStyle.Top;
            this.panWord.Location = new System.Drawing.Point(3, 178);
            this.panWord.Name = "panWord";
            this.panWord.Size = new System.Drawing.Size(1260, 32);
            this.panWord.TabIndex = 1;
            // 
            // lblWordNote
            // 
            this.lblWordNote.AutoSize = true;
            this.lblWordNote.Location = new System.Drawing.Point(560, 8);
            this.lblWordNote.Name = "lblWordNote";
            this.lblWordNote.Size = new System.Drawing.Size(35, 13);
            this.lblWordNote.TabIndex = 3;
            this.lblWordNote.Text = "label1";
            // 
            // radLowWord
            // 
            this.radLowWord.AutoSize = true;
            this.radLowWord.Location = new System.Drawing.Point(330, 6);
            this.radLowWord.Name = "radLowWord";
            this.radLowWord.Size = new System.Drawing.Size(85, 17);
            this.radLowWord.TabIndex = 2;
            this.radLowWord.TabStop = true;
            this.radLowWord.Text = "radioButton1";
            this.radLowWord.UseVisualStyleBackColor = true;
            // 
            // radHighWord
            // 
            this.radHighWord.AutoSize = true;
            this.radHighWord.Checked = true;
            this.radHighWord.Location = new System.Drawing.Point(110, 6);
            this.radHighWord.Name = "radHighWord";
            this.radHighWord.Size = new System.Drawing.Size(85, 17);
            this.radHighWord.TabIndex = 1;
            this.radHighWord.TabStop = true;
            this.radHighWord.Text = "radioButton1";
            this.radHighWord.UseVisualStyleBackColor = true;
            // 
            // lblWordOrder
            // 
            this.lblWordOrder.AutoSize = true;
            this.lblWordOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWordOrder.Location = new System.Drawing.Point(12, 8);
            this.lblWordOrder.Name = "lblWordOrder";
            this.lblWordOrder.Size = new System.Drawing.Size(92, 13);
            this.lblWordOrder.TabIndex = 0;
            this.lblWordOrder.Text = "Ordre des mots";
            // 
            // panScanTop
            // 
            this.panScanTop.Controls.Add(this.grpScan);
            this.panScanTop.Controls.Add(this.grpForms);
            this.panScanTop.Controls.Add(this.grpRanges);
            this.panScanTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panScanTop.Location = new System.Drawing.Point(3, 3);
            this.panScanTop.Name = "panScanTop";
            this.panScanTop.Size = new System.Drawing.Size(1260, 175);
            this.panScanTop.TabIndex = 0;
            // 
            // grpScan
            // 
            this.grpScan.Controls.Add(this.lblScanNote);
            this.grpScan.Controls.Add(this.btnStop);
            this.grpScan.Controls.Add(this.btnStart);
            this.grpScan.Location = new System.Drawing.Point(954, 8);
            this.grpScan.Name = "grpScan";
            this.grpScan.Size = new System.Drawing.Size(300, 160);
            this.grpScan.TabIndex = 2;
            this.grpScan.TabStop = false;
            this.grpScan.Text = "groupBox1";
            // 
            // lblScanNote
            // 
            this.lblScanNote.Location = new System.Drawing.Point(12, 76);
            this.lblScanNote.Name = "lblScanNote";
            this.lblScanNote.Size = new System.Drawing.Size(276, 70);
            this.lblScanNote.TabIndex = 2;
            this.lblScanNote.Text = "label1";
            // 
            // btnStop
            // 
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(152, 28);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(130, 32);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(12, 28);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(130, 32);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // grpForms
            // 
            this.grpForms.Controls.Add(this.lblFormsHelp);
            this.grpForms.Controls.Add(this.chkFc04x4);
            this.grpForms.Controls.Add(this.chkFc03x4);
            this.grpForms.Controls.Add(this.chkFc04x2);
            this.grpForms.Controls.Add(this.chkFc03x2);
            this.grpForms.Controls.Add(this.chkFc04);
            this.grpForms.Controls.Add(this.chkFc03);
            this.grpForms.Controls.Add(this.chkFc02);
            this.grpForms.Controls.Add(this.chkFc01);
            this.grpForms.Location = new System.Drawing.Point(506, 8);
            this.grpForms.Name = "grpForms";
            this.grpForms.Size = new System.Drawing.Size(440, 160);
            this.grpForms.TabIndex = 1;
            this.grpForms.TabStop = false;
            this.grpForms.Text = "groupBox1";
            // 
            // lblFormsHelp
            // 
            this.lblFormsHelp.Location = new System.Drawing.Point(12, 94);
            this.lblFormsHelp.Name = "lblFormsHelp";
            this.lblFormsHelp.Size = new System.Drawing.Size(420, 50);
            this.lblFormsHelp.TabIndex = 8;
            this.lblFormsHelp.Text = "label1";
            // 
            // chkFc04x4
            // 
            this.chkFc04x4.AutoSize = true;
            this.chkFc04x4.Location = new System.Drawing.Point(327, 58);
            this.chkFc04x4.Name = "chkFc04x4";
            this.chkFc04x4.Size = new System.Drawing.Size(66, 17);
            this.chkFc04x4.TabIndex = 7;
            this.chkFc04x4.Text = "FC04 ×4";
            this.chkFc04x4.UseVisualStyleBackColor = true;
            // 
            // chkFc03x4
            // 
            this.chkFc03x4.AutoSize = true;
            this.chkFc03x4.Checked = true;
            this.chkFc03x4.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFc03x4.Location = new System.Drawing.Point(222, 58);
            this.chkFc03x4.Name = "chkFc03x4";
            this.chkFc03x4.Size = new System.Drawing.Size(66, 17);
            this.chkFc03x4.TabIndex = 6;
            this.chkFc03x4.Text = "FC03 ×4";
            this.chkFc03x4.UseVisualStyleBackColor = true;
            // 
            // chkFc04x2
            // 
            this.chkFc04x2.AutoSize = true;
            this.chkFc04x2.Location = new System.Drawing.Point(117, 58);
            this.chkFc04x2.Name = "chkFc04x2";
            this.chkFc04x2.Size = new System.Drawing.Size(66, 17);
            this.chkFc04x2.TabIndex = 5;
            this.chkFc04x2.Text = "FC04 ×2";
            this.chkFc04x2.UseVisualStyleBackColor = true;
            // 
            // chkFc03x2
            // 
            this.chkFc03x2.AutoSize = true;
            this.chkFc03x2.Checked = true;
            this.chkFc03x2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFc03x2.Location = new System.Drawing.Point(12, 58);
            this.chkFc03x2.Name = "chkFc03x2";
            this.chkFc03x2.Size = new System.Drawing.Size(66, 17);
            this.chkFc03x2.TabIndex = 4;
            this.chkFc03x2.Text = "FC03 ×2";
            this.chkFc03x2.UseVisualStyleBackColor = true;
            // 
            // chkFc04
            // 
            this.chkFc04.AutoSize = true;
            this.chkFc04.Checked = true;
            this.chkFc04.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFc04.Location = new System.Drawing.Point(327, 28);
            this.chkFc04.Name = "chkFc04";
            this.chkFc04.Size = new System.Drawing.Size(51, 17);
            this.chkFc04.TabIndex = 3;
            this.chkFc04.Text = "FC04";
            this.chkFc04.UseVisualStyleBackColor = true;
            // 
            // chkFc03
            // 
            this.chkFc03.AutoSize = true;
            this.chkFc03.Checked = true;
            this.chkFc03.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFc03.Location = new System.Drawing.Point(222, 28);
            this.chkFc03.Name = "chkFc03";
            this.chkFc03.Size = new System.Drawing.Size(51, 17);
            this.chkFc03.TabIndex = 2;
            this.chkFc03.Text = "FC03";
            this.chkFc03.UseVisualStyleBackColor = true;
            // 
            // chkFc02
            // 
            this.chkFc02.AutoSize = true;
            this.chkFc02.Checked = true;
            this.chkFc02.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFc02.Location = new System.Drawing.Point(117, 28);
            this.chkFc02.Name = "chkFc02";
            this.chkFc02.Size = new System.Drawing.Size(51, 17);
            this.chkFc02.TabIndex = 1;
            this.chkFc02.Text = "FC02";
            this.chkFc02.UseVisualStyleBackColor = true;
            // 
            // chkFc01
            // 
            this.chkFc01.AutoSize = true;
            this.chkFc01.Checked = true;
            this.chkFc01.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFc01.Location = new System.Drawing.Point(12, 28);
            this.chkFc01.Name = "chkFc01";
            this.chkFc01.Size = new System.Drawing.Size(51, 17);
            this.chkFc01.TabIndex = 0;
            this.chkFc01.Text = "FC01";
            this.chkFc01.UseVisualStyleBackColor = true;
            // 
            // grpRanges
            // 
            this.grpRanges.Controls.Add(this.btnAddRange);
            this.grpRanges.Controls.Add(this.panRanges);
            this.grpRanges.Location = new System.Drawing.Point(8, 8);
            this.grpRanges.Name = "grpRanges";
            this.grpRanges.Size = new System.Drawing.Size(490, 160);
            this.grpRanges.TabIndex = 0;
            this.grpRanges.TabStop = false;
            this.grpRanges.Text = "groupBox1";
            // 
            // btnAddRange
            // 
            this.btnAddRange.Location = new System.Drawing.Point(370, 19);
            this.btnAddRange.Name = "btnAddRange";
            this.btnAddRange.Size = new System.Drawing.Size(110, 26);
            this.btnAddRange.TabIndex = 1;
            this.btnAddRange.Text = "Ajouter une plage";
            this.btnAddRange.UseVisualStyleBackColor = true;
            this.btnAddRange.Click += new System.EventHandler(this.btnAddRange_Click);
            // 
            // panRanges
            // 
            this.panRanges.AutoScroll = true;
            this.panRanges.Location = new System.Drawing.Point(8, 20);
            this.panRanges.Name = "panRanges";
            this.panRanges.Size = new System.Drawing.Size(345, 128);
            this.panRanges.TabIndex = 0;
            // 
            // tabReport
            // 
            this.tabReport.Controls.Add(this.panReportTop);
            this.tabReport.Location = new System.Drawing.Point(4, 26);
            this.tabReport.Name = "tabReport";
            this.tabReport.Padding = new System.Windows.Forms.Padding(3);
            this.tabReport.Size = new System.Drawing.Size(1266, 649);
            this.tabReport.TabIndex = 1;
            this.tabReport.Text = "Create a report";
            this.tabReport.UseVisualStyleBackColor = true;
            // 
            // panReportTop
            // 
            this.panReportTop.Controls.Add(this.btnBulkGo);
            this.panReportTop.Controls.Add(this.cmbBulkKind);
            this.panReportTop.Controls.Add(this.lblBulkKind);
            this.panReportTop.Controls.Add(this.lblReportKept);
            this.panReportTop.Controls.Add(this.btnUncheckAll);
            this.panReportTop.Controls.Add(this.btnCheckAll);
            this.panReportTop.Controls.Add(this.lblReportHint);
            this.panReportTop.Controls.Add(this.btnSaveProfile);
            this.panReportTop.Controls.Add(this.txtModel);
            this.panReportTop.Controls.Add(this.lblModel);
            this.panReportTop.Controls.Add(this.txtBrand);
            this.panReportTop.Controls.Add(this.lblBrand);
            this.panReportTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panReportTop.Location = new System.Drawing.Point(3, 3);
            this.panReportTop.Name = "panReportTop";
            this.panReportTop.Size = new System.Drawing.Size(1260, 70);
            this.panReportTop.TabIndex = 0;
            // 
            // lblReportKept
            // 
            this.lblReportKept.AutoSize = true;
            this.lblReportKept.Location = new System.Drawing.Point(755, 44);
            this.lblReportKept.Name = "lblReportKept";
            this.lblReportKept.Size = new System.Drawing.Size(35, 13);
            this.lblReportKept.TabIndex = 8;
            this.lblReportKept.Text = "label1";
            // 
            // btnUncheckAll
            // 
            this.btnUncheckAll.Location = new System.Drawing.Point(851, 9);
            this.btnUncheckAll.Name = "btnUncheckAll";
            this.btnUncheckAll.Size = new System.Drawing.Size(94, 23);
            this.btnUncheckAll.TabIndex = 7;
            this.btnUncheckAll.Text = "Tout décocher";
            this.btnUncheckAll.UseVisualStyleBackColor = true;
            // 
            // btnCheckAll
            // 
            this.btnCheckAll.Location = new System.Drawing.Point(751, 9);
            this.btnCheckAll.Name = "btnCheckAll";
            this.btnCheckAll.Size = new System.Drawing.Size(94, 23);
            this.btnCheckAll.TabIndex = 6;
            this.btnCheckAll.Text = "Tout cocher";
            this.btnCheckAll.UseVisualStyleBackColor = true;
            // 
            // lblReportHint
            // 
            this.lblReportHint.Location = new System.Drawing.Point(12, 42);
            this.lblReportHint.Name = "lblReportHint";
            this.lblReportHint.Size = new System.Drawing.Size(721, 22);
            this.lblReportHint.TabIndex = 5;
            this.lblReportHint.Text = "label1";
            // 
            // btnSaveProfile
            // 
            this.btnSaveProfile.Location = new System.Drawing.Point(513, 7);
            this.btnSaveProfile.Name = "btnSaveProfile";
            this.btnSaveProfile.Size = new System.Drawing.Size(220, 28);
            this.btnSaveProfile.TabIndex = 4;
            this.btnSaveProfile.Text = "button1";
            this.btnSaveProfile.UseVisualStyleBackColor = true;
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(330, 10);
            this.txtModel.MaxLength = 60;
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(160, 20);
            this.txtModel.TabIndex = 3;
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(256, 14);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(42, 13);
            this.lblModel.TabIndex = 2;
            this.lblModel.Text = "Modèle";
            // 
            // txtBrand
            // 
            this.txtBrand.Location = new System.Drawing.Point(83, 10);
            this.txtBrand.MaxLength = 60;
            this.txtBrand.Name = "txtBrand";
            this.txtBrand.Size = new System.Drawing.Size(160, 20);
            this.txtBrand.TabIndex = 1;
            // 
            // lblBrand
            // 
            this.lblBrand.AutoSize = true;
            this.lblBrand.Location = new System.Drawing.Point(12, 14);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(43, 13);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "Marque";
            // 
            // tabRead
            // 
            this.tabRead.Controls.Add(this.panReadTop);
            this.tabRead.Location = new System.Drawing.Point(4, 26);
            this.tabRead.Name = "tabRead";
            this.tabRead.Padding = new System.Windows.Forms.Padding(3);
            this.tabRead.Size = new System.Drawing.Size(1266, 649);
            this.tabRead.TabIndex = 2;
            this.tabRead.Text = "Read a device";
            this.tabRead.UseVisualStyleBackColor = true;
            // 
            // panReadTop
            // 
            this.panReadTop.Controls.Add(this.lblSeconds);
            this.panReadTop.Controls.Add(this.nudInterval);
            this.panReadTop.Controls.Add(this.chkAutoRefresh);
            this.panReadTop.Controls.Add(this.btnReadStop);
            this.panReadTop.Controls.Add(this.btnReadNow);
            this.panReadTop.Controls.Add(this.lblProfileName);
            this.panReadTop.Controls.Add(this.lblReadBanner);
            this.panReadTop.Controls.Add(this.lblProfileInfo);
            this.panReadTop.Controls.Add(this.btnOpenProfile);
            this.panReadTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panReadTop.Location = new System.Drawing.Point(3, 3);
            this.panReadTop.Name = "panReadTop";
            this.panReadTop.Size = new System.Drawing.Size(1260, 80);
            this.panReadTop.TabIndex = 0;
            // 
            // lblSeconds
            // 
            this.lblSeconds.AutoSize = true;
            this.lblSeconds.Location = new System.Drawing.Point(947, 49);
            this.lblSeconds.Name = "lblSeconds";
            this.lblSeconds.Size = new System.Drawing.Size(24, 13);
            this.lblSeconds.TabIndex = 8;
            this.lblSeconds.Text = "sec";
            // 
            // nudInterval
            // 
            this.nudInterval.Location = new System.Drawing.Point(882, 47);
            this.nudInterval.Name = "nudInterval";
            this.nudInterval.Size = new System.Drawing.Size(59, 20);
            this.nudInterval.TabIndex = 7;
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.Location = new System.Drawing.Point(726, 48);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(150, 17);
            this.chkAutoRefresh.TabIndex = 6;
            this.chkAutoRefresh.Text = "Rafraîchir toutes les";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            // 
            // btnReadStop
            // 
            this.btnReadStop.Location = new System.Drawing.Point(1149, 41);
            this.btnReadStop.Name = "btnReadStop";
            this.btnReadStop.Size = new System.Drawing.Size(101, 23);
            this.btnReadStop.TabIndex = 5;
            this.btnReadStop.Text = "Arrêter";
            this.btnReadStop.UseVisualStyleBackColor = true;
            // 
            // btnReadNow
            // 
            this.btnReadNow.Location = new System.Drawing.Point(1042, 41);
            this.btnReadNow.Name = "btnReadNow";
            this.btnReadNow.Size = new System.Drawing.Size(101, 23);
            this.btnReadNow.TabIndex = 4;
            this.btnReadNow.Text = "Lire maintenant";
            this.btnReadNow.UseVisualStyleBackColor = true;
            // 
            // lblProfileName
            // 
            this.lblProfileName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblProfileName.AutoEllipsis = true;
            this.lblProfileName.Location = new System.Drawing.Point(850, 14);
            this.lblProfileName.Name = "lblProfileName";
            this.lblProfileName.Size = new System.Drawing.Size(400, 24);
            this.lblProfileName.TabIndex = 3;
            this.lblProfileName.Text = "label1";
            this.lblProfileName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblProfileName.Click += new System.EventHandler(this.lblProfileName_Click);
            // 
            // lblReadBanner
            // 
            this.lblReadBanner.BackColor = System.Drawing.Color.Transparent;
            this.lblReadBanner.Location = new System.Drawing.Point(12, 44);
            this.lblReadBanner.Name = "lblReadBanner";
            this.lblReadBanner.Size = new System.Drawing.Size(703, 22);
            this.lblReadBanner.TabIndex = 2;
            this.lblReadBanner.Text = "label1";
            this.lblReadBanner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblReadBanner.Visible = false;
            // 
            // lblProfileInfo
            // 
            this.lblProfileInfo.Location = new System.Drawing.Point(220, 14);
            this.lblProfileInfo.Name = "lblProfileInfo";
            this.lblProfileInfo.Size = new System.Drawing.Size(560, 20);
            this.lblProfileInfo.TabIndex = 1;
            this.lblProfileInfo.Text = "label1";
            // 
            // btnOpenProfile
            // 
            this.btnOpenProfile.Location = new System.Drawing.Point(12, 8);
            this.btnOpenProfile.Name = "btnOpenProfile";
            this.btnOpenProfile.Size = new System.Drawing.Size(190, 28);
            this.btnOpenProfile.TabIndex = 0;
            this.btnOpenProfile.Text = "Ouvrir un profil";
            this.btnOpenProfile.UseVisualStyleBackColor = true;
            // 
            // tabWrite
            // 
            this.tabWrite.Controls.Add(this.panWriteTop);
            this.tabWrite.Location = new System.Drawing.Point(4, 26);
            this.tabWrite.Name = "tabWrite";
            this.tabWrite.Padding = new System.Windows.Forms.Padding(3);
            this.tabWrite.Size = new System.Drawing.Size(1266, 649);
            this.tabWrite.TabIndex = 3;
            this.tabWrite.Text = "Write a device";
            this.tabWrite.UseVisualStyleBackColor = true;
            // 
            // panWriteTop
            // 
            this.panWriteTop.Controls.Add(this.chkUseMultiple);
            this.panWriteTop.Controls.Add(this.chkConfirmWrite);
            this.panWriteTop.Controls.Add(this.lblWriteInfo);
            this.panWriteTop.Controls.Add(this.lblWriteNotice);
            this.panWriteTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panWriteTop.Location = new System.Drawing.Point(3, 3);
            this.panWriteTop.Name = "panWriteTop";
            this.panWriteTop.Size = new System.Drawing.Size(1260, 130);
            this.panWriteTop.TabIndex = 0;
            // 
            // chkUseMultiple
            // 
            this.chkUseMultiple.AutoSize = true;
            this.chkUseMultiple.Location = new System.Drawing.Point(8, 104);
            this.chkUseMultiple.Name = "chkUseMultiple";
            this.chkUseMultiple.Size = new System.Drawing.Size(80, 17);
            this.chkUseMultiple.TabIndex = 3;
            this.chkUseMultiple.Text = "checkBox1";
            this.chkUseMultiple.UseVisualStyleBackColor = true;
            // 
            // chkConfirmWrite
            // 
            this.chkConfirmWrite.AutoSize = true;
            this.chkConfirmWrite.Location = new System.Drawing.Point(8, 82);
            this.chkConfirmWrite.Name = "chkConfirmWrite";
            this.chkConfirmWrite.Size = new System.Drawing.Size(80, 17);
            this.chkConfirmWrite.TabIndex = 2;
            this.chkConfirmWrite.Text = "checkBox1";
            this.chkConfirmWrite.UseVisualStyleBackColor = true;
            // 
            // lblWriteInfo
            // 
            this.lblWriteInfo.Location = new System.Drawing.Point(8, 58);
            this.lblWriteInfo.Name = "lblWriteInfo";
            this.lblWriteInfo.Size = new System.Drawing.Size(800, 20);
            this.lblWriteInfo.TabIndex = 1;
            this.lblWriteInfo.Text = "label1";
            // 
            // lblWriteNotice
            // 
            this.lblWriteNotice.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWriteNotice.Location = new System.Drawing.Point(8, 8);
            this.lblWriteNotice.Name = "lblWriteNotice";
            this.lblWriteNotice.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblWriteNotice.Size = new System.Drawing.Size(1000, 40);
            this.lblWriteNotice.TabIndex = 0;
            this.lblWriteNotice.Text = "label1";
            this.lblWriteNotice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBulkKind
            // 
            this.lblBulkKind.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBulkKind.AutoSize = true;
            this.lblBulkKind.Location = new System.Drawing.Point(991, 10);
            this.lblBulkKind.Name = "lblBulkKind";
            this.lblBulkKind.Size = new System.Drawing.Size(193, 13);
            this.lblBulkKind.TabIndex = 9;
            this.lblBulkKind.Text = "Mettre si possible les lignes cochées en";
            // 
            // cmbBulkKind
            // 
            this.cmbBulkKind.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbBulkKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBulkKind.FormattingEnabled = true;
            this.cmbBulkKind.Location = new System.Drawing.Point(994, 34);
            this.cmbBulkKind.Name = "cmbBulkKind";
            this.cmbBulkKind.Size = new System.Drawing.Size(167, 21);
            this.cmbBulkKind.TabIndex = 10;
            // 
            // btnBulkGo
            // 
            this.btnBulkGo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBulkGo.Location = new System.Drawing.Point(1167, 34);
            this.btnBulkGo.Name = "btnBulkGo";
            this.btnBulkGo.Size = new System.Drawing.Size(88, 21);
            this.btnBulkGo.TabIndex = 11;
            this.btnBulkGo.Text = "Go";
            this.btnBulkGo.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1274, 811);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.panTop);
            this.Controls.Add(this.mainMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.mainMenu;
            this.MinimumSize = new System.Drawing.Size(1290, 850);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mahys - Modbus Adresses Hyper Scanner";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.mainMenu.ResumeLayout(false);
            this.mainMenu.PerformLayout();
            this.panTop.ResumeLayout(false);
            this.panTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.grpCommunication.ResumeLayout(false);
            this.grpCommunication.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPause)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSlaveId)).EndInit();
            this.tabMain.ResumeLayout(false);
            this.tabScan.ResumeLayout(false);
            this.tabForms.ResumeLayout(false);
            this.panWord.ResumeLayout(false);
            this.panWord.PerformLayout();
            this.panScanTop.ResumeLayout(false);
            this.grpScan.ResumeLayout(false);
            this.grpForms.ResumeLayout(false);
            this.grpForms.PerformLayout();
            this.grpRanges.ResumeLayout(false);
            this.tabReport.ResumeLayout(false);
            this.panReportTop.ResumeLayout(false);
            this.panReportTop.PerformLayout();
            this.tabRead.ResumeLayout(false);
            this.panReadTop.ResumeLayout(false);
            this.panReadTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).EndInit();
            this.tabWrite.ResumeLayout(false);
            this.panWriteTop.ResumeLayout(false);
            this.panWriteTop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mainMenu;
        private System.Windows.Forms.ToolStripMenuItem menuLanguage;
        private System.Windows.Forms.ToolStripMenuItem menuLanguageEnglish;
        private System.Windows.Forms.ToolStripMenuItem menuLanguageFrench;
        private System.Windows.Forms.Panel panTop;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.GroupBox grpCommunication;
        private System.Windows.Forms.Button btnRefreshPorts;
        private System.Windows.Forms.ComboBox cmbPort;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabScan;
        private System.Windows.Forms.TabPage tabReport;
        private System.Windows.Forms.TabPage tabRead;
        private System.Windows.Forms.ComboBox cmbBaud;
        private System.Windows.Forms.Label lblSlaveId;
        private System.Windows.Forms.NumericUpDown nudSlaveId;
        private System.Windows.Forms.Label lblBaud;
        private System.Windows.Forms.Label lblStopBits;
        private System.Windows.Forms.ComboBox cmbStopBits;
        private System.Windows.Forms.Label lblDataBits;
        private System.Windows.Forms.ComboBox cmbDataBits;
        private System.Windows.Forms.Label lblParity;
        private System.Windows.Forms.ComboBox cmbParity;
        private System.Windows.Forms.Label lblScanStatus;
        private System.Windows.Forms.ProgressBar progScan;
        private System.Windows.Forms.Panel panScanTop;
        private System.Windows.Forms.GroupBox grpRanges;
        private System.Windows.Forms.Button btnAddRange;
        private System.Windows.Forms.Panel panRanges;
        private System.Windows.Forms.GroupBox grpForms;
        private System.Windows.Forms.CheckBox chkFc04;
        private System.Windows.Forms.CheckBox chkFc03;
        private System.Windows.Forms.CheckBox chkFc02;
        private System.Windows.Forms.CheckBox chkFc01;
        private System.Windows.Forms.CheckBox chkFc04x4;
        private System.Windows.Forms.CheckBox chkFc03x4;
        private System.Windows.Forms.CheckBox chkFc04x2;
        private System.Windows.Forms.CheckBox chkFc03x2;
        private System.Windows.Forms.Label lblFormsHelp;
        private System.Windows.Forms.GroupBox grpScan;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label lblScanNote;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.TabControl tabForms;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Panel panWord;
        private System.Windows.Forms.Label lblWordOrder;
        private System.Windows.Forms.Label lblWordNote;
        private System.Windows.Forms.RadioButton radLowWord;
        private System.Windows.Forms.RadioButton radHighWord;
        private System.Windows.Forms.Label lblGridNote;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuFileExit;
        private System.Windows.Forms.ToolStripMenuItem menuView;
        private System.Windows.Forms.ToolStripMenuItem menuViewTableColor;
        private System.Windows.Forms.ToolStripMenuItem menuViewStripes;
        private System.Windows.Forms.ToolStripMenuItem menuViewResetColors;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuHelpAbout;
        private System.Windows.Forms.ToolStripMenuItem menuHelpProject;
        private System.Windows.Forms.Panel panReportTop;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblReportHint;
        private System.Windows.Forms.Button btnSaveProfile;
        private System.Windows.Forms.Button btnUncheckAll;
        private System.Windows.Forms.Button btnCheckAll;
        private System.Windows.Forms.Label lblReportKept;
        private System.Windows.Forms.Panel panReadTop;
        private System.Windows.Forms.Button btnOpenProfile;
        private System.Windows.Forms.Label lblProfileInfo;
        private System.Windows.Forms.Label lblReadBanner;
        private System.Windows.Forms.Label lblProfileName;
        private System.Windows.Forms.Button btnReadStop;
        private System.Windows.Forms.Button btnReadNow;
        private System.Windows.Forms.NumericUpDown nudInterval;
        private System.Windows.Forms.CheckBox chkAutoRefresh;
        private System.Windows.Forms.Label lblSeconds;
        private System.Windows.Forms.ToolStripMenuItem menuViewReadColor;
        private System.Windows.Forms.TabPage tabWrite;
        private System.Windows.Forms.Panel panWriteTop;
        private System.Windows.Forms.Label lblWriteNotice;
        private System.Windows.Forms.CheckBox chkUseMultiple;
        private System.Windows.Forms.CheckBox chkConfirmWrite;
        private System.Windows.Forms.Label lblWriteInfo;
        private System.Windows.Forms.Label lblTimeout;
        private System.Windows.Forms.NumericUpDown nudPause;
        private System.Windows.Forms.Label lblPause;
        private System.Windows.Forms.NumericUpDown nudTimeout;
        private System.Windows.Forms.Button btnBulkGo;
        private System.Windows.Forms.ComboBox cmbBulkKind;
        private System.Windows.Forms.Label lblBulkKind;
    }
}

