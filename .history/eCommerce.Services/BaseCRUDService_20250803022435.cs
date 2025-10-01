using System;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class BaseCRUDService<TModel, TSearch, TDbEntity, TInsert, TUpdate> : BaseService<TModel, TSearch, TDbEntity> where TModel : class where TSearch : BaseSearchObject where TDbEntity : class, ICRUDService<TModel, TSearch, TInsert, TUpdate>
{
    public BaseCRUDService(AppDbContext dbContext, IMapper mapper) : base(dbContext, mapper)
    {
    }
}
