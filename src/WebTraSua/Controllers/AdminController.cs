using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PagedList;
using WebTraSua.Models;

namespace WebTraSua.Controllers
{
    [KiemTraAdmin]
    public class AdminController : Controller
    {
        private const int SoDongMoiTrang = 7;
        private static readonly string[] DuoiAnhChoPhep = { ".jpg", ".jpeg", ".png", ".gif" };
        DataClasses1DataContext data = new DataClasses1DataContext();

        // ==================== Đăng nhập ====================
        [AllowAnonymous]
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string User_Admin, string Pass_Admin)
        {
            Admin ad = data.Admins.SingleOrDefault(n => n.User_Admin == User_Admin);
            if (ad == null || !MatKhau.KiemTra(ad.Pass_Admin, Pass_Admin))
            {
                ViewBag.ThongBao = "* Tên đăng nhập hoặc mật khẩu không đúng";
                return View();
            }
            Session["Admin"] = ad.User_Admin;
            Session["Ten_Admin"] = String.IsNullOrEmpty(ad.HoTen_Admin) ? ad.User_Admin : ad.HoTen_Admin;
            return RedirectToAction("Index");
        }

        public ActionResult DangXuat()
        {
            Session.Remove("Admin");
            Session.Remove("Ten_Admin");
            return RedirectToAction("Login");
        }

        // ==================== Trang tổng quan ====================
        public ActionResult Index()
        {
            ViewBag.SoMon = data.ChiTietSanPhams.Count();
            ViewBag.SoKhach = data.KhachHangs.Count();
            ViewBag.DonChuaGiao = data.DonDatHangs.Count(n => n.TinhTrangGiaoHang != true);
            DateTime dauThang = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            return View(LapThongKe(dauThang, DateTime.Today));
        }

        // ==================== Sản phẩm ====================
        public ActionResult SanPham(string tuKhoa, int? page)
        {
            ViewBag.TuKhoa = tuKhoa;
            IEnumerable<ChiTietSanPham> ds = data.ChiTietSanPhams.OrderBy(n => n.MaSP).ToList();
            if (!String.IsNullOrWhiteSpace(tuKhoa))
            {
                ds = TimKiem.LocSanPham(ds, tuKhoa);
            }
            return View(ds.ToPagedList(SoTrang(page), SoDongMoiTrang));
        }

        [HttpGet]
        public ActionResult ThemMoiSanPham()
        {
            NapDanhMuc(null);
            return View(new ChiTietSanPham());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemMoiSanPham([Bind(Include = "TenSP,NguyenLieu,GiaBan,MoTa,SlTon,MaTheLoai,MaLoai")] ChiTietSanPham sp,
            HttpPostedFileBase fileUpload, HttpPostedFileBase fileUpload_1, HttpPostedFileBase fileUpload_2, HttpPostedFileBase fileUpload_3)
        {
            KiemTraSanPham(sp);
            if (!CoTep(fileUpload))
            {
                ModelState.AddModelError("fileUpload", "Vui lòng chọn ảnh bìa.");
            }
            KiemTraAnh("fileUpload", fileUpload);
            KiemTraAnh("fileUpload_1", fileUpload_1);
            KiemTraAnh("fileUpload_2", fileUpload_2);
            KiemTraAnh("fileUpload_3", fileUpload_3);
            if (!ModelState.IsValid)
            {
                NapDanhMuc(sp);
                return View(sp);
            }
            sp.NgayCapNhat = DateTime.Now;
            sp.AnhBia = LuuAnh(fileUpload, null);
            sp.Anh_1 = LuuAnh(fileUpload_1, null);
            sp.Anh_2 = LuuAnh(fileUpload_2, null);
            sp.Anh_3 = LuuAnh(fileUpload_3, null);
            data.ChiTietSanPhams.InsertOnSubmit(sp);
            data.SubmitChanges();
            TempData["ThongBao"] = "Đã thêm sản phẩm \"" + sp.TenSP + "\".";
            return RedirectToAction("SanPham");
        }

        public ActionResult ChiTietSanPham(int id)
        {
            return XemSanPham(id);
        }

        [HttpGet]
        public ActionResult SuaSanPham(int id)
        {
            ChiTietSanPham sp = data.ChiTietSanPhams.SingleOrDefault(n => n.MaSP == id);
            if (sp == null)
            {
                return HttpNotFound();
            }
            NapDanhMuc(sp);
            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaSanPham(int id, [Bind(Include = "TenSP,NguyenLieu,GiaBan,MoTa,SlTon,MaTheLoai,MaLoai")] ChiTietSanPham moi,
            HttpPostedFileBase fileUpload, HttpPostedFileBase fileUpload_1, HttpPostedFileBase fileUpload_2, HttpPostedFileBase fileUpload_3)
        {
            // Phải lấy đối tượng từ CSDL rồi gán giá trị mới thì SubmitChanges mới ghi nhận thay đổi
            ChiTietSanPham sp = data.ChiTietSanPhams.SingleOrDefault(n => n.MaSP == id);
            if (sp == null)
            {
                return HttpNotFound();
            }
            KiemTraSanPham(moi);
            KiemTraAnh("fileUpload", fileUpload);
            KiemTraAnh("fileUpload_1", fileUpload_1);
            KiemTraAnh("fileUpload_2", fileUpload_2);
            KiemTraAnh("fileUpload_3", fileUpload_3);
            if (!ModelState.IsValid)
            {
                moi.AnhBia = sp.AnhBia;
                moi.Anh_1 = sp.Anh_1;
                moi.Anh_2 = sp.Anh_2;
                moi.Anh_3 = sp.Anh_3;
                NapDanhMuc(moi);
                return View(moi);
            }
            sp.TenSP = moi.TenSP;
            sp.NguyenLieu = moi.NguyenLieu;
            sp.GiaBan = moi.GiaBan;
            sp.MoTa = moi.MoTa;
            sp.SlTon = moi.SlTon;
            sp.TheLoaiSanPham = data.TheLoaiSanPhams.Single(n => n.MaTheLoai == moi.MaTheLoai);
            sp.PhanLoaiSanPham = data.PhanLoaiSanPhams.Single(n => n.MaLoai == moi.MaLoai);
            sp.NgayCapNhat = DateTime.Now;
            // Không chọn ảnh mới thì giữ ảnh hiện tại
            sp.AnhBia = LuuAnh(fileUpload, sp.AnhBia);
            sp.Anh_1 = LuuAnh(fileUpload_1, sp.Anh_1);
            sp.Anh_2 = LuuAnh(fileUpload_2, sp.Anh_2);
            sp.Anh_3 = LuuAnh(fileUpload_3, sp.Anh_3);
            data.SubmitChanges();
            TempData["ThongBao"] = "Đã cập nhật sản phẩm \"" + sp.TenSP + "\".";
            return RedirectToAction("SanPham");
        }

        [HttpGet]
        public ActionResult XoaSanPham(int id)
        {
            return XemSanPham(id);
        }

        [HttpPost, ActionName("XoaSanPham")]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanXoa(int id)
        {
            ChiTietSanPham sp = data.ChiTietSanPhams.SingleOrDefault(n => n.MaSP == id);
            if (sp == null)
            {
                return HttpNotFound();
            }
            // Giữ lại sản phẩm đã bán để không làm mất lịch sử đơn hàng
            if (data.ChiTietDonHangs.Any(n => n.MaSP == id))
            {
                TempData["Loi"] = "Không thể xoá \"" + sp.TenSP + "\" vì đã có trong đơn hàng. Có thể sửa số lượng tồn về 0 để ngừng bán.";
                return RedirectToAction("SanPham");
            }
            string ten = sp.TenSP;
            data.ChiTietSanPhams.DeleteOnSubmit(sp);
            data.SubmitChanges();
            TempData["ThongBao"] = "Đã xoá sản phẩm \"" + ten + "\".";
            return RedirectToAction("SanPham");
        }

        // ==================== Thể loại ====================
        public ActionResult TheLoaiSanPham(int? page)
        {
            return View(data.TheLoaiSanPhams.OrderBy(n => n.MaTheLoai).ToList().ToPagedList(SoTrang(page), SoDongMoiTrang));
        }

        [HttpGet]
        public ActionResult ThemMoiTheLoai()
        {
            return View(new TheLoaiSanPham());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ThemMoiTheLoai([Bind(Include = "TenTheLoai")] TheLoaiSanPham theloai, HttpPostedFileBase fileUpload_logo)
        {
            KiemTraTen("TenTheLoai", theloai.TenTheLoai, "Tên thể loại");
            if (data.TheLoaiSanPhams.Any(n => n.TenTheLoai == theloai.TenTheLoai))
            {
                ModelState.AddModelError("TenTheLoai", "Thể loại này đã có.");
            }
            if (!CoTep(fileUpload_logo))
            {
                ModelState.AddModelError("fileUpload_logo", "Vui lòng chọn logo.");
            }
            KiemTraAnh("fileUpload_logo", fileUpload_logo);
            if (!ModelState.IsValid)
            {
                return View(theloai);
            }
            theloai.Logo = LuuAnh(fileUpload_logo, null);
            data.TheLoaiSanPhams.InsertOnSubmit(theloai);
            data.SubmitChanges();
            TempData["ThongBao"] = "Đã thêm thể loại \"" + theloai.TenTheLoai + "\".";
            return RedirectToAction("TheLoaiSanPham");
        }

        public ActionResult ChiTietTheLoai(int id)
        {
            return XemTheLoai(id);
        }

        [HttpGet]
        public ActionResult SuaTheLoai(int id)
        {
            return XemTheLoai(id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SuaTheLoai(int id, [Bind(Include = "TenTheLoai")] TheLoaiSanPham moi, HttpPostedFileBase fileUpload_logo)
        {
            TheLoaiSanPham theloai = data.TheLoaiSanPhams.SingleOrDefault(n => n.MaTheLoai == id);
            if (theloai == null)
            {
                return HttpNotFound();
            }
            KiemTraTen("TenTheLoai", moi.TenTheLoai, "Tên thể loại");
            if (data.TheLoaiSanPhams.Any(n => n.TenTheLoai == moi.TenTheLoai && n.MaTheLoai != id))
            {
                ModelState.AddModelError("TenTheLoai", "Thể loại này đã có.");
            }
            KiemTraAnh("fileUpload_logo", fileUpload_logo);
            if (!ModelState.IsValid)
            {
                return View(theloai);
            }
            theloai.TenTheLoai = moi.TenTheLoai;
            theloai.Logo = LuuAnh(fileUpload_logo, theloai.Logo);
            data.SubmitChanges();
            TempData["ThongBao"] = "Đã cập nhật thể loại \"" + theloai.TenTheLoai + "\".";
            return RedirectToAction("TheLoaiSanPham");
        }

        [HttpGet]
        public ActionResult XoaTheLoai(int id)
        {
            return XemTheLoai(id);
        }

        [HttpPost, ActionName("XoaTheLoai")]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanXoa_TheLoai(int id)
        {
            TheLoaiSanPham theloai = data.TheLoaiSanPhams.SingleOrDefault(n => n.MaTheLoai == id);
            if (theloai == null)
            {
                return HttpNotFound();
            }
            int soMon = data.ChiTietSanPhams.Count(n => n.MaTheLoai == id);
            if (soMon > 0)
            {
                TempData["Loi"] = "Không thể xoá thể loại \"" + theloai.TenTheLoai + "\" vì đang có " + soMon + " sản phẩm.";
                return RedirectToAction("TheLoaiSanPham");
            }
            string ten = theloai.TenTheLoai;
            data.TheLoaiSanPhams.DeleteOnSubmit(theloai);
            data.SubmitChanges();
            TempData["ThongBao"] = "Đã xoá thể loại \"" + ten + "\".";
            return RedirectToAction("TheLoaiSanPham");
        }

        // ==================== Phân loại (bán chạy, món mới, khuyến mãi...) ====================
        public ActionResult PhanLoaiSanPham()
        {
            return View(data.PhanLoaiSanPhams.OrderBy(n => n.MaLoai).ToList());
        }

        // Thêm mới khi không có id, sửa khi có id
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LuuPhanLoai(int? maLoai, string loai)
        {
            loai = (loai ?? "").Trim();
            if (loai.Length == 0 || loai.Length > 30)
            {
                TempData["Loi"] = "Tên phân loại từ 1 đến 30 ký tự.";
            }
            else if (data.PhanLoaiSanPhams.Any(n => n.Loai == loai && n.MaLoai != (maLoai ?? 0)))
            {
                TempData["Loi"] = "Phân loại \"" + loai + "\" đã có.";
            }
            else
            {
                if (maLoai == null)
                {
                    data.PhanLoaiSanPhams.InsertOnSubmit(new PhanLoaiSanPham { Loai = loai });
                }
                else
                {
                    PhanLoaiSanPham phanloai = data.PhanLoaiSanPhams.SingleOrDefault(n => n.MaLoai == maLoai);
                    if (phanloai == null)
                    {
                        return HttpNotFound();
                    }
                    phanloai.Loai = loai;
                }
                data.SubmitChanges();
                TempData["ThongBao"] = "Đã lưu phân loại \"" + loai + "\".";
            }
            return RedirectToAction("PhanLoaiSanPham");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XoaPhanLoai(int maLoai)
        {
            PhanLoaiSanPham phanloai = data.PhanLoaiSanPhams.SingleOrDefault(n => n.MaLoai == maLoai);
            if (phanloai == null)
            {
                return HttpNotFound();
            }
            int soMon = data.ChiTietSanPhams.Count(n => n.MaLoai == maLoai);
            if (soMon > 0)
            {
                TempData["Loi"] = "Không thể xoá phân loại \"" + phanloai.Loai + "\" vì đang có " + soMon + " sản phẩm.";
            }
            else
            {
                string ten = phanloai.Loai;
                data.PhanLoaiSanPhams.DeleteOnSubmit(phanloai);
                data.SubmitChanges();
                TempData["ThongBao"] = "Đã xoá phân loại \"" + ten + "\".";
            }
            return RedirectToAction("PhanLoaiSanPham");
        }

        // ==================== Đơn đặt hàng ====================
        // trangThai: chuagiao, dagiao, chuathanhtoan, dathanhtoan; tuKhoa: mã đơn, tên hoặc số điện thoại khách
        public ActionResult DonHang(string trangThai, string tuKhoa, int? page)
        {
            IQueryable<DonDatHang> truyvan = data.DonDatHangs;
            switch (trangThai)
            {
                case "chuagiao": truyvan = truyvan.Where(n => n.TinhTrangGiaoHang != true); break;
                case "dagiao": truyvan = truyvan.Where(n => n.TinhTrangGiaoHang == true); break;
                case "chuathanhtoan": truyvan = truyvan.Where(n => n.DaThanhToan != true); break;
                case "dathanhtoan": truyvan = truyvan.Where(n => n.DaThanhToan == true); break;
            }
            IEnumerable<DonDatHang> ds = truyvan.OrderByDescending(n => n.MaDonHang).ToList();
            if (!String.IsNullOrWhiteSpace(tuKhoa))
            {
                ds = ds.Where(n => n.MaDonHang.ToString() == tuKhoa.Trim()
                    || (n.KhachHang != null && TimKiem.Khop(n.KhachHang.HoTen + " " + n.KhachHang.DienThoai_KH, tuKhoa)));
            }
            ViewBag.TrangThai = trangThai;
            ViewBag.TuKhoa = tuKhoa;
            return View(ds.ToPagedList(SoTrang(page), SoDongMoiTrang));
        }

        public ActionResult ChiTietDonHang(int id)
        {
            DonDatHang ddh = data.DonDatHangs.SingleOrDefault(n => n.MaDonHang == id);
            if (ddh == null)
            {
                return HttpNotFound();
            }
            return View(ddh);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatDonHang(int id, bool daThanhToan, bool daGiao, DateTime? ngayGiao)
        {
            DonDatHang ddh = data.DonDatHangs.SingleOrDefault(n => n.MaDonHang == id);
            if (ddh == null)
            {
                return HttpNotFound();
            }
            if (ngayGiao == null || ngayGiao.Value.Date < ddh.NgayDat.GetValueOrDefault().Date)
            {
                TempData["Loi"] = "Ngày giao không được trước ngày đặt.";
            }
            else
            {
                ddh.DaThanhToan = daThanhToan;
                ddh.TinhTrangGiaoHang = daGiao;
                ddh.NgayGiao = ngayGiao.Value.Date;
                data.SubmitChanges();
                TempData["ThongBao"] = "Đã cập nhật đơn hàng số " + id + ".";
            }
            return RedirectToAction("ChiTietDonHang", new { id = id });
        }

        // ==================== Thống kê ====================
        public ActionResult ThongKe(DateTime? tuNgay, DateTime? denNgay)
        {
            DateTime den = (denNgay ?? DateTime.Today).Date;
            DateTime tu = (tuNgay ?? den.AddDays(-29)).Date;
            if (tu > den)
            {
                ViewBag.Loi = "Từ ngày phải trước hoặc bằng đến ngày.";
                tu = den;
            }
            return View(LapThongKe(tu, den));
        }

        private ThongKe LapThongKe(DateTime tu, DateTime den)
        {
            DateTime hetNgay = den.AddDays(1);
            // Mỗi dòng là một món trong đơn hàng thuộc khoảng ngày
            var chitiet = (from ct in data.ChiTietDonHangs
                           join dh in data.DonDatHangs on ct.MaDonHang equals dh.MaDonHang
                           join sp in data.ChiTietSanPhams on ct.MaSP equals sp.MaSP
                           where dh.NgayDat >= tu && dh.NgayDat < hetNgay
                           select new { dh.MaDonHang, dh.NgayDat, dh.DaThanhToan, sp.MaSP, sp.TenSP, ct.SlMua, ct.DonGia })
                          .ToList()
                          .Select(n => new
                          {
                              n.MaDonHang,
                              Ngay = n.NgayDat.Value.Date,
                              DaTra = n.DaThanhToan == true,
                              n.MaSP,
                              n.TenSP,
                              SoLuong = n.SlMua ?? 0,
                              Tien = (n.SlMua ?? 0) * (n.DonGia ?? 0)
                          })
                          .ToList();
            var daTra = chitiet.Where(n => n.DaTra).ToList();
            return new ThongKe
            {
                TuNgay = tu,
                DenNgay = den,
                SoDon = chitiet.Select(n => n.MaDonHang).Distinct().Count(),
                SoDonDaThanhToan = daTra.Select(n => n.MaDonHang).Distinct().Count(),
                DoanhThu = daTra.Sum(n => n.Tien),
                ChuaThu = chitiet.Where(n => !n.DaTra).Sum(n => n.Tien),
                TheoNgay = daTra.GroupBy(n => n.Ngay).OrderBy(g => g.Key)
                    .Select(g => new DongThongKe { Ten = g.Key.ToString("dd'/'MM'/'yyyy"), SoLuong = g.Select(n => n.MaDonHang).Distinct().Count(), DoanhThu = g.Sum(n => n.Tien) })
                    .ToList(),
                TheoMon = daTra.GroupBy(n => new { n.MaSP, n.TenSP })
                    .Select(g => new DongThongKe { Ten = g.Key.TenSP, SoLuong = g.Sum(n => n.SoLuong), DoanhThu = g.Sum(n => n.Tien) })
                    .OrderByDescending(n => n.SoLuong).ThenByDescending(n => n.DoanhThu).Take(10)
                    .ToList(),
                SapHet = data.ChiTietSanPhams.Where(n => n.SlTon == null || n.SlTon <= 10).OrderBy(n => n.SlTon).ToList()
            };
        }

        // ==================== Thông tin cửa hàng ====================
        [HttpGet]
        public ActionResult CuaHang()
        {
            ViewBag.SoDienThoai = Models.CuaHang.SoDienThoai();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CuaHang(string soDienThoai, HttpPostedFileBase fileUpload_logo)
        {
            soDienThoai = (soDienThoai ?? "").Trim();
            if (soDienThoai.Length < 9 || soDienThoai.Length > 13 || !soDienThoai.All(c => c >= '0' && c <= '9'))
            {
                ModelState.AddModelError("soDienThoai", "Số điện thoại gồm 9 đến 13 chữ số.");
            }
            KiemTraAnh("fileUpload_logo", fileUpload_logo);
            if (!ModelState.IsValid)
            {
                ViewBag.SoDienThoai = soDienThoai;
                return View();
            }
            Models.CuaHang.CapNhatSoDienThoai(soDienThoai);
            if (CoTep(fileUpload_logo))
            {
                Models.CuaHang.CapNhatLogo(LuuAnh(fileUpload_logo, null));
            }
            TempData["ThongBao"] = "Đã cập nhật thông tin cửa hàng.";
            return RedirectToAction("CuaHang");
        }

        // ==================== Hàm dùng chung ====================
        private ActionResult XemSanPham(int id)
        {
            ChiTietSanPham sp = data.ChiTietSanPhams.SingleOrDefault(n => n.MaSP == id);
            if (sp == null)
            {
                return HttpNotFound();
            }
            return View(sp);
        }

        private ActionResult XemTheLoai(int id)
        {
            TheLoaiSanPham theloai = data.TheLoaiSanPhams.SingleOrDefault(n => n.MaTheLoai == id);
            if (theloai == null)
            {
                return HttpNotFound();
            }
            return View(theloai);
        }

        // Nạp danh sách thể loại, phân loại cho DropDownList
        private void NapDanhMuc(ChiTietSanPham sp)
        {
            ViewBag.MaLoai = new SelectList(data.PhanLoaiSanPhams.OrderBy(n => n.Loai).ToList(), "MaLoai", "Loai", sp == null ? null : sp.MaLoai);
            ViewBag.MaTheLoai = new SelectList(data.TheLoaiSanPhams.OrderBy(n => n.TenTheLoai).ToList(), "MaTheLoai", "TenTheLoai", sp == null ? null : sp.MaTheLoai);
        }

        private void KiemTraSanPham(ChiTietSanPham sp)
        {
            if (String.IsNullOrWhiteSpace(sp.TenSP) || sp.TenSP.Length > 50)
            {
                ModelState.AddModelError("TenSP", "Tên sản phẩm từ 1 đến 50 ký tự.");
            }
            if (sp.NguyenLieu != null && sp.NguyenLieu.Length > 30)
            {
                ModelState.AddModelError("NguyenLieu", "Nguyên liệu tối đa 30 ký tự.");
            }
            if (sp.GiaBan == null || sp.GiaBan <= 0)
            {
                ModelState.AddModelError("GiaBan", "Giá bán phải lớn hơn 0.");
            }
            if (sp.SlTon == null || sp.SlTon < 0)
            {
                ModelState.AddModelError("SlTon", "Số lượng tồn phải từ 0 trở lên.");
            }
            if (!data.TheLoaiSanPhams.Any(n => n.MaTheLoai == sp.MaTheLoai))
            {
                ModelState.AddModelError("MaTheLoai", "Vui lòng chọn thể loại.");
            }
            if (!data.PhanLoaiSanPhams.Any(n => n.MaLoai == sp.MaLoai))
            {
                ModelState.AddModelError("MaLoai", "Vui lòng chọn phân loại.");
            }
        }

        private void KiemTraTen(string truong, string giaTri, string ten)
        {
            if (String.IsNullOrWhiteSpace(giaTri) || giaTri.Length > 30)
            {
                ModelState.AddModelError(truong, ten + " từ 1 đến 30 ký tự.");
            }
        }

        private static bool CoTep(HttpPostedFileBase tep)
        {
            return tep != null && tep.ContentLength > 0;
        }

        private void KiemTraAnh(string truong, HttpPostedFileBase tep)
        {
            if (CoTep(tep) && !DuoiAnhChoPhep.Contains((Path.GetExtension(tep.FileName) ?? "").ToLowerInvariant()))
            {
                ModelState.AddModelError(truong, "Chỉ nhận ảnh JPG, PNG hoặc GIF.");
            }
        }

        // Lưu ảnh với tên mới không trùng; không có tệp mới thì trả về tên ảnh hiện tại
        private string LuuAnh(HttpPostedFileBase tep, string anhHienTai)
        {
            if (!CoTep(tep))
            {
                return anhHienTai;
            }
            string tenMoi = Guid.NewGuid().ToString("N") + Path.GetExtension(tep.FileName).ToLowerInvariant();
            tep.SaveAs(Path.Combine(Server.MapPath("~/images"), tenMoi));
            return tenMoi;
        }

        private static int SoTrang(int? page)
        {
            return Math.Max(page ?? 1, 1);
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
