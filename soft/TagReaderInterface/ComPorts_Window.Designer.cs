namespace TagReaderInterface
{
    partial class ComPorts_Window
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
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.label2 = new System.Windows.Forms.Label();
            this.OK_Button = new System.Windows.Forms.Button();
            this.Close_Button = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.DataBitsTB = new System.Windows.Forms.TextBox();
            this.ConnectionPrefencesGB = new System.Windows.Forms.GroupBox();
            this.ParityCB = new ReaLTaiizor.Controls.MetroComboBox();
            this.BaudeRateCB = new ReaLTaiizor.Controls.MetroComboBox();
            this.StopBitTB = new System.Windows.Forms.TextBox();
            this.crownGroupBox1 = new ReaLTaiizor.Controls.CrownGroupBox();
            this.foxLabel1 = new ReaLTaiizor.Controls.FoxLabel();
            this.PortCom_CB = new ReaLTaiizor.Controls.MetroComboBox();
            this.ConnectionPrefencesGB.SuspendLayout();
            this.crownGroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // webBrowser1
            // 
            this.webBrowser1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.webBrowser1.Location = new System.Drawing.Point(0, 0);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(800, 450);
            this.webBrowser1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 37);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Baude Rate";
            // 
            // OK_Button
            // 
            this.OK_Button.Location = new System.Drawing.Point(308, 47);
            this.OK_Button.Name = "OK_Button";
            this.OK_Button.Size = new System.Drawing.Size(102, 26);
            this.OK_Button.TabIndex = 7;
            this.OK_Button.Text = "OK";
            this.OK_Button.UseVisualStyleBackColor = true;
            this.OK_Button.Click += new System.EventHandler(this.OK_Button_Click);
            // 
            // Close_Button
            // 
            this.Close_Button.Location = new System.Drawing.Point(308, 89);
            this.Close_Button.Name = "Close_Button";
            this.Close_Button.Size = new System.Drawing.Size(102, 27);
            this.Close_Button.TabIndex = 8;
            this.Close_Button.Text = "Close";
            this.Close_Button.UseVisualStyleBackColor = true;
            this.Close_Button.Click += new System.EventHandler(this.Close_Button_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 75);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Nbr Data Bits:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 115);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Parity:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 160);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Nbr Stop Bits:";
            // 
            // DataBitsTB
            // 
            this.DataBitsTB.Location = new System.Drawing.Point(86, 72);
            this.DataBitsTB.Name = "DataBitsTB";
            this.DataBitsTB.Size = new System.Drawing.Size(135, 20);
            this.DataBitsTB.TabIndex = 6;
            // 
            // ConnectionPrefencesGB
            // 
            this.ConnectionPrefencesGB.Controls.Add(this.ParityCB);
            this.ConnectionPrefencesGB.Controls.Add(this.BaudeRateCB);
            this.ConnectionPrefencesGB.Controls.Add(this.StopBitTB);
            this.ConnectionPrefencesGB.Controls.Add(this.DataBitsTB);
            this.ConnectionPrefencesGB.Controls.Add(this.label2);
            this.ConnectionPrefencesGB.Controls.Add(this.label5);
            this.ConnectionPrefencesGB.Controls.Add(this.label4);
            this.ConnectionPrefencesGB.Controls.Add(this.label3);
            this.ConnectionPrefencesGB.Location = new System.Drawing.Point(23, 89);
            this.ConnectionPrefencesGB.Name = "ConnectionPrefencesGB";
            this.ConnectionPrefencesGB.Size = new System.Drawing.Size(243, 202);
            this.ConnectionPrefencesGB.TabIndex = 6;
            this.ConnectionPrefencesGB.TabStop = false;
            this.ConnectionPrefencesGB.Text = "Connection Preferences";
            // 
            // ParityCB
            // 
            this.ParityCB.AllowDrop = true;
            this.ParityCB.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.ParityCB.AutoCompleteCustomSource.AddRange(new string[] {
            "None"});
            this.ParityCB.BackColor = System.Drawing.Color.Transparent;
            this.ParityCB.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.ParityCB.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.ParityCB.CausesValidation = false;
            this.ParityCB.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.ParityCB.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(155)))), ((int)(((byte)(155)))));
            this.ParityCB.DisabledForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            this.ParityCB.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.ParityCB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ParityCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.ParityCB.FormattingEnabled = true;
            this.ParityCB.IsDerivedStyle = true;
            this.ParityCB.ItemHeight = 20;
            this.ParityCB.Items.AddRange(new object[] {
            "None"});
            this.ParityCB.Location = new System.Drawing.Point(86, 111);
            this.ParityCB.Name = "ParityCB";
            this.ParityCB.SelectedItemBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(177)))), ((int)(((byte)(225)))));
            this.ParityCB.SelectedItemForeColor = System.Drawing.Color.White;
            this.ParityCB.Size = new System.Drawing.Size(135, 26);
            this.ParityCB.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            this.ParityCB.StyleManager = null;
            this.ParityCB.TabIndex = 10;
            this.ParityCB.ThemeAuthor = "Taiizor";
            this.ParityCB.ThemeName = "MetroLight";
            // 
            // BaudeRateCB
            // 
            this.BaudeRateCB.AllowDrop = true;
            this.BaudeRateCB.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.BaudeRateCB.AutoCompleteCustomSource.AddRange(new string[] {
            "1200",
            "4800",
            "9600",
            "19200",
            "38400",
            "115200"});
            this.BaudeRateCB.BackColor = System.Drawing.Color.Transparent;
            this.BaudeRateCB.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.BaudeRateCB.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.BaudeRateCB.CausesValidation = false;
            this.BaudeRateCB.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.BaudeRateCB.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(155)))), ((int)(((byte)(155)))));
            this.BaudeRateCB.DisabledForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            this.BaudeRateCB.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.BaudeRateCB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.BaudeRateCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.BaudeRateCB.FormattingEnabled = true;
            this.BaudeRateCB.IsDerivedStyle = true;
            this.BaudeRateCB.ItemHeight = 20;
            this.BaudeRateCB.Items.AddRange(new object[] {
            "1200",
            "4800",
            "9600",
            "19200",
            "38400",
            "115200"});
            this.BaudeRateCB.Location = new System.Drawing.Point(86, 30);
            this.BaudeRateCB.Name = "BaudeRateCB";
            this.BaudeRateCB.SelectedItemBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(177)))), ((int)(((byte)(225)))));
            this.BaudeRateCB.SelectedItemForeColor = System.Drawing.Color.White;
            this.BaudeRateCB.Size = new System.Drawing.Size(135, 26);
            this.BaudeRateCB.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            this.BaudeRateCB.StyleManager = null;
            this.BaudeRateCB.TabIndex = 10;
            this.BaudeRateCB.ThemeAuthor = "Taiizor";
            this.BaudeRateCB.ThemeName = "MetroLight";
            // 
            // StopBitTB
            // 
            this.StopBitTB.Location = new System.Drawing.Point(86, 153);
            this.StopBitTB.Name = "StopBitTB";
            this.StopBitTB.Size = new System.Drawing.Size(135, 20);
            this.StopBitTB.TabIndex = 8;
            // 
            // crownGroupBox1
            // 
            this.crownGroupBox1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.crownGroupBox1.Controls.Add(this.foxLabel1);
            this.crownGroupBox1.Controls.Add(this.Close_Button);
            this.crownGroupBox1.Controls.Add(this.PortCom_CB);
            this.crownGroupBox1.Controls.Add(this.OK_Button);
            this.crownGroupBox1.Controls.Add(this.ConnectionPrefencesGB);
            this.crownGroupBox1.Location = new System.Drawing.Point(66, 104);
            this.crownGroupBox1.Name = "crownGroupBox1";
            this.crownGroupBox1.Size = new System.Drawing.Size(416, 309);
            this.crownGroupBox1.TabIndex = 9;
            this.crownGroupBox1.TabStop = false;
            this.crownGroupBox1.Text = "crownGroupBox1";
            // 
            // foxLabel1
            // 
            this.foxLabel1.BackColor = System.Drawing.Color.Transparent;
            this.foxLabel1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.foxLabel1.ForeColor = System.Drawing.Color.White;
            this.foxLabel1.Location = new System.Drawing.Point(22, 47);
            this.foxLabel1.Name = "foxLabel1";
            this.foxLabel1.Size = new System.Drawing.Size(59, 29);
            this.foxLabel1.TabIndex = 9;
            this.foxLabel1.Text = "Port Com";
            // 
            // PortCom_CB
            // 
            this.PortCom_CB.AllowDrop = true;
            this.PortCom_CB.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.PortCom_CB.BackColor = System.Drawing.Color.Transparent;
            this.PortCom_CB.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.PortCom_CB.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.PortCom_CB.CausesValidation = false;
            this.PortCom_CB.DisabledBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(204)))), ((int)(((byte)(204)))));
            this.PortCom_CB.DisabledBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(155)))), ((int)(((byte)(155)))));
            this.PortCom_CB.DisabledForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            this.PortCom_CB.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.PortCom_CB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.PortCom_CB.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.PortCom_CB.FormattingEnabled = true;
            this.PortCom_CB.IsDerivedStyle = true;
            this.PortCom_CB.ItemHeight = 20;
            this.PortCom_CB.Location = new System.Drawing.Point(87, 47);
            this.PortCom_CB.Name = "PortCom_CB";
            this.PortCom_CB.SelectedItemBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(177)))), ((int)(((byte)(225)))));
            this.PortCom_CB.SelectedItemForeColor = System.Drawing.Color.White;
            this.PortCom_CB.Size = new System.Drawing.Size(179, 26);
            this.PortCom_CB.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            this.PortCom_CB.StyleManager = null;
            this.PortCom_CB.TabIndex = 5;
            this.PortCom_CB.ThemeAuthor = "Taiizor";
            this.PortCom_CB.ThemeName = "MetroLight";
            this.PortCom_CB.DropDown += new System.EventHandler(this.PortCom_CB_DD);
            // 
            // ComPorts_Window
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.crownGroupBox1);
            this.Controls.Add(this.webBrowser1);
            this.Name = "ComPorts_Window";
            this.Text = "Port_Coms";
            this.ConnectionPrefencesGB.ResumeLayout(false);
            this.ConnectionPrefencesGB.PerformLayout();
            this.crownGroupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }


        #endregion

        private System.Windows.Forms.WebBrowser webBrowser1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button OK_Button;
        private System.Windows.Forms.Button Close_Button;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox DataBitsTB;
        private System.Windows.Forms.GroupBox ConnectionPrefencesGB;
        private System.Windows.Forms.TextBox StopBitTB;
        private ReaLTaiizor.Controls.CrownGroupBox crownGroupBox1;
        private ReaLTaiizor.Controls.MetroComboBox PortCom_CB;
        private ReaLTaiizor.Controls.MetroComboBox ParityCB;
        private ReaLTaiizor.Controls.MetroComboBox BaudeRateCB;
        private ReaLTaiizor.Controls.FoxLabel foxLabel1;
    }
}

