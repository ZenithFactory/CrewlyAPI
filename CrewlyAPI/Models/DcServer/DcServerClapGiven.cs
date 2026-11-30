using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server_clap_given")]
[Index("DcserverId", Name = "DCSERVERCLAPGIVEN_DCSERVERID_TO_DCSERVER_ID")]
[Index("UserId", Name = "DCSERVERCLAPGIVEN_USERID_TO_USERS_ID")]
public partial class DcServerClapGiven
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("DCServerID")]
    public int DcserverId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    [Column()]
    public DateTime Date { get; set; }

    [ForeignKey("DcserverId")]
    [InverseProperty("DcServerClapGivens")]
    public virtual DcServer Dcserver { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("DcServerClapGivens")]
    public virtual User User { get; set; } = null!;
}
