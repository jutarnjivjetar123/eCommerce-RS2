using System;
using System.Runtime.InteropServices;
using eCommerce.Models;
using eCommerce.Models.Entities;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class ProductsService(AppDbContext dbContext, IMapper mapper) : IProductsService
{

    private readonly AppDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;


    public List<ProductResponse> GetList(ProductsSearchObject request)
    {


        var result = new List<ProductResponse>();

        var query = dbContext.Products.AsQueryable();

        if (!string.IsNullOrEmpty(request.FTS))
        {
            query = query.Where(x => x.Name.Contains(request.FTS.Trim()) || x.ProductNumber.Contains(request.FTS.Trim()));
        }

        if (request.Page.HasValue && request.PageSize.HasValue)
        {
            query = query.Skip(request.Page.Value * request.PageSize.Value).Take(request.PageSize.Value);
        }

        var list = query.ToList();
        result = _mapper.Map(list, result);
        return result;
    }
}
