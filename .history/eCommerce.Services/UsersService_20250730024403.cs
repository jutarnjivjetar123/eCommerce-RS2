using System;
using eCommerce.Models;
using eCommerce.Services.Interfaces;

namespace eCommerce.Services;

public class UsersService(AppDbContext dbContext) : IUsersService
{
    public List<User> GetList()
    {
        
    }
}
