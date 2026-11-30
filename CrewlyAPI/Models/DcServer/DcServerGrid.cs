using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CrewlyAPI.Models;

[Table("dc_server_grid")]
public class DcServerGrid
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("server_info_card")]
    public int ServerInfoCard { get; set; } = 1;

    [Required] 
    [Column("news_card")] 
    public int NewsCard { get; set; } = 2;
    
    [Required] 
    [Column("rating_card")] 
    public int RatingCard { get; set; } = 3;
    
    [Required] 
    [Column("send_blup_card")] 
    public int SendBlupCard { get; set; } = 4;
    
    [Required] 
    [Column("comments_card")]
    public int CommentsCard { get; set; } = 5;
}