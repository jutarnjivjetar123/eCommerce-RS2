using System;
using System.ComponentModel.DataAnnotations;

namespace eCommerce.Models.Requests;

public class ProductInsertRequest
{
   

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string ProductNumber { get; set; } = string.Empty;

    [Required]
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; } = 0.0m;

    [Required]
    public int ProductTypeId { get; set; }
    


    [Required]
    public int UnitOfMeasureId { get; set; }


}
