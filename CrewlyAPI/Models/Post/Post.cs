using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("posts")]
[Index("ServerId", Name = "POSTS_GAMESERVERS_TO_GAMESERVERSID")]
[Index("UserId", Name = "POSTS_USER_TO_USERS")]
[Index("GameId", Name = "POST_GAME_TO_GAMES")]
public partial class Post
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(1024)]
    public string Body { get; set; } = null!;

    [StringLength(255)]
    public string Type { get; set; } = null!;

    public DateTime Date { get; set; }

    public DateTime? LastModified { get; set; }

    public bool Highlighted { get; set; }

    [Column("Highlighted_Timestamp")]
    public DateTime? HighlightedTimestamp { get; set; }

    public bool Deleted { get; set; }

    public bool Suspended { get; set; }

    [Column("GameID")]
    public int? GameId { get; set; }

    [Column("ServerID")]
    public int? ServerId { get; set; }

    [Column("DiscordID")]
    public int? DiscordId { get; set; }

    [StringLength(64)]
    public string? Title { get; set; }

    public int? Likes { get; set; }

    public bool HideDiscord { get; set; }

    [StringLength(255)]
    public string? Attachment { get; set; }

    public int Views { get; set; } = 0;

    public float BaseScore { get; set; } = 0;

    [ForeignKey("GameId")]
    [InverseProperty("Posts")]
    public virtual Game? Game { get; set; }

    [ForeignKey("DiscordId")]
    public virtual DcServer? DiscordServer { get; set; }

    [InverseProperty("Post")]
    public virtual ICollection<PostComment> PostComments { get; set; } = new List<PostComment>();

    [InverseProperty("Post")]
    public virtual ICollection<PostLike> PostLikes { get; set; } = new List<PostLike>();

    [ForeignKey("ServerId")]
    [InverseProperty("Posts")]
    public virtual Gameserver? Server { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Posts")]
    public virtual User User { get; set; } = null!;

    [InverseProperty("Post")]
    public virtual ICollection<PostShare> PostShares { get; set; } = new List<PostShare>();

    [InverseProperty("Post")]
    public virtual ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();

    [InverseProperty("Post")]
    public virtual ICollection<ReportedPost> ReportedPosts { get; set; } = new List<ReportedPost>();
}
