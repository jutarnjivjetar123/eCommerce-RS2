using System;
using System.Linq.Dynamic.Core;
using eCommerce.Models;
using eCommerce.Models.SearchObjects;

namespace eCommerce.Services.Interfaces;

public interface IProductTypesService
{
    PagedResult<ProductTypesResponse> GetList(ProductTypesSearchObject searchObject);
}
