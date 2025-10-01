using System;
using eCommerce.Models.Entities;
using eCommerce.Services.Interfaces;

namespace eCommerce.Services;

public class ProductService(AppDbContext dbContext) : IProductService
{

    private readonly AppDbContext _dbContext = dbContext;

    public List<Product> GetList()
    {
        var list = dbContext.Products.ToList();

        return list;
    }
}
