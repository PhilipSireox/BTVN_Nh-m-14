namespace BTVN_ASM_4._3_Nhóm_14
{
    partial class Form2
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
            label1 = new Label();
            label2 = new Label();
            txtTongSoTien = new TextBox();
            dgvBangKe = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            btnLuuCapNhat = new Button();
            label3 = new Label();
            txtTongCong = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvBangKe).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Black", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.HotTrack;
            label1.Location = new Point(170, 26);
            label1.Name = "label1";
            label1.Size = new Size(431, 50);
            label1.TabIndex = 2;
            label1.Text = "Bảng kê các loại tiền";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(192, 95);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 3;
            label2.Text = "Tổng số tiền :";
            // 
            // txtTongSoTien
            // 
            txtTongSoTien.Location = new Point(288, 95);
            txtTongSoTien.Name = "txtTongSoTien";
            txtTongSoTien.Size = new Size(276, 23);
            txtTongSoTien.TabIndex = 4;
            txtTongSoTien.Text = "0";
            txtTongSoTien.TextAlign = HorizontalAlignment.Right;
            // 
            // dgvBangKe
            // 
            dgvBangKe.AllowUserToAddRows = false;
            dgvBangKe.AllowUserToDeleteRows = false;
            dgvBangKe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBangKe.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dgvBangKe.Location = new Point(146, 133);
            dgvBangKe.Name = "dgvBangKe";
            dgvBangKe.ReadOnly = true;
            dgvBangKe.RowHeadersVisible = false;
            dgvBangKe.Size = new Size(477, 270);
            dgvBangKe.TabIndex = 5;
            // 
            // Column1
            // 
            Column1.HeaderText = "Mệnh Giá";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Số Tờ";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Column3.HeaderText = "Thành Tiền";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // btnLuuCapNhat
            // 
            btnLuuCapNhat.Location = new Point(146, 415);
            btnLuuCapNhat.Name = "btnLuuCapNhat";
            btnLuuCapNhat.Size = new Size(108, 23);
            btnLuuCapNhat.TabIndex = 6;
            btnLuuCapNhat.Text = "Lưu / Cập nhật";
            btnLuuCapNhat.UseVisualStyleBackColor = true;
            btnLuuCapNhat.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(271, 415);
            label3.Name = "label3";
            label3.Size = new Size(70, 15);
            label3.TabIndex = 7;
            label3.Text = "Tổng cộng :";
            label3.Click += label3_Click;
            // 
            // txtTongCong
            // 
            txtTongCong.Location = new Point(347, 416);
            txtTongCong.Name = "txtTongCong";
            txtTongCong.Size = new Size(276, 23);
            txtTongCong.TabIndex = 8;
            txtTongCong.Text = "0";
            txtTongCong.TextAlign = HorizontalAlignment.Right;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtTongCong);
            Controls.Add(label3);
            Controls.Add(btnLuuCapNhat);
            Controls.Add(dgvBangKe);
            Controls.Add(txtTongSoTien);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)dgvBangKe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtTongSoTien;
        private DataGridView dgvBangKe;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Button btnLuuCapNhat;
        private Label label3;
        private TextBox txtTongCong;
    }
}