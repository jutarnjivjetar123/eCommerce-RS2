using System;
using eCommerce.Models.Entities;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class ProductService(AppDbContext dbContext, IMapper mapper) : IProductService
{

    private readonly AppDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;

    public AppDbContext DbContext => _dbContext;

    public List<Models.Products> GetList()
    {
        var list = dbContext.Products.ToList();

        var result = new List<Models.Products>();
        list.ForEach(
            item =>
            {
                result.Add(
                    new Models.Products
                    {
                        ProductId = item.ProductId,
                        Name = item.Name,
                        Price = item.Price
                    }
                );
            }
        );
        return result;
    }
}
