using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eCommerce.Model.Entities
{
    public class Products
    {
        public int Id { get; set; }  
        public int MyProperty { get; private set; }
    }
}