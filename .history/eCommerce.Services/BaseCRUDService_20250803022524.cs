using System;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using MapsterMapper;

namespace eCommerce.Services;

public class BaseCRUDService<TModel, TSearch, TDbEntity, TInsert, TUpdate>(AppDbContext dbContext, IMapper mapper) : BaseService<TModel, TSearch, TDbEntity>(dbContext, mapper) where TModel : class where TSearch : BaseSearchObject where TDbEntity : class, ICRUDService<TModel, TSearch, TInsert, TUpdate>
{
    public UserResponse Insert(UsersInsertRequest request)
    {
        if (request.Password != request.PasswordConfirmation)
        {
            throw new Exception("Password and password confirmation must be the same");
        }

        User user = new User();
        _mapper.Map(request, user);

        user.PasswordSalt = GenerateSalt();
        user.PasswordHash = GenerateHash(user.PasswordSalt, request.Password);

        _dbContext.Add(user);
        _dbContext.SaveChanges();

        return _mapper.Map<User, UserResponse>(user);
    }
}
