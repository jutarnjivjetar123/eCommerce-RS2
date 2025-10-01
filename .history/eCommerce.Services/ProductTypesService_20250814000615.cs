using System;
using eCommerce.Models;
using eCommerce.Models.Entities;
using eCommerce.Models.Requests;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class ProductTypesService(
    AppDbContext dbContext,
    IMapper mapper
    ) : BaseCRUDService<ProductTypesResponse, ProductTypesSearchObject, ProductType, ProductTypeUpsertRequest, ProductTypeUpsertRequest>(dbContext, mapper), IProductTypesService
{
    
}
