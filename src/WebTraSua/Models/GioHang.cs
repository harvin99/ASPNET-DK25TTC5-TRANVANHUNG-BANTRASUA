using System;
using System.Linq;

namespace WebTraSua.Models
{
    /// <summary>Một dòng trong giỏ hàng, được lưu trong Session.</summary>
    public class GioHang
    {
        /// <summary>Số lượng tối đa của một món trong mỗi đơn hàng.</summary>
        public const int SlToiDa = 50;

        public int MaSP { set; get; }
        public String sTenSP { set; get; }
        public String sAnhBia { set; get; }
        public decimal dGiaBan { set; get; }
        public int iSlMua { set; get; }
        public decimal dThanhTien
        {
            get { return iSlMua * dGiaBan; }
        }

        // Khởi tạo dòng giỏ hàng từ sản phẩm, số lượng mặc định là 1
        public GioHang(ChiTietSanPham sp)
        {
            MaSP = sp.MaSP;
            sTenSP = sp.TenSP;
            sAnhBia = sp.AnhBia;
            dGiaBan = sp.GiaBan ?? 0;
            iSlMua = 1;
        }
    }
}
