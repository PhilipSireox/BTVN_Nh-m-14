using System;
using System.Collections.Generic;

namespace BTVN_ASM_4._3_Nhóm_14
{
    public enum CheDoBangKe
    {
        NopTien,
        RutTien,
        ThongKe
    }

    public class MenhGiaTien
    {
        public long MenhGia { get; set; }
        public int SoLuongTon { get; set; }
        public int SoTo { get; set; }

        public string MenhGiaHienThi => $"{MenhGia:N0}VND";
        public long ThanhTien => MenhGia * SoTo;
    }

    public class GiaoDich
    {
        public int STT { get; set; }
        public string MaGD { get; set; } = string.Empty;
        public string HinhThuc { get; set; } = string.Empty;
        public long SoTien { get; set; }
        public string GhiChu { get; set; } = string.Empty;
    }

    public static class BoGiaiMenhGia
    {
        public static readonly long[] CacMenhGia =
        {
            500_000, 200_000, 100_000,
            50_000, 20_000, 10_000,
            5_000, 2_000, 1_000
        };
        public static bool ThuTachTienRut(IList<MenhGiaTien> quyHienTai, long soTienCanRut, out Dictionary<long, int> ketQuaSoTo)
        {
            ketQuaSoTo = new Dictionary<long, int>();
            long conLai = soTienCanRut;

            foreach (var item in quyHienTai)
            {
                if (conLai <= 0)
                {
                    ketQuaSoTo[item.MenhGia] = 0;
                    continue;
                }

                long canLay = conLai / item.MenhGia;
                int soToLay = (int)Math.Min(canLay, item.SoLuongTon);
                ketQuaSoTo[item.MenhGia] = soToLay;
                conLai -= soToLay * item.MenhGia;
            }

            return conLai == 0;
        }
    }
}