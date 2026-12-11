namespace BTVN_Nhóm_14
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
            components = new System.ComponentModel.Container();
            picHotel = new PictureBox();
            RoomCharges = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtMisc = new TextBox();
            txtParking = new TextBox();
            txtTelephone = new TextBox();
            txtInternet = new TextBox();
            txtRoomService = new TextBox();
            txtDailyCharge = new TextBox();
            txtNights = new TextBox();
            label8 = new Label();
            btnTotalCharges = new Button();
            chkDiscount = new CheckBox();
            groupBox2 = new GroupBox();
            txtTotalCharge = new TextBox();
            txtTax = new TextBox();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            txtSubtotal = new TextBox();
            txtAdditionalCharges = new TextBox();
            txtRoomCharge = new TextBox();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)picHotel).BeginInit();
            RoomCharges.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // picHotel
            // 
            picHotel.Image = Properties.Resources.s_nh_l_tan_sang_tr_ng;
            picHotel.Location = new Point(12, 12);
            picHotel.Name = "picHotel";
            picHotel.Size = new Size(187, 128);
            picHotel.SizeMode = PictureBoxSizeMode.StretchImage;
            picHotel.TabIndex = 0;
            picHotel.TabStop = false;
            // 
            // RoomCharges
            // 
            RoomCharges.Controls.Add(label7);
            RoomCharges.Controls.Add(label6);
            RoomCharges.Controls.Add(label5);
            RoomCharges.Controls.Add(label4);
            RoomCharges.Controls.Add(label3);
            RoomCharges.Controls.Add(label2);
            RoomCharges.Controls.Add(label1);
            RoomCharges.Controls.Add(txtMisc);
            RoomCharges.Controls.Add(txtParking);
            RoomCharges.Controls.Add(txtTelephone);
            RoomCharges.Controls.Add(txtInternet);
            RoomCharges.Controls.Add(txtRoomService);
            RoomCharges.Controls.Add(txtDailyCharge);
            RoomCharges.Controls.Add(txtNights);
            RoomCharges.Location = new Point(227, 12);
            RoomCharges.Name = "RoomCharges";
            RoomCharges.Size = new Size(561, 239);
            RoomCharges.TabIndex = 2;
            RoomCharges.TabStop = false;
            RoomCharges.Text = "Room Charges";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(307, 196);
            label7.Name = "label7";
            label7.Size = new Size(76, 15);
            label7.TabIndex = 13;
            label7.Text = "Misc. Charge";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(307, 167);
            label6.Name = "label6";
            label6.Size = new Size(76, 15);
            label6.TabIndex = 12;
            label6.Text = "Daily Parking";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(307, 138);
            label5.Name = "label5";
            label5.Size = new Size(102, 15);
            label5.TabIndex = 11;
            label5.Text = "Telephone Charge";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(307, 109);
            label4.Name = "label4";
            label4.Size = new Size(89, 15);
            label4.TabIndex = 10;
            label4.Text = "Internet Charge";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(307, 80);
            label3.Name = "label3";
            label3.Size = new Size(120, 15);
            label3.TabIndex = 9;
            label3.Text = "Room Service Charge";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(307, 51);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 8;
            label2.Text = "Daily Charge";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(307, 22);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 7;
            label1.Text = "Number of Nights";
            // 
            // txtMisc
            // 
            txtMisc.Location = new Point(6, 196);
            txtMisc.Name = "txtMisc";
            txtMisc.Size = new Size(295, 23);
            txtMisc.TabIndex = 6;
            txtMisc.TextChanged += textBox7_TextChanged;
            // 
            // txtParking
            // 
            txtParking.Location = new Point(6, 167);
            txtParking.Name = "txtParking";
            txtParking.Size = new Size(295, 23);
            txtParking.TabIndex = 5;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(6, 138);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(295, 23);
            txtTelephone.TabIndex = 4;
            // 
            // txtInternet
            // 
            txtInternet.Location = new Point(6, 109);
            txtInternet.Name = "txtInternet";
            txtInternet.Size = new Size(295, 23);
            txtInternet.TabIndex = 3;
            // 
            // txtRoomService
            // 
            txtRoomService.Location = new Point(6, 80);
            txtRoomService.Name = "txtRoomService";
            txtRoomService.Size = new Size(295, 23);
            txtRoomService.TabIndex = 2;
            // 
            // txtDailyCharge
            // 
            txtDailyCharge.Location = new Point(6, 51);
            txtDailyCharge.Name = "txtDailyCharge";
            txtDailyCharge.Size = new Size(295, 23);
            txtDailyCharge.TabIndex = 1;
            // 
            // txtNights
            // 
            txtNights.Location = new Point(6, 22);
            txtNights.Name = "txtNights";
            txtNights.Size = new Size(295, 23);
            txtNights.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Arial Narrow", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(34, 150);
            label8.Name = "label8";
            label8.Size = new Size(133, 23);
            label8.TabIndex = 14;
            label8.Text = "HOTEL GRANDE";
            // 
            // btnTotalCharges
            // 
            btnTotalCharges.Location = new Point(46, 183);
            btnTotalCharges.Name = "btnTotalCharges";
            btnTotalCharges.Size = new Size(107, 23);
            btnTotalCharges.TabIndex = 15;
            btnTotalCharges.Text = "Total Charges";
            toolTip1.SetToolTip(btnTotalCharges, "Click Here To Calculate");
            btnTotalCharges.UseVisualStyleBackColor = true;
            btnTotalCharges.Click += button1_Click;
            // 
            // chkDiscount
            // 
            chkDiscount.AutoSize = true;
            chkDiscount.Location = new Point(46, 212);
            chkDiscount.Name = "chkDiscount";
            chkDiscount.Size = new Size(98, 19);
            chkDiscount.TabIndex = 16;
            chkDiscount.Text = "15% Discount";
            chkDiscount.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtTotalCharge);
            groupBox2.Controls.Add(txtTax);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(txtSubtotal);
            groupBox2.Controls.Add(txtAdditionalCharges);
            groupBox2.Controls.Add(txtRoomCharge);
            groupBox2.Location = new Point(12, 269);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(776, 169);
            groupBox2.TabIndex = 17;
            groupBox2.TabStop = false;
            groupBox2.Text = "Total Room Charges";
            // 
            // txtTotalCharge
            // 
            txtTotalCharge.ForeColor = SystemColors.Desktop;
            txtTotalCharge.Location = new Point(412, 118);
            txtTotalCharge.Name = "txtTotalCharge";
            txtTotalCharge.Size = new Size(135, 23);
            txtTotalCharge.TabIndex = 24;
            // 
            // txtTax
            // 
            txtTax.Location = new Point(412, 52);
            txtTax.Name = "txtTax";
            txtTax.Size = new Size(135, 23);
            txtTax.TabIndex = 23;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.Desktop;
            label13.Location = new Point(426, 88);
            label13.Name = "label13";
            label13.Size = new Size(112, 17);
            label13.TabIndex = 22;
            label13.Text = "TOTAL CHARGE";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(440, 29);
            label12.Name = "label12";
            label12.Size = new Size(76, 17);
            label12.TabIndex = 21;
            label12.Text = "7.00% Tax";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(170, 121);
            label11.Name = "label11";
            label11.Size = new Size(51, 15);
            label11.TabIndex = 20;
            label11.Text = "Subtotal";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(170, 73);
            label10.Name = "label10";
            label10.Size = new Size(108, 15);
            label10.TabIndex = 19;
            label10.Text = "Additional Charges";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(170, 31);
            label9.Name = "label9";
            label9.Size = new Size(80, 15);
            label9.TabIndex = 18;
            label9.Text = "Room Charge";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(6, 121);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.Size = new Size(135, 23);
            txtSubtotal.TabIndex = 8;
            // 
            // txtAdditionalCharges
            // 
            txtAdditionalCharges.Location = new Point(6, 73);
            txtAdditionalCharges.Name = "txtAdditionalCharges";
            txtAdditionalCharges.Size = new Size(135, 23);
            txtAdditionalCharges.TabIndex = 7;
            // 
            // txtRoomCharge
            // 
            txtRoomCharge.Location = new Point(6, 31);
            txtRoomCharge.Name = "txtRoomCharge";
            txtRoomCharge.Size = new Size(135, 23);
            txtRoomCharge.TabIndex = 6;
            // 
            // toolTip1
            // 
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.ToolTipTitle = "Click Here To Calculate";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox2);
            Controls.Add(chkDiscount);
            Controls.Add(btnTotalCharges);
            Controls.Add(label8);
            Controls.Add(RoomCharges);
            Controls.Add(picHotel);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picHotel).EndInit();
            RoomCharges.ResumeLayout(false);
            RoomCharges.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picHotel;
        private GroupBox RoomCharges;
        private TextBox txtMisc;
        private TextBox txtParking;
        private TextBox txtTelephone;
        private TextBox txtInternet;
        private TextBox txtRoomService;
        private TextBox txtDailyCharge;
        private TextBox txtNights;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label8;
        private Button btnTotalCharges;
        private CheckBox chkDiscount;
        private GroupBox groupBox2;
        private TextBox txtTotalCharge;
        private TextBox txtTax;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private TextBox txtSubtotal;
        private TextBox txtAdditionalCharges;
        private TextBox txtRoomCharge;
        private ToolTip toolTip1;
        private Label Room;
    }
}
