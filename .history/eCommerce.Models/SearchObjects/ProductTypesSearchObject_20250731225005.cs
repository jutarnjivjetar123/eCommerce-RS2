using System;

namespace eCommerce.Models.SearchObjects;

public class ProductTypesSearchObject
{
    public string? NameGTE { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}
