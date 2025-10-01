using System;
using eCommerce.Models;
using eCommerce.Models.Entities;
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

        result = _mapper.Map<List<Models.User>>(list, result);

        return result;
    }
}
