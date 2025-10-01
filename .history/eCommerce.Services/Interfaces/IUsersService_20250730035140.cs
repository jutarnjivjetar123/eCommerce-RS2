using System;
using eCommerce.Models;
using eCommerce.Models.Requests;

namespace eCommerce.Services.Interfaces;

public interface IUsersService
{
    List<User> GetList();
    User Insert(UserInsertRequest request);
}
