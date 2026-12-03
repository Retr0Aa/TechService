using System.ComponentModel.DataAnnotations;

namespace TechService.Models;

public class Device
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Brand { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Model { get; set; } = null!;

    [MaxLength(50)]
    public string? SerialNumber { get; set; }

    [Required]
    public int CustomerId { get; set; }

    public Customer Customer { get; set; } = null!;

    public ICollection<RepairOrder> RepairOrders { get; set; } = new List<RepairOrder>();
}