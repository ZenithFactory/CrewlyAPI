using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("shop_gift_transfers")]
[Index("PurchasedItemId", Name = "purchased_item_id", IsUnique = true)]
public partial class ShopGiftTransfer
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("purchased_item_id")]
    public int PurchasedItemId { get; set; }

    [Column("status")]
    public string? Status { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("transferred_at")]
    public DateTime? TransferredAt { get; set; }

    [ForeignKey("PurchasedItemId")]
    [InverseProperty("ShopGiftTransfer")]
    public virtual UserPurchasedItem PurchasedItem { get; set; } = null!;
}
