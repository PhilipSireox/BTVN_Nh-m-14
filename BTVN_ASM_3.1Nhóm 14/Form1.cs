using System;
using System.Globalization;
using System.Windows.Forms;
namespace BTVN_Nhóm_14
{
    public partial class Form1 : Form
    {
        private const double TaxRate = 0.07;
        private const double DiscountRate = 0.15;
        public Form1()
        {
            InitializeComponent();
            toolTip1.SetToolTip(btnTotalCharges, "Click Here To Calculate");
        }
        private double ParseOrZero(TextBox txt)
        {
            string s = txt.Text.Trim().Replace("$", "");
            if (string.IsNullOrEmpty(s))
                return 0;

            if (double.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out double val) ||
                double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out val))
            {
                return Math.Max(0, val);
            }

            throw new FormatException($"Giá trị \"{txt.Text}\" không hợp lệ.");
        }


        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    double nights = ParseOrZero(txtNights);
                    double dailyCharge = ParseOrZero(txtDailyCharge);

                    double roomService = ParseOrZero(txtRoomService);
                    double internet = ParseOrZero(txtInternet);
                    double telephone = ParseOrZero(txtTelephone);
                    double parking = ParseOrZero(txtParking);
                    double misc = ParseOrZero(txtMisc);

                    double roomCharge = nights * dailyCharge;
                    double additionalCharges = roomService + internet + telephone + parking + misc;

                    // Nếu form có CheckBox giảm giá (ví dụ chkDiscount)
                    if (chkDiscount != null && chkDiscount.Checked)
                    {
                        additionalCharges *= (1 - DiscountRate);
                    }

                    double subtotal = roomCharge + additionalCharges;
                    double tax = Math.Round(subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);
                    double totalCharge = subtotal + tax;

                    txtRoomCharge.Text = roomCharge.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                    txtAdditionalCharges.Text = additionalCharges.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                    txtSubtotal.Text = subtotal.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                    txtTax.Text = tax.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                    txtTotalCharge.Text = totalCharge.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
                }
                catch (FormatException ex)
                {
                    MessageBox.Show(ex.Message + "\nVui lòng nhập số hợp lệ.", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
