using System;
using System.Runtime.InteropServices;
using eCommerce.Models;
using eCommerce.Models.Entities;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class ProductsService(AppDbContext dbContext, IMapper mapper) : BaseService<ProductResponse, ProductsSearchObject, Product>, IProductsService
{

    private readonly AppDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;

    Product? IService<Product, ProductsSearchObject>.GetById(int id)
    {
        throw new NotImplementedException();
    }

    PagedResult<Product> IService<Product, ProductsSearchObject>.GetPaged(ProductsSearchObject search)
    {
        throw new NotImplementedException();
    }
}
