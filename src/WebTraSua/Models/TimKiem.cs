using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace WebTraSua.Models
{
    /// <summary>Tìm kiếm tương đối: không phân biệt hoa thường, có dấu hay không dấu, không cần đúng thứ tự từ.</summary>
    public static class TimKiem
    {
        /// <summary>"Trà Đào" -> "tra dao"</summary>
        public static string BoDau(string chuoi)
        {
            if (String.IsNullOrWhiteSpace(chuoi))
            {
                return "";
            }
            var ketQua = new StringBuilder();
            foreach (char c in chuoi.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    ketQua.Append(c == 'đ' ? 'd' : c);
                }
            }
            return ketQua.ToString().Normalize(NormalizationForm.FormC);
        }

        /// <summary>Đúng khi mọi từ trong từ khoá đều xuất hiện trong nội dung.</summary>
        public static bool Khop(string noiDung, string tuKhoa)
        {
            string nguon = BoDau(noiDung);
            string[] cacTu = BoDau(tuKhoa).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return cacTu.All(tu => nguon.Contains(tu));
        }

        /// <summary>Lọc sản phẩm theo tên hoặc nguyên liệu; món khớp ngay ở tên được xếp trước.</summary>
        public static IEnumerable<ChiTietSanPham> LocSanPham(IEnumerable<ChiTietSanPham> ds, string tuKhoa)
        {
            return ds.Where(sp => Khop(sp.TenSP + " " + sp.NguyenLieu, tuKhoa))
                     .OrderByDescending(sp => Khop(sp.TenSP, tuKhoa))
                     .ThenBy(sp => sp.TenSP);
        }
    }
}
