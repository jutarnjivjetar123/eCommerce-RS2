using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eCommerce.Models.Entities;

[Table("Products")]
public class Product
{
    [Key]
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ProductNumber { get; set; } = string.Empty;
    public decimal Price { get; set; } = 0.0m;
    public byte[]? Image { get; set; } = null;
    public byte[]? ThumbnailImage { get; set; } = null;
    public bool? Status { get; set; } = null;
    public string? StateMachine { get; set; } = null;


}
