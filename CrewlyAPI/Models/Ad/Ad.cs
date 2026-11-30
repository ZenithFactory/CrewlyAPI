using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("ads")]
public class Ad
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int AdvertiserId { get; set; }

    [Required]
    [StringLength(155)]
    public string ImgPath { get; set; } = null!;

    [Required]
    [StringLength(255)]
    public string RedirectUrl { get; set; } = null!;

    [Required]
    [Range(1, 3)]
    public int Tier { get; set; }

    [Required]
    [Range(10, 20)]
    public int ViewTime { get; set; } = 10;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public DateTime AvailableTo { get; set; }

    [ForeignKey("AdvertiserId")]
    public virtual Advertiser Advertiser { get; set; } = null!;

    public virtual ICollection<AdStatistic> AdStatistics { get; set; } = new List<AdStatistic>();
}