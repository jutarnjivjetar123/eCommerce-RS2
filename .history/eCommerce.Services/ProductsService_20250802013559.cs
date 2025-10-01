using System;
using System.Runtime.InteropServices;
using eCommerce.Models;
using eCommerce.Models.Entities;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class ProductsService : BaseService<ProductResponse, ProductsSearchObject, Product>, IProductsService
{

    public ProductsService(AppDbContext dbContext, IMapper mapper) : base(dbContext, mapper)
    {

    }

    Product? IService<Product, ProductsSearchObject>.GetById(int id)
    {
        throw new NotImplementedException();
    }

    PagedResult<Product> IService<Product, ProductsSearchObject>.GetPaged(ProductsSearchObject search)
    {
        throw new NotImplementedException();
    }
}
