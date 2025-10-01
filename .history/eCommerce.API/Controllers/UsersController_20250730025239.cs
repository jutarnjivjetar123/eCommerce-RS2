using eCommerce.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IUsersService) : ControllerBase
    {
        [HttpGet]
        public List<User> GetList()
        { 
            
        }
    }
}
