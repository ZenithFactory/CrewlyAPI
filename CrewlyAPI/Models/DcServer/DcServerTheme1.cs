using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server_themes")]
public partial class DcServerTheme1
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(64)]
    public string Name { get; set; } = null!;

    [StringLength(64)]
    public string ClassName { get; set; } = null!;

    [InverseProperty("DcserverTheme")]
    public virtual ICollection<DcServerTheme> DcServerThemes { get; set; } = new List<DcServerTheme>();
}
