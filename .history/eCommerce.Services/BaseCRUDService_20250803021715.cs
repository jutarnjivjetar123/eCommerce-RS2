using System;
using MapsterMapper;

namespace eCommerce.Services;

public class BaseCRUDService<TModel, TSearch, TDbEntity>(AppDbContext dbContext, IMapper mapper) : BaseService<TModel, TSearch, TDbEntity>(dbContext, mapper)
{
}
