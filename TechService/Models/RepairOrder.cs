using System.ComponentModel.DataAnnotations;

namespace TechService.Models;

public class RepairOrder
{
    public int Id { get; set; }

    [Required]
    public int DeviceId { get; set; }

    [Required]
    [MaxLength(300)]
    public string ReportedProblem { get; set; } = null!;

    [Required]
    public DateTime CreatedOn { get; set; }

    // Kept until Status is verified as populated; remove in a follow-up migration.
    public bool IsCompleted { get; set; }

    public RepairOrderStatus Status { get; set; } = RepairOrderStatus.Received;

    public Device Device { get; set; } = null!;

    public ICollection<RepairTask> RepairTasks { get; set; } = new List<RepairTask>();
}