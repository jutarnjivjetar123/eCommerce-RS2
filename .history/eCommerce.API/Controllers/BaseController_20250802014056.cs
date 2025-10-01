using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController<TService, TModel, TSearch> : ControllerBase where TService : IService<TModel, TSearch> where TSearch : BaseSearchObject
    {
        protected TService _service;

        public BaseController(TService service)
        {
            _service = service;
        }
    }
}
