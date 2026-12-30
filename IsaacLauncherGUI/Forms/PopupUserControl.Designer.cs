namespace IsaacLauncherGUI
{
    partial class PopupUserControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(PopupUserControl));
            title = new Label();
            message = new Label();
            panel1 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            primaryButton = new Button();
            secondaryButton = new Button();
            tertiaryButton = new Button();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // title
            // 
            title.BackColor = Color.FromArgb(95, 58, 48);
            title.Dock = DockStyle.Fill;
            title.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Underline, GraphicsUnit.Point, 0);
            title.ForeColor = Color.Gold;
            title.ImeMode = ImeMode.NoControl;
            title.Location = new Point(0, 0);
            title.Margin = new Padding(0);
            title.Name = "title";
            title.Size = new Size(520, 55);
            title.TabIndex = 14;
            title.Text = "    placeholder   ";
            title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // message
            // 
            message.AutoSize = true;
            message.BackColor = Color.FromArgb(109, 67, 56);
            message.Dock = DockStyle.Fill;
            message.Font = new Font("Comic Sans MS", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 238);
            message.ForeColor = Color.White;
            message.ImeMode = ImeMode.NoControl;
            message.Location = new Point(0, 55);
            message.Margin = new Padding(0);
            message.MaximumSize = new Size(520, 1000);
            message.Name = "message";
            message.Padding = new Padding(20, 5, 20, 10);
            message.Size = new Size(520, 44);
            message.TabIndex = 15;
            message.Tag = "KeepComic";
            message.Text = "placeHolderText";
            message.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(95, 58, 48);
            panel1.Controls.Add(tableLayoutPanel1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(520, 300);
            panel1.TabIndex = 16;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel1.BackColor = Color.FromArgb(109, 67, 56);
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(title, 0, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 0, 2);
            tableLayoutPanel1.Controls.Add(message, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(520, 169);
            tableLayoutPanel1.TabIndex = 20;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.None;
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel1.BackColor = Color.FromArgb(109, 67, 56);
            flowLayoutPanel1.Controls.Add(primaryButton);
            flowLayoutPanel1.Controls.Add(secondaryButton);
            flowLayoutPanel1.Controls.Add(tertiaryButton);
            flowLayoutPanel1.Location = new Point(0, 109);
            flowLayoutPanel1.Margin = new Padding(0, 10, 0, 10);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(520, 50);
            flowLayoutPanel1.TabIndex = 19;
            flowLayoutPanel1.WrapContents = false;
            // 
            // primaryButton
            // 
            primaryButton.BackColor = Color.Transparent;
            primaryButton.BackgroundImage = (Image)resources.GetObject("primaryButton.BackgroundImage");
            primaryButton.BackgroundImageLayout = ImageLayout.Stretch;
            primaryButton.DialogResult = DialogResult.Cancel;
            primaryButton.FlatAppearance.BorderSize = 0;
            primaryButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            primaryButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            primaryButton.FlatStyle = FlatStyle.Flat;
            primaryButton.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            primaryButton.ForeColor = Color.FromArgb(84, 76, 74);
            primaryButton.ImeMode = ImeMode.NoControl;
            primaryButton.Location = new Point(3, 3);
            primaryButton.Name = "primaryButton";
            primaryButton.Size = new Size(170, 44);
            primaryButton.TabIndex = 16;
            primaryButton.Text = "Update";
            primaryButton.UseVisualStyleBackColor = false;
            primaryButton.Click += PrimaryButton_click;
            // 
            // secondaryButton
            // 
            secondaryButton.BackColor = Color.Transparent;
            secondaryButton.BackgroundImage = (Image)resources.GetObject("secondaryButton.BackgroundImage");
            secondaryButton.BackgroundImageLayout = ImageLayout.Stretch;
            secondaryButton.DialogResult = DialogResult.Cancel;
            secondaryButton.FlatAppearance.BorderSize = 0;
            secondaryButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            secondaryButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            secondaryButton.FlatStyle = FlatStyle.Flat;
            secondaryButton.Font = new Font("Microsoft Sans Serif", 12F);
            secondaryButton.ForeColor = Color.FromArgb(84, 76, 74);
            secondaryButton.ImeMode = ImeMode.NoControl;
            secondaryButton.Location = new Point(179, 3);
            secondaryButton.Name = "secondaryButton";
            secondaryButton.Size = new Size(170, 44);
            secondaryButton.TabIndex = 17;
            secondaryButton.Text = "later";
            secondaryButton.UseVisualStyleBackColor = false;
            secondaryButton.Click += SecondaryButton_click;
            // 
            // tertiaryButton
            // 
            tertiaryButton.BackColor = Color.Transparent;
            tertiaryButton.BackgroundImage = (Image)resources.GetObject("tertiaryButton.BackgroundImage");
            tertiaryButton.BackgroundImageLayout = ImageLayout.Stretch;
            tertiaryButton.DialogResult = DialogResult.Cancel;
            tertiaryButton.FlatAppearance.BorderSize = 0;
            tertiaryButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
            tertiaryButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
            tertiaryButton.FlatStyle = FlatStyle.Flat;
            tertiaryButton.Font = new Font("Microsoft Sans Serif", 12F);
            tertiaryButton.ForeColor = Color.FromArgb(84, 76, 74);
            tertiaryButton.ImeMode = ImeMode.NoControl;
            tertiaryButton.Location = new Point(355, 3);
            tertiaryButton.Name = "tertiaryButton";
            tertiaryButton.Size = new Size(170, 44);
            tertiaryButton.TabIndex = 18;
            tertiaryButton.Text = "skip";
            tertiaryButton.UseVisualStyleBackColor = false;
            tertiaryButton.Click += TertiaryButton_click;
            // 
            // PopupUserControl
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(109, 67, 56);
            Controls.Add(panel1);
            Name = "PopupUserControl";
            Size = new Size(520, 300);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label message;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button tertiaryButton;
        private System.Windows.Forms.Button secondaryButton;
        private System.Windows.Forms.Button primaryButton;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}
