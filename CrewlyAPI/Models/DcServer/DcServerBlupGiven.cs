using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server_blup_given")]
[Index("DcserverId", Name = "DCSERVERBLUPGIVEN_DCSERVERID_TO_DCSERVER_ID")]
[Index("UserId", Name = "DCSERVERBLUPGIVEN_USERID_TO_USERS_ID")]
public partial class DcServerBlupGiven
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
    [InverseProperty("DcServerBlupGivens")]
    public virtual DcServer Dcserver { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("DcServerBlupGivens")]
    public virtual User User { get; set; } = null!;
}
