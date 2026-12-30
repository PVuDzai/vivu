using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ViVu.API.Models;

namespace ViVu.API.Services;

public class ContractPdfService
{
    public byte[] GenerateContractPdf(Contract contract)
    {
        var booking = contract.Booking;
        var vehicle = booking.Vehicle;
        var owner = vehicle.Owner;
        var renter = booking.Renter;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.DefaultTextStyle(x => x.FontSize(10.5f).FontFamily("Arial"));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("VI VU - NỀN TẢNG CHO THUÊ XE TỰ LÁI P2P")
                                .Bold().FontSize(14).FontColor("#155E3F");
                            c.Item().Text("Chốt lịch gọn, vi vu trọn hành trình")
                                .FontSize(9.5f).FontColor("#555555");
                        });
                        row.ConstantItem(180).AlignRight().Column(c =>
                        {
                            c.Item().Text($"Số HĐ: {contract.ContractNumber}").Bold();
                            c.Item().Text($"Mã đơn: {booking.BookingCode}").FontSize(9.5f);
                            c.Item().Text($"Trạng thái: {contract.Status}").FontSize(9.5f);
                        });
                    });

                    col.Item().PaddingVertical(8).LineHorizontal(1.5f).LineColor("#155E3F");
                    col.Item().AlignCenter().PaddingTop(4).Text("HỢP ĐỒNG THUÊ XE Ô TÔ TỰ LÁI")
                        .Bold().FontSize(15);
                });

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Text("1. THÔNG TIN CÁC BÊN").Bold().FontColor("#155E3F");
                    col.Item().Table(t =>
                    {
                        t.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn();
                            c.RelativeColumn();
                        });

                        t.Cell().Border(0.5f).BorderColor("#CCCCCC").Padding(8).Column(c =>
                        {
                            c.Item().Text("BÊN CHO THUÊ (CHỦ XE)").Bold();
                            c.Item().Text($"Họ tên: {owner.FullName}");
                            c.Item().Text($"Điện thoại: {owner.Phone ?? "Chưa cập nhật"}");
                            c.Item().Text($"CCCD: {owner.IdCardNo ?? "Đã xác minh"}");
                        });

                        t.Cell().Border(0.5f).BorderColor("#CCCCCC").Padding(8).Column(c =>
                        {
                            c.Item().Text("BÊN THUÊ XE (NGƯỜI THUÊ)").Bold();
                            c.Item().Text($"Họ tên: {renter.FullName}");
                            c.Item().Text($"Điện thoại: {renter.Phone ?? "Chưa cập nhật"}");
                            c.Item().Text($"CCCD: {renter.IdCardNo ?? "—"} | GPLX: {renter.DriverLicenseNo ?? "—"}");
                        });
                    });

                    col.Item().Text("2. THÔNG TIN XE VÀ LỊCH TRÌNH THUÊ").Bold().FontColor("#155E3F");
                    col.Item().Border(0.5f).BorderColor("#CCCCCC").Padding(8).Column(c =>
                    {
                        c.Spacing(3);
                        c.Item().Text($"Xe thuê: {vehicle.Brand} {vehicle.Model} ({vehicle.Year}) - {vehicle.BodyType} {vehicle.Seats} chỗ ({vehicle.Transmission})");
                        c.Item().Text($"Biển số: {vehicle.LicensePlate} | Khu vực giao xe: {vehicle.PickupAddress ?? vehicle.LocationCity}");
                        c.Item().Text($"Thời gian nhận xe: {booking.StartTime:dd/MM/yyyy HH:mm}");
                        c.Item().Text($"Thời gian trả xe: {booking.EndTime:dd/MM/yyyy HH:mm}");
                    });

                    col.Item().Text("3. GIÁ THUÊ VÀ THANH TOÁN").Bold().FontColor("#155E3F");
                    col.Item().Border(0.5f).BorderColor("#CCCCCC").Padding(8).Column(c =>
                    {
                        c.Spacing(3);
                        c.Item().Text($"Tiền thuê xe cơ bản: {booking.BaseAmount:N0} VNĐ");
                        c.Item().Text($"Phí dịch vụ nền tảng Vi Vu: {booking.PlatformFee:N0} VNĐ");
                        c.Item().Text($"Tiền cọc giữ chỗ đã thanh toán: {booking.DepositAmount:N0} VNĐ");
                        c.Item().Text($"Phụ phí phát sinh khi trả xe: {contract.ExtraFeeAmount:N0} VNĐ {(string.IsNullOrWhiteSpace(contract.ExtraFeeNote) ? "" : $"({contract.ExtraFeeNote})")}");
                        c.Item().Text($"Tổng giá trị hợp đồng: {(booking.TotalAmount + contract.ExtraFeeAmount):N0} VNĐ").Bold();
                    });

                    col.Item().Text("4. BIÊN BẢN GIAO NHẬN XE").Bold().FontColor("#155E3F");
                    col.Item().Border(0.5f).BorderColor("#CCCCCC").Padding(8).Column(c =>
                    {
                        c.Spacing(3);
                        c.Item().Text($"Lúc giao xe (Check-in): ODO {(contract.CheckinOdoKm?.ToString("N0") ?? "Chưa ghi")} km | Nhiên liệu/Pin: {(contract.CheckinFuelPct?.ToString() ?? "—")}%");
                        c.Item().Text($"Lúc trả xe (Check-out): ODO {(contract.CheckoutOdoKm?.ToString("N0") ?? "Chưa ghi")} km | Nhiên liệu/Pin: {(contract.CheckoutFuelPct?.ToString() ?? "—")}%");
                    });

                    col.Item().Text("5. ĐIỀU KHOẢN CHUNG").Bold().FontColor("#155E3F");
                    col.Item().Text(contract.TermsSnapshot).FontSize(10);

                    col.Item().PaddingTop(16).Row(row =>
                    {
                        row.RelativeItem().AlignCenter().Column(c =>
                        {
                            c.Item().Text("ĐẠI DIỆN BÊN CHO THUÊ").Bold();
                            c.Item().PaddingTop(6).Text(string.IsNullOrEmpty(contract.OwnerSignatureUrl) ? "(Chưa ký)" : "[Đã ký điện tử]")
                                .FontColor(string.IsNullOrEmpty(contract.OwnerSignatureUrl) ? "#888888" : "#155E3F");
                            c.Item().PaddingTop(4).Text(owner.FullName);
                        });
                        row.RelativeItem().AlignCenter().Column(c =>
                        {
                            c.Item().Text("ĐẠI DIỆN BÊN THUÊ").Bold();
                            c.Item().PaddingTop(6).Text(string.IsNullOrEmpty(contract.RenterSignatureUrl) ? "(Chưa ký)" : "[Đã ký điện tử]")
                                .FontColor(string.IsNullOrEmpty(contract.RenterSignatureUrl) ? "#888888" : "#155E3F");
                            c.Item().PaddingTop(4).Text(renter.FullName);
                        });
                    });
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Hợp đồng điện tử phát hành bởi nền tảng Vi Vu · ");
                    x.Span($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
                });
            });
        });

        return document.GeneratePdf();
    }
}
