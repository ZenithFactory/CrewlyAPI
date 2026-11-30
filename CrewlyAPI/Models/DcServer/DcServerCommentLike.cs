using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server_comment_likes")]
[Index("CommentId", Name = "DC_SERVER_COMMENT_LIKES_COMMENTID_TO_DC_SERVER_COMMENTS_ID")]
[Index("UserId", Name = "DC_SERVER_COMMENT_LIKES_USERID_TO_USERS_ID")]
public partial class DcServerCommentLike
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
    [InverseProperty("DcServerCommentLikes")]
    public virtual DcServerComment Comment { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("DcServerCommentLikes")]
    public virtual User User { get; set; } = null!;
}
