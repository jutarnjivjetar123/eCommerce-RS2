using System;

namespace eCommerce.Models.SearchObjects;

public class ProductTypesSearchObject : BaseSearchObject
{
    public string? NameGTE { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
}
