# Website Bán Trà Sữa - Trần Văn Hưng

Website thương mại điện tử bán trà sữa trực tuyến, built với **ASP.NET MVC 5 (C#)**, LINQ to SQL và SQL Server.

---

## Máy cần cài gì

- **Visual Studio 2019 trở lên** (kèm workload ASP.NET and web development, .NET Framework 4.8) - Tải tại: https://visualstudio.microsoft.com/downloads/
- **SQL Server Express** - Giữ tên instance mặc định `SQLEXPRESS` - Tải tại: https://www.microsoft.com/sql-server/sql-server-downloads
- **SSMS** (SQL Server Management Studio) - Để mở và chạy file SQL khi cần

Trên **Mac** chỉ cần **Docker Desktop** - Tải tại: https://www.docker.com/products/docker-desktop/

---

## Cách chạy (Click chạy ngay)

Trong thư mục dự án, có 3 file script:

| File | Dùng khi |
|------|----------|
| `Chay-Du-An.bat` | Windows, máy đã từng chạy, có database rồi |
| `Chay-Day-Du-Chu.bat` | Windows, máy mới, lần đầu chạy |
| `Chay-Tren-Mac.command` | Mac, cả lần đầu và những lần sau |

Nhấn đúp vào file phù hợp → xong.

### Chi tiết khi chạy trên Windows
1. Cài đủ phần mềm ở mục trên, rồi clone dự án:
   ```bash
   git clone https://github.com/harvin99/ASPNET-DK25TTC5-TRANVANHUNG-BANTRASUA.git
   ```
2. **Lần đầu:** nhấn đúp `Chay-Day-Du-Chu.bat` (cần có mạng). Script tạo CSDL, tải gói NuGet, build, rồi mở http://localhost:64335.
3. **Những lần sau:** nhấn đúp `Chay-Du-An.bat`, dữ liệu được giữ nguyên.
4. **Tắt website:** đóng cửa sổ "IIS Express - Web Tra Sua".

> ⚠️ Mỗi lần chạy `Chay-Day-Du-Chu.bat`, CSDL `QuanLiTraSua` bị **xoá và tạo lại**, mất các dữ liệu đã nhập.

Hai file `.bat` dùng SQL Server `.\SQLEXPRESS`. Nếu máy dùng instance khác hoặc script báo lỗi, làm theo mục "Cách chạy bằng tay" bên dưới.

### Chi tiết khi chạy trên Mac
```bash
git clone https://github.com/harvin99/ASPNET-DK25TTC5-TRANVANHUNG-BANTRASUA.git
cd ASPNET-DK25TTC5-TRANVANHUNG-BANTRASUA
./Chay-Tren-Mac.command      # hoặc nhấn đúp file này trong Finder
```
- Script tự mở Docker, build website (Mono), tạo CSDL (SQL Server 2022) rồi mở http://localhost:64335. Không cần sửa `Web.config`.
- Lần đầu cần mạng và khoảng 5 GB trống; những lần sau dùng lại bản đã tải, dữ liệu được giữ nguyên.
- Tạo lại CSDL từ đầu (**xoá mọi dữ liệu đã nhập**): `docker compose -f docker/docker-compose.yml down -v` rồi chạy lại script.
- Nếu tải file ZIP thay vì `git clone`, macOS có thể chặn nhấn đúp. Khi đó mở Terminal tại thư mục dự án và chạy `bash Chay-Tren-Mac.command`.

---
## Cách chạy bằng tay (Visual Studio)

### Bước 1: Tạo cơ sở dữ liệu
Mở file `QuanLiTraSua.sql` bằng **SQL Server Management Studio (SSMS)** → nhấn **Execute (F5)**.
Script sẽ tạo CSDL `QuanLiTraSua` cùng dữ liệu mẫu (sản phẩm, thể loại, tài khoản admin, cấu hình cửa hàng).

### Bước 2: Sửa đường dẫn database
Mở file `src/WebTraSua/Web.config` bằng Notepad hoặc VS Code.
Tìm `Data Source=...` trong cả 3 chuỗi kết nối, sửa thành server SQL trên máy bạn (mặc định là `.\SQLEXPRESS`):

| Loại SQL Server | Data Source |
|---|---|
| SQL Server Express | `.\SQLEXPRESS` |
| SQL Server đầy đủ | `localhost` hoặc `.` |
| LocalDB | `(localdb)\MSSQLLocalDB` |

Ví dụ nếu dùng SQL Server Express:
```xml
<add name="QuanLiTraSuaConnectionString"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=QuanLiTraSua;Integrated Security=True"
     providerName="System.Data.SqlClient"/>
```

### Bước 3: Mở solution
Mở file `src/WebTraSua.sln` bằng Visual Studio.

### Bước 4: Restore và chạy
Chuột phải Solution → **Restore NuGet Packages**, sau đó nhấn **F5** (hoặc Ctrl+F5) để build và chạy trên IIS Express.

### Bước 5: Mở trình duyệt
Truy cập: **http://localhost:64335**

---

## Lỗi thường gặp

| Hệ điều hành | Lỗi | Cách xử lý |
|---|---|---|
| Windows | Không tạo được database | Mở `services.msc`, kiểm tra **SQL Server (SQLEXPRESS)** đang chạy; hoặc mở `QuanLiTraSua.sql` bằng SSMS và nhấn F5 |
| Windows | Website báo lỗi kết nối SQL Server | Sửa `Data Source` ở cả 3 chuỗi kết nối trong `src/WebTraSua/Web.config` |
| Windows | Không tìm thấy MSBuild hoặc IIS Express | Mở Visual Studio Installer, cài workload **ASP.NET and web development** |
| Windows | Build lỗi vì thiếu .NET Framework 4.8 | Cài **.NET Framework 4.8 targeting pack** trong Visual Studio Installer |
| Windows | Không tải được NuGet | Kiểm tra mạng, hoặc mở solution và chọn **Restore NuGet Packages** |
| Mac | Docker không phản hồi | Quit Docker Desktop, mở lại, rồi chạy lại script |
| Cả hai | Cổng 64335 đang được dùng | Tắt bản website đang chạy trước đó |

---

## Tài khoản đăng nhập

| Vai trò | Tài khoản | Mật khẩu |
|---------|-----------|----------|
| Quản trị (Admin) | `admin` | `admin123` |
| Khách hàng | `khachhang` | `123456` |

---

## Cấu trúc thư mục

```
ASPNET-DK25TTC5-TRANVANHUNG-BANTRASUA/
├── Chay-Du-An.bat        # Script chạy nhanh
├── Chay-Day-Du-Chu.bat   # Script cài đặt + chạy
├── Chay-Tren-Mac.command # Script chạy trên Mac
├── docker/               # Cấu hình Docker cho bản chạy trên Mac
├── progress-report/      # Báo cáo tiến độ
├── src/WebTraSua/
│   ├── Controllers/      # Xử lý logic
│   ├── Models/           # Cấu trúc dữ liệu
│   ├── Views/            # Giao diện
│   └── Web.config        # Cấu hình database
├── thesis/               # Báo cáo đồ án (slide bảo vệ trong thesis/abs)
├── QuanLiTraSua.sql      # Script tạo database
└── README.md             # File này
```

---

## Tính năng chính

- **Khách hàng**: Xem và tìm kiếm sản phẩm, giỏ hàng, đặt hàng, theo dõi đơn hàng, đăng ký/đăng nhập, quản lý tài khoản
- **Admin**: Quản lý sản phẩm, thể loại, phân loại, đơn hàng; thống kê doanh thu; cập nhật thông tin cửa hàng
- **2 vai trò**: Admin, Khách hàng

---

## Ghi chú quan trọng

- Đổi mật khẩu admin mặc định sau khi deploy
- Dữ liệu mẫu (sản phẩm, thể loại, tài khoản admin) được tạo sẵn trong file SQL
- File SQL tạo database nằm ở thư mục gốc: `QuanLiTraSua.sql`

---

**Sinh viên**: Trần Văn Hưng | **Lớp**: DK25TTC5

---

## 📖 Giới thiệu

**Website Bán Trà Sữa (WebTraSua)** là đồ án môn học **Chuyên đề ASP.NET (mã học phần 220064)**, xây dựng bằng **ASP.NET MVC 5**. Ứng dụng mô phỏng một cửa hàng trà sữa trực tuyến: khách hàng duyệt menu theo thể loại (trà sữa, trà trái cây, cà phê, đá xay, topping), thêm món vào giỏ hàng và đặt hàng; cửa hàng có trang quản trị riêng để quản lý sản phẩm và đơn hàng.

### 🎯 Mục tiêu dự án
- Xây dựng website bán hàng trực tuyến hoàn chỉnh theo mô hình MVC
- Đơn giản hóa quy trình chọn món, đặt hàng và theo dõi đơn
- Cung cấp trang quản trị đầy đủ cho việc quản lý menu và đơn hàng
- Áp dụng kiến thức ASP.NET MVC, LINQ to SQL và SQL Server vào bài toán thực tế

---

## ✨ Tính năng nổi bật

### 👥 Dành cho Khách hàng
- **🏠 Trang chủ** – Banner slide, giới thiệu sản phẩm nổi bật
- **🧋 Xem menu theo thể loại** – Trà sữa, trà trái cây, cà phê, đá xay, topping
- **🔎 Xem theo phân loại** – Bán chạy, món mới, khuyến mãi
- **🔍 Tìm kiếm tương đối** – Không phân biệt hoa thường, có dấu hay không dấu (`tra dao` tìm ra "Trà đào cam sả"), lọc theo thể loại và khoảng giá
- **📄 Chi tiết sản phẩm** – Mô tả, giá, nhiều hình ảnh, tình trạng còn hàng
- **🛒 Giỏ hàng** – Thêm / xoá / cập nhật số lượng, tự tính tổng tiền
- **📦 Đặt hàng** – Chọn ngày giao, kiểm tra tồn kho, xác nhận đơn và theo dõi trạng thái
- **👤 Quản lý tài khoản** – Đăng ký, đăng nhập, sửa thông tin giao hàng, đổi mật khẩu

### 🔧 Dành cho Admin
- **🔐 Trang đăng nhập quản trị riêng** – Tách biệt với đăng nhập khách hàng
- **🧋 Quản lý sản phẩm** – Thêm / sửa / xoá, upload tối đa 4 hình cho mỗi món
- **🗂️ Quản lý thể loại** – Thêm / sửa / xoá thể loại kèm logo
- **🏷️ Quản lý phân loại** – Gắn nhãn bán chạy / món mới / khuyến mãi
- **📋 Quản lý đơn đặt hàng** – Tìm, lọc theo trạng thái, xem chi tiết, cập nhật thanh toán và giao hàng
- **📊 Thống kê** – Doanh thu theo khoảng ngày, món bán chạy, món sắp hết hàng
- **⚙️ Cập nhật thông tin cửa hàng** – Logo và số điện thoại hiển thị trên website

### 🔐 Bảo mật & Phân quyền
- **Mật khẩu được băm** – PBKDF2 có muối ngẫu nhiên, không lưu mật khẩu dạng thô
- **Phân quyền** – Mọi trang quản trị đều kiểm tra đăng nhập (`[KiemTraAdmin]`); khách chỉ xem được đơn hàng của mình
- **Anti-forgery token** – Chống CSRF cho các form gửi dữ liệu

---

## 🛠️ Công nghệ sử dụng

| Thành phần | Công nghệ |
|------------|-----------|
| **Ngôn ngữ** | C# |
| **Backend Framework** | ASP.NET MVC 5.2.3 (.NET Framework 4.8) |
| **Database** | Microsoft SQL Server |
| **ORM** | LINQ to SQL (`DataClasses1.dbml`) + Entity Framework 6.1.3 |
| **Authentication** | Session + mật khẩu băm PBKDF2 (có sẵn khung ASP.NET Identity 2.2 + OWIN) |
| **Frontend** | Razor View, HTML5, CSS3, JavaScript |
| **UI Framework** | Bootstrap 3 + jQuery |
| **Phân trang** | PagedList.Mvc |

### 🎨 Thiết kế UI
- **Tông màu chủ đạo**: Xanh teal trên nền sáng, theo bộ nhận diện Trà Mây
- **Bố cục**: Banner slide trang chủ, lưới sản phẩm dạng card
- **Hiệu ứng**: Hover trên card sản phẩm, chuyển trang mượt
- **Responsive**: Tối ưu cho Desktop và Tablet

---

## 📂 Cấu trúc dự án

```
src/WebTraSua/
│
├── Controllers/
│   ├── HomeController.cs          # Trang chủ, giới thiệu, liên hệ
│   ├── WebTraSuaController.cs     # Thực đơn, tìm kiếm, thể loại, phân loại, chi tiết
│   ├── GioHangController.cs       # Giỏ hàng, đặt hàng
│   ├── NguoiDungController.cs     # Đăng ký, đăng nhập, tài khoản, đơn hàng của khách
│   ├── AdminController.cs         # Quản trị sản phẩm, danh mục, đơn hàng, thống kê
│   └── Account/ManageController.cs # Khung mẫu ASP.NET Identity
│
├── Models/
│   ├── DataClasses1.dbml          # LINQ to SQL — ánh xạ toàn bộ bảng CSDL
│   ├── GioHang.cs                 # Model giỏ hàng (lưu trong Session)
│   ├── TimKiem.cs                 # Tìm kiếm tương đối, bỏ dấu tiếng Việt
│   ├── ThongKe.cs                 # Số liệu thống kê
│   ├── MatKhau.cs                 # Băm và kiểm tra mật khẩu
│   ├── KiemTraAdminAttribute.cs   # Bộ lọc phân quyền trang quản trị
│   ├── CuaHang.cs, TienTe.cs      # Thông tin cửa hàng, định dạng tiền
│   ├── IdentityModels.cs          # Model người dùng ASP.NET Identity
│   ├── AccountViewModels.cs       # ViewModel đăng ký / đăng nhập
│   └── ManageViewModels.cs        # ViewModel quản lý tài khoản
│
├── Views/
│   ├── Home/                      # Views trang chủ
│   ├── WebTraSua/                 # Views sản phẩm
│   ├── GioHang/                   # Views giỏ hàng, đặt hàng
│   ├── Admin/                     # Views quản trị
│   ├── NguoiDung/                 # Views tài khoản, đơn hàng của khách
│   └── Shared/                    # Layout và partial views
│
├── Content/                       # CSS
├── Scripts/                       # JavaScript
├── images/, image_slide/          # Hình sản phẩm, banner
├── App_Start/                     # RouteConfig, BundleConfig, FilterConfig
├── Global.asax.cs                 # Entry point ứng dụng
└── Web.config                     # Cấu hình + chuỗi kết nối
```

---

## 🗂️ Database Schema

CSDL tên **`QuanLiTraSua`** gồm các bảng chính:

#### **ChiTietSanPham** (Sản phẩm)
| Cột | Kiểu | Mô tả |
|-----|------|-------|
| MaSP | int | Primary key |
| TenSP | nvarchar | Tên món (trà sữa trân châu đường đen, ...) |
| NguyenLieu | nvarchar | Nguyên liệu chính |
| GiaBan | decimal | Giá bán |
| MoTa | ntext | Mô tả sản phẩm |
| AnhBia, Anh_1, Anh_2, Anh_3 | varchar | Đường dẫn hình ảnh |
| SlTon | int | Số lượng tồn kho |
| NgayCapNhat | datetime | Ngày cập nhật |
| MaTheLoai | int | Foreign key đến TheLoaiSanPham |
| MaLoai | int | Foreign key đến PhanLoaiSanPham |

#### **TheLoaiSanPham** (Thể loại)
| Cột | Kiểu | Mô tả |
|-----|------|-------|
| MaTheLoai | int | Primary key |
| TenTheLoai | nvarchar | Trà sữa / Trà trái cây / Cà phê / Đá xay / Topping |
| Logo | varchar | Hình đại diện thể loại |

#### **PhanLoaiSanPham** (Phân loại)
| Cột | Kiểu | Mô tả |
|-----|------|-------|
| MaLoai | int | Primary key |
| Loai | nvarchar | Bán chạy / Món mới / Khuyến mãi |

#### **DonDatHang** (Đơn đặt hàng)
| Cột | Kiểu | Mô tả |
|-----|------|-------|
| MaDonHang | int | Primary key |
| MaKH | int | Foreign key đến KhachHang |
| NgayDat | datetime | Ngày đặt |
| NgayGiao | datetime | Ngày giao |
| DaThanhToan | bit | Đã thanh toán hay chưa |
| TinhTrangGiaoHang | bit | Trạng thái giao hàng |

#### **ChiTietDonHang** (Chi tiết đơn)
| Cột | Kiểu | Mô tả |
|-----|------|-------|
| MaDonHang | int | Foreign key đến DonDatHang |
| MaSP | int | Foreign key đến ChiTietSanPham |
| SlMua | int | Số lượng đặt |
| DonGia | decimal | Đơn giá tại thời điểm đặt |

#### **Các bảng khác**
| Bảng | Ý nghĩa |
|------|---------|
| `KhachHang` | Thông tin khách hàng (tên, SĐT, địa chỉ, email) |
| `Admin` | Tài khoản quản trị |
| `CapNhat_LogoCuaHang` | Logo cửa hàng hiển thị trên website |
| `CapNhat_SdtCuaHang` | Số điện thoại cửa hàng |
| `AspNetUsers`, `AspNetRoles`, ... | Bảng hệ thống ASP.NET Identity |

---

## 🚀 Hướng dẫn cài đặt và chạy

### 1️⃣ Yêu cầu hệ thống
- **Visual Studio 2019** trở lên với .NET Framework 4.8
- **SQL Server Express** trở lên + **SSMS**
- **Git** (để clone repository)

### 2️⃣ Clone repository
```bash
git clone https://github.com/harvin99/ASPNET-DK25TTC5-TRANVANHUNG-BANTRASUA.git
cd ASPNET-DK25TTC5-TRANVANHUNG-BANTRASUA
```

### 3️⃣ Tạo database
Mở `QuanLiTraSua.sql` bằng SSMS → nhấn **Execute (F5)**.

### 4️⃣ Cập nhật chuỗi kết nối
Sửa `Data Source` trong `src/WebTraSua/Web.config` cho khớp với SQL Server trên máy bạn.

### 5️⃣ Restore & Build
Mở `src/WebTraSua.sln` → chuột phải Solution → **Restore NuGet Packages** → **Build Solution**.

### 6️⃣ Chạy ứng dụng
Nhấn **F5** (hoặc Ctrl+F5). Ứng dụng sẽ chạy tại: **http://localhost:64335**

### 7️⃣ Dữ liệu mẫu (Demo Data)
File `QuanLiTraSua.sql` đã tạo sẵn:
- **1 tài khoản Admin**:
  - Tài khoản: `admin`
  - Mật khẩu: `admin123`
- **1 tài khoản khách hàng demo**: `khachhang` / `123456`
- **5 thể loại** (Trà sữa, Trà trái cây, Cà phê, Đá xay, Topping) và **3 phân loại** (Bán chạy, Món mới, Khuyến mãi)
- **18 sản phẩm mẫu** kèm hình ảnh có sẵn trong `src/WebTraSua/images`
- **4 đơn hàng mẫu** để xem trang đơn hàng và thống kê
- **Cấu hình cửa hàng** (logo, số điện thoại)

> Chạy lại script sẽ xoá CSDL `QuanLiTraSua` cũ và tạo lại từ đầu.

---

## 📋 Routes & Endpoints

### 🏠 Public Routes
| Route | Method | Mô tả |
|-------|--------|-------|
| `/` | GET | Trang chủ |
| `/WebTraSua/Index` | GET | Danh sách toàn bộ sản phẩm (có phân trang) |
| `/WebTraSua/TheLoaiSanPham` | GET | Danh sách thể loại |
| `/WebTraSua/PhanLoaiSanPham` | GET | Danh sách phân loại |
| `/WebTraSua/SP_TheoTheLoai/{id}` | GET | Sản phẩm theo thể loại |
| `/WebTraSua/SP_TheoPhanLoai/{id}` | GET | Sản phẩm theo phân loại |
| `/WebTraSua/ChiTietSanPham/{id}` | GET | Chi tiết sản phẩm |
| `/WebTraSua/LienHe` | GET | Trang liên hệ |
| `/WebTraSua/TimKiem` | GET | Tìm kiếm theo từ khoá, thể loại, khoảng giá |
| `/NguoiDung/DangNhap` | GET/POST | Đăng nhập |
| `/NguoiDung/DangKi` | GET/POST | Đăng ký tài khoản |
| `/NguoiDung/TaiKhoan` | GET/POST | Thông tin tài khoản |
| `/NguoiDung/DoiMatKhau` | GET/POST | Đổi mật khẩu |
| `/NguoiDung/DonHang` | GET | Đơn hàng của tôi |
| `/NguoiDung/ChiTietDonHang/{id}` | GET | Chi tiết một đơn hàng |

### 🛒 Giỏ hàng & Đặt hàng
| Route | Method | Mô tả |
|-------|--------|-------|
| `/GioHang/ThemGioHang` | GET | Thêm sản phẩm vào giỏ |
| `/GioHang/GioHang` | GET | Xem giỏ hàng |
| `/GioHang/CapNhatGioHang` | POST | Cập nhật số lượng |
| `/GioHang/XoaGioHang?iMaSP={id}` | GET | Xoá 1 sản phẩm khỏi giỏ |
| `/GioHang/XoaTatCaGioHang` | GET | Xoá toàn bộ giỏ hàng |
| `/GioHang/DatHang` | GET/POST | Nhập thông tin và đặt hàng |
| `/GioHang/XacNhanDonHang/{id}` | GET | Đặt hàng thành công |

### 👨‍💼 Admin Routes
| Route | Method | Mô tả |
|-------|--------|-------|
| `/Admin/Login` | GET/POST | Đăng nhập quản trị |
| `/Admin/Index` | GET | Tổng quan |
| `/Admin/DonHang` | GET | Danh sách đơn hàng, tìm và lọc |
| `/Admin/ChiTietDonHang/{id}` | GET | Chi tiết đơn hàng |
| `/Admin/CapNhatDonHang/{id}` | POST | Cập nhật thanh toán, giao hàng |
| `/Admin/ThongKe` | GET | Thống kê doanh thu |
| `/Admin/SanPham` | GET | Danh sách sản phẩm |
| `/Admin/ThemMoiSanPham` | GET/POST | Thêm sản phẩm mới |
| `/Admin/SuaSanPham/{id}` | GET/POST | Sửa sản phẩm |
| `/Admin/XoaSanPham/{id}` | GET/POST | Xoá sản phẩm |
| `/Admin/ChiTietSanPham/{id}` | GET | Chi tiết sản phẩm |
| `/Admin/TheLoaiSanPham` | GET | Danh sách thể loại |
| `/Admin/ThemMoiTheLoai` | GET/POST | Thêm thể loại |
| `/Admin/SuaTheLoai/{id}` | GET/POST | Sửa thể loại |
| `/Admin/XoaTheLoai/{id}` | GET/POST | Xoá thể loại |
| `/Admin/PhanLoaiSanPham` | GET | Quản lý phân loại |
| `/Admin/CuaHang` | GET/POST | Logo, số điện thoại cửa hàng |

---

## 🎯 Use Cases

### Use Case 1: Khách hàng đặt trà sữa
1. Khách truy cập trang chủ
2. Chọn thể loại (ví dụ "Trà sữa") hoặc xem món bán chạy
3. Click vào sản phẩm để xem chi tiết (giá, mô tả, hình)
4. Click "Thêm vào giỏ hàng"
5. Vào giỏ hàng kiểm tra số lượng và tổng tiền
6. Đăng nhập, chọn ngày giao và xác nhận đặt hàng

### Use Case 2: Khách hàng cập nhật giỏ hàng
1. Vào trang giỏ hàng
2. Sửa số lượng của món cần thay đổi → "Cập nhật"
3. Hoặc click "Xoá" để bỏ món khỏi giỏ
4. Hệ thống tính lại tổng tiền

### Use Case 3: Admin thêm món mới vào menu
1. Đăng nhập `/Admin/Login` với tài khoản admin
2. Vào "Quản Lý" → "Sản Phẩm" → "Thêm sản phẩm mới"
3. Nhập tên món, giá, mô tả, chọn thể loại và phân loại
4. Upload tối đa 4 hình ảnh
5. Lưu → món mới hiển thị ngay trên website

### Use Case 4: Admin xử lý đơn hàng
1. Đăng nhập trang quản trị
2. Vào "Đơn Hàng" → "Xử lý"
3. Xem chi tiết đơn (khách hàng, món, số lượng, tổng tiền)
4. Cập nhật trạng thái thanh toán và giao hàng
5. Lưu thay đổi

---

## 📝 Ghi chú quan trọng

### ⚠️ Lưu ý bảo mật
- Đổi mật khẩu admin mặc định sau khi deploy
- Cấu hình HTTPS cho production
- Bảo vệ connection string trong `Web.config` khi triển khai thực tế
- Không commit file cấu hình chứa thông tin nhạy cảm lên Git

### 🔄 Roadmap tương lai
- [ ] Tích hợp thanh toán online (VNPay, MoMo)
- [ ] Gửi email/SMS xác nhận khi đơn thay đổi trạng thái
- [ ] Đánh giá và bình luận sản phẩm
- [ ] Chương trình tích điểm cho khách hàng thân thiết
- [ ] Ứng dụng mobile đặt trà sữa

---

## 👥 Đóng góp

Mọi đóng góp đều được hoan nghênh! Vui lòng:
1. Fork repository
2. Tạo branch mới (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Tạo Pull Request

---

## 📄 License

Dự án này được phát triển cho mục đích học tập và demo.

---

## 📞 Liên hệ

**Sinh viên**: Trần Văn Hưng
**Lớp**: DK25TTC5
**Mã học phần**: 220064 — Chuyên đề ASP.NET
**Giảng viên hướng dẫn**: TS. Nguyễn Nhứt Lam
**Điện thoại**: 0364777144
**Email**: hungtx1001@gmail.com
