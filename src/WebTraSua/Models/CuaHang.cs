using System;
using System.Linq;

namespace WebTraSua.Models
{
    /// <summary>Đọc và cập nhật thông tin cửa hàng (logo, số điện thoại) lưu trong CSDL.</summary>
    public static class CuaHang
    {
        public static string SoDienThoai()
        {
            using (var data = new DataClasses1DataContext())
            {
                return data.CapNhat_SdtCuaHangs.Select(n => n.SdtCuaHang).FirstOrDefault() ?? "";
            }
        }

        public static string Logo()
        {
            using (var data = new DataClasses1DataContext())
            {
                string logo = data.CapNhat_LogoCuaHangs.Select(n => n.LogoCuaHang).FirstOrDefault();
                return String.IsNullOrEmpty(logo) ? "Logo_Webtrasua.PNG" : logo;
            }
        }

        // Hai bảng này không có khoá chính nên LINQ to SQL không cập nhật được, phải dùng câu lệnh có tham số
        public static void CapNhatSoDienThoai(string sdt)
        {
            using (var data = new DataClasses1DataContext())
            {
                if (data.ExecuteCommand("UPDATE dbo.CapNhat_SdtCuaHang SET SdtCuaHang = {0}", sdt) == 0)
                {
                    data.ExecuteCommand("INSERT INTO dbo.CapNhat_SdtCuaHang (SdtCuaHang) VALUES ({0})", sdt);
                }
            }
        }

        public static void CapNhatLogo(string tenTep)
        {
            using (var data = new DataClasses1DataContext())
            {
                if (data.ExecuteCommand("UPDATE dbo.CapNhat_LogoCuaHang SET LogoCuaHang = {0}", tenTep) == 0)
                {
                    data.ExecuteCommand("INSERT INTO dbo.CapNhat_LogoCuaHang (LogoCuaHang) VALUES ({0})", tenTep);
                }
            }
        }
    }
}
