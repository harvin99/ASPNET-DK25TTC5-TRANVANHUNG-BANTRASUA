using System;
using System.Web.Helpers;

namespace WebTraSua.Models
{
    /// <summary>Băm và kiểm tra mật khẩu (PBKDF2 có muối ngẫu nhiên), không lưu mật khẩu dạng thô.</summary>
    public static class MatKhau
    {
        public static string Bam(string matKhau)
        {
            return Crypto.HashPassword(matKhau);
        }

        public static bool KiemTra(string chuoiBam, string matKhau)
        {
            if (String.IsNullOrEmpty(chuoiBam) || String.IsNullOrEmpty(matKhau))
            {
                return false;
            }
            try
            {
                return Crypto.VerifyHashedPassword(chuoiBam, matKhau);
            }
            catch (FormatException)
            {
                // Dữ liệu cũ chưa được băm: không chấp nhận
                return false;
            }
        }
    }
}
