namespace A101.Forms
{
    partial class CEK_SENET_YAZ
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CEK_SENET_YAZ));
            this.rbcek = new System.Windows.Forms.RadioButton();
            this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            this.rbsenet = new System.Windows.Forms.RadioButton();
            this.lblTur = new System.Windows.Forms.Label();
            this.dtpYazma = new System.Windows.Forms.DateTimePicker();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.lblFirma = new System.Windows.Forms.Label();
            this.lblOdeme = new System.Windows.Forms.Label();
            this.dtpOdeme = new System.Windows.Forms.DateTimePicker();
            this.lblyazma = new System.Windows.Forms.Label();
            this.txttutar = new System.Windows.Forms.Label();
            this.tutar = new System.Windows.Forms.TextBox();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.txtacıklama = new System.Windows.Forms.TextBox();
            this.cbFirma = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.temizle = new System.Windows.Forms.Button();
            this.kaydet = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.bntMinimize = new System.Windows.Forms.Button();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.tableLayoutPanel8.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // rbcek
            // 
            this.rbcek.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rbcek.AutoSize = true;
            this.rbcek.Checked = true;
            this.rbcek.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbcek.ForeColor = System.Drawing.Color.Gainsboro;
            this.rbcek.Location = new System.Drawing.Point(33, 20);
            this.rbcek.Name = "rbcek";
            this.rbcek.Size = new System.Drawing.Size(55, 24);
            this.rbcek.TabIndex = 2;
            this.rbcek.TabStop = true;
            this.rbcek.Text = "Çek";
            this.rbcek.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel8
            // 
            this.tableLayoutPanel8.ColumnCount = 2;
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.Controls.Add(this.rbsenet, 1, 0);
            this.tableLayoutPanel8.Controls.Add(this.rbcek, 0, 0);
            this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel8.Location = new System.Drawing.Point(249, 3);
            this.tableLayoutPanel8.Margin = new System.Windows.Forms.Padding(2, 3, 3, 3);
            this.tableLayoutPanel8.Name = "tableLayoutPanel8";
            this.tableLayoutPanel8.RowCount = 1;
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.Size = new System.Drawing.Size(242, 65);
            this.tableLayoutPanel8.TabIndex = 16;
            // 
            // rbsenet
            // 
            this.rbsenet.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.rbsenet.AutoSize = true;
            this.rbsenet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbsenet.ForeColor = System.Drawing.Color.Gainsboro;
            this.rbsenet.Location = new System.Drawing.Point(146, 20);
            this.rbsenet.Name = "rbsenet";
            this.rbsenet.Size = new System.Drawing.Size(70, 24);
            this.rbsenet.TabIndex = 3;
            this.rbsenet.TabStop = true;
            this.rbsenet.Text = "Senet";
            this.rbsenet.UseVisualStyleBackColor = true;
            // 
            // lblTur
            // 
            this.lblTur.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblTur.AutoSize = true;
            this.lblTur.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTur.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblTur.Location = new System.Drawing.Point(207, 26);
            this.lblTur.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(38, 18);
            this.lblTur.TabIndex = 15;
            this.lblTur.Text = "Tür:";
            // 
            // dtpYazma
            // 
            this.dtpYazma.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpYazma.Location = new System.Drawing.Point(250, 309);
            this.dtpYazma.Name = "dtpYazma";
            this.dtpYazma.Size = new System.Drawing.Size(241, 20);
            this.dtpYazma.TabIndex = 13;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(35)))), ((int)(((byte)(76)))));
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel5, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 44);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 83.94584F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.05416F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(498, 517);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 2;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Controls.Add(this.lblFirma, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.lblOdeme, 0, 5);
            this.tableLayoutPanel5.Controls.Add(this.dtpOdeme, 1, 5);
            this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel8, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.lblTur, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.lblyazma, 0, 4);
            this.tableLayoutPanel5.Controls.Add(this.dtpYazma, 1, 4);
            this.tableLayoutPanel5.Controls.Add(this.txttutar, 0, 3);
            this.tableLayoutPanel5.Controls.Add(this.tutar, 1, 3);
            this.tableLayoutPanel5.Controls.Add(this.lblAciklama, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.txtacıklama, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.cbFirma, 1, 2);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(2, 2);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(2);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 6;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 16.66667F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(494, 430);
            this.tableLayoutPanel5.TabIndex = 5;
            this.tableLayoutPanel5.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel5_Paint);
            // 
            // lblFirma
            // 
            this.lblFirma.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblFirma.AutoSize = true;
            this.lblFirma.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirma.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblFirma.Location = new System.Drawing.Point(189, 168);
            this.lblFirma.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFirma.Name = "lblFirma";
            this.lblFirma.Size = new System.Drawing.Size(56, 18);
            this.lblFirma.TabIndex = 20;
            this.lblFirma.Text = "Firma:";
            // 
            // lblOdeme
            // 
            this.lblOdeme.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblOdeme.AutoSize = true;
            this.lblOdeme.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOdeme.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblOdeme.Location = new System.Drawing.Point(131, 383);
            this.lblOdeme.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblOdeme.Name = "lblOdeme";
            this.lblOdeme.Size = new System.Drawing.Size(114, 18);
            this.lblOdeme.TabIndex = 17;
            this.lblOdeme.Text = "Ödeme Tarihi:";
            // 
            // dtpOdeme
            // 
            this.dtpOdeme.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpOdeme.Location = new System.Drawing.Point(250, 382);
            this.dtpOdeme.Name = "dtpOdeme";
            this.dtpOdeme.Size = new System.Drawing.Size(241, 20);
            this.dtpOdeme.TabIndex = 18;
            // 
            // lblyazma
            // 
            this.lblyazma.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblyazma.AutoSize = true;
            this.lblyazma.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblyazma.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblyazma.Location = new System.Drawing.Point(134, 310);
            this.lblyazma.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblyazma.Name = "lblyazma";
            this.lblyazma.Size = new System.Drawing.Size(111, 18);
            this.lblyazma.TabIndex = 2;
            this.lblyazma.Text = "Yazma Tarihi:";
            // 
            // txttutar
            // 
            this.txttutar.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.txttutar.AutoSize = true;
            this.txttutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttutar.ForeColor = System.Drawing.Color.Gainsboro;
            this.txttutar.Location = new System.Drawing.Point(193, 239);
            this.txttutar.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txttutar.Name = "txttutar";
            this.txttutar.Size = new System.Drawing.Size(52, 18);
            this.txttutar.TabIndex = 1;
            this.txttutar.Text = "Tutar:";
            // 
            // tutar
            // 
            this.tutar.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.tutar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tutar.Location = new System.Drawing.Point(251, 236);
            this.tutar.Margin = new System.Windows.Forms.Padding(4, 2, 8, 2);
            this.tutar.Name = "tutar";
            this.tutar.Size = new System.Drawing.Size(235, 24);
            this.tutar.TabIndex = 9;
            // 
            // lblAciklama
            // 
            this.lblAciklama.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAciklama.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblAciklama.Location = new System.Drawing.Point(164, 97);
            this.lblAciklama.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(81, 18);
            this.lblAciklama.TabIndex = 0;
            this.lblAciklama.Text = "Açıklama:";
            // 
            // txtacıklama
            // 
            this.txtacıklama.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.txtacıklama.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtacıklama.Location = new System.Drawing.Point(251, 85);
            this.txtacıklama.Margin = new System.Windows.Forms.Padding(4, 2, 8, 2);
            this.txtacıklama.Multiline = true;
            this.txtacıklama.Name = "txtacıklama";
            this.txtacıklama.Size = new System.Drawing.Size(235, 43);
            this.txtacıklama.TabIndex = 8;
            // 
            // cbFirma
            // 
            this.cbFirma.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cbFirma.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFirma.FormattingEnabled = true;
            this.cbFirma.Location = new System.Drawing.Point(250, 164);
            this.cbFirma.Name = "cbFirma";
            this.cbFirma.Size = new System.Drawing.Size(241, 26);
            this.cbFirma.TabIndex = 19;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.temizle, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.kaydet, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(295, 437);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(200, 77);
            this.tableLayoutPanel2.TabIndex = 4;
            // 
            // temizle
            // 
            this.temizle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.temizle.FlatAppearance.BorderSize = 0;
            this.temizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.temizle.Image = ((System.Drawing.Image)(resources.GetObject("temizle.Image")));
            this.temizle.Location = new System.Drawing.Point(3, 12);
            this.temizle.Name = "temizle";
            this.temizle.Size = new System.Drawing.Size(94, 52);
            this.temizle.TabIndex = 5;
            this.temizle.UseVisualStyleBackColor = true;
            // 
            // kaydet
            // 
            this.kaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.kaydet.FlatAppearance.BorderSize = 0;
            this.kaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.kaydet.Image = ((System.Drawing.Image)(resources.GetObject("kaydet.Image")));
            this.kaydet.Location = new System.Drawing.Point(103, 12);
            this.kaydet.Name = "kaydet";
            this.kaydet.Size = new System.Drawing.Size(94, 52);
            this.kaydet.TabIndex = 4;
            this.kaydet.UseVisualStyleBackColor = true;
            this.kaydet.Click += new System.EventHandler(this.kaydet_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(27)))), ((int)(((byte)(61)))));
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Controls.Add(this.bntMinimize);
            this.panel1.Controls.Add(this.btnMaximize);
            this.panel1.Controls.Add(this.btnClose);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(498, 44);
            this.panel1.TabIndex = 6;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(149, 9);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(212, 26);
            this.lblTitle.TabIndex = 8;
            this.lblTitle.Text = "ÇEK / SENET EKLE";
            // 
            // bntMinimize
            // 
            this.bntMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.bntMinimize.FlatAppearance.BorderSize = 0;
            this.bntMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bntMinimize.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bntMinimize.ForeColor = System.Drawing.Color.White;
            this.bntMinimize.Image = ((System.Drawing.Image)(resources.GetObject("bntMinimize.Image")));
            this.bntMinimize.Location = new System.Drawing.Point(420, 2);
            this.bntMinimize.Margin = new System.Windows.Forms.Padding(2);
            this.bntMinimize.Name = "bntMinimize";
            this.bntMinimize.Size = new System.Drawing.Size(22, 24);
            this.bntMinimize.TabIndex = 7;
            this.bntMinimize.UseVisualStyleBackColor = true;
            // 
            // btnMaximize
            // 
            this.btnMaximize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMaximize.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnMaximize.BackgroundImage")));
            this.btnMaximize.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaximize.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMaximize.ForeColor = System.Drawing.Color.White;
            this.btnMaximize.Location = new System.Drawing.Point(447, 2);
            this.btnMaximize.Margin = new System.Windows.Forms.Padding(2);
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.Size = new System.Drawing.Size(22, 24);
            this.btnMaximize.TabIndex = 6;
            this.btnMaximize.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnClose.BackgroundImage")));
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(474, 2);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(22, 24);
            this.btnClose.TabIndex = 5;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // CEK_SENET_YAZ
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(498, 561);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "CEK_SENET_YAZ";
            this.Text = "CEK_SENET_YAZ";
            this.Load += new System.EventHandler(this.CEK_SENET_YAZ_Load);
            this.tableLayoutPanel8.ResumeLayout(false);
            this.tableLayoutPanel8.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RadioButton rbcek;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel8;
        private System.Windows.Forms.RadioButton rbsenet;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.DateTimePicker dtpYazma;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.Label lblyazma;
        private System.Windows.Forms.Label txttutar;
        private System.Windows.Forms.TextBox tutar;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtacıklama;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button temizle;
        private System.Windows.Forms.Button kaydet;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button bntMinimize;
        private System.Windows.Forms.Button btnMaximize;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblOdeme;
        private System.Windows.Forms.DateTimePicker dtpOdeme;
        private System.Windows.Forms.Label lblFirma;
        private System.Windows.Forms.ComboBox cbFirma;
    }
}