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
                    new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 55000, IsActive = true, Stock = 10 },
                    new Product { Id = 2, Name = "Mouse", Category = "Accessories", Price = 500, IsActive = true, Stock = 20 },
                    new Product { Id = 3, Name = "Keyboard", Category = "Accessories", Price = 1500, IsActive = false, Stock = 15 },
                    new Product { Id = 4, Name = "Monitor", Category = "Electronics", Price = 12000, IsActive = true, Stock = 0 },
                    new Product { Id = 5, Name = "Headphones", Category = "Accessories", Price = 2500, IsActive = true, Stock = 8 },
                    new Product { Id = 6, Name = "Webcam", Category = "Electronics", Price = 3500, IsActive = true, Stock = 5 }
                };

        }
    }
}