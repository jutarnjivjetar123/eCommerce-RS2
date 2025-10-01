using System;
using eCommerce.Models;
using eCommerce.Services.Interfaces;

namespace eCommerce.Services;

public class UsersService(AppDbContext dbContext) : IUsersService
{
    private readonly AppDbContext _dbContext = dbContext;
    public List<User> GetList()
    {
        
    }
}
