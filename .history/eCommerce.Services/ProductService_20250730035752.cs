using System;
using System.Runtime.InteropServices;
using eCommerce.Models.Entities;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class ProductService(AppDbContext dbContext, IMapper mapper) : IProductService
{

    private readonly AppDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;


    public List<Š> GetList()
    {
        var list = dbContext.Products.ToList();

        var result = new List<Š>();

        result = _mapper.Map(list, result);
        return result;
    }
}
