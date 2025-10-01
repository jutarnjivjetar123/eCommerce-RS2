using System;
using eCommerce.Models;
using eCommerce.Models.Entities;
using eCommerce.Models.Requests;
using eCommerce.Models.SearchObjects;

namespace eCommerce.Services.Interfaces;

public interface IProductsService : ICRUDService<ProductResponse, ProductsSearchObject, ProductInsertRequest, ProductUpdateRequest>
{
    
}
