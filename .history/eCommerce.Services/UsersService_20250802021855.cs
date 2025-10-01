using System;
using System.Buffers;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using eCommerce.Models;
using eCommerce.Models.Entities;
using eCommerce.Models.Requests;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Linq.Dynamic;
using System.Linq.Dynamic.Core;

namespace eCommerce.Services;

public class UsersService(AppDbContext dbContext, IMapper mapper) : BaseService<UserResponse, UsersSearchObject, User>(dbContext, mapper), IUsersService
{
    public override IQueryable<User> AddFilter(UsersSearchObject search, IQueryable<User> query)
    {
        var filteredQuery = base.AddFilter(search, query);

        if (!string.IsNullOrEmpty(search.FirstNameGTE))
        {
            filteredQuery = filteredQuery.Where(x => x.FirstName.StartsWith(search.FirstNameGTE.Trim()));
        }

        if (!string.IsNullOrEmpty(search.LastNameGTE))
        {
            filteredQuery = filteredQuery.Where(x => x.LastName.StartsWith(search.LastNameGTE.Trim()));
        }

        if (!string.IsNullOrEmpty(search.Email))
        {
            filteredQuery = filteredQuery.Where(x => x.Email == search.Email.Trim());
        }

        if (!string.IsNullOrEmpty(search.Username))
        {
            filteredQuery = filteredQuery.Where(x => x.Username == search.Username.Trim());
        }

        if (search.IsUserRolesIncluded)
        {
            filteredQuery = filteredQuery.Include(x => x.UserRoles).ThenInclude(x => x.Role);
        }

        if (!string.IsNullOrEmpty(search.OrderBy))
        {
            try
            {
                filteredQuery = filteredQuery.OrderBy(search.OrderBy);
            }
            catch (System.Exception ex)
            {

                Console.WriteLine(ex);
            }
        }

        return filteredQuery;

    }
    public Models.PagedResult<UserResponse> GetList(UsersSearchObject request)
    {
        List<UserResponse> result = new List<UserResponse>();

        var query = _dbContext.Users.AsQueryable();

        if (!string.IsNullOrEmpty(request.FirstNameGTE))
        {
            query = query.Where(x => x.FirstName.StartsWith(request.FirstNameGTE.Trim()));
        }

        if (!string.IsNullOrEmpty(request.LastNameGTE))
        {
            query = query.Where(x => x.LastName.StartsWith(request.LastNameGTE.Trim()));
        }

        if (!string.IsNullOrEmpty(request.Email))
        {
            query = query.Where(x => x.Email == request.Email.Trim());
        }

        if (!string.IsNullOrEmpty(request.Username))
        {
            query = query.Where(x => x.Username == request.Username.Trim());
        }

        if (request.IsUserRolesIncluded)
        {
            query = query.Include(x => x.UserRoles).ThenInclude(x => x.Role);
        }

        int count = query.Count();


        if (request.Page.HasValue && request.PageSize.HasValue)
        {
            query = query.Skip(request.Page.Value * request.PageSize.Value).Take(request.PageSize.Value);
        }

        if (!string.IsNullOrEmpty(request.OrderBy))
        {
            try
            {
                query = query.OrderBy(request.OrderBy);
            }
            catch (System.Exception ex)
            {

                Console.WriteLine(ex);
            }
        }

        var list = query.ToList();

        var resultList = _mapper.Map(list, result);


        Models.PagedResult<UserResponse> response = new();

        response.Count = count;
        response.ResultList = resultList;

        return response;
    }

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

    public static string GenerateSalt()
    {
        var byteArray = RNGCryptoServiceProvider.GetBytes(16);

        return Convert.ToBase64String(byteArray);

    }

    public static string GenerateHash(string salt, string password)
    {
        byte[] src = Convert.FromBase64String(salt);
        byte[] bytes = Encoding.Unicode.GetBytes(password);
        byte[] dst = new byte[src.Length + bytes.Length];

        System.Buffer.BlockCopy(src, 0, dst, 0, src.Length);
        System.Buffer.BlockCopy(bytes, 0, dst, src.Length, bytes.Length);

        HashAlgorithm algorithm = HashAlgorithm.Create("SHA1");
        byte[] inArray = algorithm.ComputeHash(dst);

        return Convert.ToBase64String(inArray);
    }

    public UserResponse Update(int id, UsersUpdateRequest request)
    {
        var entity = _dbContext.Users.Find(id);

        _mapper.Map(request, entity);

        if (!string.IsNullOrEmpty(request.Password))
        {
            if (request.Password != request.PasswordConfirmation)
            {
                throw new Exception("Password and password confirmation must be the same");
            }

            entity.PasswordSalt = GenerateSalt();
            entity.PasswordHash = GenerateHash(entity.PasswordSalt, request.Password);
        }

        _dbContext.SaveChanges();

        return _mapper.Map<UserResponse>(entity);
    }


}
