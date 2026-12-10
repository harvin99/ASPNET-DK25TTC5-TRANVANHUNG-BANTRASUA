using System;
using System.Collections.Generic;

namespace WebTraSua.Models
{
    /// <summary>Số liệu thống kê trong một khoảng ngày. Doanh thu chỉ tính các đơn đã thanh toán.</summary>
    public class ThongKe
    {
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }
        public int SoDon { get; set; }
        public int SoDonDaThanhToan { get; set; }
        public decimal DoanhThu { get; set; }
        public decimal ChuaThu { get; set; }
        public List<DongThongKe> TheoNgay { get; set; }
        public List<DongThongKe> TheoMon { get; set; }
        public List<ChiTietSanPham> SapHet { get; set; }
    }

    public class DongThongKe
    {
        public string Ten { get; set; }
        public int SoLuong { get; set; }
        public decimal DoanhThu { get; set; }
    }
}
