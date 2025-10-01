using System;
using eCommerce.Services.Interfaces;

namespace eCommerce.Services;

public class BaseService : IService
{
    public BaseService(
        AppDbContext dbContext,
        
    ) { }
}
