using eCommerce.Models;
using eCommerce.Models.Requests;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUsersService service) : BaseController<UserResponse, UsersSearchObject>(service)
    {

        private readonly IUsersService _usersService = usersService;
        [HttpGet]
        public PagedResult<UserResponse> GetList([FromQuery] UsersSearchObject request)
        {
            return _usersService.GetList(request);
        }

        [HttpPost]
        public UserResponse Insert(UsersInsertRequest request)
        {
            return _usersService.Insert(request);
        }

        [HttpPut("{id}")]
        public UserResponse Update([FromRoute] int id, [FromBody] UsersUpdateRequest request)
        {
            return _usersService.Update(id, request);
        }
    }
}
