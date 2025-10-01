using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eCommerce.Services.Interfaces
{
    public interface IProductsService
    {
        List<Product> GetProducts();
    }
}