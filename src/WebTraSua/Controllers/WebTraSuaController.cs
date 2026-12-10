using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using WebTraSua.Models;
using PagedList;

namespace WebTraSua.Controllers
{
    public class WebTraSuaController : Controller
    {
        // Số sản phẩm trên một trang
        private const int SoMonMoiTrang = 6;
        DataClasses1DataContext data = new DataClasses1DataContext();

        // Trang chủ: toàn bộ thực đơn, món cập nhật gần nhất đứng trước
        public ActionResult Index(int? page)
        {
            var sanpham = data.ChiTietSanPhams.OrderByDescending(a => a.NgayCapNhat).ThenBy(a => a.MaSP);
            return View(sanpham.ToPagedList(SoTrang(page), SoMonMoiTrang));
        }

        public ActionResult PhanLoaiSanPham()
        {
            return PartialView(data.PhanLoaiSanPhams.OrderBy(n => n.MaLoai).ToList());
        }

        public ActionResult TheLoaiSanPham()
        {
            return PartialView(data.TheLoaiSanPhams.OrderBy(n => n.MaTheLoai).ToList());
        }

        public ActionResult SP_TheoPhanLoai(int id, int? page)
        {
            var phanloai = data.PhanLoaiSanPhams.SingleOrDefault(n => n.MaLoai == id);
            if (phanloai == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaNhom = id;
            ViewBag.TenNhom = phanloai.Loai;
            var sanpham = data.ChiTietSanPhams.Where(s => s.MaLoai == id).OrderBy(s => s.MaSP);
            return View(sanpham.ToPagedList(SoTrang(page), SoMonMoiTrang));
        }

        public ActionResult SP_TheoTheLoai(int id, int? page)
        {
            var theloai = data.TheLoaiSanPhams.SingleOrDefault(n => n.MaTheLoai == id);
            if (theloai == null)
            {
                return HttpNotFound();
            }
            ViewBag.MaNhom = id;
            ViewBag.TenNhom = theloai.TenTheLoai;
            var sanpham = data.ChiTietSanPhams.Where(s => s.MaTheLoai == id).OrderBy(s => s.MaSP);
            return View(sanpham.ToPagedList(SoTrang(page), SoMonMoiTrang));
        }

        // Tìm kiếm tương đối theo tên món, nguyên liệu; lọc thêm theo thể loại và khoảng giá
        public ActionResult TimKiem(string tuKhoa, int? maTheLoai, int? giaTu, int? giaDen, int? page)
        {
            IQueryable<ChiTietSanPham> truyvan = data.ChiTietSanPhams;
            if (maTheLoai.HasValue)
            {
                truyvan = truyvan.Where(s => s.MaTheLoai == maTheLoai.Value);
            }
            if (giaTu.HasValue)
            {
                truyvan = truyvan.Where(s => s.GiaBan >= giaTu.Value);
            }
            if (giaDen.HasValue)
            {
                truyvan = truyvan.Where(s => s.GiaBan <= giaDen.Value);
            }
            List<ChiTietSanPham> ketqua = Models.TimKiem.LocSanPham(truyvan.ToList(), tuKhoa).ToList();

            ViewBag.TenNhom = "Kết quả";
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.GiaTu = giaTu;
            ViewBag.GiaDen = giaDen;
            ViewBag.TheLoaiDaChon = maTheLoai;
            ViewBag.DanhSachTheLoai = new SelectList(data.TheLoaiSanPhams.OrderBy(n => n.MaTheLoai).ToList(), "MaTheLoai", "TenTheLoai", maTheLoai);
            return View(ketqua.ToPagedList(SoTrang(page), SoMonMoiTrang));
        }

        public ActionResult ChiTietSanPham(int id)
        {
            var sanpham = data.ChiTietSanPhams.SingleOrDefault(n => n.MaSP == id);
            if (sanpham == null)
            {
                return HttpNotFound();
            }
            return View(sanpham);
        }

        public ActionResult LienHe()
        {
            return View();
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
