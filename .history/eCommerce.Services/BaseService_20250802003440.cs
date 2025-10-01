using System;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class BaseService(
    AppDbContext dbContext,
    IMapper mapper
    ) : IService
{
    public AppDbContext _dbContext = dbContext;
    public IMapper _mapper = mapper;

    
}
