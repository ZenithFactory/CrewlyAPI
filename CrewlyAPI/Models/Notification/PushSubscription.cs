using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("push_subscriptions")]
[Index("DeviceToken", Name = "UX_push_subscriptions_DeviceToken", IsUnique = true)]
public partial class PushSubscription
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [StringLength(512)]
    public string DeviceToken { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    [InverseProperty("PushSubscriptions")]
    public virtual User User { get; set; } = null!;
}