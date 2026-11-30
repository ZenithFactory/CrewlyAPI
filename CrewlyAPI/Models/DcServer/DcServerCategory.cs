using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("dc_server_categories")]
[Index("Name", Name = "Name", IsUnique = true)]
public partial class DcServerCategory
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(64)]
    public string Name { get; set; } = null!;

    [InverseProperty("Category")]
    public virtual ICollection<DcServer> DcServers { get; set; } = new List<DcServer>();
}
