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

public interface IUsersService1
{
    static abstract string GenerateHash(string salt, string password);
    static abstract string GenerateSalt();
    IQueryable<User> AddFilter(UsersSearchObject search, IQueryable<User> query);
    void BeforeInsert(UsersInsertRequest request, User entity);
    void BeforeUpdate(UsersUpdateRequest request, User entity);
}

public class UsersService(AppDbContext dbContext, IMapper mapper) : BaseCRUDService<UserResponse, UsersSearchObject, User, UsersInsertRequest, UsersUpdateRequest>(dbContext, mapper), IUsersService1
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


    public override void BeforeInsert(UsersInsertRequest request, User entity)
    {
        if (request.Password != request.PasswordConfirmation)
        {
            throw new Exception("Password and password confirmation must be the same");
        }

        entity.PasswordSalt = GenerateSalt();
        entity.PasswordHash = GenerateHash(entity.PasswordSalt, request.Password);

        base.BeforeInsert(request, entity);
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

    public override void BeforeUpdate(UsersUpdateRequest request, User entity)
    {
        if (!string.IsNullOrEmpty(request.Password))
        {
            if (request.Password != request.PasswordConfirmation)
            {
                throw new Exception("Password and password confirmation must be the same");
            }

            entity.PasswordSalt = GenerateSalt();
            entity.PasswordHash = GenerateHash(entity.PasswordSalt, request.Password);
        }

        base.BeforeUpdate(request, entity);
    }

}
