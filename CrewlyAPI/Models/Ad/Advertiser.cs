using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("advertisers")]
public class Advertiser
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(55)]
    public string Name { get; set; } = null!;

    [Required]
    [StringLength(155)]
    public string ProfilePath { get; set; } = null!;

    public virtual ICollection<Ad> Ads { get; set; } = new List<Ad>();
}