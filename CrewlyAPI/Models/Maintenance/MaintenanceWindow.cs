using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("maintenance_windows")]
public class MaintenanceWindow
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("startTime")]
    public DateTime StartTime { get; set; }

    [Required]
    [Column("endTime")]
    public DateTime EndTime { get; set; }

    [Required]
    [Column("isActive")]
    public bool IsActive { get; set; } = true;
}