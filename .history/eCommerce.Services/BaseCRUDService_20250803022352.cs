using System;
using eCommerce.Models.SearchObjects;
using MapsterMapper;

namespace eCommerce.Services;

public class BaseCRUDService<TModel, TSearch, TDbEntity> : BaseService<TModel, TSearch, TDbEntity> where TModel : class where TSearch : BaseSearchObject where TD
{
    public BaseCRUDService(AppDbContext dbContext, IMapper mapper) : base(dbContext, mapper)
    {
    }
}
