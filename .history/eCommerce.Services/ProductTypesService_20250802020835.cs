using System;
using eCommerce.Models;
using eCommerce.Models.Entities;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class ProductTypesService(AppDbContext dbContext, IMapper mapper) : BaseService<ProductTypesResponse, ProductTypesSearchObject, ProductType> IProductTypesService
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;

    public PagedResult<ProductTypesResponse> GetList(ProductTypesSearchObject searchObject)
    {
        List<ProductTypesResponse> result = [];

        var query = _dbContext.ProductTypes.AsQueryable();

        if (!string.IsNullOrEmpty(searchObject.NameGTE))
        {
            query = query.Where(x => x.Name.Contains(searchObject.NameGTE));
        }

        int count = query.Count();

        if (searchObject.Page.HasValue && searchObject.PageSize.HasValue)
        {
            query = query.Skip(searchObject.PageSize.Value * searchObject.Page.Value).Take(searchObject.PageSize.Value);
        }


        var list = query.ToList();

        var resultList = _mapper.Map(list, result);



        var response = new PagedResult<ProductTypesResponse>
        {
            Count = count,
            ResultList = resultList,
        };


        return response;


    }
}
