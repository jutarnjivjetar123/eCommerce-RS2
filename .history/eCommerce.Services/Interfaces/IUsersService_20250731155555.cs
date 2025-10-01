using System;
using eCommerce.Models;
using eCommerce.Models.Requests;

namespace eCommerce.Services.Interfaces;

public interface IUsersService
{
    List<UserResponse> GetList(UsersSearchObject request);
    UserResponse Insert(UsersInsertRequest request);
    UserResponse Update(int id, UsersUpdateRequest request);
}
