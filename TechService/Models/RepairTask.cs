using System.ComponentModel.DataAnnotations;

namespace TechService.Models;

public class RepairTask
{
    public int Id { get; set; }

    [Required]
    public int RepairOrderId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Description { get; set; } = null!;

    [Required]
    public decimal Price { get; set; }

    public RepairOrder RepairOrder { get; set; } = null!;
}