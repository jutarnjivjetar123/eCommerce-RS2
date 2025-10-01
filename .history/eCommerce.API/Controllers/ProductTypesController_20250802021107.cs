using eCommerce.Models;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductTypesController : BaseController<ProductTypesResponse, ProductTypesSearchObject>
    {
        public ProductTypesController(IService<ProductTypesResponse, ProductTypesSearchObject> service) : base(service)
        {
        }
    }
}
