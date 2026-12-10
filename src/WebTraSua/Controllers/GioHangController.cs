using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Web.Mvc;
using WebTraSua.Models;

namespace WebTraSua.Controllers
{
    public class GioHangController : Controller
    {
        DataClasses1DataContext data = new DataClasses1DataContext();

        // Lấy giỏ hàng trong Session, chưa có thì tạo mới
        private List<GioHang> LayGioHang()
        {
            List<GioHang> listGiohang = Session["Giohang"] as List<GioHang>;
            if (listGiohang == null)
            {
                listGiohang = new List<GioHang>();
                Session["Giohang"] = listGiohang;
            }
            return listGiohang;
        }

        // Số lượng được phép mua: không quá tồn kho và không quá giới hạn mỗi đơn
        private static int SlChoPhep(ChiTietSanPham sp)
        {
            return Math.Min(Math.Max(sp.SlTon ?? 0, 0), Models.GioHang.SlToiDa);
        }

        // Thêm một món vào giỏ rồi quay lại trang đang xem
        public ActionResult ThemGioHang(int iMaSP, string strURL)
        {
            ChiTietSanPham sp = data.ChiTietSanPhams.SingleOrDefault(n => n.MaSP == iMaSP);
            if (sp == null)
            {
                return HttpNotFound();
            }
            List<GioHang> listGiohang = LayGioHang();
            GioHang sanpham = listGiohang.Find(n => n.MaSP == iMaSP);
            int slMoi = (sanpham == null ? 0 : sanpham.iSlMua) + 1;
            if (slMoi > SlChoPhep(sp))
            {
                TempData["Loi"] = SlChoPhep(sp) == 0
                    ? "Món \"" + sp.TenSP + "\" đã hết hàng."
                    : "Chỉ có thể mua tối đa " + SlChoPhep(sp) + " phần \"" + sp.TenSP + "\".";
            }
            else
            {
                if (sanpham == null)
                {
                    listGiohang.Add(new GioHang(sp));
                }
                else
                {
                    sanpham.iSlMua = slMoi;
                }
                TempData["ThongBao"] = "Đã thêm \"" + sp.TenSP + "\" vào giỏ hàng.";
            }
            // Chỉ quay lại địa chỉ trong website, tránh bị chuyển hướng sang trang lạ
            if (Url.IsLocalUrl(strURL))
            {
                return Redirect(strURL);
            }
            return RedirectToAction("GioHang");
        }

        private int TongSoLuong()
        {
            return LayGioHang().Sum(n => n.iSlMua);
        }

        private decimal TongTien()
        {
            return LayGioHang().Sum(n => n.dThanhTien);
        }

        // Trang giỏ hàng
        public ActionResult GioHang()
        {
            List<GioHang> listGiohang = LayGioHang();
            if (listGiohang.Count == 0)
            {
                return RedirectToAction("Index", "WebTraSua");
            }
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return View(listGiohang);
        }

        // Biểu tượng giỏ hàng ở đầu trang
        [ChildActionOnly]
        public ActionResult GioHangPartial()
        {
            ViewBag.TongSoLuong = TongSoLuong();
            return PartialView();
        }

        // Xoá một món khỏi giỏ
        public ActionResult XoaGioHang(int iMaSP)
        {
            LayGioHang().RemoveAll(n => n.MaSP == iMaSP);
            return RedirectToAction("GioHang");
        }

        // Cập nhật số lượng của một món
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatGioHang(int iMaSP, int? txtSlMua)
        {
            GioHang sanpham = LayGioHang().SingleOrDefault(n => n.MaSP == iMaSP);
            ChiTietSanPham sp = data.ChiTietSanPhams.SingleOrDefault(n => n.MaSP == iMaSP);
            if (sanpham != null && sp != null)
            {
                if (txtSlMua == null || txtSlMua < 1 || txtSlMua > SlChoPhep(sp))
                {
                    TempData["Loi"] = "Số lượng \"" + sp.TenSP + "\" phải từ 1 đến " + SlChoPhep(sp) + ".";
                }
                else
                {
                    sanpham.iSlMua = txtSlMua.Value;
                }
            }
            return RedirectToAction("GioHang");
        }

        public ActionResult XoaTatCaGioHang()
        {
            LayGioHang().Clear();
            return RedirectToAction("Index", "WebTraSua");
        }

        // Trang xác nhận thông tin trước khi đặt hàng
        public ActionResult DatHang()
        {
            if (Session["TaiKhoan"] == null)
            {
                return RedirectToAction("DangNhap", "NguoiDung");
            }
            if (LayGioHang().Count == 0)
            {
                return RedirectToAction("Index", "WebTraSua");
            }
            return TrangDatHang();
        }

        private ActionResult TrangDatHang()
        {
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return View("DatHang", LayGioHang());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DatHang(DateTime? NgayGiao)
        {
            KhachHang kh = Session["TaiKhoan"] as KhachHang;
            if (kh == null)
            {
                return RedirectToAction("DangNhap", "NguoiDung");
            }
            List<GioHang> giohang = LayGioHang();
            if (giohang.Count == 0)
            {
                return RedirectToAction("Index", "WebTraSua");
            }
            if (NgayGiao == null || NgayGiao.Value.Date < DateTime.Today)
            {
                ViewBag.Loi = "Ngày giao hàng phải từ hôm nay trở đi.";
                return TrangDatHang();
            }

            DonDatHang ddh = new DonDatHang();
            ddh.MaKH = kh.MaKH;
            ddh.NgayDat = DateTime.Now;
            ddh.NgayGiao = NgayGiao.Value.Date;
            ddh.TinhTrangGiaoHang = false;
            ddh.DaThanhToan = false;
            foreach (var item in giohang)
            {
                ChiTietSanPham sp = data.ChiTietSanPhams.SingleOrDefault(n => n.MaSP == item.MaSP);
                if (sp == null || item.iSlMua > (sp.SlTon ?? 0))
                {
                    ViewBag.Loi = "Món \"" + item.sTenSP + "\" chỉ còn " + (sp == null ? 0 : sp.SlTon ?? 0) + " phần. Vui lòng cập nhật lại giỏ hàng.";
                    return TrangDatHang();
                }
                // Trừ tồn kho và thêm dòng chi tiết vào đơn hàng
                sp.SlTon -= item.iSlMua;
                ddh.ChiTietDonHangs.Add(new ChiTietDonHang
                {
                    MaSP = item.MaSP,
                    SlMua = item.iSlMua,
                    DonGia = item.dGiaBan
                });
            }
            data.DonDatHangs.InsertOnSubmit(ddh);
            try
            {
                // Đơn hàng, chi tiết và tồn kho được lưu trong cùng một giao dịch
                data.SubmitChanges();
            }
            catch (ChangeConflictException)
            {
                ViewBag.Loi = "Tồn kho vừa thay đổi do có khách khác đặt hàng. Vui lòng thử lại.";
                return TrangDatHang();
            }
            Session["Giohang"] = null;
            return RedirectToAction("XacNhanDonHang", new { id = ddh.MaDonHang });
        }

        public ActionResult XacNhanDonHang(int? id)
        {
            ViewBag.MaDonHang = id;
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                data.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
