using System;
using eCommerce.Models;
using eCommerce.Models.Entities;

namespace eCommerce.Services.Interfaces;

public interface IProductsService
{
    List<ProductResponse> GetList(ProductsSearchObject);
}
