using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OnlineShopBlazor.Models.Db;

[Keyless]
public partial class BestSellingTemp
{
    public int ProductId { get; set; }

    public int Count { get; set; }

    [StringLength(200)]
    public string? Title { get; set; }

    [Column(TypeName = "money")]
    public decimal? Price { get; set; }

    [Column(TypeName = "money")]
    public decimal? Discount { get; set; }

    [StringLength(50)]
    public string? Image { get; set; }

    public int? Qty { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    public int OrderId { get; set; }
}
