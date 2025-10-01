using System;
using eCommerce.Models;
using eCommerce.Models.Entities;
using eCommerce.Models.Requests;
using eCommerce.Services.Interfaces;
using MapsterMapper;
using Microsoft.Identity.Client;

namespace eCommerce.Services;

public class UsersService(AppDbContext dbContext, IMapper mapper) : IUsersService
{
    private readonly AppDbContext _dbContext = dbContext;
    private readonly IMapper _mapper = mapper;
    public List<Models.User> GetList()
    {
        List<Models.User> result = new List<Models.User>();

        var list = _dbContext.Users.ToList();

        result = _mapper.Map(list, result);

        return result;
    }

    public Models.User Insert(UserInsertRequest request)
    {
        if (request.Password != request.PasswordConfirmation)
        {
            throw new Exception("Password and password confirmation must be the same");
        }

        
    }
}
