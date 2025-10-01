using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eCommerce.Models;
using eCommerce.Models.Entities;
using eCommerce.Models.SearchObjects;
using eCommerce.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController(IProductsService productService) : ControllerBase
    {
        private readonly IProductsService _productService = productService;
        [HttpGet]
        public List<ProductResponse> GetList([FromQuery] ProductsSearchObject searchObject)
        {
            return _productService.GetList(searchObject);
        }
    }
}