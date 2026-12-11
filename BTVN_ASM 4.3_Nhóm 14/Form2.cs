using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BTVN_ASM_4._3_Nhóm_14
{
    public partial class Form2 : Form
    {
        private readonly CheDoBangKe _cheDo;
        private readonly long _soTienMucTieu;
        private readonly BindingList<MenhGiaTien> _dongBangKe;
        private bool _dangCapNhatLuoi;

        public Dictionary<long, int> SoToChot { get; private set; } = new Dictionary<long, int>();
        public Form2(CheDoBangKe cheDo, long soTienMucTieu, IEnumerable<MenhGiaTien> quyHienTai)
        {
            InitializeComponent();
            _cheDo = cheDo;
            _soTienMucTieu = soTienMucTieu;

            _dongBangKe = new BindingList<MenhGiaTien>(
                quyHienTai.Select(x => new MenhGiaTien
                {
                    MenhGia = x.MenhGia,
                    SoLuongTon = x.SoLuongTon,
                    SoTo = _cheDo == CheDoBangKe.ThongKe ? x.SoLuongTon : 0
                }).ToList()
            );

            CauHinhLuoi();
            ApDungCheDoKhoiTao();
            CapNhatTongCongVaTrangThai();
        }
        private void CauHinhLuoi()
        {
            dgvBangKe.AutoGenerateColumns = false;
            dgvBangKe.AllowUserToAddRows = false;
            dgvBangKe.AllowUserToDeleteRows = false;
            dgvBangKe.MultiSelect = false;
            dgvBangKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBangKe.Columns.Clear();

            dgvBangKe.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMenhGia",
                HeaderText = "Mệnh giá",
                DataPropertyName = nameof(MenhGiaTien.MenhGiaHienThi),
                ReadOnly = true,
                Width = 130
            });

            dgvBangKe.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoTo",
                HeaderText = "Số tờ",
                DataPropertyName = nameof(MenhGiaTien.SoTo),
                ReadOnly = _cheDo != CheDoBangKe.NopTien,
                Width = 90,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N0"
                }
            });

            dgvBangKe.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colThanhTien",
                HeaderText = "Thành Tiền",
                DataPropertyName = nameof(MenhGiaTien.ThanhTien),
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Format = "N0"
                }
            });

            dgvBangKe.DataSource = _dongBangKe;

            dgvBangKe.CellEndEdit += DgvBangKe_CellEndEdit;
            dgvBangKe.CurrentCellDirtyStateChanged += DgvBangKe_CurrentCellDirtyStateChanged;
            btnLuuCapNhat.Click += button1_Click;
        }

        private void ApDungCheDoKhoiTao()
        {
            txtTongSoTien.ReadOnly = true;
            txtTongCong.ReadOnly = true;
            txtTongSoTien.Text = _soTienMucTieu.ToString("N0");

            if (_cheDo == CheDoBangKe.NopTien)
            {
                dgvBangKe.ReadOnly = false;
                dgvBangKe.Columns["colMenhGia"]!.ReadOnly = true;
                dgvBangKe.Columns["colThanhTien"]!.ReadOnly = true;
                dgvBangKe.Columns["colSoTo"]!.ReadOnly = false;
                btnLuuCapNhat.Enabled = false;
            }
            else if (_cheDo == CheDoBangKe.RutTien)
            {
                if (BoGiaiMenhGia.ThuTachTienRut(_dongBangKe, _soTienMucTieu, out var soToRut))
                {
                    foreach (var dong in _dongBangKe)
                    {
                        dong.SoTo = soToRut.TryGetValue(dong.MenhGia, out int sl) ? sl : 0;
                    }
                    dgvBangKe.ReadOnly = true;
                    btnLuuCapNhat.Enabled = true;
                }
                else
                {
                    dgvBangKe.ReadOnly = true;
                    btnLuuCapNhat.Enabled = false;
                }
            }
            else // CheDoBangKe.ThongKe
            {
                dgvBangKe.ReadOnly = true;
                btnLuuCapNhat.Enabled = false;
            }
        }

        private void DgvBangKe_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dgvBangKe.IsCurrentCellDirty)
            {
                dgvBangKe.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void DgvBangKe_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (_dangCapNhatLuoi || e.RowIndex < 0)
                return;

            var dong = _dongBangKe[e.RowIndex];
            if (dong.SoTo < 0)
            {
                dong.SoTo = 0;
            }

            _dangCapNhatLuoi = true;
            _dongBangKe.ResetBindings();
            CapNhatTongCongVaTrangThai();
            _dangCapNhatLuoi = false;
        }

        private void CapNhatTongCongVaTrangThai()
        {
            long tongCong = _dongBangKe.Sum(x => x.ThanhTien);
            txtTongCong.Text = tongCong.ToString("N0");

            if (_cheDo == CheDoBangKe.ThongKe)
            {
                txtTongCong.ForeColor = Color.DarkGreen;
                btnLuuCapNhat.Enabled = false;
                return;
            }

            if (_cheDo == CheDoBangKe.NopTien)
            {
                if (tongCong < _soTienMucTieu)
                {
                    txtTongCong.ForeColor = Color.Green;
                    btnLuuCapNhat.Enabled = false;
                }
                else if (tongCong > _soTienMucTieu)
                {
                    txtTongCong.ForeColor = Color.Red;
                    btnLuuCapNhat.Enabled = false;
                }
                else
                {
                    txtTongCong.ForeColor = Color.Black;
                    btnLuuCapNhat.Enabled = _soTienMucTieu > 0;
                }
            }
            else if (_cheDo == CheDoBangKe.RutTien)
            {
                bool khopSoTien = tongCong == _soTienMucTieu && _soTienMucTieu > 0;
                txtTongCong.ForeColor = khopSoTien ? Color.Black : Color.Red;
                btnLuuCapNhat.Enabled = khopSoTien;
            }
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SoToChot = _dongBangKe.ToDictionary(x => x.MenhGia, x => x.SoTo);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
