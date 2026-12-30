namespace IsaacLauncherGUI
{
    partial class StreakReminder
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
            ComponentResourceManager resources = new ComponentResourceManager(typeof(StreakReminder));
            StreakLabel = new Label();
            label14 = new Label();
            RemindLaunch = new Button();
            CloseReminder = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // StreakLabel
            // 
            StreakLabel.BackColor = Color.FromArgb(95, 58, 48);
            StreakLabel.Font = new Font("Upheaval TT (BRK)", 21.75F, FontStyle.Underline);
            StreakLabel.ForeColor = Color.Gold;
            StreakLabel.ImeMode = ImeMode.NoControl;
            StreakLabel.Location = new Point(0, 0);
            StreakLabel.Name = "StreakLabel";
            StreakLabel.Size = new Size(406, 33);
            StreakLabel.TabIndex = 15;
            StreakLabel.Text = "xxxxxxxx day Streak";
            StreakLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            label14.BackColor = Color.Transparent;
            label14.Font = new Font("Comic Sans MS", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            label14.ForeColor = Color.White;
            label14.ImeMode = ImeMode.NoControl;
            label14.Location = new Point(12, 24);
            label14.Name = "label14";
            label14.Size = new Size(380, 110);
            label14.TabIndex = 24;
            label14.Tag = "KeepComic";
            label14.Text = "You haven't launched Isaac today yet!";
            label14.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RemindLaunch
            // 
            RemindLaunch.BackColor = Color.Transparent;
            RemindLaunch.BackgroundImage = (Image)resources.GetObject("RemindLaunch.BackgroundImage");
            RemindLaunch.BackgroundImageLayout = ImageLayout.Stretch;
            RemindLaunch.FlatAppearance.BorderSize = 0;
            RemindLaunch.FlatAppearance.MouseDownBackColor = Color.Transparent;
            RemindLaunch.FlatAppearance.MouseOverBackColor = Color.Transparent;
            RemindLaunch.FlatStyle = FlatStyle.Flat;
            RemindLaunch.Font = new Font("Upheaval TT (BRK)", 20.25F);
            RemindLaunch.ForeColor = Color.FromArgb(84, 76, 74);
            RemindLaunch.ImeMode = ImeMode.NoControl;
            RemindLaunch.Location = new Point(60, 173);
            RemindLaunch.Name = "RemindLaunch";
            RemindLaunch.Size = new Size(280, 50);
            RemindLaunch.TabIndex = 25;
            RemindLaunch.Tag = "";
            RemindLaunch.Text = "Launch Isaac";
            RemindLaunch.UseVisualStyleBackColor = false;
            RemindLaunch.Click += RemindLaunch_Click;
            // 
            // CloseReminder
            // 
            CloseReminder.BackColor = Color.Transparent;
            CloseReminder.BackgroundImage = Properties.Resources.redbutton;
            CloseReminder.BackgroundImageLayout = ImageLayout.Stretch;
            CloseReminder.DialogResult = DialogResult.Cancel;
            CloseReminder.FlatAppearance.BorderSize = 0;
            CloseReminder.FlatAppearance.MouseDownBackColor = Color.Transparent;
            CloseReminder.FlatAppearance.MouseOverBackColor = Color.Transparent;
            CloseReminder.FlatStyle = FlatStyle.Flat;
            CloseReminder.Font = new Font("Upheaval TT (BRK)", 20.25F);
            CloseReminder.ForeColor = Color.White;
            CloseReminder.ImeMode = ImeMode.NoControl;
            CloseReminder.Location = new Point(60, 228);
            CloseReminder.Name = "CloseReminder";
            CloseReminder.Size = new Size(280, 50);
            CloseReminder.TabIndex = 26;
            CloseReminder.Tag = "";
            CloseReminder.Text = "Close";
            CloseReminder.UseVisualStyleBackColor = false;
            CloseReminder.Click += CloseReminder_Click;
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.Controls.Add(label14);
            panel1.Location = new Point(0, 36);
            panel1.Name = "panel1";
            panel1.Size = new Size(406, 265);
            panel1.TabIndex = 27;
            // 
            // StreakReminder
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSize = true;
            BackColor = Color.FromArgb(109, 67, 56);
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(404, 301);
            Controls.Add(CloseReminder);
            Controls.Add(RemindLaunch);
            Controls.Add(StreakLabel);
            Controls.Add(panel1);
            Font = new Font("Comic Sans MS", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            ForeColor = Color.Transparent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(420, 340);
            MinimizeBox = false;
            MinimumSize = new Size(420, 340);
            Name = "StreakReminder";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Streak Reminder";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label StreakLabel;
        private Label label14;
        private Button RemindLaunch;
        private Button CloseReminder;
        private Panel panel1;
    }
}