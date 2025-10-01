using System;

namespace eCommerce.Models.Requests;

public class ProductTypeUpsertRequest
{
    public int ProductTypeId { get; set; }
    public string Name { get; set; }
}
