using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server_comments")]
[Index("DcserverId", Name = "DCSERVERCOMMENTS_DCSERVERID_TO_DC_SERVERID")]
[Index("UserId", Name = "DCSERVERCOMMENTS_USERID_TO_USERID")]
public partial class DcServerComment
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [Column("DCServerID")]
    public int DcserverId { get; set; }

    [StringLength(2048)]
    public string Text { get; set; } = null!;

    [Column()]
    public DateTime Date { get; set; }

    [InverseProperty("Comment")]
    public virtual ICollection<DcServerCommentLike> DcServerCommentLikes { get; set; } = new List<DcServerCommentLike>();

    [ForeignKey("DcserverId")]
    [InverseProperty("DcServerComments")]
    public virtual DcServer Dcserver { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("DcServerComments")]
    public virtual User User { get; set; } = null!;
}
