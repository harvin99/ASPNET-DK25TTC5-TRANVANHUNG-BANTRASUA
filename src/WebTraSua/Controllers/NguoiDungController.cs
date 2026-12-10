using System;
using System.Linq;
using System.Web.Mvc;
using WebTraSua.Models;

namespace WebTraSua.Controllers
{
    public class NguoiDungController : Controller
    {
        DataClasses1DataContext data = new DataClasses1DataContext();

        // ---------- Đăng ký ----------
        [HttpGet]
        public ActionResult DangKi()
        {
            return View(new KhachHang());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKi([Bind(Include = "HoTen,TaiKhoan,MatKhau,Email,DiaChi_KH,DienThoai_KH")] KhachHang kh, string NhapLaiMatKhau)
        {
            kh.TaiKhoan = (kh.TaiKhoan ?? "").Trim();
            KiemTraThongTin(kh);
            if (kh.TaiKhoan.Length < 4 || kh.TaiKhoan.Length > 50 || !kh.TaiKhoan.All(c => c < 128 && (Char.IsLetterOrDigit(c) || c == '_' || c == '.')))
            {
                ModelState.AddModelError("TaiKhoan", "Tài khoản từ 4 đến 50 ký tự, chỉ gồm chữ không dấu, số, dấu chấm và gạch dưới.");
            }
            else if (data.KhachHangs.Any(n => n.TaiKhoan == kh.TaiKhoan))
            {
                ModelState.AddModelError("TaiKhoan", "Tài khoản này đã có người sử dụng.");
            }
            KiemTraMatKhauMoi("MatKhau", kh.MatKhau, NhapLaiMatKhau);
            if (!ModelState.IsValid)
            {
                return View(kh);
            }
            kh.MatKhau = Models.MatKhau.Bam(kh.MatKhau);
            data.KhachHangs.InsertOnSubmit(kh);
            data.SubmitChanges();
            TempData["ThongBao"] = "Đăng ký thành công. Mời bạn đăng nhập.";
            return RedirectToAction("DangNhap");
        }

        // ---------- Đăng nhập, đăng xuất ----------
        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(string TaiKhoan, string MatKhau)
        {
            KhachHang kh = data.KhachHangs.SingleOrDefault(n => n.TaiKhoan == TaiKhoan);
            if (kh == null || !Models.MatKhau.KiemTra(kh.MatKhau, MatKhau))
            {
                ViewBag.ThongBao = "Tài Khoản hoặc Mật khẩu không đúng";
                return View();
            }
            LuuDangNhap(kh);
            return RedirectToAction("GioHang", "GioHang");
        }

        public ActionResult DangXuat()
        {
            Session.Remove("TaiKhoan");
            Session.Remove("HoTen");
            Session.Remove("Giohang");
            return RedirectToAction("Index", "WebTraSua");
        }

        // ---------- Tài khoản ----------
        [HttpGet]
        public ActionResult TaiKhoan()
        {
            KhachHang kh = LayKhachHang();
            if (kh == null)
            {
                return RedirectToAction("DangNhap");
            }
            return View(kh);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TaiKhoan([Bind(Include = "HoTen,Email,DiaChi_KH,DienThoai_KH")] KhachHang moi)
        {
            KhachHang kh = LayKhachHang();
            if (kh == null)
            {
                return RedirectToAction("DangNhap");
            }
            KiemTraThongTin(moi);
            if (!ModelState.IsValid)
            {
                moi.TaiKhoan = kh.TaiKhoan;
                return View(moi);
            }
            kh.HoTen = moi.HoTen;
            kh.Email = moi.Email;
            kh.DiaChi_KH = moi.DiaChi_KH;
            kh.DienThoai_KH = moi.DienThoai_KH;
            data.SubmitChanges();
            LuuDangNhap(kh);
            TempData["ThongBao"] = "Đã cập nhật thông tin tài khoản.";
            return RedirectToAction("TaiKhoan");
        }

        [HttpGet]
        public ActionResult DoiMatKhau()
        {
            if (LayKhachHang() == null)
            {
                return RedirectToAction("DangNhap");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoiMatKhau(string MatKhauCu, string MatKhauMoi, string NhapLaiMatKhau)
        {
            KhachHang kh = LayKhachHang();
            if (kh == null)
            {
                return RedirectToAction("DangNhap");
            }
            if (!Models.MatKhau.KiemTra(kh.MatKhau, MatKhauCu))
            {
                ModelState.AddModelError("MatKhauCu", "Mật khẩu hiện tại không đúng.");
            }
            KiemTraMatKhauMoi("MatKhauMoi", MatKhauMoi, NhapLaiMatKhau);
            if (!ModelState.IsValid)
            {
                return View();
            }
            kh.MatKhau = Models.MatKhau.Bam(MatKhauMoi);
            data.SubmitChanges();
            LuuDangNhap(kh);
            TempData["ThongBao"] = "Đã đổi mật khẩu.";
            return RedirectToAction("TaiKhoan");
        }

        // ---------- Theo dõi đơn hàng ----------
        public ActionResult DonHang()
        {
            KhachHang kh = LayKhachHang();
            if (kh == null)
            {
                return RedirectToAction("DangNhap");
            }
            return View(data.DonDatHangs.Where(n => n.MaKH == kh.MaKH).OrderByDescending(n => n.MaDonHang).ToList());
        }

        public ActionResult ChiTietDonHang(int id)
        {
            KhachHang kh = LayKhachHang();
            if (kh == null)
            {
                return RedirectToAction("DangNhap");
            }
            // Khách chỉ xem được đơn hàng của chính mình
            DonDatHang ddh = data.DonDatHangs.SingleOrDefault(n => n.MaDonHang == id && n.MaKH == kh.MaKH);
            if (ddh == null)
            {
                return HttpNotFound();
            }
            return View(ddh);
        }

        // ---------- Hàm dùng chung ----------
        private KhachHang LayKhachHang()
        {
            KhachHang dangNhap = Session["TaiKhoan"] as KhachHang;
            return dangNhap == null ? null : data.KhachHangs.SingleOrDefault(n => n.MaKH == dangNhap.MaKH);
        }

        private void LuuDangNhap(KhachHang kh)
        {
            // Chỉ giữ thông tin cần dùng, không giữ mật khẩu và kết nối CSDL trong Session
            Session["TaiKhoan"] = new KhachHang
            {
                MaKH = kh.MaKH,
                HoTen = kh.HoTen,
                TaiKhoan = kh.TaiKhoan,
                Email = kh.Email,
                DiaChi_KH = kh.DiaChi_KH,
                DienThoai_KH = kh.DienThoai_KH
            };
            Session["HoTen"] = kh.HoTen;
        }

        private void KiemTraThongTin(KhachHang kh)
        {
            KiemTraDoDai("HoTen", kh.HoTen, 50, "Họ tên");
            KiemTraDoDai("Email", kh.Email, 50, "Email");
            KiemTraDoDai("DiaChi_KH", kh.DiaChi_KH, 70, "Địa chỉ");
            if (!String.IsNullOrEmpty(kh.Email) && !kh.Email.Contains("@"))
            {
                ModelState.AddModelError("Email", "Email không hợp lệ.");
            }
            string sdt = kh.DienThoai_KH ?? "";
            if (sdt.Length < 9 || sdt.Length > 13 || !sdt.All(c => c >= '0' && c <= '9'))
            {
                ModelState.AddModelError("DienThoai_KH", "Số điện thoại gồm 9 đến 13 chữ số.");
            }
        }

        private void KiemTraDoDai(string truong, string giaTri, int toiDa, string ten)
        {
            if (String.IsNullOrWhiteSpace(giaTri))
            {
                ModelState.AddModelError(truong, ten + " là bắt buộc.");
            }
            else if (giaTri.Length > toiDa)
            {
                ModelState.AddModelError(truong, ten + " tối đa " + toiDa + " ký tự.");
            }
        }

        private void KiemTraMatKhauMoi(string truong, string matKhau, string nhapLai)
        {
            if (String.IsNullOrEmpty(matKhau) || matKhau.Length < 6)
            {
                ModelState.AddModelError(truong, "Mật khẩu phải có ít nhất 6 ký tự.");
            }
            else if (matKhau != nhapLai)
            {
                ModelState.AddModelError("NhapLaiMatKhau", "Mật khẩu nhập lại không khớp.");
            }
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
