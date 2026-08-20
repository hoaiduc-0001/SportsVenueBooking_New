# Sports Venue Booking System

Hệ thống đặt sân thể thao trực tuyến được xây dựng bằng ASP.NET Core 8 Razor Pages với Identity Framework.

---

## 🎯 Tính năng

### Khách hàng (Customer)
- ✅ Đăng ký/Đăng nhập tài khoản
- ✅ Xem danh sách sân (theo loại sân, giá, địa điểm)
- ✅ Đặt sân theo khung giờ
- ✅ Quản lý lịch sử đặt sân
- ✅ Hủy đơn đặt sân
- ✅ Đánh giá & nhận xét sân
- ✅ Cập nhật hồ sơ cá nhân
- ✅ Nhận email xác nhận đặt sân
- ✅ Mua các tiện ích của từng loại sân
### Quản trị viên (Admin)
- ✅ Dashboard thống kê doanh thu
- ✅ Quản lý sân (CRUD)
- ✅ Quản lý loại sân
- ✅ Quản lý khung giờ
- ✅ Quản lý đơn đặt sân
- ✅ Quản lý người dùng
- ✅ Xem báo cáo doanh thu
- ✅ Quản lý đánh giá
---

## 🛠 Công nghệ sử dụng

- **Framework**: ASP.NET Core 8.0 (Razor Pages)
- **Database**: SQL Server (LocalDB/Express)
- **ORM**: Entity Framework Core 8.0
- **Authentication**: ASP.NET Core Identity
- **Frontend**: 
  - Bootstrap 5.3
  - Bootstrap Icons
  - JavaScript (Vanilla)
- **Email**: SMTP (Gmail/Outlook)
- **Architecture**: MVC Pattern, Repository Pattern
---

## 💻 Yêu cầu hệ thống

### Phần mềm cần thiết:
1. **.NET 8 SDK** 
   - [Download tại đây](https://dotnet.microsoft.com/download/dotnet/8.0)
   - Kiểm tra: `dotnet --version`

2. **Visual Studio 2022** (khuyên dùng)
   - Community Edition (miễn phí)
   - Workload: ASP.NET and web development
   
   **HOẶC**
   
   **Visual Studio Code**
   - Extension: C# Dev Kit

3. **SQL Server**
   - SQL Server Express (miễn phí)
   - HOẶC SQL Server LocalDB (đi kèm Visual Studio)

4. **Git** (tùy chọn)
   - [Download Git](https://git-scm.com/downloads)

---

## 📥 Cài đặt

### Cách 1: Clone từ GitHub (Khuyên dùng)

```bash
git clone https://github.com/username/repository-name.git
```

### Cách 2: Download ZIP
1. Click nút **Code** → **Download ZIP**
2. Giải nén file ZIP
3. Mở thư mục trong Terminal/CMD

### Bước tiếp theo (chung cho cả 2 cách):

---

## ⚙️ Cấu hình

### 1. Cấu hình Database

Mở file `appsettings.json` và cập nhật chuỗi kết nối:

```
"ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=aspnet-FootballFieldBooking-53B85D8A-CC2E-401D-A518-FE55BF79BA68;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
```

**Lưu ý**: 
- Nếu dùng SQL Server Express, đổi thành: `Server=.\\SQLEXPRESS;Database=FootballDB;...`
- Nếu dùng SQL Server có authentication, thêm: `User Id=sa;Password=yourpassword;`

### 2. Tạo Database

Mở Terminal/CMD và điều hướng đến thư mục project, chạy các lệnh sau:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

### 3. Seed dữ liệu mẫu (Tùy chọn)

Ứng dụng sẽ tự động seed dữ liệu mẫu khi chạy lần đầu tiên nhờ `SeedData.cs`:
- Tài khoản Admin & User mặc định
- 10+ sân bóng mẫu
- Các loại sân (5, 7, 11 người)
- Khung giờ từ 6:00 - 23:00

### 4. Cấu hình Email (Tùy chọn)

Để gửi email xác nhận đặt sân, cập nhật phần `EmailSettings` trong `appsettings.json`:

````````markdown
"EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "your_email@gmail.com",
    "SenderPassword": "your_app_password",
    "UseSsl": true
  }
````````

**Hướng dẫn lấy App Password cho Gmail:**
1. Truy cập [Google Account Security](https://myaccount.google.com/security)
2. Bật **2-Step Verification**
3. Tạo **App Password** cho "Mail"
4. Copy mật khẩu 16 ký tự vào `SenderPassword`

---

## 🚀 Chạy ứng dụng

### Cách 1: Dùng Visual Studio
1. Mở file `FootballFieldBooking_New.sln`
2. Nhấn **F5** hoặc click **Start Debugging**
3. Trình duyệt tự động mở tại `https://localhost:7186`

### Cách 2: Dùng Command Line
```bash
dotnet run
```

Mở trình duyệt và truy cập: `http://localhost:5000`

---

## 👤 Tài khoản mặc định

| Vai trò     | Tài khoản                |
|-------------|--------------------------|
| **Admin**   | admin@footballfield.com  |
| **Customer**| customer@footballfield.com|

**Mật khẩu**: `Password123!`

---

## 📂 Cấu trúc project

```
- /Areas
  - /Identity
- /Data
- /Pages
- /wwwroot
- appsettings.json
- Program.cs
- Startup.cs
```

- `/Areas/Identity`: Chứa các trang và mã nguồn liên quan đến xác thực người dùng.
Tạo migration (nếu chưa có)
- dotnet ef migrations add InitialCreate

---

## ⚠️ Lỗi thường gặp

### Lỗi: "Unable to resolve service for type 'IEmailService'"
**Nguyên nhân**: Chưa đăng ký service trong `Program.cs`

**Giải pháp**: Đảm bảo có dòng này trong `Program.cs`:
builder.Services.AddScoped<IEmailService, EmailService>();

### Lỗi: Migration failed
**Giải pháp**:
Xóa database cũ : dotnet ef database drop
Update database: dotnet ef database update
