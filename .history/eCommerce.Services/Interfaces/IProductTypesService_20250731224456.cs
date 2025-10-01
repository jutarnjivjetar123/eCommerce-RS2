using System;
using System.Linq.Dynamic.Core;
using eCommerce.Models;

namespace eCommerce.Services.Interfaces;

public interface IProductTypesService
{
    PagedResult<ProductTypesResponse> GetList(ProductTypes)
}
