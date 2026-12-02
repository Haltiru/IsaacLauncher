namespace IsaacLauncherGUI
{
    partial class IsaacLauncher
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
            components = new Container();
            ComponentResourceManager resources = new ComponentResourceManager(typeof(IsaacLauncher));
            launcherButton = new Button();
            settingsButton = new Button();
            toolsButton = new Button();
            label7 = new Label();
            notifyIcon1 = new NotifyIcon(components);
            menu = new ReaLTaiizor.Controls.CrownContextMenuStrip();
            Play = new ToolStripMenuItem();
            showToolStripMenuItem = new ToolStripMenuItem();
            closeToolStripMenuItem = new ToolStripMenuItem();
            aboutButton = new Button();
            tabControl1 = new NoBorderTabControl();
            launcherPage = new TabPage();
            panel1 = new Panel();
            panel2 = new Panel();
            NewProfilePanel = new Panel();
            ProfileNameTextBox = new TextBox();
            createProfileButton = new Button();
            label20 = new Label();
            cancellProfileButton = new Button();
            panel13 = new ReaLTaiizor.Controls.Panel();
            exportButton = new Button();
            deleteProfile = new Button();
            ProfileSelection = new ComboBox();
            smartStartTooltip = new PictureBox();
            repentogonToolTip = new PictureBox();
            modsToolTip = new PictureBox();
            label3 = new Label();
            borderlessFullscreenTooltip = new PictureBox();
            playButton = new Button();
            borderless = new CheckBox();
            repentogonCheckbox = new CheckBox();
            smart = new CheckBox();
            mods = new CheckBox();
            panel3 = new Panel();
            panel9 = new Panel();
            label26 = new Label();
            label9 = new Label();
            label10 = new Label();
            panel12 = new ReaLTaiizor.Controls.Panel();
            label25 = new Label();
            label1 = new Label();
            label24 = new Label();
            label23 = new Label();
            label22 = new Label();
            totalTime = new Label();
            sessionTime = new Label();
            label19 = new Label();
            label18 = new Label();
            panel11 = new ReaLTaiizor.Controls.Panel();
            label17 = new Label();
            label15 = new Label();
            label11 = new Label();
            button2 = new Button();
            settingsPage = new TabPage();
            panel4 = new Panel();
            repentogonPathToolTip = new PictureBox();
            pathLine2 = new ReaLTaiizor.Controls.Panel();
            repentogonPathText = new Label();
            repentogonExePathLabel = new Label();
            gamePathToolTip = new PictureBox();
            gameExeLabel = new Label();
            ghostModeTooltip = new PictureBox();
            ghost = new CheckBox();
            startInSystemTrayToolTip = new PictureBox();
            systemTrayToolTip = new PictureBox();
            instantLaunchToolTip = new PictureBox();
            portableToolTip = new PictureBox();
            customToolTip = new PictureBox();
            startTray = new CheckBox();
            trayBox = new CheckBox();
            label8 = new Label();
            portable = new CheckBox();
            instantLaunch = new CheckBox();
            label4 = new Label();
            pathLine = new ReaLTaiizor.Controls.Panel();
            custom = new CheckBox();
            pathText = new Label();
            toolsPage = new TabPage();
            panel5 = new Panel();
            label2 = new Label();
            backupButton = new Button();
            backupBeforePlayToolip = new PictureBox();
            button1 = new Button();
            backupBeforePlayCheckbox = new CheckBox();
            panel6 = new Panel();
            panel14 = new Panel();
            label21 = new Label();
            importButton = new Button();
            portableCreate = new Button();
            label6 = new Label();
            label5 = new Label();
            aboutPage = new TabPage();
            panel7 = new Panel();
            label14 = new Label();
            label13 = new Label();
            panel8 = new Panel();
            button6 = new Button();
            button5 = new Button();
            label12 = new Label();
            button3 = new Button();
            panel10 = new Panel();
            label27 = new Label();
            BetaReleaseCheckbox = new CheckBox();
            label16 = new Label();
            checkForUpdatesButton = new Button();
            menu.SuspendLayout();
            tabControl1.SuspendLayout();
            launcherPage.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            NewProfilePanel.SuspendLayout();
            ((ISupportInitialize)smartStartTooltip).BeginInit();
            ((ISupportInitialize)repentogonToolTip).BeginInit();
            ((ISupportInitialize)modsToolTip).BeginInit();
            ((ISupportInitialize)borderlessFullscreenTooltip).BeginInit();
            panel3.SuspendLayout();
            panel9.SuspendLayout();
            settingsPage.SuspendLayout();
            panel4.SuspendLayout();
            ((ISupportInitialize)repentogonPathToolTip).BeginInit();
            ((ISupportInitialize)gamePathToolTip).BeginInit();
            ((ISupportInitialize)ghostModeTooltip).BeginInit();
            ((ISupportInitialize)startInSystemTrayToolTip).BeginInit();
            ((ISupportInitialize)systemTrayToolTip).BeginInit();
            ((ISupportInitialize)instantLaunchToolTip).BeginInit();
            ((ISupportInitialize)portableToolTip).BeginInit();
            ((ISupportInitialize)customToolTip).BeginInit();
            toolsPage.SuspendLayout();
            panel5.SuspendLayout();
            ((ISupportInitialize)backupBeforePlayToolip).BeginInit();
            panel6.SuspendLayout();
            panel14.SuspendLayout();
            aboutPage.SuspendLayout();
            panel7.SuspendLayout();
            panel8.SuspendLayout();
            panel10.SuspendLayout();
            SuspendLayout();
            // 
            // launcherButton
            // 
            launcherButton.BackColor = Color.Transparent;
            resources.ApplyResources(launcherButton, "launcherButton");
            launcherButton.DialogResult = DialogResult.Cancel;
            launcherButton.FlatAppearance.BorderSize = 0;
            launcherButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            launcherButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            launcherButton.ForeColor = Color.FromArgb(84, 76, 74);
            launcherButton.Name = "launcherButton";
            launcherButton.UseVisualStyleBackColor = false;
            launcherButton.Click += NavigationButton_Click;
            // 
            // settingsButton
            // 
            settingsButton.BackColor = Color.Transparent;
            resources.ApplyResources(settingsButton, "settingsButton");
            settingsButton.DialogResult = DialogResult.Cancel;
            settingsButton.FlatAppearance.BorderSize = 0;
            settingsButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            settingsButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            settingsButton.ForeColor = Color.FromArgb(84, 76, 74);
            settingsButton.Name = "settingsButton";
            settingsButton.UseVisualStyleBackColor = false;
            settingsButton.Click += NavigationButton_Click;
            // 
            // toolsButton
            // 
            toolsButton.BackColor = Color.Transparent;
            resources.ApplyResources(toolsButton, "toolsButton");
            toolsButton.DialogResult = DialogResult.Cancel;
            toolsButton.FlatAppearance.BorderSize = 0;
            toolsButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            toolsButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            toolsButton.ForeColor = Color.FromArgb(84, 76, 74);
            toolsButton.Name = "toolsButton";
            toolsButton.UseVisualStyleBackColor = false;
            toolsButton.Click += NavigationButton_Click;
            // 
            // label7
            // 
            resources.ApplyResources(label7, "label7");
            label7.ForeColor = Color.Gold;
            label7.Name = "label7";
            // 
            // notifyIcon1
            // 
            notifyIcon1.ContextMenuStrip = menu;
            resources.ApplyResources(notifyIcon1, "notifyIcon1");
            notifyIcon1.MouseClick += ShowApp;
            // 
            // menu
            // 
            menu.BackColor = Color.FromArgb(60, 63, 65);
            menu.ForeColor = Color.FromArgb(220, 220, 220);
            menu.Items.AddRange(new ToolStripItem[] { Play, showToolStripMenuItem, closeToolStripMenuItem });
            menu.Name = "menu";
            resources.ApplyResources(menu, "menu");
            menu.MouseClick += ShowApp;
            // 
            // Play
            // 
            Play.BackColor = Color.FromArgb(60, 63, 65);
            Play.ForeColor = Color.FromArgb(220, 220, 220);
            Play.Name = "Play";
            resources.ApplyResources(Play, "Play");
            Play.Click += PlayButton_Click;
            // 
            // showToolStripMenuItem
            // 
            showToolStripMenuItem.BackColor = Color.FromArgb(60, 63, 65);
            showToolStripMenuItem.ForeColor = Color.FromArgb(220, 220, 220);
            showToolStripMenuItem.Name = "showToolStripMenuItem";
            resources.ApplyResources(showToolStripMenuItem, "showToolStripMenuItem");
            showToolStripMenuItem.Click += ShowApp;
            // 
            // closeToolStripMenuItem
            // 
            closeToolStripMenuItem.BackColor = Color.FromArgb(60, 63, 65);
            closeToolStripMenuItem.ForeColor = Color.FromArgb(220, 220, 220);
            closeToolStripMenuItem.Name = "closeToolStripMenuItem";
            resources.ApplyResources(closeToolStripMenuItem, "closeToolStripMenuItem");
            closeToolStripMenuItem.Click += Close_Click;
            // 
            // aboutButton
            // 
            aboutButton.BackColor = Color.Transparent;
            resources.ApplyResources(aboutButton, "aboutButton");
            aboutButton.DialogResult = DialogResult.Cancel;
            aboutButton.FlatAppearance.BorderSize = 0;
            aboutButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            aboutButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            aboutButton.ForeColor = Color.FromArgb(84, 76, 74);
            aboutButton.Name = "aboutButton";
            aboutButton.UseVisualStyleBackColor = false;
            aboutButton.Click += NavigationButton_Click;
            // 
            // tabControl1
            // 
            resources.ApplyResources(tabControl1, "tabControl1");
            tabControl1.Controls.Add(launcherPage);
            tabControl1.Controls.Add(settingsPage);
            tabControl1.Controls.Add(toolsPage);
            tabControl1.Controls.Add(aboutPage);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.SizeMode = TabSizeMode.Fixed;
            // 
            // launcherPage
            // 
            launcherPage.BackColor = Color.FromArgb(109, 67, 56);
            resources.ApplyResources(launcherPage, "launcherPage");
            launcherPage.Controls.Add(panel1);
            launcherPage.ForeColor = Color.Transparent;
            launcherPage.Name = "launcherPage";
            // 
            // panel1
            // 
            resources.ApplyResources(panel1, "panel1");
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel3);
            panel1.Name = "panel1";
            // 
            // panel2
            // 
            panel2.Controls.Add(NewProfilePanel);
            panel2.Controls.Add(exportButton);
            panel2.Controls.Add(deleteProfile);
            panel2.Controls.Add(ProfileSelection);
            panel2.Controls.Add(smartStartTooltip);
            panel2.Controls.Add(repentogonToolTip);
            panel2.Controls.Add(modsToolTip);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(borderlessFullscreenTooltip);
            panel2.Controls.Add(playButton);
            panel2.Controls.Add(borderless);
            panel2.Controls.Add(repentogonCheckbox);
            panel2.Controls.Add(smart);
            panel2.Controls.Add(mods);
            resources.ApplyResources(panel2, "panel2");
            panel2.Name = "panel2";
            // 
            // NewProfilePanel
            // 
            NewProfilePanel.Controls.Add(ProfileNameTextBox);
            NewProfilePanel.Controls.Add(createProfileButton);
            NewProfilePanel.Controls.Add(label20);
            NewProfilePanel.Controls.Add(cancellProfileButton);
            NewProfilePanel.Controls.Add(panel13);
            resources.ApplyResources(NewProfilePanel, "NewProfilePanel");
            NewProfilePanel.Name = "NewProfilePanel";
            // 
            // ProfileNameTextBox
            // 
            ProfileNameTextBox.BackColor = Color.FromArgb(109, 67, 56);
            ProfileNameTextBox.BorderStyle = BorderStyle.None;
            resources.ApplyResources(ProfileNameTextBox, "ProfileNameTextBox");
            ProfileNameTextBox.ForeColor = Color.White;
            ProfileNameTextBox.Name = "ProfileNameTextBox";
            ProfileNameTextBox.Tag = "KeepComic";
            ProfileNameTextBox.TextChanged += ProfileNameTextChanged;
            ProfileNameTextBox.KeyDown += ProfileNameBox_KeyDown;
            // 
            // createProfileButton
            // 
            createProfileButton.BackColor = Color.Transparent;
            resources.ApplyResources(createProfileButton, "createProfileButton");
            createProfileButton.DialogResult = DialogResult.Cancel;
            createProfileButton.FlatAppearance.BorderSize = 0;
            createProfileButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            createProfileButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            createProfileButton.ForeColor = Color.FromArgb(84, 76, 74);
            createProfileButton.Name = "createProfileButton";
            createProfileButton.UseVisualStyleBackColor = false;
            createProfileButton.Click += createProfileButton_Click;
            // 
            // label20
            // 
            resources.ApplyResources(label20, "label20");
            label20.ForeColor = Color.Gold;
            label20.Name = "label20";
            // 
            // cancellProfileButton
            // 
            cancellProfileButton.BackColor = Color.Transparent;
            resources.ApplyResources(cancellProfileButton, "cancellProfileButton");
            cancellProfileButton.DialogResult = DialogResult.Cancel;
            cancellProfileButton.FlatAppearance.BorderSize = 0;
            cancellProfileButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            cancellProfileButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            cancellProfileButton.ForeColor = Color.FromArgb(84, 76, 74);
            cancellProfileButton.Name = "cancellProfileButton";
            cancellProfileButton.UseVisualStyleBackColor = false;
            cancellProfileButton.Click += cancellProfileButton_Click;
            // 
            // panel13
            // 
            panel13.BackColor = Color.FromArgb(233, 218, 223);
            panel13.EdgeColor = Color.Transparent;
            resources.ApplyResources(panel13, "panel13");
            panel13.Name = "panel13";
            panel13.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            // 
            // exportButton
            // 
            exportButton.BackColor = Color.Transparent;
            resources.ApplyResources(exportButton, "exportButton");
            exportButton.FlatAppearance.BorderSize = 0;
            exportButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            exportButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            exportButton.ForeColor = Color.FromArgb(84, 76, 74);
            exportButton.Name = "exportButton";
            exportButton.UseVisualStyleBackColor = false;
            exportButton.Click += ExportButton_Clicked;
            // 
            // deleteProfile
            // 
            deleteProfile.BackColor = Color.Transparent;
            resources.ApplyResources(deleteProfile, "deleteProfile");
            deleteProfile.DialogResult = DialogResult.Cancel;
            deleteProfile.FlatAppearance.BorderSize = 0;
            deleteProfile.FlatAppearance.MouseDownBackColor = Color.Transparent;
            deleteProfile.FlatAppearance.MouseOverBackColor = Color.Transparent;
            deleteProfile.ForeColor = Color.FromArgb(84, 76, 74);
            deleteProfile.Name = "deleteProfile";
            deleteProfile.UseVisualStyleBackColor = false;
            deleteProfile.Click += DeleteProfileButton_Click;
            // 
            // ProfileSelection
            // 
            ProfileSelection.DropDownStyle = ComboBoxStyle.DropDownList;
            resources.ApplyResources(ProfileSelection, "ProfileSelection");
            ProfileSelection.Name = "ProfileSelection";
            ProfileSelection.Tag = "KeepComic";
            ProfileSelection.SelectedIndexChanged += ProfileComboBox_SelectedIndexChanged;
            // 
            // smartStartTooltip
            // 
            smartStartTooltip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(smartStartTooltip, "smartStartTooltip");
            smartStartTooltip.Name = "smartStartTooltip";
            smartStartTooltip.TabStop = false;
            // 
            // repentogonToolTip
            // 
            repentogonToolTip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(repentogonToolTip, "repentogonToolTip");
            repentogonToolTip.Name = "repentogonToolTip";
            repentogonToolTip.TabStop = false;
            // 
            // modsToolTip
            // 
            modsToolTip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(modsToolTip, "modsToolTip");
            modsToolTip.Name = "modsToolTip";
            modsToolTip.TabStop = false;
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.ForeColor = Color.Gold;
            label3.Name = "label3";
            // 
            // borderlessFullscreenTooltip
            // 
            borderlessFullscreenTooltip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(borderlessFullscreenTooltip, "borderlessFullscreenTooltip");
            borderlessFullscreenTooltip.Name = "borderlessFullscreenTooltip";
            borderlessFullscreenTooltip.TabStop = false;
            // 
            // playButton
            // 
            playButton.BackColor = Color.Transparent;
            resources.ApplyResources(playButton, "playButton");
            playButton.DialogResult = DialogResult.Cancel;
            playButton.FlatAppearance.BorderSize = 0;
            playButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            playButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            playButton.ForeColor = Color.FromArgb(84, 76, 74);
            playButton.Name = "playButton";
            playButton.UseVisualStyleBackColor = false;
            playButton.Click += PlayButton_Click;
            // 
            // borderless
            // 
            resources.ApplyResources(borderless, "borderless");
            borderless.FlatAppearance.BorderSize = 100;
            borderless.ForeColor = Color.White;
            borderless.Name = "borderless";
            borderless.UseVisualStyleBackColor = true;
            // 
            // repentogonCheckbox
            // 
            resources.ApplyResources(repentogonCheckbox, "repentogonCheckbox");
            repentogonCheckbox.FlatAppearance.BorderSize = 100;
            repentogonCheckbox.ForeColor = Color.White;
            repentogonCheckbox.Name = "repentogonCheckbox";
            repentogonCheckbox.UseVisualStyleBackColor = true;
            repentogonCheckbox.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // smart
            // 
            resources.ApplyResources(smart, "smart");
            smart.FlatAppearance.BorderSize = 100;
            smart.ForeColor = Color.White;
            smart.Name = "smart";
            smart.UseVisualStyleBackColor = true;
            smart.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // mods
            // 
            resources.ApplyResources(mods, "mods");
            mods.FlatAppearance.BorderSize = 100;
            mods.ForeColor = Color.White;
            mods.Name = "mods";
            mods.UseVisualStyleBackColor = true;
            mods.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // panel3
            // 
            panel3.Controls.Add(panel9);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(button2);
            resources.ApplyResources(panel3, "panel3");
            panel3.Name = "panel3";
            // 
            // panel9
            // 
            panel9.BackgroundImage = Properties.Resources.button;
            resources.ApplyResources(panel9, "panel9");
            panel9.Controls.Add(label26);
            panel9.Controls.Add(label9);
            panel9.Controls.Add(label10);
            panel9.Controls.Add(panel12);
            panel9.Controls.Add(label25);
            panel9.Controls.Add(label1);
            panel9.Controls.Add(label24);
            panel9.Controls.Add(label23);
            panel9.Controls.Add(label22);
            panel9.Controls.Add(totalTime);
            panel9.Controls.Add(sessionTime);
            panel9.Controls.Add(label19);
            panel9.Controls.Add(label18);
            panel9.Controls.Add(panel11);
            panel9.Controls.Add(label17);
            panel9.Controls.Add(label15);
            panel9.Name = "panel9";
            // 
            // label26
            // 
            resources.ApplyResources(label26, "label26");
            label26.ForeColor = Color.FromArgb(84, 76, 74);
            label26.Name = "label26";
            // 
            // label9
            // 
            resources.ApplyResources(label9, "label9");
            label9.ForeColor = Color.FromArgb(84, 76, 74);
            label9.Name = "label9";
            // 
            // label10
            // 
            resources.ApplyResources(label10, "label10");
            label10.ForeColor = Color.FromArgb(84, 76, 74);
            label10.Name = "label10";
            // 
            // panel12
            // 
            panel12.BackColor = Color.FromArgb(84, 76, 74);
            panel12.EdgeColor = Color.Transparent;
            resources.ApplyResources(panel12, "panel12");
            panel12.Name = "panel12";
            panel12.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            // 
            // label25
            // 
            resources.ApplyResources(label25, "label25");
            label25.ForeColor = Color.FromArgb(84, 76, 74);
            label25.Name = "label25";
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.ForeColor = Color.FromArgb(84, 76, 74);
            label1.Name = "label1";
            // 
            // label24
            // 
            resources.ApplyResources(label24, "label24");
            label24.ForeColor = Color.FromArgb(84, 76, 74);
            label24.Name = "label24";
            // 
            // label23
            // 
            resources.ApplyResources(label23, "label23");
            label23.ForeColor = Color.FromArgb(84, 76, 74);
            label23.Name = "label23";
            // 
            // label22
            // 
            resources.ApplyResources(label22, "label22");
            label22.ForeColor = Color.FromArgb(84, 76, 74);
            label22.Name = "label22";
            // 
            // totalTime
            // 
            resources.ApplyResources(totalTime, "totalTime");
            totalTime.ForeColor = Color.FromArgb(84, 76, 74);
            totalTime.Name = "totalTime";
            // 
            // sessionTime
            // 
            resources.ApplyResources(sessionTime, "sessionTime");
            sessionTime.ForeColor = Color.FromArgb(84, 76, 74);
            sessionTime.Name = "sessionTime";
            // 
            // label19
            // 
            resources.ApplyResources(label19, "label19");
            label19.ForeColor = Color.FromArgb(84, 76, 74);
            label19.Name = "label19";
            // 
            // label18
            // 
            resources.ApplyResources(label18, "label18");
            label18.ForeColor = Color.FromArgb(84, 76, 74);
            label18.Name = "label18";
            // 
            // panel11
            // 
            panel11.BackColor = Color.FromArgb(84, 76, 74);
            panel11.EdgeColor = Color.Transparent;
            resources.ApplyResources(panel11, "panel11");
            panel11.Name = "panel11";
            panel11.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            // 
            // label17
            // 
            resources.ApplyResources(label17, "label17");
            label17.ForeColor = Color.FromArgb(84, 76, 74);
            label17.Name = "label17";
            // 
            // label15
            // 
            resources.ApplyResources(label15, "label15");
            label15.ForeColor = Color.FromArgb(84, 76, 74);
            label15.Name = "label15";
            // 
            // label11
            // 
            resources.ApplyResources(label11, "label11");
            label11.ForeColor = Color.Gold;
            label11.Name = "label11";
            // 
            // button2
            // 
            button2.BackColor = Color.Transparent;
            resources.ApplyResources(button2, "button2");
            button2.DialogResult = DialogResult.Cancel;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button2.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button2.ForeColor = Color.FromArgb(84, 76, 74);
            button2.Name = "button2";
            button2.UseVisualStyleBackColor = false;
            button2.Click += OpenModManagerButton_Click;
            // 
            // settingsPage
            // 
            settingsPage.BackColor = Color.FromArgb(109, 67, 56);
            resources.ApplyResources(settingsPage, "settingsPage");
            settingsPage.Controls.Add(panel4);
            settingsPage.ForeColor = Color.Transparent;
            settingsPage.Name = "settingsPage";
            // 
            // panel4
            // 
            panel4.BackColor = Color.Transparent;
            panel4.Controls.Add(repentogonPathToolTip);
            panel4.Controls.Add(pathLine2);
            panel4.Controls.Add(repentogonPathText);
            panel4.Controls.Add(repentogonExePathLabel);
            panel4.Controls.Add(gamePathToolTip);
            panel4.Controls.Add(gameExeLabel);
            panel4.Controls.Add(ghostModeTooltip);
            panel4.Controls.Add(ghost);
            panel4.Controls.Add(startInSystemTrayToolTip);
            panel4.Controls.Add(systemTrayToolTip);
            panel4.Controls.Add(instantLaunchToolTip);
            panel4.Controls.Add(portableToolTip);
            panel4.Controls.Add(customToolTip);
            panel4.Controls.Add(startTray);
            panel4.Controls.Add(trayBox);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(portable);
            panel4.Controls.Add(instantLaunch);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(pathLine);
            panel4.Controls.Add(custom);
            panel4.Controls.Add(pathText);
            resources.ApplyResources(panel4, "panel4");
            panel4.Name = "panel4";
            // 
            // repentogonPathToolTip
            // 
            repentogonPathToolTip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(repentogonPathToolTip, "repentogonPathToolTip");
            repentogonPathToolTip.Name = "repentogonPathToolTip";
            repentogonPathToolTip.TabStop = false;
            // 
            // pathLine2
            // 
            pathLine2.BackColor = Color.FromArgb(233, 218, 223);
            pathLine2.EdgeColor = Color.Transparent;
            resources.ApplyResources(pathLine2, "pathLine2");
            pathLine2.Name = "pathLine2";
            pathLine2.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            // 
            // repentogonPathText
            // 
            repentogonPathText.AutoEllipsis = true;
            repentogonPathText.Cursor = Cursors.IBeam;
            resources.ApplyResources(repentogonPathText, "repentogonPathText");
            repentogonPathText.ForeColor = Color.White;
            repentogonPathText.Name = "repentogonPathText";
            repentogonPathText.Tag = "KeepComic";
            repentogonPathText.Click += BrowseRepentogonPath;
            // 
            // repentogonExePathLabel
            // 
            resources.ApplyResources(repentogonExePathLabel, "repentogonExePathLabel");
            repentogonExePathLabel.ForeColor = Color.Gold;
            repentogonExePathLabel.Name = "repentogonExePathLabel";
            // 
            // gamePathToolTip
            // 
            gamePathToolTip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(gamePathToolTip, "gamePathToolTip");
            gamePathToolTip.Name = "gamePathToolTip";
            gamePathToolTip.TabStop = false;
            // 
            // gameExeLabel
            // 
            resources.ApplyResources(gameExeLabel, "gameExeLabel");
            gameExeLabel.ForeColor = Color.Gold;
            gameExeLabel.Name = "gameExeLabel";
            // 
            // ghostModeTooltip
            // 
            ghostModeTooltip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(ghostModeTooltip, "ghostModeTooltip");
            ghostModeTooltip.Name = "ghostModeTooltip";
            ghostModeTooltip.TabStop = false;
            // 
            // ghost
            // 
            resources.ApplyResources(ghost, "ghost");
            ghost.FlatAppearance.BorderSize = 100;
            ghost.ForeColor = Color.White;
            ghost.Name = "ghost";
            ghost.UseVisualStyleBackColor = true;
            ghost.CheckedChanged += ghost_CheckedChanged;
            // 
            // startInSystemTrayToolTip
            // 
            startInSystemTrayToolTip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(startInSystemTrayToolTip, "startInSystemTrayToolTip");
            startInSystemTrayToolTip.Name = "startInSystemTrayToolTip";
            startInSystemTrayToolTip.TabStop = false;
            // 
            // systemTrayToolTip
            // 
            systemTrayToolTip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(systemTrayToolTip, "systemTrayToolTip");
            systemTrayToolTip.Name = "systemTrayToolTip";
            systemTrayToolTip.TabStop = false;
            // 
            // instantLaunchToolTip
            // 
            instantLaunchToolTip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(instantLaunchToolTip, "instantLaunchToolTip");
            instantLaunchToolTip.Name = "instantLaunchToolTip";
            instantLaunchToolTip.TabStop = false;
            // 
            // portableToolTip
            // 
            portableToolTip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(portableToolTip, "portableToolTip");
            portableToolTip.Name = "portableToolTip";
            portableToolTip.TabStop = false;
            // 
            // customToolTip
            // 
            customToolTip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(customToolTip, "customToolTip");
            customToolTip.Name = "customToolTip";
            customToolTip.TabStop = false;
            // 
            // startTray
            // 
            resources.ApplyResources(startTray, "startTray");
            startTray.FlatAppearance.BorderSize = 100;
            startTray.ForeColor = Color.White;
            startTray.Name = "startTray";
            startTray.UseVisualStyleBackColor = true;
            // 
            // trayBox
            // 
            resources.ApplyResources(trayBox, "trayBox");
            trayBox.FlatAppearance.BorderSize = 100;
            trayBox.ForeColor = Color.White;
            trayBox.Name = "trayBox";
            trayBox.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            resources.ApplyResources(label8, "label8");
            label8.ForeColor = Color.Gold;
            label8.Name = "label8";
            // 
            // portable
            // 
            resources.ApplyResources(portable, "portable");
            portable.FlatAppearance.BorderSize = 100;
            portable.ForeColor = Color.White;
            portable.Name = "portable";
            portable.UseVisualStyleBackColor = true;
            portable.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // instantLaunch
            // 
            resources.ApplyResources(instantLaunch, "instantLaunch");
            instantLaunch.FlatAppearance.BorderSize = 100;
            instantLaunch.ForeColor = Color.White;
            instantLaunch.Name = "instantLaunch";
            instantLaunch.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.ForeColor = Color.Gold;
            label4.Name = "label4";
            // 
            // pathLine
            // 
            pathLine.BackColor = Color.FromArgb(233, 218, 223);
            pathLine.EdgeColor = Color.Transparent;
            resources.ApplyResources(pathLine, "pathLine");
            pathLine.Name = "pathLine";
            pathLine.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            // 
            // custom
            // 
            resources.ApplyResources(custom, "custom");
            custom.FlatAppearance.BorderSize = 100;
            custom.ForeColor = Color.White;
            custom.Name = "custom";
            custom.UseVisualStyleBackColor = true;
            custom.CheckedChanged += CheckBox_CheckedChanged;
            // 
            // pathText
            // 
            pathText.AutoEllipsis = true;
            pathText.Cursor = Cursors.IBeam;
            resources.ApplyResources(pathText, "pathText");
            pathText.ForeColor = Color.White;
            pathText.Name = "pathText";
            pathText.Tag = "KeepComic";
            pathText.Click += BrowseGamePath;
            // 
            // toolsPage
            // 
            toolsPage.BackColor = Color.FromArgb(109, 67, 56);
            resources.ApplyResources(toolsPage, "toolsPage");
            toolsPage.Controls.Add(panel5);
            toolsPage.Controls.Add(panel6);
            toolsPage.Controls.Add(label5);
            toolsPage.ForeColor = Color.Transparent;
            toolsPage.Name = "toolsPage";
            // 
            // panel5
            // 
            panel5.Controls.Add(label2);
            panel5.Controls.Add(backupButton);
            panel5.Controls.Add(backupBeforePlayToolip);
            panel5.Controls.Add(button1);
            panel5.Controls.Add(backupBeforePlayCheckbox);
            resources.ApplyResources(panel5, "panel5");
            panel5.Name = "panel5";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.ForeColor = Color.Gold;
            label2.Name = "label2";
            // 
            // backupButton
            // 
            backupButton.BackColor = Color.Transparent;
            resources.ApplyResources(backupButton, "backupButton");
            backupButton.DialogResult = DialogResult.Cancel;
            backupButton.FlatAppearance.BorderSize = 0;
            backupButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            backupButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            backupButton.ForeColor = Color.FromArgb(84, 76, 74);
            backupButton.Name = "backupButton";
            backupButton.UseVisualStyleBackColor = false;
            backupButton.Click += BackupButton_Click;
            // 
            // backupBeforePlayToolip
            // 
            backupBeforePlayToolip.BackgroundImage = Properties.Resources.hdsecretroom;
            resources.ApplyResources(backupBeforePlayToolip, "backupBeforePlayToolip");
            backupBeforePlayToolip.Name = "backupBeforePlayToolip";
            backupBeforePlayToolip.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            resources.ApplyResources(button1, "button1");
            button1.DialogResult = DialogResult.Cancel;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button1.ForeColor = Color.FromArgb(84, 76, 74);
            button1.Name = "button1";
            button1.UseVisualStyleBackColor = false;
            button1.Click += OpenBackupFolderButton;
            // 
            // backupBeforePlayCheckbox
            // 
            resources.ApplyResources(backupBeforePlayCheckbox, "backupBeforePlayCheckbox");
            backupBeforePlayCheckbox.FlatAppearance.BorderSize = 100;
            backupBeforePlayCheckbox.ForeColor = Color.White;
            backupBeforePlayCheckbox.Name = "backupBeforePlayCheckbox";
            backupBeforePlayCheckbox.UseVisualStyleBackColor = true;
            // 
            // panel6
            // 
            panel6.BackColor = Color.Transparent;
            panel6.Controls.Add(panel14);
            panel6.Controls.Add(portableCreate);
            panel6.Controls.Add(label6);
            resources.ApplyResources(panel6, "panel6");
            panel6.Name = "panel6";
            // 
            // panel14
            // 
            panel14.Controls.Add(label21);
            panel14.Controls.Add(importButton);
            resources.ApplyResources(panel14, "panel14");
            panel14.Name = "panel14";
            // 
            // label21
            // 
            resources.ApplyResources(label21, "label21");
            label21.ForeColor = Color.Gold;
            label21.Name = "label21";
            // 
            // importButton
            // 
            importButton.BackColor = Color.Transparent;
            resources.ApplyResources(importButton, "importButton");
            importButton.DialogResult = DialogResult.Cancel;
            importButton.FlatAppearance.BorderSize = 0;
            importButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            importButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            importButton.ForeColor = Color.FromArgb(84, 76, 74);
            importButton.Name = "importButton";
            importButton.UseVisualStyleBackColor = false;
            importButton.Click += ImportButton_Clicked;
            // 
            // portableCreate
            // 
            portableCreate.BackColor = Color.Transparent;
            resources.ApplyResources(portableCreate, "portableCreate");
            portableCreate.DialogResult = DialogResult.Cancel;
            portableCreate.FlatAppearance.BorderSize = 0;
            portableCreate.FlatAppearance.MouseDownBackColor = Color.Transparent;
            portableCreate.FlatAppearance.MouseOverBackColor = Color.Transparent;
            portableCreate.ForeColor = Color.FromArgb(84, 76, 74);
            portableCreate.Name = "portableCreate";
            portableCreate.UseVisualStyleBackColor = false;
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            label6.ForeColor = Color.Gold;
            label6.Name = "label6";
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.Name = "label5";
            // 
            // aboutPage
            // 
            aboutPage.BackColor = Color.FromArgb(109, 67, 56);
            resources.ApplyResources(aboutPage, "aboutPage");
            aboutPage.Controls.Add(panel7);
            aboutPage.Name = "aboutPage";
            // 
            // panel7
            // 
            resources.ApplyResources(panel7, "panel7");
            panel7.BackColor = Color.Transparent;
            panel7.Controls.Add(label14);
            panel7.Controls.Add(label13);
            panel7.Controls.Add(panel8);
            panel7.Controls.Add(panel10);
            panel7.Name = "panel7";
            // 
            // label14
            // 
            resources.ApplyResources(label14, "label14");
            label14.ForeColor = Color.White;
            label14.Name = "label14";
            label14.Tag = "KeepComic";
            // 
            // label13
            // 
            resources.ApplyResources(label13, "label13");
            label13.ForeColor = Color.Gold;
            label13.Name = "label13";
            // 
            // panel8
            // 
            panel8.Controls.Add(button6);
            panel8.Controls.Add(button5);
            panel8.Controls.Add(label12);
            panel8.Controls.Add(button3);
            resources.ApplyResources(panel8, "panel8");
            panel8.Name = "panel8";
            // 
            // button6
            // 
            button6.BackColor = Color.Transparent;
            resources.ApplyResources(button6, "button6");
            button6.DialogResult = DialogResult.Cancel;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button6.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button6.ForeColor = Color.FromArgb(84, 76, 74);
            button6.Name = "button6";
            button6.Tag = "https://ko-fi.com/haltiru";
            button6.UseVisualStyleBackColor = false;
            button6.Click += OpenLinkOnClick;
            // 
            // button5
            // 
            button5.BackColor = Color.Transparent;
            resources.ApplyResources(button5, "button5");
            button5.DialogResult = DialogResult.Cancel;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button5.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button5.ForeColor = Color.FromArgb(84, 76, 74);
            button5.Name = "button5";
            button5.Tag = "https://github.com/Haltiru/IsaacLauncher/issues/new/choose";
            button5.UseVisualStyleBackColor = false;
            button5.Click += OpenLinkOnClick;
            // 
            // label12
            // 
            resources.ApplyResources(label12, "label12");
            label12.ForeColor = Color.Gold;
            label12.Name = "label12";
            // 
            // button3
            // 
            button3.BackColor = Color.Transparent;
            resources.ApplyResources(button3, "button3");
            button3.DialogResult = DialogResult.Cancel;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseDownBackColor = Color.Transparent;
            button3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            button3.ForeColor = Color.FromArgb(84, 76, 74);
            button3.Name = "button3";
            button3.Tag = "https://github.com/Haltiru/IsaacLauncher";
            button3.UseVisualStyleBackColor = false;
            button3.Click += OpenLinkOnClick;
            // 
            // panel10
            // 
            panel10.Controls.Add(label27);
            panel10.Controls.Add(BetaReleaseCheckbox);
            panel10.Controls.Add(label16);
            panel10.Controls.Add(checkForUpdatesButton);
            resources.ApplyResources(panel10, "panel10");
            panel10.Name = "panel10";
            // 
            // label27
            // 
            resources.ApplyResources(label27, "label27");
            label27.ForeColor = Color.OrangeRed;
            label27.Name = "label27";
            label27.Tag = "KeepComic";
            // 
            // BetaReleaseCheckbox
            // 
            resources.ApplyResources(BetaReleaseCheckbox, "BetaReleaseCheckbox");
            BetaReleaseCheckbox.FlatAppearance.BorderSize = 100;
            BetaReleaseCheckbox.ForeColor = Color.White;
            BetaReleaseCheckbox.Name = "BetaReleaseCheckbox";
            BetaReleaseCheckbox.UseVisualStyleBackColor = true;
            BetaReleaseCheckbox.CheckedChanged += betaUpdatesCheckBox_CheckedChanged;
            // 
            // label16
            // 
            resources.ApplyResources(label16, "label16");
            label16.ForeColor = Color.Gold;
            label16.Name = "label16";
            // 
            // checkForUpdatesButton
            // 
            checkForUpdatesButton.BackColor = Color.Transparent;
            resources.ApplyResources(checkForUpdatesButton, "checkForUpdatesButton");
            checkForUpdatesButton.DialogResult = DialogResult.Cancel;
            checkForUpdatesButton.FlatAppearance.BorderSize = 0;
            checkForUpdatesButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            checkForUpdatesButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            checkForUpdatesButton.ForeColor = Color.FromArgb(84, 76, 74);
            checkForUpdatesButton.Name = "checkForUpdatesButton";
            checkForUpdatesButton.UseVisualStyleBackColor = false;
            checkForUpdatesButton.Click += CheckForUpdatesButton_Click;
            // 
            // IsaacLauncher
            // 
            AutoScaleMode = AutoScaleMode.None;
            resources.ApplyResources(this, "$this");
            BackColor = Color.FromArgb(109, 67, 56);
            Controls.Add(aboutButton);
            Controls.Add(label7);
            Controls.Add(toolsButton);
            Controls.Add(settingsButton);
            Controls.Add(tabControl1);
            Controls.Add(launcherButton);
            DoubleBuffered = true;
            ForeColor = Color.Transparent;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            Name = "IsaacLauncher";
            SizeGripStyle = SizeGripStyle.Hide;
            FormClosing += IsaacLauncher_FormClosing;
            Load += IsaacLauncher_Load;
            Shown += IsaacLauncher_Shown;
            menu.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            launcherPage.ResumeLayout(false);
            launcherPage.PerformLayout();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            NewProfilePanel.ResumeLayout(false);
            NewProfilePanel.PerformLayout();
            ((ISupportInitialize)smartStartTooltip).EndInit();
            ((ISupportInitialize)repentogonToolTip).EndInit();
            ((ISupportInitialize)modsToolTip).EndInit();
            ((ISupportInitialize)borderlessFullscreenTooltip).EndInit();
            panel3.ResumeLayout(false);
            panel9.ResumeLayout(false);
            settingsPage.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ((ISupportInitialize)repentogonPathToolTip).EndInit();
            ((ISupportInitialize)gamePathToolTip).EndInit();
            ((ISupportInitialize)ghostModeTooltip).EndInit();
            ((ISupportInitialize)startInSystemTrayToolTip).EndInit();
            ((ISupportInitialize)systemTrayToolTip).EndInit();
            ((ISupportInitialize)instantLaunchToolTip).EndInit();
            ((ISupportInitialize)portableToolTip).EndInit();
            ((ISupportInitialize)customToolTip).EndInit();
            toolsPage.ResumeLayout(false);
            toolsPage.PerformLayout();
            panel5.ResumeLayout(false);
            ((ISupportInitialize)backupBeforePlayToolip).EndInit();
            panel6.ResumeLayout(false);
            panel14.ResumeLayout(false);
            aboutPage.ResumeLayout(false);
            aboutPage.PerformLayout();
            panel7.ResumeLayout(false);
            panel8.ResumeLayout(false);
            panel10.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.CheckBox mods;
        private System.Windows.Forms.CheckBox smart;
        private System.Windows.Forms.Panel panel1;
        private NoBorderTabControl tabControl1;
        private System.Windows.Forms.TabPage settingsPage;
        private System.Windows.Forms.Button launcherButton;
        private System.Windows.Forms.Button playButton;
        private System.Windows.Forms.CheckBox custom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button settingsButton;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox borderless;
        private System.Windows.Forms.CheckBox instantLaunch;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button toolsButton;
        private System.Windows.Forms.TabPage toolsPage;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Button portableCreate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox portable;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.CheckBox trayBox;
        private System.Windows.Forms.Label label8;
        private ReaLTaiizor.Controls.CrownContextMenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem Play;
        private System.Windows.Forms.ToolStripMenuItem showToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
        private System.Windows.Forms.CheckBox startTray;
        private System.Windows.Forms.PictureBox modsToolTip;
        private System.Windows.Forms.PictureBox borderlessFullscreenTooltip;
        private System.Windows.Forms.PictureBox smartStartTooltip;
        private System.Windows.Forms.PictureBox startInSystemTrayToolTip;
        private System.Windows.Forms.PictureBox systemTrayToolTip;
        private System.Windows.Forms.PictureBox instantLaunchToolTip;
        private System.Windows.Forms.PictureBox portableToolTip;
        private System.Windows.Forms.PictureBox customToolTip;
        private System.Windows.Forms.PictureBox ghostModeTooltip;
        private System.Windows.Forms.CheckBox ghost;
        private System.Windows.Forms.Label label9;
        private ReaLTaiizor.Controls.Panel pathLine;
        private System.Windows.Forms.Label pathText;
        private System.Windows.Forms.Label gameExeLabel;
        private System.Windows.Forms.PictureBox gamePathToolTip;
        private System.Windows.Forms.Button backupButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox repentogonToolTip;
        private System.Windows.Forms.CheckBox repentogonCheckbox;
        private System.Windows.Forms.PictureBox repentogonPathToolTip;
        private ReaLTaiizor.Controls.Panel pathLine2;
        private System.Windows.Forms.Label repentogonPathText;
        private System.Windows.Forms.Label repentogonExePathLabel;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button aboutButton;
        private System.Windows.Forms.TabPage launcherPage;
        private System.Windows.Forms.TabPage aboutPage;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Button checkForUpdatesButton;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.PictureBox backupBeforePlayToolip;
        private System.Windows.Forms.CheckBox backupBeforePlayCheckbox;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label totalTime;
        private System.Windows.Forms.Label sessionTime;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label18;
        private ReaLTaiizor.Controls.Panel panel11;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label23;
        private ReaLTaiizor.Controls.Panel panel12;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.CheckBox BetaReleaseCheckbox;
        private System.Windows.Forms.Label label27;
        private ComboBox ProfileSelection;
        private Panel NewProfilePanel;
        private TextBox ProfileNameTextBox;
        private Label label20;
        private ReaLTaiizor.Controls.Panel panel13;
        private Button createProfileButton;
        private Button cancellProfileButton;
        private Button deleteProfile;
        private Button exportButton;
        private Panel panel5;
        private Panel panel14;
        private Label label21;
        private Button importButton;
    }
}

