using System;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class BaseService : IService
{
    public AppDbContext _dbContext;
    public IMapper _mapper;
    public BaseService(
        AppDbContext dbContext,
        IMapper mapper
    )
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }
}
