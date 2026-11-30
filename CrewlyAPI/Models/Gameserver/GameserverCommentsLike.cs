using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_comments_likes")]
public partial class GameserverCommentsLike
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("CommentID")]
    public int CommentId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("CommentId")]
    [InverseProperty("GameserverCommentLikes")]
    public virtual GameserverComment Comment { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("GameserverCommentLikes")]
    public virtual User User { get; set; } = null!;
}
