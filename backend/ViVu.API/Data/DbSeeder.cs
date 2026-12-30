using Microsoft.EntityFrameworkCore;
using ViVu.API.Models;

namespace ViVu.API.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync()) return;

        var admin = new User
        {
            Username = "admin",
            Email = "admin@vivu.vn",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            FullName = "Quản trị viên Vi Vu",
            Phone = "0900000001",
            Role = "Admin",
            KycStatus = "Verified"
        };

        var owner1 = new User
        {
            Username = "chuxe1",
            Email = "chuxe1@vivu.vn",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            FullName = "Nguyễn Minh Quân",
            Phone = "0912345678",
            Role = "Owner",
            IdCardNo = "001095001234",
            DriverLicenseNo = "790195001234",
            KycStatus = "Verified"
        };

        var owner2 = new User
        {
            Username = "chuxe2",
            Email = "chuxe2@vivu.vn",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            FullName = "Trần Thảo Linh",
            Phone = "0987654321",
            Role = "Owner",
            IdCardNo = "001098005678",
            DriverLicenseNo = "790198005678",
            KycStatus = "Verified"
        };

        var renter1 = new User
        {
            Username = "khach1",
            Email = "khach1@vivu.vn",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            FullName = "Phạm Hoàng Vũ",
            Phone = "0933112233",
            Role = "Renter",
            IdCardNo = "001203009999",
            DriverLicenseNo = "790203009999",
            KycStatus = "Verified"
        };

        var renter2 = new User
        {
            Username = "khach2",
            Email = "khach2@vivu.vn",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456"),
            FullName = "Lê Gia Huy",
            Phone = "0944556677",
            Role = "Renter",
            IdCardNo = "001204008888",
            DriverLicenseNo = "790204008888",
            KycStatus = "Pending"
        };

        db.Users.AddRange(admin, owner1, owner2, renter1, renter2);
        await db.SaveChangesAsync();

        var vehicles = new List<Vehicle>
        {
            new()
            {
                OwnerId = owner1.Id, LicensePlate = "30K-123.45", Brand = "Toyota", Model = "Vios G",
                Year = 2023, BodyType = "Sedan", Seats = 5, Transmission = "Auto",
                PricePerDay = 750000, WeekendPrice = 850000, LocationCity = "Hà Nội",
                PickupAddress = "Cầu Giấy, Hà Nội",
                Description = "Xe gia đình sạch sẽ, tiết kiệm nhiên liệu, trang bị camera 360 và Apple CarPlay.",
                CurrentOdoKm = 24800, LastMaintenanceOdoKm = 20000, MaintenanceIntervalKm = 5000,
                NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(8)),
                ApprovalStatus = "Approved", Status = "Active",
                Images = { new VehicleImage { ImageUrl = "https://images.unsplash.com/photo-1590362891991-f776e747a588?w=1200&auto=format&fit=crop", IsPrimary = true } }
            },
            new()
            {
                OwnerId = owner1.Id, LicensePlate = "30K-567.89", Brand = "Mazda", Model = "CX-5 Premium",
                Year = 2024, BodyType = "SUV", Seats = 5, Transmission = "Auto",
                PricePerDay = 1150000, WeekendPrice = 1300000, LocationCity = "Hà Nội",
                PickupAddress = "Thanh Xuân, Hà Nội",
                Description = "SUV gầm cao êm ái, phù hợp đi Tam Đảo, Ba Vì, Hạ Long.",
                CurrentOdoKm = 35200, LastMaintenanceOdoKm = 30000, MaintenanceIntervalKm = 5000,
                NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(18)),
                ApprovalStatus = "Approved", Status = "Active",
                Images = { new VehicleImage { ImageUrl = "https://images.unsplash.com/photo-1533473359331-0135ef1b58bf?w=1200&auto=format&fit=crop", IsPrimary = true } }
            },
            new()
            {
                OwnerId = owner1.Id, LicensePlate = "30H-888.66", Brand = "Mitsubishi", Model = "Xpander Cross",
                Year = 2023, BodyType = "MPV", Seats = 7, Transmission = "Auto",
                PricePerDay = 950000, WeekendPrice = 1100000, LocationCity = "Hà Nội",
                PickupAddress = "Hà Đông, Hà Nội",
                Description = "Xe 7 chỗ rộng rãi cho nhóm bạn hoặc gia đình đi du lịch cuối tuần.",
                CurrentOdoKm = 18500, LastMaintenanceOdoKm = 15000, MaintenanceIntervalKm = 5000,
                NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(10)),
                ApprovalStatus = "Approved", Status = "Active",
                Images = { new VehicleImage { ImageUrl = "https://images.unsplash.com/photo-1519641471654-76ce0107ad1b?w=1200&auto=format&fit=crop", IsPrimary = true } }
            },
            new()
            {
                OwnerId = owner1.Id, LicensePlate = "30K-456.12", Brand = "VinFast", Model = "VF 8 Eco",
                Year = 2024, BodyType = "EV", Seats = 5, Transmission = "Auto",
                PricePerDay = 1350000, WeekendPrice = 1500000, LocationCity = "Hà Nội",
                PickupAddress = "Nam Từ Liêm, Hà Nội",
                Description = "Xe điện thông minh, tăng tốc mượt, giao xe kèm 90% pin.",
                CurrentOdoKm = 11200, LastMaintenanceOdoKm = 10000, MaintenanceIntervalKm = 12000,
                NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(14)),
                ApprovalStatus = "Approved", Status = "Active",
                Images = { new VehicleImage { ImageUrl = "https://images.unsplash.com/photo-1593941707882-a5bba14938c7?w=1200&auto=format&fit=crop", IsPrimary = true } }
            },
            new()
            {
                OwnerId = owner2.Id, LicensePlate = "51K-234.56", Brand = "Hyundai", Model = "Accent AT",
                Year = 2023, BodyType = "Sedan", Seats = 5, Transmission = "Auto",
                PricePerDay = 700000, WeekendPrice = 800000, LocationCity = "TP.HCM",
                PickupAddress = "Quận 7, TP.HCM",
                Description = "Xe mới bảo dưỡng hãng, nội thất sạch thơm, giao xe nhanh.",
                CurrentOdoKm = 16000, LastMaintenanceOdoKm = 15000, MaintenanceIntervalKm = 5000,
                NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(9)),
                ApprovalStatus = "Approved", Status = "Active",
                Images = { new VehicleImage { ImageUrl = "https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=1200&auto=format&fit=crop", IsPrimary = true } }
            },
            new()
            {
                OwnerId = owner2.Id, LicensePlate = "51K-777.99", Brand = "Kia", Model = "Carnival Signature",
                Year = 2024, BodyType = "MPV", Seats = 7, Transmission = "Auto",
                PricePerDay = 1600000, WeekendPrice = 1850000, LocationCity = "TP.HCM",
                PickupAddress = "TP. Thủ Đức, TP.HCM",
                Description = "MPV hạng sang 7 chỗ ghế thương gia, cực kỳ êm ái cho chuyến đi dài.",
                CurrentOdoKm = 9400, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 5000,
                NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(16)),
                ApprovalStatus = "Approved", Status = "Active",
                Images = { new VehicleImage { ImageUrl = "https://images.unsplash.com/photo-1503376780353-7e6692767b70?w=1200&auto=format&fit=crop", IsPrimary = true } }
            },
            new()
            {
                OwnerId = owner2.Id, LicensePlate = "51H-333.22", Brand = "Kia", Model = "Morning X-Line",
                Year = 2022, BodyType = "Hatchback", Seats = 4, Transmission = "Manual",
                PricePerDay = 550000, WeekendPrice = 620000, LocationCity = "TP.HCM",
                PickupAddress = "Bình Thạnh, TP.HCM",
                Description = "Xe nhỏ gọn dễ đi phố đông, siêu tiết kiệm nhiên liệu.",
                CurrentOdoKm = 32000, LastMaintenanceOdoKm = 30000, MaintenanceIntervalKm = 5000,
                NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(5)),
                ApprovalStatus = "Approved", Status = "Active",
                Images = { new VehicleImage { ImageUrl = "https://images.unsplash.com/photo-1541899481282-d53bffe3c35d?w=1200&auto=format&fit=crop", IsPrimary = true } }
            },
            new()
            {
                OwnerId = owner2.Id, LicensePlate = "43A-686.86", Brand = "Honda", Model = "CR-V L",
                Year = 2023, BodyType = "SUV", Seats = 7, Transmission = "Auto",
                PricePerDay = 1250000, WeekendPrice = 1400000, LocationCity = "Đà Nẵng",
                PickupAddress = "Hải Châu, Đà Nẵng",
                Description = "Xe 7 chỗ Honda Sensing an toàn, phù hợp hành trình Hội An và Huế.",
                CurrentOdoKm = 21500, LastMaintenanceOdoKm = 20000, MaintenanceIntervalKm = 5000,
                NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(11)),
                ApprovalStatus = "Approved", Status = "Active",
                Images = { new VehicleImage { ImageUrl = "https://images.unsplash.com/photo-1568605117036-5fe5e7bab0b7?w=1200&auto=format&fit=crop", IsPrimary = true } }
            },
            new()
            {
                OwnerId = owner1.Id, LicensePlate = "30K-999.01", Brand = "VinFast", Model = "VF 5 Plus",
                Year = 2024, BodyType = "EV", Seats = 5, Transmission = "Auto",
                PricePerDay = 650000, WeekendPrice = 750000, LocationCity = "Hà Nội",
                PickupAddress = "Đống Đa, Hà Nội",
                Description = "Xe điện nhỏ gọn cho phố thị, chạy êm, chi phí sạc thấp.",
                CurrentOdoKm = 4200, LastMaintenanceOdoKm = 0, MaintenanceIntervalKm = 12000,
                NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(20)),
                ApprovalStatus = "Approved", Status = "Active",
                Images = { new VehicleImage { ImageUrl = "https://images.unsplash.com/photo-1617788138017-80ad40651399?w=1200&auto=format&fit=crop", IsPrimary = true } }
            },
            new()
            {
                OwnerId = owner2.Id, LicensePlate = "51K-909.09", Brand = "Ford", Model = "Everest Titanium",
                Year = 2024, BodyType = "SUV", Seats = 7, Transmission = "Auto",
                PricePerDay = 1550000, WeekendPrice = 1750000, LocationCity = "TP.HCM",
                PickupAddress = "Quận 1, TP.HCM",
                Description = "Xe 7 chỗ máy dầu mạnh mẽ, vừa đăng mới chờ Admin kiểm duyệt.",
                CurrentOdoKm = 6000, LastMaintenanceOdoKm = 5000, MaintenanceIntervalKm = 10000,
                NextInspectionDate = DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(18)),
                ApprovalStatus = "Pending", Status = "Active",
                Images = { new VehicleImage { ImageUrl = "https://images.unsplash.com/photo-1552519507-da3b142c6e3d?w=1200&auto=format&fit=crop", IsPrimary = true } }
            }
        };

        db.Vehicles.AddRange(vehicles);
        await db.SaveChangesAsync();

        var vios = vehicles[0];
        var cx5 = vehicles[1];

        db.VehicleBlocks.Add(new VehicleBlock
        {
            VehicleId = vios.Id,
            StartTime = DateTime.UtcNow.Date.AddDays(5).AddHours(8),
            EndTime = DateTime.UtcNow.Date.AddDays(6).AddHours(20),
            Reason = "Gia đình về quê cuối tuần"
        });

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

        var sampleBooking = new Booking
        {
            BookingCode = "VV-2026-0001",
            VehicleId = vios.Id,
            RenterId = renter1.Id,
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

        await db.SaveChangesAsync();
    }
}
