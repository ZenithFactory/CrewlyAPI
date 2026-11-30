using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("post_tags")]
[Index(nameof(PostId), Name = "IX_PostTags_PostId")]
[Index(nameof(TagId), Name = "IX_PostTags_TagId")]
public partial class PostTag
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("post_id")]
    public int PostId { get; set; }
    
    [Column("tag_id")]
    public int TagId { get; set; }

    [ForeignKey("PostId")]
    [InverseProperty("PostTags")]
    public virtual Post? Post { get; set; }
    
    [ForeignKey("TagId")]
    [InverseProperty("PostTags")]
    public virtual Tag? Tag { get; set; }
}
