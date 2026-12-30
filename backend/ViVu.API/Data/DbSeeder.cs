using Microsoft.EntityFrameworkCore;
using ViVu.API.Models;

namespace ViVu.API.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        var defaultUserHash = BCrypt.Net.BCrypt.HashPassword("123456");
        var adminHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");

        var seedUsers = new List<User>
        {
            new() { Username = "admin", Email = "admin@vivu.vn", PasswordHash = adminHash, FullName = "Quản trị viên Vi Vu", Phone = "0900000001", Role = "Admin", KycStatus = "Verified" },
            new() { Username = "khach1", Email = "khach1@vivu.vn", PasswordHash = defaultUserHash, FullName = "Phạm Hoàng Vũ", Phone = "0933112233", Role = "Renter", IdCardNo = "001203009999", DriverLicenseNo = "790203009999", KycStatus = "Verified" },
            new() { Username = "khach2", Email = "khach2@vivu.vn", PasswordHash = defaultUserHash, FullName = "Lê Gia Huy", Phone = "0944556677", Role = "Renter", IdCardNo = "001204008888", DriverLicenseNo = "790204008888", KycStatus = "Pending" },
            new() { Username = "khach3", Email = "khach3@vivu.vn", PasswordHash = defaultUserHash, FullName = "Nguyễn Văn An", Phone = "0932100003", Role = "Renter", IdCardNo = "001203000003", DriverLicenseNo = "790203000003", KycStatus = "Verified" },
            new() { Username = "khach4", Email = "khach4@vivu.vn", PasswordHash = defaultUserHash, FullName = "Trần Thị Minh Châu", Phone = "0932100004", Role = "Renter", IdCardNo = "001204000004", DriverLicenseNo = "790204000004", KycStatus = "Verified" },
            new() { Username = "khach5", Email = "khach5@vivu.vn", PasswordHash = defaultUserHash, FullName = "Lê Hoàng Phúc", Phone = "0932100005", Role = "Renter", IdCardNo = "001205000005", DriverLicenseNo = "790205000005", KycStatus = "Verified" },
            new() { Username = "khach6", Email = "khach6@vivu.vn", PasswordHash = defaultUserHash, FullName = "Phạm Ngọc Anh", Phone = "0932100006", Role = "Renter", IdCardNo = "001206000006", DriverLicenseNo = "790206000006", KycStatus = "Verified" },
            new() { Username = "khach7", Email = "khach7@vivu.vn", PasswordHash = defaultUserHash, FullName = "Hoàng Đức Mạnh", Phone = "0932100007", Role = "Renter", IdCardNo = "001207000007", DriverLicenseNo = "790207000007", KycStatus = "Verified" },
            new() { Username = "khach8", Email = "khach8@vivu.vn", PasswordHash = defaultUserHash, FullName = "Vũ Thùy Dung", Phone = "0932100008", Role = "Renter", IdCardNo = "001208000008", DriverLicenseNo = "790208000008", KycStatus = "Verified" },
            new() { Username = "khach9", Email = "khach9@vivu.vn", PasswordHash = defaultUserHash, FullName = "Đặng Quốc Khánh", Phone = "0932100009", Role = "Renter", IdCardNo = "001209000009", DriverLicenseNo = "790209000009", KycStatus = "Verified" },
            new() { Username = "khach10", Email = "khach10@vivu.vn", PasswordHash = defaultUserHash, FullName = "Bùi Hải Đăng", Phone = "0932100010", Role = "Renter", IdCardNo = "001200000010", DriverLicenseNo = "790200000010", KycStatus = "Verified" },
            new() { Username = "khach11", Email = "khach11@vivu.vn", PasswordHash = defaultUserHash, FullName = "Đỗ Mai Phương", Phone = "0932100011", Role = "Renter", IdCardNo = "001201000011", DriverLicenseNo = "790201000011", KycStatus = "Verified" },
            new() { Username = "khach12", Email = "khach12@vivu.vn", PasswordHash = defaultUserHash, FullName = "Hồ Trọng Nghĩa", Phone = "0932100012", Role = "Renter", IdCardNo = "001202000012", DriverLicenseNo = "790202000012", KycStatus = "Verified" },
            new() { Username = "khach13", Email = "khach13@vivu.vn", PasswordHash = defaultUserHash, FullName = "Ngô Gia Kiệt", Phone = "0932100013", Role = "Renter", IdCardNo = "001203000013", DriverLicenseNo = "790203000013", KycStatus = "Verified" },
            new() { Username = "khach14", Email = "khach14@vivu.vn", PasswordHash = defaultUserHash, FullName = "Dương Thanh Hằng", Phone = "0932100014", Role = "Renter", IdCardNo = "001204000014", DriverLicenseNo = "790204000014", KycStatus = "Verified" },
            new() { Username = "khach15", Email = "khach15@vivu.vn", PasswordHash = defaultUserHash, FullName = "Lý Minh Tuấn", Phone = "0932100015", Role = "Renter", IdCardNo = "001205000015", DriverLicenseNo = "790205000015", KycStatus = "Verified" },
            new() { Username = "khach16", Email = "khach16@vivu.vn", PasswordHash = defaultUserHash, FullName = "Phan Bảo Trâm", Phone = "0932100016", Role = "Renter", IdCardNo = "001206000016", DriverLicenseNo = "790206000016", KycStatus = "Verified" },
            new() { Username = "khach17", Email = "khach17@vivu.vn", PasswordHash = defaultUserHash, FullName = "Võ Nhật Hào", Phone = "0932100017", Role = "Renter", IdCardNo = "001207000017", DriverLicenseNo = "790207000017", KycStatus = "Verified" },
            new() { Username = "khach18", Email = "khach18@vivu.vn", PasswordHash = defaultUserHash, FullName = "Trịnh Quang Vinh", Phone = "0932100018", Role = "Renter", IdCardNo = "001208000018", DriverLicenseNo = "790208000018", KycStatus = "Verified" },
            new() { Username = "khach19", Email = "khach19@vivu.vn", PasswordHash = defaultUserHash, FullName = "Tạ Khánh Vy", Phone = "0932100019", Role = "Renter", IdCardNo = "001209000019", DriverLicenseNo = "790209000019", KycStatus = "Verified" },
            new() { Username = "khach20", Email = "khach20@vivu.vn", PasswordHash = defaultUserHash, FullName = "Mai Đức Thịnh", Phone = "0932100020", Role = "Renter", IdCardNo = "001200000020", DriverLicenseNo = "790200000020", KycStatus = "Verified" },
            new() { Username = "khach21", Email = "khach21@vivu.vn", PasswordHash = defaultUserHash, FullName = "Chu Thu Hà", Phone = "0932100021", Role = "Renter", IdCardNo = "001201000021", DriverLicenseNo = "790201000021", KycStatus = "Verified" },
            new() { Username = "khach22", Email = "khach22@vivu.vn", PasswordHash = defaultUserHash, FullName = "Lương Tiến Dũng", Phone = "0932100022", Role = "Renter", IdCardNo = "001202000022", DriverLicenseNo = "790202000022", KycStatus = "Verified" },
            new() { Username = "khach23", Email = "khach23@vivu.vn", PasswordHash = defaultUserHash, FullName = "Cao Hoàng Yến", Phone = "0932100023", Role = "Renter", IdCardNo = "001203000023", DriverLicenseNo = "790203000023", KycStatus = "Verified" },
            new() { Username = "khach24", Email = "khach24@vivu.vn", PasswordHash = defaultUserHash, FullName = "Đinh Công Sơn", Phone = "0932100024", Role = "Renter", IdCardNo = "001204000024", DriverLicenseNo = "790204000024", KycStatus = "Verified" },
            new() { Username = "khach25", Email = "khach25@vivu.vn", PasswordHash = defaultUserHash, FullName = "Phùng Minh Khôi", Phone = "0932100025", Role = "Renter", IdCardNo = "001205000025", DriverLicenseNo = "790205000025", KycStatus = "Verified" },
            new() { Username = "khach26", Email = "khach26@vivu.vn", PasswordHash = defaultUserHash, FullName = "Nguyễn Lan Hương", Phone = "0932100026", Role = "Renter", IdCardNo = "001206000026", DriverLicenseNo = "790206000026", KycStatus = "Verified" },
            new() { Username = "khach27", Email = "khach27@vivu.vn", PasswordHash = defaultUserHash, FullName = "Trần Gia Bảo", Phone = "0932100027", Role = "Renter", IdCardNo = "001207000027", DriverLicenseNo = "790207000027", KycStatus = "Verified" },
            new() { Username = "khach28", Email = "khach28@vivu.vn", PasswordHash = defaultUserHash, FullName = "Lê Quỳnh Như", Phone = "0932100028", Role = "Renter", IdCardNo = "001208000028", DriverLicenseNo = "790208000028", KycStatus = "Verified" },
            new() { Username = "khach29", Email = "khach29@vivu.vn", PasswordHash = defaultUserHash, FullName = "Phạm Thành Trung", Phone = "0932100029", Role = "Renter", IdCardNo = "001209000029", DriverLicenseNo = "790209000029", KycStatus = "Verified" },
            new() { Username = "khach30", Email = "khach30@vivu.vn", PasswordHash = defaultUserHash, FullName = "Hoàng Tuấn Anh", Phone = "0932100030", Role = "Renter", IdCardNo = "001200000030", DriverLicenseNo = "790200000030", KycStatus = "Verified" },
            new() { Username = "khach31", Email = "khach31@vivu.vn", PasswordHash = defaultUserHash, FullName = "Vũ Hồng Nhung", Phone = "0932100031", Role = "Renter", IdCardNo = "001201000031", DriverLicenseNo = "790201000031", KycStatus = "Verified" },
            new() { Username = "khach32", Email = "khach32@vivu.vn", PasswordHash = defaultUserHash, FullName = "Đặng Hải Phong", Phone = "0932100032", Role = "Renter", IdCardNo = "001202000032", DriverLicenseNo = "790202000032", KycStatus = "Verified" },
            new() { Username = "khach33", Email = "khach33@vivu.vn", PasswordHash = defaultUserHash, FullName = "Bùi Thảo My", Phone = "0932100033", Role = "Renter", IdCardNo = "001203000033", DriverLicenseNo = "790203000033", KycStatus = "Verified" },
            new() { Username = "khach34", Email = "khach34@vivu.vn", PasswordHash = defaultUserHash, FullName = "Đỗ Xuân Bắc", Phone = "0932100034", Role = "Renter", IdCardNo = "001204000034", DriverLicenseNo = "790204000034", KycStatus = "Verified" },
            new() { Username = "khach35", Email = "khach35@vivu.vn", PasswordHash = defaultUserHash, FullName = "Hồ Minh Triết", Phone = "0932100035", Role = "Renter", IdCardNo = "001205000035", DriverLicenseNo = "790205000035", KycStatus = "Verified" },
            new() { Username = "khach36", Email = "khach36@vivu.vn", PasswordHash = defaultUserHash, FullName = "Ngô Phương Thảo", Phone = "0932100036", Role = "Renter", IdCardNo = "001206000036", DriverLicenseNo = "790206000036", KycStatus = "Verified" },
            new() { Username = "khach37", Email = "khach37@vivu.vn", PasswordHash = defaultUserHash, FullName = "Dương Việt Hoàng", Phone = "0932100037", Role = "Renter", IdCardNo = "001207000037", DriverLicenseNo = "790207000037", KycStatus = "Verified" },
            new() { Username = "khach38", Email = "khach38@vivu.vn", PasswordHash = defaultUserHash, FullName = "Lý Ngọc Hân", Phone = "0932100038", Role = "Renter", IdCardNo = "001208000038", DriverLicenseNo = "790208000038", KycStatus = "Verified" },
            new() { Username = "khach39", Email = "khach39@vivu.vn", PasswordHash = defaultUserHash, FullName = "Phan Đức Duy", Phone = "0932100039", Role = "Renter", IdCardNo = "001209000039", DriverLicenseNo = "790209000039", KycStatus = "Verified" },
            new() { Username = "khach40", Email = "khach40@vivu.vn", PasswordHash = defaultUserHash, FullName = "Võ Kim Ngân", Phone = "0932100040", Role = "Renter", IdCardNo = "001200000040", DriverLicenseNo = "790200000040", KycStatus = "Verified" },
            new() { Username = "khach41", Email = "khach41@vivu.vn", PasswordHash = defaultUserHash, FullName = "Trịnh Gia Hưng", Phone = "0932100041", Role = "Renter", IdCardNo = "001201000041", DriverLicenseNo = "790201000041", KycStatus = "Verified" },
            new() { Username = "khach42", Email = "khach42@vivu.vn", PasswordHash = defaultUserHash, FullName = "Tạ Thùy Linh", Phone = "0932100042", Role = "Renter", IdCardNo = "001202000042", DriverLicenseNo = "790202000042", KycStatus = "Verified" },
            new() { Username = "khach43", Email = "khach43@vivu.vn", PasswordHash = defaultUserHash, FullName = "Mai Quốc Cường", Phone = "0932100043", Role = "Renter", IdCardNo = "001203000043", DriverLicenseNo = "790203000043", KycStatus = "Verified" },
            new() { Username = "khach44", Email = "khach44@vivu.vn", PasswordHash = defaultUserHash, FullName = "Chu Bảo Long", Phone = "0932100044", Role = "Renter", IdCardNo = "001204000044", DriverLicenseNo = "790204000044", KycStatus = "Verified" },
            new() { Username = "khach45", Email = "khach45@vivu.vn", PasswordHash = defaultUserHash, FullName = "Lương Mỹ Linh", Phone = "0932100045", Role = "Renter", IdCardNo = "001205000045", DriverLicenseNo = "790205000045", KycStatus = "Verified" },
            new() { Username = "khach46", Email = "khach46@vivu.vn", PasswordHash = defaultUserHash, FullName = "Cao Đức Tài", Phone = "0932100046", Role = "Renter", IdCardNo = "001206000046", DriverLicenseNo = "790206000046", KycStatus = "Pending" },
            new() { Username = "khach47", Email = "khach47@vivu.vn", PasswordHash = defaultUserHash, FullName = "Đinh Ngọc Diệp", Phone = "0932100047", Role = "Renter", IdCardNo = "001207000047", DriverLicenseNo = "790207000047", KycStatus = "Pending" },
            new() { Username = "khach48", Email = "khach48@vivu.vn", PasswordHash = defaultUserHash, FullName = "Phùng Anh Quân", Phone = "0932100048", Role = "Renter", IdCardNo = "001208000048", DriverLicenseNo = "790208000048", KycStatus = "Pending" },
            new() { Username = "khach49", Email = "khach49@vivu.vn", PasswordHash = defaultUserHash, FullName = "Nguyễn Minh Thiện", Phone = "0932100049", Role = "Renter", KycStatus = "Unverified" },
            new() { Username = "khach50", Email = "khach50@vivu.vn", PasswordHash = defaultUserHash, FullName = "Trần Hải Nam", Phone = "0932100050", Role = "Renter", KycStatus = "Unverified" },
            new() { Username = "chuxe1", Email = "chuxe1@vivu.vn", PasswordHash = defaultUserHash, FullName = "Nguyễn Minh Quân", Phone = "0912345678", Role = "Owner", IdCardNo = "001095001234", DriverLicenseNo = "790195001234", KycStatus = "Verified" },
            new() { Username = "chuxe2", Email = "chuxe2@vivu.vn", PasswordHash = defaultUserHash, FullName = "Trần Thảo Linh", Phone = "0987654321", Role = "Owner", IdCardNo = "001098005678", DriverLicenseNo = "790198005678", KycStatus = "Verified" },
            new() { Username = "chuxe3", Email = "chuxe3@vivu.vn", PasswordHash = defaultUserHash, FullName = "Lê Đức Anh", Phone = "0913456701", Role = "Owner", IdCardNo = "001092003401", DriverLicenseNo = "790192003401", KycStatus = "Verified" },
            new() { Username = "chuxe4", Email = "chuxe4@vivu.vn", PasswordHash = defaultUserHash, FullName = "Phạm Quang Huy", Phone = "0913456702", Role = "Owner", IdCardNo = "001093003402", DriverLicenseNo = "790193003402", KycStatus = "Verified" },
            new() { Username = "chuxe5", Email = "chuxe5@vivu.vn", PasswordHash = defaultUserHash, FullName = "Đỗ Hải Yến", Phone = "0913456703", Role = "Owner", IdCardNo = "001096003403", DriverLicenseNo = "790196003403", KycStatus = "Verified" },
            new() { Username = "chuxe6", Email = "chuxe6@vivu.vn", PasswordHash = defaultUserHash, FullName = "Vũ Thành Đạt", Phone = "0913456704", Role = "Owner", IdCardNo = "001091003404", DriverLicenseNo = "790191003404", KycStatus = "Verified" },
            new() { Username = "chuxe7", Email = "chuxe7@vivu.vn", PasswordHash = defaultUserHash, FullName = "Hoàng Bảo Ngọc", Phone = "0913456705", Role = "Owner", IdCardNo = "001094003405", DriverLicenseNo = "790194003405", KycStatus = "Verified" },
            new() { Username = "chuxe8", Email = "chuxe8@vivu.vn", PasswordHash = defaultUserHash, FullName = "Bùi Tuấn Kiệt", Phone = "0913456706", Role = "Owner", IdCardNo = "001090003406", DriverLicenseNo = "790190003406", KycStatus = "Verified" },
            new() { Username = "chuxe9", Email = "chuxe9@vivu.vn", PasswordHash = defaultUserHash, FullName = "Ngô Khánh Linh", Phone = "0913456707", Role = "Owner", IdCardNo = "001097003407", DriverLicenseNo = "790197003407", KycStatus = "Verified" },
            new() { Username = "chuxe10", Email = "chuxe10@vivu.vn", PasswordHash = defaultUserHash, FullName = "Đặng Nhật Minh", Phone = "0913456708", Role = "Owner", IdCardNo = "001095003408", DriverLicenseNo = "790195003408", KycStatus = "Verified" },
            new() { Username = "chuxe11", Email = "chuxe11@vivu.vn", PasswordHash = defaultUserHash, FullName = "Trịnh Minh Thư", Phone = "0913456709", Role = "Owner", IdCardNo = "001099003409", DriverLicenseNo = "790199003409", KycStatus = "Verified" },
            new() { Username = "chuxe12", Email = "chuxe12@vivu.vn", PasswordHash = defaultUserHash, FullName = "Lý Hoàng Nam", Phone = "0913456710", Role = "Owner", IdCardNo = "001093003410", DriverLicenseNo = "790193003410", KycStatus = "Verified" },
            new() { Username = "chuxe13", Email = "chuxe13@vivu.vn", PasswordHash = defaultUserHash, FullName = "Phan Quốc Bảo", Phone = "0913456711", Role = "Owner", IdCardNo = "001092003411", DriverLicenseNo = "790192003411", KycStatus = "Verified" },
            new() { Username = "chuxe14", Email = "chuxe14@vivu.vn", PasswordHash = defaultUserHash, FullName = "Võ Thanh Trúc", Phone = "0913456712", Role = "Owner", IdCardNo = "001096003412", DriverLicenseNo = "790196003412", KycStatus = "Verified" },
            new() { Username = "chuxe15", Email = "chuxe15@vivu.vn", PasswordHash = defaultUserHash, FullName = "Dương Gia Bảo", Phone = "0913456713", Role = "Owner", IdCardNo = "001094003413", DriverLicenseNo = "790194003413", KycStatus = "Verified" },
            new() { Username = "chuxe16", Email = "chuxe16@vivu.vn", PasswordHash = defaultUserHash, FullName = "Tạ Phương Anh", Phone = "0913456714", Role = "Owner", IdCardNo = "001098003414", DriverLicenseNo = "790198003414", KycStatus = "Verified" },
            new() { Username = "chuxe17", Email = "chuxe17@vivu.vn", PasswordHash = defaultUserHash, FullName = "Mai Xuân Trường", Phone = "0913456715", Role = "Owner", IdCardNo = "001091003415", DriverLicenseNo = "790191003415", KycStatus = "Verified" },
            new() { Username = "chuxe18", Email = "chuxe18@vivu.vn", PasswordHash = defaultUserHash, FullName = "Chu Ngọc Diệp", Phone = "0913456716", Role = "Owner", IdCardNo = "001095003416", DriverLicenseNo = "790195003416", KycStatus = "Verified" },
            new() { Username = "chuxe19", Email = "chuxe19@vivu.vn", PasswordHash = defaultUserHash, FullName = "Lương Văn Hùng", Phone = "0913456717", Role = "Owner", IdCardNo = "001089003417", DriverLicenseNo = "790189003417", KycStatus = "Verified" },
            new() { Username = "chuxe20", Email = "chuxe20@vivu.vn", PasswordHash = defaultUserHash, FullName = "Cao Mỹ Duyên", Phone = "0913456718", Role = "Owner", IdCardNo = "001097003418", DriverLicenseNo = "790197003418", KycStatus = "Verified" },
            new() { Username = "chuxe21", Email = "chuxe21@vivu.vn", PasswordHash = defaultUserHash, FullName = "Nguyễn Hữu Nghĩa", Phone = "0913456719", Role = "Owner", IdCardNo = "001092003419", DriverLicenseNo = "790192003419", KycStatus = "Verified" },
            new() { Username = "chuxe22", Email = "chuxe22@vivu.vn", PasswordHash = defaultUserHash, FullName = "Trần Quốc Việt", Phone = "0913456720", Role = "Owner", IdCardNo = "001093003420", DriverLicenseNo = "790193003420", KycStatus = "Verified" },
            new() { Username = "chuxe23", Email = "chuxe23@vivu.vn", PasswordHash = defaultUserHash, FullName = "Đinh Thị Hương", Phone = "0913456721", Role = "Owner", IdCardNo = "001096003421", DriverLicenseNo = "790196003421", KycStatus = "Verified" },
            new() { Username = "chuxe24", Email = "chuxe24@vivu.vn", PasswordHash = defaultUserHash, FullName = "Phùng Thế Anh", Phone = "0913456722", Role = "Owner", IdCardNo = "001094003422", DriverLicenseNo = "790194003422", KycStatus = "Verified" },
        };

        var existingUsernames = (await db.Users.Select(u => u.Username).ToListAsync()).ToHashSet();
        var newUsers = seedUsers.Where(u => !existingUsernames.Contains(u.Username)).ToList();
        if (newUsers.Count > 0)
        {
            db.Users.AddRange(newUsers);
            await db.SaveChangesAsync();
        }

        var userMap = await db.Users.ToDictionaryAsync(u => u.Username, u => u.Id);

        var seedVehicles = new List<(string OwnerUsername, Vehicle Vehicle, string ImageUrl)>
        {
            ("chuxe1", new Vehicle { LicensePlate = "30K-123.45", Brand = "Toyota", Model = "Vios G", Year = 2023, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 750000m, WeekendPrice = 850000m, LocationCity = "Hà Nội", PickupAddress = "Cầu Giấy, Hà Nội", Description = "Sedan hạng B bền bỉ, tiết kiệm xăng 5.7L/100km, có camera 360 và Apple CarPlay.", CurrentOdoKm = 24800, LastMaintenanceOdoKm = 20000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(8)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/a3/Toyota_Vios_1.5_VVT-i_G_%28IV%29_%E2%80%93_f_13032025.jpg/960px-Toyota_Vios_1.5_VVT-i_G_%28IV%29_%E2%80%93_f_13032025.jpg"),
            ("chuxe1", new Vehicle { LicensePlate = "30K-567.89", Brand = "Mazda", Model = "CX-5 Premium", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 1150000m, WeekendPrice = 1300000m, LocationCity = "Hà Nội", PickupAddress = "Thanh Xuân, Hà Nội", Description = "SUV 5 chỗ gầm cao êm ái, nội thất da Nappa, loa Bose, phù hợp đi Tam Đảo, Ba Vì.", CurrentOdoKm = 35200, LastMaintenanceOdoKm = 30000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(18)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/a5/2024_Mazda_CX-5_2.5_S_Select_in_Platinum_Quartz_Metallic%2C_front_right.jpg/960px-2024_Mazda_CX-5_2.5_S_Select_in_Platinum_Quartz_Metallic%2C_front_right.jpg"),
            ("chuxe1", new Vehicle { LicensePlate = "30H-888.66", Brand = "Mitsubishi", Model = "Xpander Cross", Year = 2023, BodyType = "MPV", Seats = 7, Transmission = "Auto", PricePerDay = 950000m, WeekendPrice = 1100000m, LocationCity = "Hà Nội", PickupAddress = "Hà Đông, Hà Nội", Description = "MPV 7 chỗ gầm cao rộng rãi cho gia đình và nhóm bạn đi du lịch cuối tuần.", CurrentOdoKm = 18500, LastMaintenanceOdoKm = 15000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(10)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/86/2018_Mitsubishi_Xpander_Ultimate_1.5_NC1W_%2820190623%29.jpg/960px-2018_Mitsubishi_Xpander_Ultimate_1.5_NC1W_%2820190623%29.jpg"),
            ("chuxe2", new Vehicle { LicensePlate = "51K-234.56", Brand = "Hyundai", Model = "Accent AT", Year = 2023, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 700000m, WeekendPrice = 800000m, LocationCity = "TP.HCM", PickupAddress = "Quận 7, TP.HCM", Description = "Sedan phổ thông êm ái, màn hình giải trí tích hợp bản đồ dẫn đường, giao xe tận nơi.", CurrentOdoKm = 16000, LastMaintenanceOdoKm = 15000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(9)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/9/9d/2019_Hyundai_Accent_1.6L%2C_front_10.8.19.jpg/960px-2019_Hyundai_Accent_1.6L%2C_front_10.8.19.jpg"),
            ("chuxe2", new Vehicle { LicensePlate = "51K-777.99", Brand = "Kia", Model = "Carnival Signature", Year = 2024, BodyType = "MPV", Seats = 7, Transmission = "Auto", PricePerDay = 1650000m, WeekendPrice = 1900000m, LocationCity = "TP.HCM", PickupAddress = "TP. Thủ Đức, TP.HCM", Description = "MPV cao cấp 7 chỗ ghế thương gia chỉnh điện, cửa trượt tự động, cực êm cho đường dài.", CurrentOdoKm = 9400, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(16)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/a7/2025_Kia_Carnival_Hybrid_EX%2C_front_right%2C_10-12-2025.jpg/960px-2025_Kia_Carnival_Hybrid_EX%2C_front_right%2C_10-12-2025.jpg"),
            ("chuxe2", new Vehicle { LicensePlate = "51H-333.22", Brand = "Kia", Model = "Morning X-Line", Year = 2022, BodyType = "Hatchback", Seats = 4, Transmission = "Manual", PricePerDay = 550000m, WeekendPrice = 620000m, LocationCity = "TP.HCM", PickupAddress = "Bình Thạnh, TP.HCM", Description = "Xe đô thị nhỏ gọn dễ luồn lách phố đông, tiết kiệm nhiên liệu tối đa.", CurrentOdoKm = 32000, LastMaintenanceOdoKm = 30000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(5)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/8/8d/2018_Kia_Picanto_3_Automatic_1.2_Front.jpg/960px-2018_Kia_Picanto_3_Automatic_1.2_Front.jpg"),
            ("chuxe3", new Vehicle { LicensePlate = "30K-456.12", Brand = "VinFast", Model = "VF 8 Eco", Year = 2024, BodyType = "EV", Seats = 5, Transmission = "Auto", PricePerDay = 1350000m, WeekendPrice = 1500000m, LocationCity = "Hà Nội", PickupAddress = "Nam Từ Liêm, Hà Nội", Description = "SUV điện hạng D vận hành mạnh mẽ, trợ lý ảo tiếng Việt, giao xe kèm 90% pin.", CurrentOdoKm = 11200, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 12000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(14)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/61/VinFast_VF_8_DSC_8568.jpg/960px-VinFast_VF_8_DSC_8568.jpg"),
            ("chuxe3", new Vehicle { LicensePlate = "30K-999.01", Brand = "VinFast", Model = "VF 5 Plus", Year = 2024, BodyType = "EV", Seats = 5, Transmission = "Auto", PricePerDay = 650000m, WeekendPrice = 750000m, LocationCity = "Hà Nội", PickupAddress = "Đống Đa, Hà Nội", Description = "Xe điện đô thị nhỏ gọn, chi phí sạc siêu rẻ, phù hợp đi làm và đi chơi nội thành.", CurrentOdoKm = 4200, LastMaintenanceOdoKm = 0, MaintenanceIntervalKm = 12000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(20)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/a9/VinFast_VF5.jpg/960px-VinFast_VF5.jpg"),
            ("chuxe3", new Vehicle { LicensePlate = "30L-118.07", Brand = "VinFast", Model = "VF 7 Plus", Year = 2024, BodyType = "EV", Seats = 5, Transmission = "Auto", PricePerDay = 1150000m, WeekendPrice = 1300000m, LocationCity = "Hà Nội", PickupAddress = "Tây Hồ, Hà Nội", Description = "SUV điện thiết kế thể thao, 349 mã lực, cửa sổ trời toàn cảnh, hỗ trợ lái ADAS.", CurrentOdoKm = 6800, LastMaintenanceOdoKm = 0, MaintenanceIntervalKm = 12000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(22)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/1d/VinFast_VF7%2C_front_NYIAS_2022.jpg/960px-VinFast_VF7%2C_front_NYIAS_2022.jpg"),
            ("chuxe4", new Vehicle { LicensePlate = "43A-686.86", Brand = "Honda", Model = "CR-V L", Year = 2023, BodyType = "SUV", Seats = 7, Transmission = "Auto", PricePerDay = 1250000m, WeekendPrice = 1400000m, LocationCity = "Đà Nẵng", PickupAddress = "Hải Châu, Đà Nẵng", Description = "SUV 7 chỗ trang bị Honda Sensing an toàn, phù hợp hành trình Hội An, Bà Nà và Huế.", CurrentOdoKm = 21500, LastMaintenanceOdoKm = 20000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(11)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/1b/Honda_CR-V_e-HEV_Elegance_AWD_%28VI%29_%E2%80%93_f_14072024.jpg/960px-Honda_CR-V_e-HEV_Elegance_AWD_%28VI%29_%E2%80%93_f_14072024.jpg"),
            ("chuxe4", new Vehicle { LicensePlate = "43A-512.34", Brand = "Honda", Model = "City RS", Year = 2024, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 800000m, WeekendPrice = 900000m, LocationCity = "Đà Nẵng", PickupAddress = "Sơn Trà, Đà Nẵng", Description = "Sedan hạng B lái thể thao nhất phân khúc, có lẫy chuyển số và phanh đĩa 4 bánh.", CurrentOdoKm = 12400, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(15)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e7/Honda_City_1.5_i-VTEC_V_%28VIII%2C_Facelift%29_%E2%80%93_f_22032025.jpg/960px-Honda_City_1.5_i-VTEC_V_%28VIII%2C_Facelift%29_%E2%80%93_f_22032025.jpg"),
            ("chuxe4", new Vehicle { LicensePlate = "43A-779.12", Brand = "Honda", Model = "HR-V RS", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 980000m, WeekendPrice = 1120000m, LocationCity = "Đà Nẵng", PickupAddress = "Ngũ Hành Sơn, Đà Nẵng", Description = "CUV 5 chỗ tăng áp 1.5L VTEC Turbo bốc và mượt, nội thất rộng rãi cho cặp đôi và gia đình.", CurrentOdoKm = 9800, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(17)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/7/71/2023_Honda_HR-V_Advance_i-MMD_CVT_1.5.jpg/960px-2023_Honda_HR-V_Advance_i-MMD_CVT_1.5.jpg"),
            ("chuxe5", new Vehicle { LicensePlate = "51K-909.09", Brand = "Ford", Model = "Everest Titanium", Year = 2024, BodyType = "SUV", Seats = 7, Transmission = "Auto", PricePerDay = 1550000m, WeekendPrice = 1750000m, LocationCity = "TP.HCM", PickupAddress = "Quận 1, TP.HCM", Description = "SUV 7 chỗ khung gầm rời máy dầu 2.0L Bi-Turbo mạnh mẽ, phù hợp đi địa hình và đường đèo.", CurrentOdoKm = 6000, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 10000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(18)), ApprovalStatus = "Pending", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/ab/Ford_Everest_3.0_V6_Turbo_Diesel_4WD_Platinum_%28III%29_%E2%80%93_f_02012026.jpg/960px-Ford_Everest_3.0_V6_Turbo_Diesel_4WD_Platinum_%28III%29_%E2%80%93_f_02012026.jpg"),
            ("chuxe5", new Vehicle { LicensePlate = "51K-442.18", Brand = "Ford", Model = "Territory Titanium", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 1100000m, WeekendPrice = 1250000m, LocationCity = "TP.HCM", PickupAddress = "Quận 3, TP.HCM", Description = "SUV 5 chỗ khoang hành khách siêu rộng, màn hình kép 12.3 inch, cửa sổ trời Panorama.", CurrentOdoKm = 14200, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 10000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(14)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/1e/FORD_EQUATOR_China_%284%29.jpg/960px-FORD_EQUATOR_China_%284%29.jpg"),
            ("chuxe5", new Vehicle { LicensePlate = "51K-668.24", Brand = "Hyundai", Model = "Santa Fe Calligraphy", Year = 2024, BodyType = "SUV", Seats = 7, Transmission = "Auto", PricePerDay = 1550000m, WeekendPrice = 1750000m, LocationCity = "TP.HCM", PickupAddress = "Phú Nhuận, TP.HCM", Description = "SUV 7 chỗ cao cấp thế hệ mới, 2 hàng ghế thương gia, camera 360 và hiển thị HUD kính lái.", CurrentOdoKm = 8300, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(19)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e6/2024_Hyundai_Santa_Fe_Luxury_AWD_in_Hampton_Grey%2C_front_left%2C_2024-06-30.jpg/960px-2024_Hyundai_Santa_Fe_Luxury_AWD_in_Hampton_Grey%2C_front_left%2C_2024-06-30.jpg"),
            ("chuxe6", new Vehicle { LicensePlate = "30K-889.01", Brand = "Mercedes-Benz", Model = "C200 Avantgarde", Year = 2024, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 2300000m, WeekendPrice = 2650000m, LocationCity = "Hà Nội", PickupAddress = "Hoàn Kiếm, Hà Nội", Description = "Sedan hạng sang thế hệ W206 lịch lãm, đèn viền nội thất 64 màu, phù hợp gặp đối tác và tiệc cưới.", CurrentOdoKm = 13500, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 8000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(16)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/24/Mercedes-Benz_W206_IMG_5796.jpg/960px-Mercedes-Benz_W206_IMG_5796.jpg"),
            ("chuxe6", new Vehicle { LicensePlate = "30K-889.02", Brand = "Mercedes-Benz", Model = "GLC 300 4MATIC", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 3300000m, WeekendPrice = 3800000m, LocationCity = "Hà Nội", PickupAddress = "Ba Đình, Hà Nội", Description = "SUV hạng sang dẫn động 4 bánh toàn thời gian, loa Burmester 15 loa, kính cách âm đa lớp.", CurrentOdoKm = 11000, LastMaintenanceOdoKm = 8000, MaintenanceIntervalKm = 8000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(18)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/2c/Mercedes-Benz_X254_1X7A6343.jpg/960px-Mercedes-Benz_X254_1X7A6343.jpg"),
            ("chuxe6", new Vehicle { LicensePlate = "30L-889.03", Brand = "Mercedes-Benz", Model = "E300 AMG", Year = 2024, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 3200000m, WeekendPrice = 3600000m, LocationCity = "Hà Nội", PickupAddress = "Tây Hồ, Hà Nội", Description = "Sedan doanh nhân hạng sang gói thể thao AMG, vận hành đỉnh cao và khoang sau cực êm.", CurrentOdoKm = 7900, LastMaintenanceOdoKm = 0, MaintenanceIntervalKm = 8000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(22)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/fd/Mercedes-Benz_W214_1X7A1841.jpg/960px-Mercedes-Benz_W214_1X7A1841.jpg"),
            ("chuxe7", new Vehicle { LicensePlate = "51K-991.01", Brand = "BMW", Model = "320i M Sport", Year = 2024, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 2450000m, WeekendPrice = 2800000m, LocationCity = "TP.HCM", PickupAddress = "Quận 2, TP.HCM", Description = "Sedan thể thao hạng sang cảm giác lái sắc bén, vô lăng M Sport và màn hình cong BMW OS 8.", CurrentOdoKm = 12100, LastMaintenanceOdoKm = 8000, MaintenanceIntervalKm = 8000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(17)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e4/2019_BMW_318d_SE_Automatic_2.0_Front.jpg/960px-2019_BMW_318d_SE_Automatic_2.0_Front.jpg"),
            ("chuxe7", new Vehicle { LicensePlate = "51K-991.02", Brand = "BMW", Model = "X3 xDrive30i M Sport", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 3100000m, WeekendPrice = 3550000m, LocationCity = "TP.HCM", PickupAddress = "Quận 7, TP.HCM", Description = "SUV hạng sang dẫn động xDrive mạnh mẽ 245 mã lực, loa Harman Kardon, rộng rãi và sang trọng.", CurrentOdoKm = 10500, LastMaintenanceOdoKm = 8000, MaintenanceIntervalKm = 8000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(18)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/7/72/BMW_G45_20_IMG_3794.jpg/960px-BMW_G45_20_IMG_3794.jpg"),
            ("chuxe7", new Vehicle { LicensePlate = "51K-991.03", Brand = "Porsche", Model = "Macan", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 4600000m, WeekendPrice = 5200000m, LocationCity = "TP.HCM", PickupAddress = "Quận 1, TP.HCM", Description = "SUV thể thao hạng sang đẳng cấp Porsche, hộp số PDK siêu mượt, tạo điểm nhấn cho mọi sự kiện.", CurrentOdoKm = 8400, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 10000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(20)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/3a/Porsche_Macan_4_IMG_2153.jpg/960px-Porsche_Macan_4_IMG_2153.jpg"),
            ("chuxe8", new Vehicle { LicensePlate = "30K-310.01", Brand = "Toyota", Model = "Camry 2.5Q", Year = 2024, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 1500000m, WeekendPrice = 1700000m, LocationCity = "Hà Nội", PickupAddress = "Hai Bà Trưng, Hà Nội", Description = "Sedan hạng D cao cấp, ghế sau ngả điện có bảng điều khiển riêng, dàn loa JBL 9 loa.", CurrentOdoKm = 15200, LastMaintenanceOdoKm = 15000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(14)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/ac/2018_Toyota_Camry_%28ASV70R%29_Ascent_sedan_%282018-08-27%29_01.jpg/960px-2018_Toyota_Camry_%28ASV70R%29_Ascent_sedan_%282018-08-27%29_01.jpg"),
            ("chuxe8", new Vehicle { LicensePlate = "30K-310.02", Brand = "Toyota", Model = "Corolla Cross V", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 1050000m, WeekendPrice = 1200000m, LocationCity = "Hà Nội", PickupAddress = "Long Biên, Hà Nội", Description = "CUV đô thị bán chạy hàng đầu, gói an toàn Toyota Safety Sense, cốp rộng cho vali du lịch.", CurrentOdoKm = 17400, LastMaintenanceOdoKm = 15000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(13)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/43/2023_Toyota_Corolla_Cross_XLE_4WD_in_Wind_Chill_Pearl%2C_front_left.jpg/960px-2023_Toyota_Corolla_Cross_XLE_4WD_in_Wind_Chill_Pearl%2C_front_left.jpg"),
            ("chuxe8", new Vehicle { LicensePlate = "30L-310.03", Brand = "Toyota", Model = "Innova Cross HEV", Year = 2024, BodyType = "MPV", Seats = 7, Transmission = "Auto", PricePerDay = 1250000m, WeekendPrice = 1420000m, LocationCity = "Hà Nội", PickupAddress = "Cầu Giấy, Hà Nội", Description = "MPV 7 chỗ Hybrid siêu tiết kiệm 4.9L/100km, hàng ghế giữa kiểu thương gia có bệ đỡ chân.", CurrentOdoKm = 9200, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(21)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/36/Toyota_Innova_Zenix_2.0_V_%28III%29_%E2%80%93_f_22032025.jpg/960px-Toyota_Innova_Zenix_2.0_V_%28III%29_%E2%80%93_f_22032025.jpg"),
            ("chuxe9", new Vehicle { LicensePlate = "51K-700.01", Brand = "Lexus", Model = "RX 350 Luxury", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 4200000m, WeekendPrice = 4800000m, LocationCity = "TP.HCM", PickupAddress = "Quận 1, TP.HCM", Description = "SUV hạng sang êm ái bậc nhất phân khúc, da Semi-Aniline, loa Mark Levinson 21 loa.", CurrentOdoKm = 9600, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 10000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(19)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/af/Lexus_RX_500h_F_SPORT%2B_%28V%29_%E2%80%93_f_14072024.jpg/960px-Lexus_RX_500h_F_SPORT%2B_%28V%29_%E2%80%93_f_14072024.jpg"),
            ("chuxe9", new Vehicle { LicensePlate = "51K-700.02", Brand = "Volvo", Model = "XC60 Ultimate", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 3000000m, WeekendPrice = 3450000m, LocationCity = "TP.HCM", PickupAddress = "Quận 2, TP.HCM", Description = "SUV hạng sang Thụy Điển an toàn chuẩn Bắc Âu, cần số pha lê Orrefors, loa Bowers & Wilkins.", CurrentOdoKm = 11400, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 10000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(17)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/1a/2018_Volvo_XC60_R-Design_D5_P-Pulse_2.0_Front.jpg/960px-2018_Volvo_XC60_R-Design_D5_P-Pulse_2.0_Front.jpg"),
            ("chuxe10", new Vehicle { LicensePlate = "30K-412.01", Brand = "Mazda", Model = "3 Luxury", Year = 2024, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 920000m, WeekendPrice = 1050000m, LocationCity = "Hà Nội", PickupAddress = "Thanh Xuân, Hà Nội", Description = "Sedan hạng C thiết kế KODO trẻ trung, nội thất tối giản sang trọng, lái rất đầm chắc.", CurrentOdoKm = 13800, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(15)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/2a/Mazda3_SKYACTIV-G.jpg/960px-Mazda3_SKYACTIV-G.jpg"),
            ("chuxe10", new Vehicle { LicensePlate = "30K-412.02", Brand = "Mazda", Model = "2 Sport", Year = 2024, BodyType = "Hatchback", Seats = 5, Transmission = "Auto", PricePerDay = 680000m, WeekendPrice = 780000m, LocationCity = "Hà Nội", PickupAddress = "Đống Đa, Hà Nội", Description = "Hatchback 5 cửa nhỏ gọn thời trang, bán kính quay vòng nhỏ cực dễ đỗ xe trong phố.", CurrentOdoKm = 11200, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(16)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e9/2021_Mazda2_GT_Sport_NAV_MHEV_1.5_Front.jpg/960px-2021_Mazda2_GT_Sport_NAV_MHEV_1.5_Front.jpg"),
            ("chuxe11", new Vehicle { LicensePlate = "43A-221.01", Brand = "Hyundai", Model = "Creta Cao cấp", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 920000m, WeekendPrice = 1050000m, LocationCity = "Đà Nẵng", PickupAddress = "Hải Châu, Đà Nẵng", Description = "CUV 5 chỗ làm mát ghế trước, loa Bose 8 loa, rất hợp chạy cung đường biển Đà Nẵng - Hội An.", CurrentOdoKm = 14100, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(14)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/21/2024_Hyundai_Creta_1.5_MPi_SX%28O%29_%28India%29_front_view.png/960px-2024_Hyundai_Creta_1.5_MPi_SX%28O%29_%28India%29_front_view.png"),
            ("chuxe11", new Vehicle { LicensePlate = "43A-221.02", Brand = "Hyundai", Model = "Tucson Turbo", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 1150000m, WeekendPrice = 1300000m, LocationCity = "Đà Nẵng", PickupAddress = "Thanh Khê, Đà Nẵng", Description = "SUV 5 chỗ 1.6 Turbo dẫn động HTRAC mạnh mẽ, thiết kế hiện đại, cốp điện thông minh.", CurrentOdoKm = 10900, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(18)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/61/Hyundai_Tucson_1.6_T-GDI_PHEV_Prime_%28IV%29_%E2%80%93_f_05072025.jpg/960px-Hyundai_Tucson_1.6_T-GDI_PHEV_Prime_%28IV%29_%E2%80%93_f_05072025.jpg"),
            ("chuxe12", new Vehicle { LicensePlate = "51K-523.01", Brand = "Kia", Model = "Seltos Turbo", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 900000m, WeekendPrice = 1050000m, LocationCity = "TP.HCM", PickupAddress = "Tân Bình, TP.HCM", Description = "CUV đô thị trẻ trung, làm mát hàng ghế trước, phanh tay điện tử và Auto Hold.", CurrentOdoKm = 16500, LastMaintenanceOdoKm = 15000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(12)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/6c/Kia_Seltos_SP2_PE_Snow_White_Pearl_%2817%29_%28cropped%29.jpg/960px-Kia_Seltos_SP2_PE_Snow_White_Pearl_%2817%29_%28cropped%29.jpg"),
            ("chuxe12", new Vehicle { LicensePlate = "51K-523.02", Brand = "Kia", Model = "Sonet Premium", Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 800000m, WeekendPrice = 900000m, LocationCity = "TP.HCM", PickupAddress = "Gò Vấp, TP.HCM", Description = "CUV cỡ A gầm cao 205mm dễ đi đường ngập, trang bị cửa sổ trời và màn hình 10.25 inch.", CurrentOdoKm = 12900, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(15)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/37/2021_Kia_Sonet_1.5_Premiere_%28Indonesia%29_front_view_03.jpg/960px-2021_Kia_Sonet_1.5_Premiere_%28Indonesia%29_front_view_03.jpg"),
            ("chuxe13", new Vehicle { LicensePlate = "30K-634.01", Brand = "Kia", Model = "K3 Premium", Year = 2023, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 880000m, WeekendPrice = 980000m, LocationCity = "Hà Nội", PickupAddress = "Hoàng Mai, Hà Nội", Description = "Sedan hạng C nhiều tiện nghi: nhớ vị trí ghế, sưởi/làm mát ghế, cửa sổ trời.", CurrentOdoKm = 22100, LastMaintenanceOdoKm = 20000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(10)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/62/Kia_K3_BD_FL_Snow_White_Pearl_%2813%29_%28cropped%29.jpg/960px-Kia_K3_BD_FL_Snow_White_Pearl_%2813%29_%28cropped%29.jpg"),
            ("chuxe13", new Vehicle { LicensePlate = "30K-634.02", Brand = "Kia", Model = "Carens Signature", Year = 2024, BodyType = "MPV", Seats = 7, Transmission = "Auto", PricePerDay = 1050000m, WeekendPrice = 1200000m, LocationCity = "Hà Nội", PickupAddress = "Nam Từ Liêm, Hà Nội", Description = "MPV 7 chỗ thế hệ mới, nội thất đèn viền 64 màu, cửa gió điều hòa đủ cả 3 hàng ghế.", CurrentOdoKm = 10400, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(17)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/30/2016_Kia_Rondo_LX_Value_in_Sterling_Metallic%2C_Front_Right%2C_05-18-2023.jpg/960px-2016_Kia_Rondo_LX_Value_in_Sterling_Metallic%2C_Front_Right%2C_05-18-2023.jpg"),
            ("chuxe14", new Vehicle { LicensePlate = "51K-645.01", Brand = "Honda", Model = "Civic RS", Year = 2024, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 1050000m, WeekendPrice = 1200000m, LocationCity = "TP.HCM", PickupAddress = "Quận 3, TP.HCM", Description = "Sedan hạng C thể thao 1.5 Turbo 176 mã lực, loa Bose 12 loa, cảm giác lái phấn khích.", CurrentOdoKm = 11800, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(16)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/1a/Honda_Civic_e-HEV_Sport_%28XI%29_%E2%80%93_f_30062024.jpg/960px-Honda_Civic_e-HEV_Sport_%28XI%29_%E2%80%93_f_30062024.jpg"),
            ("chuxe14", new Vehicle { LicensePlate = "51H-645.02", Brand = "Honda", Model = "Brio RS", Year = 2022, BodyType = "Hatchback", Seats = 5, Transmission = "Auto", PricePerDay = 600000m, WeekendPrice = 680000m, LocationCity = "TP.HCM", PickupAddress = "Quận 10, TP.HCM", Description = "Hatchback 5 chỗ số tự động CVT vận hành mượt, khoang sau rộng nhất nhóm xe hạng A.", CurrentOdoKm = 29400, LastMaintenanceOdoKm = 25000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(7)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/2/2f/Honda_Brio_DD1_FL_1.2_V_Rallye_Red.jpg/960px-Honda_Brio_DD1_FL_1.2_V_Rallye_Red.jpg"),
            ("chuxe15", new Vehicle { LicensePlate = "43A-356.01", Brand = "Toyota", Model = "Veloz Cross Top", Year = 2024, BodyType = "MPV", Seats = 7, Transmission = "Auto", PricePerDay = 920000m, WeekendPrice = 1050000m, LocationCity = "Đà Nẵng", PickupAddress = "Liên Chiểu, Đà Nẵng", Description = "MPV 7 chỗ ghế sofa linh hoạt, camera 360 độ, gói an toàn Toyota Safety Sense.", CurrentOdoKm = 13200, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(15)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e0/2022_Toyota_Avanza_1.5_G_Toyota_Safety_Sense_W101RE_%2820220403%29.jpg/960px-2022_Toyota_Avanza_1.5_G_Toyota_Safety_Sense_W101RE_%2820220403%29.jpg"),
            ("chuxe15", new Vehicle { LicensePlate = "43A-356.02", Brand = "Toyota", Model = "Raize", Year = 2023, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 780000m, WeekendPrice = 880000m, LocationCity = "Đà Nẵng", PickupAddress = "Cẩm Lệ, Đà Nẵng", Description = "CUV nhỏ gọn động cơ 1.0 Turbo tiết kiệm, cảnh báo điểm mù, cực hợp nhóm bạn 4 người.", CurrentOdoKm = 19300, LastMaintenanceOdoKm = 15000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(11)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/d/da/2021_Daihatsu_Rocky_1.0_TC_R_ADS_Package_%28Indonesia%29_front_view_02.jpg/960px-2021_Daihatsu_Rocky_1.0_TC_R_ADS_Package_%28Indonesia%29_front_view_02.jpg"),
            ("chuxe16", new Vehicle { LicensePlate = "30L-767.01", Brand = "VinFast", Model = "VF 6 Plus", Year = 2024, BodyType = "EV", Seats = 5, Transmission = "Auto", PricePerDay = 950000m, WeekendPrice = 1100000m, LocationCity = "Hà Nội", PickupAddress = "Cầu Giấy, Hà Nội", Description = "CUV điện hạng B thiết kế châu Âu, HUD kính lái, phạm vi di chuyển ~380km mỗi lần sạc.", CurrentOdoKm = 5400, LastMaintenanceOdoKm = 0, MaintenanceIntervalKm = 12000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(22)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/1b/VinFast_VF_6_DSC_8468.jpg/960px-VinFast_VF_6_DSC_8468.jpg"),
            ("chuxe16", new Vehicle { LicensePlate = "30L-767.02", Brand = "VinFast", Model = "VF 9 Plus", Year = 2024, BodyType = "EV", Seats = 7, Transmission = "Auto", PricePerDay = 1900000m, WeekendPrice = 2200000m, LocationCity = "Hà Nội", PickupAddress = "Long Biên, Hà Nội", Description = "SUV điện full-size 7 chỗ hạng sang, 402 mã lực, ghế massage thông gió cực rộng.", CurrentOdoKm = 7200, LastMaintenanceOdoKm = 0, MaintenanceIntervalKm = 12000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(21)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/7/7a/VinFast_VF9%2C_front_NYIAS_2022.jpg/960px-VinFast_VF9%2C_front_NYIAS_2022.jpg"),
            ("chuxe17", new Vehicle { LicensePlate = "51K-878.01", Brand = "Hyundai", Model = "Grand i10", Year = 2023, BodyType = "Hatchback", Seats = 5, Transmission = "Auto", PricePerDay = 550000m, WeekendPrice = 650000m, LocationCity = "TP.HCM", PickupAddress = "Bình Tân, TP.HCM", Description = "Xe hạng A số tự động dễ lái cho người mới lấy bằng, có cửa gió điều hòa hàng ghế sau.", CurrentOdoKm = 21400, LastMaintenanceOdoKm = 20000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(10)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/44/Hyundai_i10_1.0_Intro_%28III%29_%E2%80%93_f_03012021.jpg/960px-Hyundai_i10_1.0_Intro_%28III%29_%E2%80%93_f_03012021.jpg"),
            ("chuxe17", new Vehicle { LicensePlate = "51K-878.02", Brand = "Hyundai", Model = "Stargazer X", Year = 2024, BodyType = "MPV", Seats = 7, Transmission = "Auto", PricePerDay = 900000m, WeekendPrice = 1020000m, LocationCity = "TP.HCM", PickupAddress = "Quận 8, TP.HCM", Description = "MPV 7 chỗ dáng tương lai, loa Bose 8 loa, sạc không dây, điều hòa mát cực sâu.", CurrentOdoKm = 8900, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(19)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/6/68/Hyundai_Stargazer_X_KS_Cartenz_1.5_Premium_Creamy_White_Pearl_with_Black_roof.jpg/960px-Hyundai_Stargazer_X_KS_Cartenz_1.5_Premium_Creamy_White_Pearl_with_Black_roof.jpg"),
            ("chuxe18", new Vehicle { LicensePlate = "15K-189.01", Brand = "Hyundai", Model = "Elantra N-Line", Year = 2024, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 950000m, WeekendPrice = 1100000m, LocationCity = "Hải Phòng", PickupAddress = "Ngô Quyền, Hải Phòng", Description = "Sedan thể thao 1.6 Turbo 204 mã lực, ngoại hình cá tính, phù hợp đi Cát Bà - Hạ Long.", CurrentOdoKm = 11600, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(16)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/a/a4/2023_Hyundai_Elantra_Limited_in_Silver%2C_front_left%2C_04-04-2026.jpg/960px-2023_Hyundai_Elantra_Limited_in_Silver%2C_front_left%2C_04-04-2026.jpg"),
            ("chuxe18", new Vehicle { LicensePlate = "15K-189.02", Brand = "VinFast", Model = "VF e34", Year = 2023, BodyType = "EV", Seats = 5, Transmission = "Auto", PricePerDay = 800000m, WeekendPrice = 900000m, LocationCity = "Hải Phòng", PickupAddress = "Hồng Bàng, Hải Phòng", Description = "CUV điện phổ thông rộng rãi, chạy êm không tiếng ồn, hỗ trợ trạm sạc khắp thành phố.", CurrentOdoKm = 18900, LastMaintenanceOdoKm = 12000, MaintenanceIntervalKm = 12000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(12)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/1/18/2024_VinFast_VFe34%2C_06-14-2024.jpg/960px-2024_VinFast_VFe34%2C_06-14-2024.jpg"),
            ("chuxe19", new Vehicle { LicensePlate = "30K-290.01", Brand = "Toyota", Model = "Corolla Altis V", Year = 2023, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 950000m, WeekendPrice = 1080000m, LocationCity = "Hà Nội", PickupAddress = "Bắc Từ Liêm, Hà Nội", Description = "Sedan hạng C khung gầm TNGA đầm chắc, vận hành bền bỉ, nội thất lịch sự.", CurrentOdoKm = 19700, LastMaintenanceOdoKm = 15000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(11)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/fe/Toyota_Corolla_Hybrid_%28E210%29_IMG_4338.jpg/960px-Toyota_Corolla_Hybrid_%28E210%29_IMG_4338.jpg"),
            ("chuxe19", new Vehicle { LicensePlate = "30L-290.02", Brand = "Toyota", Model = "Wigo G", Year = 2024, BodyType = "Hatchback", Seats = 5, Transmission = "Auto", PricePerDay = 580000m, WeekendPrice = 660000m, LocationCity = "Hà Nội", PickupAddress = "Hai Bà Trưng, Hà Nội", Description = "Xe đô thị thế hệ mới số tự động D-CVT, siêu tiết kiệm 4.3L/100km, có cảnh báo điểm mù.", CurrentOdoKm = 7600, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(20)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/0/04/2014_Daihatsu_Ayla_1.0_X_B100RS_%2820190615%29.jpg/960px-2014_Daihatsu_Ayla_1.0_X_B100RS_%2820190615%29.jpg"),
            ("chuxe20", new Vehicle { LicensePlate = "49A-401.01", Brand = "Subaru", Model = "Forester i-S EyeSight", Year = 2023, BodyType = "SUV", Seats = 5, Transmission = "Auto", PricePerDay = 1280000m, WeekendPrice = 1450000m, LocationCity = "Đà Lạt", PickupAddress = "Phường 1, Đà Lạt", Description = "SUV dẫn động 4 bánh đối xứng S-AWD bám đường vượt trội trên đèo Prenn, Mimosa và cung đường Tây Nguyên.", CurrentOdoKm = 16800, LastMaintenanceOdoKm = 15000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(13)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/4/48/Subaru_Forester_%28SL%29_e-BOXER_DSC_8811.jpg/960px-Subaru_Forester_%28SL%29_e-BOXER_DSC_8811.jpg"),
            ("chuxe20", new Vehicle { LicensePlate = "49A-401.02", Brand = "Suzuki", Model = "XL7 Hybrid", Year = 2024, BodyType = "MPV", Seats = 7, Transmission = "Auto", PricePerDay = 880000m, WeekendPrice = 980000m, LocationCity = "Đà Lạt", PickupAddress = "Phường 3, Đà Lạt", Description = "MPV 7 chỗ lai điện tiết kiệm nhiên liệu, gầm cao thoáng, chi phí thuê cực hợp lý cho nhóm bạn đi Đà Lạt.", CurrentOdoKm = 9100, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(18)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/f/f9/Suzuki_Ertiga_NC_FL_1.5_GLX_Hybrid_Snow_White_Pearl.jpg/960px-Suzuki_Ertiga_NC_FL_1.5_GLX_Hybrid_Snow_White_Pearl.jpg"),
            ("chuxe21", new Vehicle { LicensePlate = "51K-311.01", Brand = "Mitsubishi", Model = "Attrage CVT", Year = 2023, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 650000m, WeekendPrice = 720000m, LocationCity = "TP.HCM", PickupAddress = "Quận 12, TP.HCM", Description = "Sedan nhập khẩu Thái Lan tiết kiệm xăng hàng đầu, khoang sau rộng rãi, giá thuê mềm.", CurrentOdoKm = 23100, LastMaintenanceOdoKm = 20000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(9)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e8/2021_Mitsubishi_Mirage_Carbonite_Edition_in_White_Diamond%2C_front_right.jpg/960px-2021_Mitsubishi_Mirage_Carbonite_Edition_in_White_Diamond%2C_front_right.jpg"),
            ("chuxe22", new Vehicle { LicensePlate = "30H-422.01", Brand = "VinFast", Model = "Fadil Plus", Year = 2022, BodyType = "Hatchback", Seats = 5, Transmission = "Auto", PricePerDay = 580000m, WeekendPrice = 650000m, LocationCity = "Hà Nội", PickupAddress = "Hoàng Mai, Hà Nội", Description = "Hatchback động cơ 1.4L mạnh nhất hạng A, khung gầm chắc chắn chuẩn châu Âu.", CurrentOdoKm = 34200, LastMaintenanceOdoKm = 30000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(6)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/9/9a/2020_VinFast_Fadil_front_view_%28Vietnam%29.png/960px-2020_VinFast_Fadil_front_view_%28Vietnam%29.png"),
            ("chuxe23", new Vehicle { LicensePlate = "43A-533.01", Brand = "Suzuki", Model = "Swift GLX", Year = 2023, BodyType = "Hatchback", Seats = 5, Transmission = "Auto", PricePerDay = 650000m, WeekendPrice = 750000m, LocationCity = "Đà Nẵng", PickupAddress = "Hải Châu, Đà Nẵng", Description = "Hatchback kiểu dáng châu Âu cá tính, lái linh hoạt trong phố, rất được giới trẻ yêu thích.", CurrentOdoKm = 15400, LastMaintenanceOdoKm = 15000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(14)), ApprovalStatus = "Approved", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/3/3d/Suzuki_Swift_%282024%29_hybrid_DSC_6076.jpg/960px-Suzuki_Swift_%282024%29_hybrid_DSC_6076.jpg"),
            ("chuxe24", new Vehicle { LicensePlate = "15K-644.01", Brand = "Kia", Model = "Soluto AT Deluxe", Year = 2022, BodyType = "Sedan", Seats = 5, Transmission = "Auto", PricePerDay = 650000m, WeekendPrice = 730000m, LocationCity = "Hải Phòng", PickupAddress = "Lê Chân, Hải Phòng", Description = "Sedan hạng B số tự động dễ điều khiển, chi phí hợp lý, mới đăng chờ quản trị viên duyệt.", CurrentOdoKm = 26000, LastMaintenanceOdoKm = 25000, MaintenanceIntervalKm = 5000, NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(8)), ApprovalStatus = "Pending", Status = "Active" }, "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/ba/Kia_Pegas_Shishi_01_2022-10-15.jpg/960px-Kia_Pegas_Shishi_01_2022-10-15.jpg"),
        };

        var existingVehicles = await db.Vehicles.Include(v => v.Images).ToDictionaryAsync(v => v.LicensePlate);
        var changed = false;

        foreach (var (ownerUsername, vehicle, imageUrl) in seedVehicles)
        {
            if (!userMap.TryGetValue(ownerUsername, out var ownerId)) continue;

            if (existingVehicles.TryGetValue(vehicle.LicensePlate, out var existing))
            {
                // Đồng bộ lại chủ xe (đảm bảo mỗi chủ xe 1-3 xe) và ảnh chuẩn đúng mẫu xe
                if (existing.OwnerId != ownerId)
                {
                    existing.OwnerId = ownerId;
                    changed = true;
                }
                var primaryImg = existing.Images.FirstOrDefault(i => i.IsPrimary);
                if (primaryImg is null)
                {
                    existing.Images.Add(new VehicleImage { ImageUrl = imageUrl, IsPrimary = true });
                    changed = true;
                }
                else if (primaryImg.ImageUrl != imageUrl && primaryImg.ImageUrl.Contains("unsplash.com"))
                {
                    primaryImg.ImageUrl = imageUrl;
                    changed = true;
                }
            }
            else
            {
                vehicle.OwnerId = ownerId;
                vehicle.Images.Add(new VehicleImage { ImageUrl = imageUrl, IsPrimary = true });
                db.Vehicles.Add(vehicle);
                changed = true;
            }
        }

        if (changed)
        {
            await db.SaveChangesAsync();
        }

        // Dữ liệu lịch bận, bảo dưỡng và hợp đồng mẫu (chỉ tạo khi chưa có)
        var vios = await db.Vehicles.FirstOrDefaultAsync(v => v.LicensePlate == "30K-123.45");
        var cx5 = await db.Vehicles.FirstOrDefaultAsync(v => v.LicensePlate == "30K-567.89");
        var renter1Id = userMap["khach1"];

        if (vios is not null && !await db.VehicleBlocks.AnyAsync())
        {
            db.VehicleBlocks.Add(new VehicleBlock
            {
                VehicleId = vios.Id,
                StartTime = DateTime.UtcNow.Date.AddDays(5).AddHours(8),
                EndTime = DateTime.UtcNow.Date.AddDays(6).AddHours(20),
                Reason = "Gia đình về quê cuối tuần"
            });
        }

        if (cx5 is not null && !await db.MaintenanceRecords.AnyAsync())
        {
            db.MaintenanceRecords.Add(new MaintenanceRecord
            {
                VehicleId = cx5.Id,
                Type = "Routine",
                Title = "Bảo dưỡng định kỳ mốc 35.000 km",
                Description = "Thay dầu máy, lọc gió động cơ, kiểm tra phanh và lốp.",
                StartTime = DateTime.UtcNow.Date.AddDays(2).AddHours(8),
                EndTime = DateTime.UtcNow.Date.AddDays(2).AddHours(17),
                OdoAtMaintenance = 35200,
                Cost = 2800000,
                GarageName = "Mazda Giải Phóng",
                Status = "Scheduled"
            });
        }

        if (vios is not null && !await db.Bookings.AnyAsync(b => b.BookingCode == "VV-2026-0001"))
        {
            var sampleBooking = new Booking
            {
                BookingCode = "VV-2026-0001",
                VehicleId = vios.Id,
                RenterId = renter1Id,
                StartTime = DateTime.UtcNow.Date.AddDays(2).AddHours(9),
                EndTime = DateTime.UtcNow.Date.AddDays(4).AddHours(9),
                BaseAmount = 1500000,
                PlatformFee = 150000,
                DepositAmount = 495000,
                TotalAmount = 1650000,
                Status = "Confirmed"
            };
            db.Bookings.Add(sampleBooking);
            await db.SaveChangesAsync();

            db.Contracts.Add(new Contract
            {
                BookingId = sampleBooking.Id,
                ContractNumber = "HD-VV-2026-0001",
                TermsSnapshot = "Hợp đồng thuê xe tự lái nền tảng Vi Vu. Giới hạn 300km/ngày, phụ phí vượt km 5.000đ/km, phụ phí quá giờ 100.000đ/giờ. Người thuê chịu trách nhiệm giữ gìn xe và tuân thủ Luật Giao thông Đường bộ.",
                Status = "Draft"
            });

            db.Payments.Add(new Payment
            {
                BookingId = sampleBooking.Id,
                Amount = 495000,
                PaymentType = "Deposit",
                Method = "Mock",
                Status = "Success",
                PaidAt = DateTime.UtcNow
            });
        }


        // 34 đơn thuê đã ký hợp đồng của 30 người thuê khác nhau (trải đều các chủ xe)
        var allVehiclesByPlate = await db.Vehicles.ToDictionaryAsync(v => v.LicensePlate);
        var existingBookingCodes = (await db.Bookings.Select(b => b.BookingCode).ToListAsync()).ToHashSet();

        var signedTripSeeds = new List<(string Code, string Plate, string RenterUsername, int StartOffsetDays, int Days, string BookingStatus, string ContractStatus, int KmDriven, decimal ExtraFee, string? ExtraNote, int? Rating, string? ReviewComment)>
        {
            ("VV-2026-0101", "30K-123.45", "khach3", -48, 2, "Completed", "Closed", 340, 0m, null, 5, "Xe Toyota Vios sạch sẽ, tiết kiệm xăng, chủ xe giao đúng giờ."),
            ("VV-2026-0102", "30K-567.89", "khach4", -44, 3, "Completed", "Closed", 520, 0m, null, 5, "Mazda CX-5 chạy đèo Tam Đảo cực êm, loa Bose nghe rất thích."),
            ("VV-2026-0103", "30H-888.66", "khach5", -41, 2, "Completed", "Closed", 410, 0m, null, 5, "Xpander 7 chỗ rộng cho cả gia đình, điều hòa mát sâu."),
            ("VV-2026-0104", "51K-234.56", "khach6", -39, 2, "Completed", "Closed", 290, 0m, null, 4, "Hyundai Accent chạy nhẹ nhàng trong phố, thủ tục nhận xe nhanh gọn."),
            ("VV-2026-0105", "51K-777.99", "khach7", -37, 3, "Completed", "Closed", 640, 100000m, "Trả xe trễ 1 giờ", 5, "Kia Carnival ghế thương gia đi Vũng Tàu quá êm, đáng tiền."),
            ("VV-2026-0106", "51H-333.22", "khach8", -35, 2, "Completed", "Closed", 210, 0m, null, 4, "Morning nhỏ gọn dễ đỗ xe, chi phí thuê rất hợp túi tiền."),
            ("VV-2026-0107", "30K-456.12", "khach9", -33, 2, "Completed", "Closed", 380, 0m, null, 5, "Lần đầu lái VinFast VF 8 thấy tăng tốc rất mượt, pin giao đủ 90%."),
            ("VV-2026-0108", "30K-999.01", "khach10", -31, 2, "Completed", "Closed", 195, 0m, null, 5, "VF 5 Plus chạy phố êm ru, chủ xe hướng dẫn sạc rất nhiệt tình."),
            ("VV-2026-0109", "43A-686.86", "khach11", -29, 3, "Completed", "Closed", 470, 0m, null, 5, "Honda CR-V chạy Đà Nẵng - Huế rất đầm, hệ thống an toàn yên tâm."),
            ("VV-2026-0110", "43A-512.34", "khach12", -27, 2, "Completed", "Closed", 260, 0m, null, 5, "City RS lái bốc, xe mới thơm sạch sẽ."),
            ("VV-2026-0111", "51K-442.18", "khach13", -26, 2, "Completed", "Closed", 320, 0m, null, 5, "Ford Territory rộng rãi bất ngờ, cửa sổ trời rất thoáng."),
            ("VV-2026-0112", "51K-668.24", "khach14", -24, 3, "Completed", "Closed", 590, 50000m, "Phụ phí rửa xe", 5, "Santa Fe đời mới sang trọng, cả nhà đi Phan Thiết ai cũng khen."),
            ("VV-2026-0113", "30K-889.01", "khach15", -22, 2, "Completed", "Closed", 230, 0m, null, 5, "Mercedes C200 đẹp long lanh, rất lịch sự khi đi gặp đối tác."),
            ("VV-2026-0114", "30K-889.02", "khach16", -20, 2, "Completed", "Closed", 310, 0m, null, 5, "GLC 300 cách âm cực đỉnh, nội thất sạch như mới xuất xưởng."),
            ("VV-2026-0115", "51K-991.01", "khach17", -19, 2, "Completed", "Closed", 275, 0m, null, 5, "BMW 320i cảm giác lái thể thao tuyệt vời, chủ xe hỗ trợ nhanh."),
            ("VV-2026-0116", "51K-991.03", "khach18", -17, 2, "Completed", "Closed", 240, 0m, null, 5, "Trải nghiệm Porsche Macan cuối tuần quá xuất sắc, hợp đồng minh bạch."),
            ("VV-2026-0117", "30K-310.01", "khach19", -16, 2, "Completed", "Closed", 350, 0m, null, 5, "Camry 2.5Q đi công tác cực kỳ êm ái và sang trọng."),
            ("VV-2026-0118", "51K-700.01", "khach20", -15, 2, "Completed", "Closed", 280, 0m, null, 5, "Lexus RX 350 êm tuyệt đối, dàn loa Mark Levinson nghe mê luôn."),
            ("VV-2026-0119", "30K-412.01", "khach21", -14, 2, "Completed", "Closed", 310, 0m, null, 4, "Mazda 3 dáng đẹp, tiết kiệm nhiên liệu, giao nhận đúng hẹn."),
            ("VV-2026-0120", "43A-221.02", "khach22", -13, 3, "Completed", "Closed", 490, 0m, null, 5, "Hyundai Tucson Turbo chạy đèo Hải Vân rất khỏe và chắc tay lái."),
            ("VV-2026-0121", "51K-523.01", "khach23", -12, 2, "Completed", "Closed", 265, 0m, null, 4, "Kia Seltos làm mát ghế ngồi rất sướng giữa trưa Sài Gòn."),
            ("VV-2026-0122", "30K-634.02", "khach24", -11, 2, "Completed", "Closed", 360, 0m, null, 5, "Kia Carens 7 chỗ rộng, có cửa gió đầy đủ cho hàng ghế sau."),
            ("VV-2026-0123", "51K-645.01", "khach25", -10, 2, "Completed", "Closed", 295, 0m, null, null, null),
            ("VV-2026-0124", "43A-356.01", "khach26", -9, 2, "Completed", "Closed", 315, 0m, null, null, null),
            ("VV-2026-0125", "15K-189.01", "khach27", -8, 2, "Completed", "Closed", 330, 0m, null, null, null),
            ("VV-2026-0126", "49A-401.01", "khach28", -7, 3, "Completed", "Closed", 420, 0m, null, 5, "Subaru Forester bám đường cực tốt trên đèo Đà Lạt, rất an tâm."),
            ("VV-2026-0127", "30L-767.01", "khach29", -1, 3, "InProgress", "Active", 0, 0m, null, null, null),
            ("VV-2026-0128", "51K-878.02", "khach30", -1, 3, "InProgress", "Active", 0, 0m, null, null, null),
            ("VV-2026-0129", "30K-290.01", "khach31", -1, 2, "InProgress", "Active", 0, 0m, null, null, null),
            ("VV-2026-0130", "51K-311.01", "khach32", -1, 2, "InProgress", "Active", 0, 0m, null, null, null),
            ("VV-2026-0131", "30H-422.01", "khach3", 7, 2, "Confirmed", "Signed", 0, 0m, null, null, null),
            ("VV-2026-0132", "43A-533.01", "khach4", 8, 2, "Confirmed", "Signed", 0, 0m, null, null, null),
            ("VV-2026-0133", "30L-889.03", "khach5", 9, 2, "Confirmed", "Signed", 0, 0m, null, null, null),
            ("VV-2026-0134", "51K-700.02", "khach6", 10, 2, "Confirmed", "Signed", 0, 0m, null, null, null),
        };

        foreach (var item in signedTripSeeds)
        {
            if (existingBookingCodes.Contains(item.Code)) continue;
            if (!allVehiclesByPlate.TryGetValue(item.Plate, out var veh)) continue;
            if (!userMap.TryGetValue(item.RenterUsername, out var renterId)) continue;

            var start = DateTime.UtcNow.Date.AddDays(item.StartOffsetDays).AddHours(9);
            var end = start.AddDays(item.Days);
            var baseAmount = veh.PricePerDay * item.Days;
            var platformFee = Math.Round(baseAmount * 0.10m, 0);
            var totalAmount = baseAmount + platformFee;
            var depositAmount = Math.Round(totalAmount * 0.30m, 0);

            var booking = new Booking
            {
                BookingCode = item.Code,
                VehicleId = veh.Id,
                RenterId = renterId,
                StartTime = start,
                EndTime = end,
                BaseAmount = baseAmount,
                PlatformFee = platformFee,
                DepositAmount = depositAmount,
                TotalAmount = totalAmount,
                Status = item.BookingStatus,
                CreatedAt = start.AddDays(-2)
            };
            db.Bookings.Add(booking);
            await db.SaveChangesAsync();

            int? checkinOdo = item.BookingStatus is "InProgress" or "Completed" ? Math.Max(0, veh.CurrentOdoKm - item.KmDriven) : null;
            int? checkoutOdo = item.BookingStatus == "Completed" ? veh.CurrentOdoKm : null;

            db.Contracts.Add(new Contract
            {
                BookingId = booking.Id,
                ContractNumber = $"HD-{item.Code}",
                TermsSnapshot = $"Hợp đồng thuê xe tự lái Vi Vu cho xe {veh.Brand} {veh.Model} ({veh.LicensePlate}). Giới hạn 300km/ngày, vượt km 5.000đ/km, quá giờ 100.000đ/giờ. Hai bên đã xác nhận ký điện tử đầy đủ.",
                OwnerSignatureUrl = "/signatures/owner-signed.svg",
                RenterSignatureUrl = "/signatures/renter-signed.svg",
                CheckinOdoKm = checkinOdo,
                CheckoutOdoKm = checkoutOdo,
                CheckinFuelPct = checkinOdo.HasValue ? 90 : null,
                CheckoutFuelPct = checkoutOdo.HasValue ? 85 : null,
                ExtraFeeAmount = item.ExtraFee,
                ExtraFeeNote = item.ExtraNote,
                Status = item.ContractStatus,
                SignedAt = start.AddDays(-1)
            });

            db.Payments.Add(new Payment
            {
                BookingId = booking.Id,
                Amount = depositAmount,
                PaymentType = "Deposit",
                Method = "VietQR",
                Status = "Success",
                PaidAt = start.AddDays(-1)
            });

            if (item.BookingStatus == "Completed")
            {
                db.Payments.Add(new Payment
                {
                    BookingId = booking.Id,
                    Amount = (totalAmount - depositAmount) + item.ExtraFee,
                    PaymentType = "FinalSettlement",
                    Method = "VietQR",
                    Status = "Success",
                    PaidAt = end
                });
            }

            if (item.BookingStatus == "Completed" && item.Rating.HasValue)
            {
                db.Reviews.Add(new Review
                {
                    BookingId = booking.Id,
                    VehicleId = veh.Id,
                    RenterId = renterId,
                    Rating = item.Rating.Value,
                    Comment = item.ReviewComment,
                    CreatedAt = end.AddHours(4)
                });
            }
        }

        await db.SaveChangesAsync();
    }
}
