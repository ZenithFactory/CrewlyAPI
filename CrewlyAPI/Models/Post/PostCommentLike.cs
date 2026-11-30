using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("post_comment_likes")]
[Index("CommentId", Name = "POST_COMMENT_LIKES_COMMENTID_TO_COMMENTSID")]
[Index("UserId", Name = "POST_COMMENT_LIKES_USERID_TO_USERSID")]
public partial class PostCommentLike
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
    [InverseProperty("PostCommentLikes")]
    public virtual PostComment Comment { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("PostCommentLikes")]
    public virtual User User { get; set; } = null!;
}
