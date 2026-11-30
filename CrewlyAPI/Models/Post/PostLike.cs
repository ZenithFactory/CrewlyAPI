using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("post_likes")]
[Index("PostId", Name = "POST_LIKES_POSTID_TO_POSTSID")]
[Index("UserId", Name = "POST_LIKES_USERID_TO_USERID")]
public partial class PostLike
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("PostID")]
    public int PostId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("PostId")]
    [InverseProperty("PostLikes")]
    public virtual Post Post { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("PostLikes")]
    public virtual User User { get; set; } = null!;
}
