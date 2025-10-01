using System;

namespace eCommerce.Models;

public class ProductTypesResponse
{
     public int ProductTypeId { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}
