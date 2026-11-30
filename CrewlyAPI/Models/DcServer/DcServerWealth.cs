using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server_wealth")]
[Index("DcserverId", Name = "DCSERVERWEALTH_TO_DCSERVER_ID")]
public partial class DcServerWealth
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("DCServerID")]
    public int DcserverId { get; set; }

    public int Claps { get; set; }

    public int Blups { get; set; }

    [ForeignKey("DcserverId")]
    [InverseProperty("DcServerWealths")]
    public virtual DcServer Dcserver { get; set; } = null!;
}
