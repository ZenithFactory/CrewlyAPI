using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CrewlyAPI.Models;

[Table("shop_item_categories")]
public partial class ShopItemCategory
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("category")]
    [StringLength(64)]
    public string Category { get; set; } = null!;

    [InverseProperty("Category")]
    public virtual ICollection<ShopItem> ShopItems { get; set; } = new List<ShopItem>();
    
    [InverseProperty("Category")]
    public virtual ICollection<UserPurchasedItem> PurchasedItems { get; set; } = new List<UserPurchasedItem>();
}
