using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("post_comments")]
[Index("PostId", Name = "POST_COMMENTS_POST_TO_POSTS")]
[Index("UserId", Name = "POST_COMMENTS_USER_TO_USERS")]
[Index("ParentCommentId", Name = "parent_comment_id")]
public partial class PostComment
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [Column("PostID")]
    public int PostId { get; set; }

    [StringLength(1028)]
    public string Text { get; set; } = null!;

    public bool Deleted { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [Column("parent_comment_id")]
    public int? ParentCommentId { get; set; }

    [InverseProperty("ParentComment")]
    public virtual ICollection<PostComment> InverseParentComment { get; set; } = new List<PostComment>();

    [ForeignKey("ParentCommentId")]
    [InverseProperty("InverseParentComment")]
    public virtual PostComment? ParentComment { get; set; }

    [ForeignKey("PostId")]
    [InverseProperty("PostComments")]
    public virtual Post Post { get; set; } = null!;

    [InverseProperty("Comment")]
    public virtual ICollection<PostCommentLike> PostCommentLikes { get; set; } = new List<PostCommentLike>();

    [ForeignKey("UserId")]
    [InverseProperty("PostComments")]
    public virtual User User { get; set; } = null!;
}
