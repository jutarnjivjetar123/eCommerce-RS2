using System;
using System.Runtime.InteropServices;
using eCommerce.Models;
using eCommerce.Models.Entities;
using eCommerce.Models.Requests;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class ProductsService : BaseCRUDService<ProductResponse, ProductsSearchObject, Product, ProductInsertRequest, ProductUpdateRequest>, IProductsService
{
    public ProductsService(AppDbContext context, IMapper mapper) : base(context, mapper)
    {
    }

    public override IQueryable<Product> AddFilter(ProductsSearchObject search, IQueryable<Product> query)
    {
        var filteredQuery = base.AddFilter(search, query);

        if (!string.IsNullOrEmpty(search.FTS))
        {
            filteredQuery = filteredQuery.Where(x => x.Name.Contains(search.FTS));
        }

        return filteredQuery;
    }

    public override void BeforeInsert(ProductInsertRequest request, Product entity)
    {
        //TODO: throw exception if product code is existing
        base.BeforeInsert(request, entity);
    }
}
