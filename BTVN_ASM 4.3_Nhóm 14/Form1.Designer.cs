namespace BTVN_ASM_4._3_Nhóm_14
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            thốngKêToolStripMenuItem = new ToolStripMenuItem();
            mnuBangKeTien = new ToolStripMenuItem();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cboHinhThuc = new ComboBox();
            txtMaGD = new TextBox();
            txtSoTien = new TextBox();
            txtGhiChu = new TextBox();
            btnThem = new Button();
            dgvGiaoDich = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            label6 = new Label();
            txtSoDu = new TextBox();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { thốngKêToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // thốngKêToolStripMenuItem
            // 
            thốngKêToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuBangKeTien });
            thốngKêToolStripMenuItem.Name = "thốngKêToolStripMenuItem";
            thốngKêToolStripMenuItem.Size = new Size(68, 20);
            thốngKêToolStripMenuItem.Text = "Thống kê";
            // 
            // mnuBangKeTien
            // 
            mnuBangKeTien.Name = "mnuBangKeTien";
            mnuBangKeTien.ShortcutKeys = Keys.F1;
            mnuBangKeTien.Size = new Size(201, 22);
            mnuBangKeTien.Text = "Bảng kê các loại tiền";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Black", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(141, 36);
            label1.Name = "label1";
            label1.Size = new Size(543, 50);
            label1.TabIndex = 1;
            label1.Text = "Quản lý dòng tiền giao dịch";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 114);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 2;
            label2.Text = "Hình thức :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 152);
            label3.Name = "label3";
            label3.Size = new Size(40, 15);
            label3.TabIndex = 3;
            label3.Text = "MGD :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 192);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 4;
            label4.Text = "Số tiền :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 232);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 5;
            label5.Text = "Ghi Chú :";
            // 
            // cboHinhThuc
            // 
            cboHinhThuc.FormattingEnabled = true;
            cboHinhThuc.Items.AddRange(new object[] { "Nộp tiền", "Rút tiền" });
            cboHinhThuc.Location = new Point(84, 114);
            cboHinhThuc.Name = "cboHinhThuc";
            cboHinhThuc.Size = new Size(195, 23);
            cboHinhThuc.TabIndex = 6;
            // 
            // txtMaGD
            // 
            txtMaGD.Location = new Point(84, 152);
            txtMaGD.Name = "txtMaGD";
            txtMaGD.Size = new Size(194, 23);
            txtMaGD.TabIndex = 7;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(83, 192);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(195, 23);
            txtSoTien.TabIndex = 8;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(80, 232);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(198, 142);
            txtGhiChu.TabIndex = 9;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(80, 390);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 23);
            btnThem.TabIndex = 10;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += button1_Click;
            // 
            // dgvGiaoDich
            // 
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.AllowUserToDeleteRows = false;
            dgvGiaoDich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGiaoDich.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dgvGiaoDich.Location = new Point(306, 114);
            dgvGiaoDich.Name = "dgvGiaoDich";
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.RowHeadersVisible = false;
            dgvGiaoDich.Size = new Size(482, 260);
            dgvGiaoDich.TabIndex = 11;
            // 
            // Column1
            // 
            Column1.HeaderText = "STT";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Mã GD";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.HeaderText = "Số tiền";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(635, 390);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 12;
            label6.Text = "Số dư :";
            // 
            // txtSoDu
            // 
            txtSoDu.Location = new Point(679, 390);
            txtSoDu.Name = "txtSoDu";
            txtSoDu.Size = new Size(109, 23);
            txtSoDu.TabIndex = 13;
            txtSoDu.Text = "0";
            txtSoDu.TextAlign = HorizontalAlignment.Right;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtSoDu);
            Controls.Add(label6);
            Controls.Add(dgvGiaoDich);
            Controls.Add(btnThem);
            Controls.Add(txtGhiChu);
            Controls.Add(txtSoTien);
            Controls.Add(txtMaGD);
            Controls.Add(cboHinhThuc);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGiaoDich).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem thốngKêToolStripMenuItem;
        private ToolStripMenuItem mnuBangKeTien;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cboHinhThuc;
        private TextBox txtMaGD;
        private TextBox txtSoTien;
        private TextBox txtGhiChu;
        private Button btnThem;
        private DataGridView dgvGiaoDich;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Label label6;
        private TextBox txtSoDu;
    }
}
