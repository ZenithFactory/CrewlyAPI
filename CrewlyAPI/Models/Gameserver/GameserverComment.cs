using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("gameserver_comments")]
[Index("GameServerId", Name = "GAMESERVER_COMMENTS_GAMESERVERID_TO_GAMESERVERSID")]
[Index("UserId", Name = "GAMESERVER_COMMENTS_USERID_TO_USERSID")]
public partial class GameserverComment
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int GameServerId { get; set; }

    [StringLength(512)]
    public string Text { get; set; } = null!;

    public int Likes { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [InverseProperty("Comment")]
    public virtual ICollection<GameserverCommentsLike> GameserverCommentLikes { get; set; } = new List<GameserverCommentsLike>();

    [ForeignKey("GameServerId")]
    [InverseProperty("GameserverComments")]
    public virtual Gameserver GameServer { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("GameserverComments")]
    public virtual User User { get; set; } = null!;
}
