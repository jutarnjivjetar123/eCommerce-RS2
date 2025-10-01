using System;

namespace eCommerce.Models.SearchObjects;

public class ProductsSearchObject : Base
{
    public string? FTS { get; set; } = string.Empty;
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}
