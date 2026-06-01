namespace TagReaderInterface
{
    partial class Form1
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tagTypeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.v4050P4150 = new System.Windows.Forms.ToolStripMenuItem();
            this.h400xH410 = new System.Windows.Forms.ToolStripMenuItem();
            this.comPort_MSI = new System.Windows.Forms.ToolStripMenuItem();
            this.InfoTB = new ReaLTaiizor.Controls.ForeverTextBox();
            this.crownGroupBox1 = new ReaLTaiizor.Controls.CrownGroupBox();
            this.V4050_GB = new ReaLTaiizor.Controls.CrownGroupBox();
            this.foreverLabel2 = new ReaLTaiizor.Controls.ForeverLabel();
            this.foreverLabel1 = new ReaLTaiizor.Controls.ForeverLabel();
            this.End_TB = new System.Windows.Forms.TextBox();
            this.Start_TB = new System.Windows.Forms.TextBox();
            this.V4050GridView = new ReaLTaiizor.Controls.PoisonDataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ResetButton = new ReaLTaiizor.Controls.FoxButton();
            this.AutoReadButton = new ReaLTaiizor.Controls.FoxButton();
            this.WriteButton = new ReaLTaiizor.Controls.FoxButton();
            this.Read_Button = new ReaLTaiizor.Controls.FoxButton();
            this.H400xH410x = new ReaLTaiizor.Controls.CrownGroupBox();
            this.foreverLabel3 = new ReaLTaiizor.Controls.ForeverLabel();
            this.foreverLabel4 = new ReaLTaiizor.Controls.ForeverLabel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.Reset_H400x = new ReaLTaiizor.Controls.FoxButton();
            this.AutoRdButtonH400x = new ReaLTaiizor.Controls.FoxButton();
            this.ReadButtonH400x = new ReaLTaiizor.Controls.FoxButton();
            this.foreverTextBox1 = new ReaLTaiizor.Controls.ForeverTextBox();
            this.SerialNumber = new ReaLTaiizor.Controls.FoxLabel();
            this.menuStrip1.SuspendLayout();
            this.crownGroupBox1.SuspendLayout();
            this.V4050_GB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.V4050GridView)).BeginInit();
            this.H400xH410x.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.tagTypeToolStripMenuItem,
            this.comPort_MSI});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.menuStrip1.Size = new System.Drawing.Size(788, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            // 
            // tagTypeToolStripMenuItem
            // 
            this.tagTypeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.v4050P4150,
            this.h400xH410});
            this.tagTypeToolStripMenuItem.Name = "tagTypeToolStripMenuItem";
            this.tagTypeToolStripMenuItem.Size = new System.Drawing.Size(64, 20);
            this.tagTypeToolStripMenuItem.Text = "Tag Type";
            // 
            // v4050P4150
            // 
            this.v4050P4150.Name = "v4050P4150";
            this.v4050P4150.Size = new System.Drawing.Size(180, 22);
            this.v4050P4150.Text = "V4050 / P4150";
            this.v4050P4150.Click += new System.EventHandler(this.v4050P4150_Click);
            // 
            // h400xH410
            // 
            this.h400xH410.Name = "h400xH410";
            this.h400xH410.Size = new System.Drawing.Size(180, 22);
            this.h400xH410.Text = "H400x / H410x";
            this.h400xH410.Click += new System.EventHandler(this.h400xH410_Click);
            // 
            // comPort_MSI
            // 
            this.comPort_MSI.Name = "comPort_MSI";
            this.comPort_MSI.Size = new System.Drawing.Size(67, 20);
            this.comPort_MSI.Text = "ComPort";
            this.comPort_MSI.Click += new System.EventHandler(this.comPort_MSI_Click);
            // 
            // InfoTB
            // 
            this.InfoTB.BackColor = System.Drawing.Color.Transparent;
            this.InfoTB.BaseColor = System.Drawing.Color.White;
            this.InfoTB.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(168)))), ((int)(((byte)(109)))));
            this.InfoTB.FocusOnHover = false;
            this.InfoTB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.InfoTB.Location = new System.Drawing.Point(16, 40);
            this.InfoTB.MaxLength = 32767;
            this.InfoTB.Multiline = true;
            this.InfoTB.Name = "InfoTB";
            this.InfoTB.ReadOnly = false;
            this.InfoTB.Size = new System.Drawing.Size(273, 552);
            this.InfoTB.TabIndex = 3;
            this.InfoTB.Text = "InfoTB";
            this.InfoTB.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.InfoTB.UseSystemPasswordChar = false;
            // 
            // crownGroupBox1
            // 
            this.crownGroupBox1.BackColor = System.Drawing.Color.YellowGreen;
            this.crownGroupBox1.BorderColor = System.Drawing.SystemColors.Highlight;
            this.crownGroupBox1.Controls.Add(this.InfoTB);
            this.crownGroupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.crownGroupBox1.ForeColor = System.Drawing.SystemColors.Info;
            this.crownGroupBox1.Location = new System.Drawing.Point(12, 27);
            this.crownGroupBox1.Name = "crownGroupBox1";
            this.crownGroupBox1.Size = new System.Drawing.Size(311, 654);
            this.crownGroupBox1.TabIndex = 4;
            this.crownGroupBox1.TabStop = false;
            this.crownGroupBox1.Text = "Info Window";
            // 
            // V4050_GB
            // 
            this.V4050_GB.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.V4050_GB.BorderColor = System.Drawing.SystemColors.Highlight;
            this.V4050_GB.Controls.Add(this.foreverLabel2);
            this.V4050_GB.Controls.Add(this.foreverLabel1);
            this.V4050_GB.Controls.Add(this.End_TB);
            this.V4050_GB.Controls.Add(this.Start_TB);
            this.V4050_GB.Controls.Add(this.V4050GridView);
            this.V4050_GB.Controls.Add(this.ResetButton);
            this.V4050_GB.Controls.Add(this.AutoReadButton);
            this.V4050_GB.Controls.Add(this.WriteButton);
            this.V4050_GB.Controls.Add(this.Read_Button);
            this.V4050_GB.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.V4050_GB.ForeColor = System.Drawing.SystemColors.Info;
            this.V4050_GB.Location = new System.Drawing.Point(329, 27);
            this.V4050_GB.Name = "V4050_GB";
            this.V4050_GB.Size = new System.Drawing.Size(446, 654);
            this.V4050_GB.TabIndex = 5;
            this.V4050_GB.TabStop = false;
            this.V4050_GB.Text = "V4050_GB";
            // 
            // foreverLabel2
            // 
            this.foreverLabel2.AutoSize = true;
            this.foreverLabel2.BackColor = System.Drawing.Color.Transparent;
            this.foreverLabel2.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.foreverLabel2.ForeColor = System.Drawing.Color.LightGray;
            this.foreverLabel2.Location = new System.Drawing.Point(275, 596);
            this.foreverLabel2.Name = "foreverLabel2";
            this.foreverLabel2.Size = new System.Drawing.Size(19, 13);
            this.foreverLabel2.TabIndex = 8;
            this.foreverLabel2.Text = "To";
            // 
            // foreverLabel1
            // 
            this.foreverLabel1.AutoSize = true;
            this.foreverLabel1.BackColor = System.Drawing.Color.Transparent;
            this.foreverLabel1.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.foreverLabel1.ForeColor = System.Drawing.Color.LightGray;
            this.foreverLabel1.Location = new System.Drawing.Point(231, 562);
            this.foreverLabel1.Name = "foreverLabel1";
            this.foreverLabel1.Size = new System.Drawing.Size(64, 13);
            this.foreverLabel1.TabIndex = 7;
            this.foreverLabel1.Text = "Write From";
            // 
            // End_TB
            // 
            this.End_TB.Location = new System.Drawing.Point(313, 586);
            this.End_TB.Name = "End_TB";
            this.End_TB.Size = new System.Drawing.Size(83, 30);
            this.End_TB.TabIndex = 6;
            // 
            // Start_TB
            // 
            this.Start_TB.Location = new System.Drawing.Point(313, 550);
            this.Start_TB.Name = "Start_TB";
            this.Start_TB.Size = new System.Drawing.Size(83, 30);
            this.Start_TB.TabIndex = 5;
            // 
            // V4050GridView
            // 
            this.V4050GridView.AllowUserToResizeRows = false;
            this.V4050GridView.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.V4050GridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.V4050GridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.V4050GridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.V4050GridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.V4050GridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.V4050GridView.ColumnHeadersVisible = false;
            this.V4050GridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.V4050GridView.DefaultCellStyle = dataGridViewCellStyle2;
            this.V4050GridView.EnableHeadersVisualStyles = false;
            this.V4050GridView.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.V4050GridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.V4050GridView.Location = new System.Drawing.Point(36, 81);
            this.V4050GridView.Name = "V4050GridView";
            this.V4050GridView.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(174)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(198)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.V4050GridView.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.V4050GridView.RowHeadersVisible = false;
            this.V4050GridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.V4050GridView.RowTemplate.Height = 25;
            this.V4050GridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.V4050GridView.Size = new System.Drawing.Size(297, 445);
            this.V4050GridView.TabIndex = 4;
            this.V4050GridView.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.V4050GridView_ECS);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Column1";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Column2";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Column3";
            this.Column3.Name = "Column3";
            // 
            // ResetButton
            // 
            this.ResetButton.BackColor = System.Drawing.Color.Transparent;
            this.ResetButton.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.ResetButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(193)))), ((int)(((byte)(193)))));
            this.ResetButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ResetButton.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.ResetButton.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.ResetButton.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.ResetButton.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.ResetButton.EnabledCalc = true;
            this.ResetButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ResetButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(78)))), ((int)(((byte)(90)))));
            this.ResetButton.Location = new System.Drawing.Point(313, 42);
            this.ResetButton.Name = "ResetButton";
            this.ResetButton.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.ResetButton.Size = new System.Drawing.Size(93, 33);
            this.ResetButton.TabIndex = 3;
            this.ResetButton.Text = "Reset";
            this.ResetButton.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.ResetButton_Click);
            // 
            // AutoReadButton
            // 
            this.AutoReadButton.BackColor = System.Drawing.Color.Transparent;
            this.AutoReadButton.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.AutoReadButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(193)))), ((int)(((byte)(193)))));
            this.AutoReadButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AutoReadButton.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.AutoReadButton.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.AutoReadButton.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.AutoReadButton.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.AutoReadButton.EnabledCalc = true;
            this.AutoReadButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AutoReadButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(78)))), ((int)(((byte)(90)))));
            this.AutoReadButton.Location = new System.Drawing.Point(115, 42);
            this.AutoReadButton.Name = "AutoReadButton";
            this.AutoReadButton.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.AutoReadButton.Size = new System.Drawing.Size(93, 33);
            this.AutoReadButton.TabIndex = 2;
            this.AutoReadButton.Text = "AutoRd";
            this.AutoReadButton.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.AutoReadButton_Click);
            // 
            // WriteButton
            // 
            this.WriteButton.BackColor = System.Drawing.Color.Transparent;
            this.WriteButton.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.WriteButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(193)))), ((int)(((byte)(193)))));
            this.WriteButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.WriteButton.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.WriteButton.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.WriteButton.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.WriteButton.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.WriteButton.EnabledCalc = true;
            this.WriteButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.WriteButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(78)))), ((int)(((byte)(90)))));
            this.WriteButton.Location = new System.Drawing.Point(214, 42);
            this.WriteButton.Name = "WriteButton";
            this.WriteButton.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.WriteButton.Size = new System.Drawing.Size(93, 33);
            this.WriteButton.TabIndex = 1;
            this.WriteButton.Text = "Write";
            this.WriteButton.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.WriteButton_Click);
            // 
            // Read_Button
            // 
            this.Read_Button.BackColor = System.Drawing.Color.Transparent;
            this.Read_Button.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.Read_Button.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(193)))), ((int)(((byte)(193)))));
            this.Read_Button.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Read_Button.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.Read_Button.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.Read_Button.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.Read_Button.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.Read_Button.EnabledCalc = true;
            this.Read_Button.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Read_Button.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(78)))), ((int)(((byte)(90)))));
            this.Read_Button.Location = new System.Drawing.Point(15, 42);
            this.Read_Button.Name = "Read_Button";
            this.Read_Button.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.Read_Button.Size = new System.Drawing.Size(94, 33);
            this.Read_Button.TabIndex = 0;
            this.Read_Button.Text = "Read";
            this.Read_Button.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.Read_Button_Click);
            // 
            // H400xH410x
            // 
            this.H400xH410x.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.H400xH410x.BorderColor = System.Drawing.SystemColors.Highlight;
            this.H400xH410x.Controls.Add(this.SerialNumber);
            this.H400xH410x.Controls.Add(this.foreverTextBox1);
            this.H400xH410x.Controls.Add(this.foreverLabel3);
            this.H400xH410x.Controls.Add(this.foreverLabel4);
            this.H400xH410x.Controls.Add(this.textBox1);
            this.H400xH410x.Controls.Add(this.textBox2);
            this.H400xH410x.Controls.Add(this.Reset_H400x);
            this.H400xH410x.Controls.Add(this.AutoRdButtonH400x);
            this.H400xH410x.Controls.Add(this.ReadButtonH400x);
            this.H400xH410x.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.H400xH410x.ForeColor = System.Drawing.SystemColors.Info;
            this.H400xH410x.Location = new System.Drawing.Point(329, 179);
            this.H400xH410x.Name = "H400xH410x";
            this.H400xH410x.Size = new System.Drawing.Size(459, 178);
            this.H400xH410x.TabIndex = 9;
            this.H400xH410x.TabStop = false;
            this.H400xH410x.Text = "H400xH410x";
            this.H400xH410x.Visible = false;
            // 
            // foreverLabel3
            // 
            this.foreverLabel3.AutoSize = true;
            this.foreverLabel3.BackColor = System.Drawing.Color.Transparent;
            this.foreverLabel3.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.foreverLabel3.ForeColor = System.Drawing.Color.LightGray;
            this.foreverLabel3.Location = new System.Drawing.Point(275, 596);
            this.foreverLabel3.Name = "foreverLabel3";
            this.foreverLabel3.Size = new System.Drawing.Size(19, 13);
            this.foreverLabel3.TabIndex = 8;
            this.foreverLabel3.Text = "To";
            // 
            // foreverLabel4
            // 
            this.foreverLabel4.AutoSize = true;
            this.foreverLabel4.BackColor = System.Drawing.Color.Transparent;
            this.foreverLabel4.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.foreverLabel4.ForeColor = System.Drawing.Color.LightGray;
            this.foreverLabel4.Location = new System.Drawing.Point(231, 562);
            this.foreverLabel4.Name = "foreverLabel4";
            this.foreverLabel4.Size = new System.Drawing.Size(64, 13);
            this.foreverLabel4.TabIndex = 7;
            this.foreverLabel4.Text = "Write From";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(313, 586);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(83, 30);
            this.textBox1.TabIndex = 6;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(313, 550);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(83, 30);
            this.textBox2.TabIndex = 5;
            // 
            // Reset_H400x
            // 
            this.Reset_H400x.BackColor = System.Drawing.Color.Transparent;
            this.Reset_H400x.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.Reset_H400x.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(193)))), ((int)(((byte)(193)))));
            this.Reset_H400x.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Reset_H400x.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.Reset_H400x.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.Reset_H400x.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.Reset_H400x.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.Reset_H400x.EnabledCalc = true;
            this.Reset_H400x.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Reset_H400x.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(78)))), ((int)(((byte)(90)))));
            this.Reset_H400x.Location = new System.Drawing.Point(253, 42);
            this.Reset_H400x.Name = "Reset_H400x";
            this.Reset_H400x.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.Reset_H400x.Size = new System.Drawing.Size(93, 33);
            this.Reset_H400x.TabIndex = 3;
            this.Reset_H400x.Text = "Reset";
            this.Reset_H400x.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.Reset_H400x_Click);
            // 
            // AutoRdButtonH400x
            // 
            this.AutoRdButtonH400x.BackColor = System.Drawing.Color.Transparent;
            this.AutoRdButtonH400x.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.AutoRdButtonH400x.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(193)))), ((int)(((byte)(193)))));
            this.AutoRdButtonH400x.Cursor = System.Windows.Forms.Cursors.Hand;
            this.AutoRdButtonH400x.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.AutoRdButtonH400x.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.AutoRdButtonH400x.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.AutoRdButtonH400x.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.AutoRdButtonH400x.EnabledCalc = true;
            this.AutoRdButtonH400x.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AutoRdButtonH400x.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(78)))), ((int)(((byte)(90)))));
            this.AutoRdButtonH400x.Location = new System.Drawing.Point(143, 42);
            this.AutoRdButtonH400x.Name = "AutoRdButtonH400x";
            this.AutoRdButtonH400x.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.AutoRdButtonH400x.Size = new System.Drawing.Size(93, 33);
            this.AutoRdButtonH400x.TabIndex = 2;
            this.AutoRdButtonH400x.Text = "AutoRd";
            this.AutoRdButtonH400x.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.AutoRdButtonH400x_Click);
            // 
            // ReadButtonH400x
            // 
            this.ReadButtonH400x.BackColor = System.Drawing.Color.Transparent;
            this.ReadButtonH400x.BaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.ReadButtonH400x.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(193)))), ((int)(((byte)(193)))));
            this.ReadButtonH400x.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ReadButtonH400x.DisabledBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(249)))), ((int)(((byte)(249)))));
            this.ReadButtonH400x.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(209)))), ((int)(((byte)(209)))));
            this.ReadButtonH400x.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(190)))));
            this.ReadButtonH400x.DownColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(232)))), ((int)(((byte)(232)))));
            this.ReadButtonH400x.EnabledCalc = true;
            this.ReadButtonH400x.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ReadButtonH400x.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(78)))), ((int)(((byte)(90)))));
            this.ReadButtonH400x.Location = new System.Drawing.Point(28, 42);
            this.ReadButtonH400x.Name = "ReadButtonH400x";
            this.ReadButtonH400x.OverColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.ReadButtonH400x.Size = new System.Drawing.Size(94, 33);
            this.ReadButtonH400x.TabIndex = 0;
            this.ReadButtonH400x.Text = "Read";
            this.ReadButtonH400x.Click += new ReaLTaiizor.Util.FoxBase.ButtonFoxBase.ClickEventHandler(this.ReadButtonH400x_Click);
            // 
            // foreverTextBox1
            // 
            this.foreverTextBox1.BackColor = System.Drawing.Color.Transparent;
            this.foreverTextBox1.BaseColor = System.Drawing.Color.White;
            this.foreverTextBox1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(168)))), ((int)(((byte)(109)))));
            this.foreverTextBox1.FocusOnHover = false;
            this.foreverTextBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.foreverTextBox1.Location = new System.Drawing.Point(156, 99);
            this.foreverTextBox1.MaxLength = 32767;
            this.foreverTextBox1.Multiline = true;
            this.foreverTextBox1.Name = "foreverTextBox1";
            this.foreverTextBox1.ReadOnly = false;
            this.foreverTextBox1.Size = new System.Drawing.Size(188, 47);
            this.foreverTextBox1.TabIndex = 9;
            this.foreverTextBox1.Text = "foreverTextBox1";
            this.foreverTextBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.foreverTextBox1.UseSystemPasswordChar = false;
            // 
            // SerialNumber
            // 
            this.SerialNumber.BackColor = System.Drawing.Color.Transparent;
            this.SerialNumber.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SerialNumber.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.SerialNumber.Location = new System.Drawing.Point(6, 105);
            this.SerialNumber.Name = "SerialNumber";
            this.SerialNumber.Size = new System.Drawing.Size(144, 31);
            this.SerialNumber.TabIndex = 10;
            this.SerialNumber.Text = "Serial Number :";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(788, 709);
            this.Controls.Add(this.H400xH410x);
            this.Controls.Add(this.V4050_GB);
            this.Controls.Add(this.crownGroupBox1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.crownGroupBox1.ResumeLayout(false);
            this.V4050_GB.ResumeLayout(false);
            this.V4050_GB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.V4050GridView)).EndInit();
            this.H400xH410x.ResumeLayout(false);
            this.H400xH410x.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }


        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tagTypeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem comPort_MSI;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem v4050P4150;
        private System.Windows.Forms.ToolStripMenuItem h400xH410;
        private ReaLTaiizor.Controls.ForeverTextBox InfoTB;
        private ReaLTaiizor.Controls.CrownGroupBox crownGroupBox1;
        private ReaLTaiizor.Controls.CrownGroupBox V4050_GB;
        private ReaLTaiizor.Controls.PoisonDataGridView V4050GridView;
        private ReaLTaiizor.Controls.FoxButton ResetButton;
        private ReaLTaiizor.Controls.FoxButton AutoReadButton;
        private ReaLTaiizor.Controls.FoxButton WriteButton;
        private ReaLTaiizor.Controls.FoxButton Read_Button;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private ReaLTaiizor.Controls.ForeverLabel foreverLabel2;
        private ReaLTaiizor.Controls.ForeverLabel foreverLabel1;
        private System.Windows.Forms.TextBox End_TB;
        private System.Windows.Forms.TextBox Start_TB;
        private ReaLTaiizor.Controls.CrownGroupBox H400xH410x;
        private ReaLTaiizor.Controls.ForeverLabel foreverLabel3;
        private ReaLTaiizor.Controls.ForeverLabel foreverLabel4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private ReaLTaiizor.Controls.FoxButton Reset_H400x;
        private ReaLTaiizor.Controls.FoxButton AutoRdButtonH400x;
        private ReaLTaiizor.Controls.FoxButton ReadButtonH400x;
        private ReaLTaiizor.Controls.FoxLabel SerialNumber;
        private ReaLTaiizor.Controls.ForeverTextBox foreverTextBox1;
    }
}

