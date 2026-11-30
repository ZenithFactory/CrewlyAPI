using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("shop_items")]
[Index("ItemKey", Name = "item_key", IsUnique = true)]
public partial class ShopItem
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column("description")]
    [StringLength(500)]
    public string? Description { get; set; }

    [Column("category_id")]
    public int CategoryId { get; set; }

    [Column("type")]
    [StringLength(64)]
    public string Type { get; set; } = null!;

    [Column("price")]
    public int Price { get; set; }

    [Column("item_key")]
    [StringLength(100)]
    public string ItemKey { get; set; } = null!;

    [Column("is_custom")]
    public bool IsCustom { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("ShopItems")]
    public virtual ShopItemCategory Category { get; set; } = null!;

    [InverseProperty("ShopItem")]
    public virtual ICollection<UserPurchasedItem> UserPurchasedItems { get; set; } = new List<UserPurchasedItem>();
}
