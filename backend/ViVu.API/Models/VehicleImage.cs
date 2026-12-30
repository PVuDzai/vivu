using System.ComponentModel.DataAnnotations;

namespace ViVu.API.Models;

public class VehicleImage
{
    public int Id { get; set; }
    public int VehicleId { get; set; }

    [Required, MaxLength(255)]
    public string ImageUrl { get; set; } = string.Empty;

    public bool IsPrimary { get; set; } = false;

    public Vehicle Vehicle { get; set; } = null!;
}
