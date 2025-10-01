using eCommerce.Models;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductTypesController(IProductTypesService productTypesService) : ControllerBase
    {
        private readonly IProductTypesService _productTypesService = productTypesService;

        [HttpGet]
        public PagedResult<ProductTypesResponse> GetList([FromQuery] ProductTypesSearchObject searchObject)
        { 
            
            return _productTypesService.GetList()
        }
    }
}
