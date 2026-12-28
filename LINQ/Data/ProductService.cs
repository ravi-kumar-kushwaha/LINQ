using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LINQ.Model;

namespace LINQ.Data
{
    public static class ProductService
    {
        public static List<Product> GetProducts()
        {
            return new List<Product>
                {
                    new Product { Id = 1, Name = "Laptop", Price = 55000, IsActive = true, Stock = 10 },
                    new Product { Id = 2, Name = "Mouse", Price = 500, IsActive = true, Stock = 20 },
                    new Product { Id = 3, Name = "Keyboard", Price = 1500, IsActive = false, Stock = 15 },
                    new Product { Id = 4, Name = "Monitor", Price = 12000, IsActive = true, Stock = 0 },
                    new Product { Id = 5, Name = "Headphones", Price = 2500, IsActive = true, Stock = 8 },
                    new Product { Id = 6, Name = "Webcam", Price = 3500, IsActive = true, Stock = 5 }
                };

        }
    }
}