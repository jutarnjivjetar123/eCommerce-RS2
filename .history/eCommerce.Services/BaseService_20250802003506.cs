using System;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class BaseService<TModel, TSearch>(
    AppDbContext dbContext,
    IMapper mapper
    ) : IService<TModel, T
{
    public AppDbContext _dbContext = dbContext;
    public IMapper _mapper = mapper;


}
