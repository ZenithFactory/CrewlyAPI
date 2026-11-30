using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("purchased_items")]
[Index("ShopItemId", Name = "shop_item_id")]
[Index("UserId", Name = "user_id")]
[Index("CategoryId", Name = "category_id")]
public partial class UserPurchasedItem
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_id")]
    public int UserId { get; set; }

    [Column("shop_item_id")]
    public int ShopItemId { get; set; }

    [Column("category_id")]
    public int CategoryId { get; set; }

    [Column("target_id")]
    public int TargetId { get; set; }

    [Column("purchased_at")]
    public DateTime? PurchasedAt { get; set; }

    [Column("is_active")]
    public bool? IsActive { get; set; }

    [Column("custom_data")]
    public string? CustomData { get; set; }

    [InverseProperty("PurchasedItem")]
    public virtual ShopGiftTransfer? ShopGiftTransfer { get; set; }

    [ForeignKey("ShopItemId")]
    [InverseProperty("UserPurchasedItems")]
    public virtual ShopItem ShopItem { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("UserPurchasedItems")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("CategoryId")]
    [InverseProperty("PurchasedItems")]
    public virtual ShopItemCategory Category { get; set; } = null!;
}
