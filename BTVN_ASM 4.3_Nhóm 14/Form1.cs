using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
namespace BTVN_ASM_4._3_Nhóm_14
{
    public partial class Form1 : Form
    {
        private readonly List<MenhGiaTien> _quyTienMat = new List<MenhGiaTien>();
        private readonly BindingList<GiaoDich> _danhSachGiaoDich = new BindingList<GiaoDich>();
        private long _soDuHienTai = 0;
        private bool _dangFormatSoTien = false;
        public Form1()
        {
            InitializeComponent();
            KhoiTaoQuyTienMat();
            CauHinhGiaoDienVaLuoi();
            GanSuKien();
            CapNhatSoDu();
        }
        private void KhoiTaoQuyTienMat()
        {
            _quyTienMat.Clear();
            foreach (long mg in BoGiaiMenhGia.CacMenhGia)
            {
                _quyTienMat.Add(new MenhGiaTien
                {
                    MenhGia = mg,
                    SoLuongTon = 0,
                    SoTo = 0
                });
            }
        }

        private void CauHinhGiaoDienVaLuoi()
        {
            if (cboHinhThuc.Items.Count == 0)
            {
                cboHinhThuc.Items.AddRange(new object[] { "Nộp tiền", "Rút tiền" });
            }
            cboHinhThuc.SelectedIndex = 0;

            txtSoDu.ReadOnly = true;
            txtSoTien.TextAlign = HorizontalAlignment.Right;
            txtSoDu.TextAlign = HorizontalAlignment.Right;

            dgvGiaoDich.AutoGenerateColumns = false;
            dgvGiaoDich.AllowUserToAddRows = false;
            dgvGiaoDich.AllowUserToDeleteRows = false;
            dgvGiaoDich.ReadOnly = true;
            dgvGiaoDich.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGiaoDich.Columns.Clear();

            dgvGiaoDich.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "STT",
                DataPropertyName = nameof(GiaoDich.STT),
                Width = 55
            });
            dgvGiaoDich.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Mã GD",
                DataPropertyName = nameof(GiaoDich.MaGD),
                Width = 100
            });
            dgvGiaoDich.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Hình thức",
                DataPropertyName = nameof(GiaoDich.HinhThuc),
                Width = 95
            });
            dgvGiaoDich.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Số tiền",
                DataPropertyName = nameof(GiaoDich.SoTien),
                Width = 115,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N0"
                }
            });
            dgvGiaoDich.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Ghi chú",
                DataPropertyName = nameof(GiaoDich.GhiChu),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvGiaoDich.DataSource = _danhSachGiaoDich;
        }

        private void GanSuKien()
        {
            btnThem.Click += button1_Click;
            txtSoTien.Leave += TxtSoTien_Leave;
            txtSoTien.TextChanged += TxtSoTien_TextChanged;
            mnuBangKeTien.Click += MnuBangKeTien_Click;
        }

        private bool ThuDocSoTien(out long soTien)
        {
            soTien = 0;
            string raw = txtSoTien.Text.Trim()
                .Replace(",", "")
                .Replace(".", "")
                .Replace("VND", "", StringComparison.OrdinalIgnoreCase)
                .Replace("đ", "", StringComparison.OrdinalIgnoreCase)
                .Trim();

            if (string.IsNullOrEmpty(raw))
                return false;

            return long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out soTien);
        }

        private void TxtSoTien_TextChanged(object? sender, EventArgs e)
        {
            if (_dangFormatSoTien)
                return;

            if (ThuDocSoTien(out long val) && val > 0)
            {
                _dangFormatSoTien = true;
                int viTriConTro = txtSoTien.SelectionStart;
                string formatted = val.ToString("N0");
                txtSoTien.Text = formatted;
                txtSoTien.SelectionStart = Math.Min(formatted.Length, Math.Max(0, viTriConTro + (formatted.Length - txtSoTien.Text.Length)));
                _dangFormatSoTien = false;
            }
        }

        private void TxtSoTien_Leave(object? sender, EventArgs e)
        {
            if (ThuDocSoTien(out long val) && val > 0)
            {
                _dangFormatSoTien = true;
                txtSoTien.Text = val.ToString("N0");
                _dangFormatSoTien = false;
            }
        }
        private void CapNhatQuyTheoGiaoDich(bool laRutTien, Dictionary<long, int> soToChot)
        {
            foreach (var mgItem in _quyTienMat)
            {
                if (!soToChot.TryGetValue(mgItem.MenhGia, out int soTo))
                    continue;

                if (laRutTien)
                    mgItem.SoLuongTon = Math.Max(0, mgItem.SoLuongTon - soTo);
                else
                    mgItem.SoLuongTon += soTo;
            }
        }

        private void CapNhatSoDu()
        {
            long tongNop = _danhSachGiaoDich
                .Where(x => x.HinhThuc.Equals("Nộp tiền", StringComparison.OrdinalIgnoreCase))
                .Sum(x => x.SoTien);

            long tongRut = _danhSachGiaoDich
                .Where(x => x.HinhThuc.Equals("Rút tiền", StringComparison.OrdinalIgnoreCase))
                .Sum(x => x.SoTien);

            _soDuHienTai = tongNop - tongRut;
            txtSoDu.Text = _soDuHienTai.ToString("N0");
        }

        private void XoaFormNhap()
        {
            txtMaGD.Clear();
            txtSoTien.Clear();
            txtGhiChu.Clear();
            txtMaGD.Focus();
        }

        private void MnuBangKeTien_Click(object? sender, EventArgs e)
        {
            using var dialogThongKe = new Form2(CheDoBangKe.ThongKe, _soDuHienTai, _quyTienMat);
            dialogThongKe.ShowDialog(this);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string maGD = txtMaGD.Text.Trim();
            string hinhThuc = cboHinhThuc.SelectedItem?.ToString() ?? "Nộp tiền";
            string ghiChu = txtGhiChu.Text.Trim();

            if (string.IsNullOrEmpty(maGD))
            {
                MessageBox.Show("MGD không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaGD.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSoTien.Text) || !ThuDocSoTien(out long soTien) || soTien <= 0)
            {
                MessageBox.Show("Số tiền không được để trống và phải lớn hơn 0!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoTien.Focus();
                return;
            }

            if (soTien % 1000 != 0)
            {
                MessageBox.Show("Số tiền phải là bội số của 1,000!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoTien.Focus();
                return;
            }

            bool laRutTien = hinhThuc.Equals("Rút tiền", StringComparison.OrdinalIgnoreCase);

            if (laRutTien)
            {
                if (soTien > _soDuHienTai)
                {
                    MessageBox.Show("Số tiền rút phải nhỏ hơn hoặc bằng số dư hiện tại!", "Không đủ tiền",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoTien.Focus();
                    return;
                }

                if (!BoGiaiMenhGia.ThuTachTienRut(_quyTienMat, soTien, out _))
                {
                    MessageBox.Show("Số lượng tờ tiền và mệnh giá hiện có trong két không đủ để đáp ứng số tiền rút!",
                        "Không đủ mệnh giá", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            CheDoBangKe cheDo = laRutTien ? CheDoBangKe.RutTien : CheDoBangKe.NopTien;
            using var dialog = new Form2(cheDo, soTien, _quyTienMat);

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                CapNhatQuyTheoGiaoDich(laRutTien, dialog.SoToChot);

                _danhSachGiaoDich.Add(new GiaoDich
                {
                    STT = _danhSachGiaoDich.Count + 1,
                    MaGD = maGD,
                    HinhThuc = hinhThuc,
                    SoTien = soTien,
                    GhiChu = ghiChu
                });

                CapNhatSoDu();
                XoaFormNhap();
            }
        }
    }
}
