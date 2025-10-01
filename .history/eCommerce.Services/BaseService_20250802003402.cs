using System;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class BaseService : IService
{
    public 
    public BaseService(
        AppDbContext dbContext,
        IMapper mapper
    )
    { }
}
