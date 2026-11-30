using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("tags")]
[Index(nameof(Name), IsUnique = true, Name = "IX_Tags_Name")]
[Index(nameof(UsageCount), Name = "IX_Tags_UsageCount")]
public partial class Tag
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")] 
    [StringLength(64)] 
    public string Name { get; set; } = null!;
    
    [Column("usage_count")]
    public int UsageCount { get; set; }

    [InverseProperty("Tag")] 
    public virtual ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
}