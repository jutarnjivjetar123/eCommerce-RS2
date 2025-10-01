using System;
using eCommerce.Models;
using eCommerce.Models.Requests;
using eCommerce.Models.SearchObjects;

namespace eCommerce.Services.Interfaces;

public interface IUsersService : ICRUDService<UserResponse, UsersSearchObject, UsersInsertRequest, UsersUpdateRequest>
{
}
