using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eCommerce.Models.Entities;

[Table("ProductTypes")]
public class ProductType
{
    [Key]
    public int ProductTypeId { get; set; }

    [Required, MaxLength(50)]
    public 
}
