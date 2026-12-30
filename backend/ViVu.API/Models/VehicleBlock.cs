using System.ComponentModel.DataAnnotations;

namespace ViVu.API.Models;

public class VehicleBlock
{
    public int Id { get; set; }
    public int VehicleId { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }

    [MaxLength(255)]
    public string? Reason { get; set; }

    public Vehicle Vehicle { get; set; } = null!;
}
