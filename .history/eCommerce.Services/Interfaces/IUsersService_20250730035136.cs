using System;
using eCommerce.Models;

namespace eCommerce.Services.Interfaces;

public interface IUsersService
{
    List<User> GetList();
    User Insert(UserInsertRequest)
}
