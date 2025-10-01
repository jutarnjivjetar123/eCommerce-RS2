using System;
using MapsterMapper;

namespace eCommerce.Services;

public class BaseCRUDService<TModel, TSearch, TDbEntity> : BaseService<TModel, TSearch, TDbEntity> where TModel : class 
{
    public BaseCRUDService(AppDbContext dbContext, IMapper mapper) : base(dbContext, mapper)
    {
    }
}
