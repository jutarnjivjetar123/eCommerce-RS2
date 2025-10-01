using System;
using eCommerce.Models.Entities;
using eCommerce.Services.Interfaces;

namespace eCommerce.Services;

public class ProductService : IProductService
{
    public List<Product> List = new List<Product>()
    { 
        new Product(){
            ProductId = 1,
            Name = "Laptop",
            Price = 
        }
    }
    public List<Product> GetList()
    {
        throw new NotImplementedException();
    }
}
