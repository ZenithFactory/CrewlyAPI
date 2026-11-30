using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("dc_server_rating_likes")]
public partial class DcServerRatingLike
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int UserId { get; set; }
    
    public int DcServerRatingId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(DcServerRatingId))]
    [InverseProperty(nameof(DcServerRating.Likes))]
    public virtual DcServerRating DcServerRating { get; set; } = null!;
}