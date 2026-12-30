# Vi Vu — Nền tảng Cho thuê xe Tự lái P2P & Quản lý Lịch trình

> **Chốt lịch gọn, vi vu trọn hành trình.**

Đồ án Full-Stack xây dựng bằng **ASP.NET Core 8 Web API + Entity Framework Core + SQL Server + JWT** (Back-end) và **Vue 3 + Vuetify 3 + Pinia + Axios + FullCalendar** (Front-end), giao diện thiết kế theo chuẩn **Hallmark (Theme Squeeze)**.

---

## 1. Tính năng nổi bật

* **Tìm kiếm & lọc xe đa tiêu chí:** Lọc theo khu vực, dòng xe (`Sedan`, `SUV`, `MPV`, `Hatchback`, `EV`), số chỗ, hộp số, khoảng giá và **khoảng ngày trống lịch thực tế**.
* **Kiểm tra lịch trống 3 nguồn & chống trùng lịch:** Kết hợp `Bookings`, `VehicleBlocks` (lịch khóa cá nhân chủ xe) và `MaintenanceRecords` (lịch bảo dưỡng), chống đặt trùng đồng thời bằng SQL Server `WITH (UPDLOCK, ROWLOCK)` trong Transaction.
* **Đặt xe & tự động hủy giữ chỗ quá hạn:** Chủ xe duyệt đơn → mở hạn 15 phút thanh toán cọc (`HoldExpirationWorker` chạy nền tự động hủy đơn quá hạn).
* **Hợp đồng điện tử & Giao/nhận xe (Check-in / Check-out):** Ký tay trực tiếp trên web (HTML5 Canvas), xuất file PDF hợp đồng (`QuestPDF`), ghi nhận ODO/nhiên liệu/phụ phí khi giao và trả xe.
* **Quản lý bảo dưỡng & Cảnh báo ODO tự động:** Lập lịch bảo dưỡng tự động khóa lịch thuê; tự động cảnh báo khi xe vượt định mức km bảo dưỡng hoặc sắp hết hạn đăng kiểm.
* **Lịch trình tổng thể Chủ xe (`FullCalendar`) & Bảng quản trị Admin:** Duyệt KYC (CCCD/GPLX), duyệt xe mới, khóa/mở tài khoản, thống kê doanh thu phí nền tảng.

---

## 2. Hướng dẫn chạy nhanh trên Windows (VS Code)

### Yêu cầu
* `.NET 8 SDK` + `dotnet-ef`
* `SQL Server` (đã cấu hình sẵn `localhost\SQLEXPRESS01` trong `backend/ViVu.API/appsettings.json`)
* `Node.js` (LTS) & `npm`

### Bước 1: Clone mã nguồn
```powershell
git clone https://github.com/PVuDzai/vivu.git
cd vivu
```

### Bước 2: Chạy Back-end (`ViVu.API`)
Mở Terminal 1 trong VS Code:
```powershell
cd backend/ViVu.API
dotnet run
```
*Ứng dụng sẽ tự động chạy EF Core Migration tạo CSDL `ViVuDb` trên `localhost\SQLEXPRESS01` và tự nạp 5 tài khoản mẫu + 10 xe mẫu.*
* **Swagger UI:** `http://localhost:5150/swagger`

### Bước 3: Chạy Front-end (`vivu-web`)
Mở Terminal 2 trong VS Code:
```powershell
cd frontend/vivu-web
npm install
npm run dev
```
* **Trang web Vi Vu:** `http://localhost:5173`

---

## 3. Tài khoản mẫu có sẵn (Seed Data — 75 tài khoản, 52 xe, 34 hợp đồng đã ký)

| Vai trò | Tên đăng nhập | Mật khẩu | Ghi chú |
| :--- | :--- | :--- | :--- |
| **Quản trị viên (Admin)** | `admin` | `Admin@123` | Duyệt 4 hồ sơ KYC chờ duyệt, 2 xe chờ duyệt, xem thống kê |
| **24 Chủ xe (`Owner`)** | `chuxe1` → `chuxe24` | `123456` | Mỗi chủ xe sở hữu từ **1 đến 3 xe** (tổng **52 xe** phổ thông, xe điện EV và hạng sang Mercedes/BMW/Lexus/Volvo/Porsche) |
| **50 Người thuê (`Renter`)** | `khach1` → `khach50` | `123456` | `khach1` + `khach3`→`khach45` đã KYC `Verified` (trong đó **30 người thuê `khach3`→`khach32` đã ký 34 hợp đồng thuê xe** với 23 chủ xe khác nhau, kèm 23 đánh giá); `khach2` & `khach46`→`khach48` chờ duyệt KYC; `khach49`→`khach50` chưa KYC |
