using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server_rating")]
public partial class DcServerRating
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public int DiscordServerId { get; set; }

    public int UserId { get; set; }

    [MaxLength(255)] 
    public string? Comment { get; set; } = string.Empty;

    public int Rating { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    public virtual DcServer? DiscordServer { get; set; }

    public virtual User? User { get; set; }

    [InverseProperty(nameof(DcServerRatingLike.DcServerRating))]
    public virtual ICollection<DcServerRatingLike> Likes { get; set; } = new List<DcServerRatingLike>();
}
