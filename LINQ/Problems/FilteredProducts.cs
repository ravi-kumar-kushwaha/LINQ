using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LINQ.Model;

namespace LINQ.Problems
{
    public static class FilteredProducts
    {
        public static void filteredProducts(List<Product> products)
        {
            /*
  1-
  Product must be active.
  Product price must be greater than ₹1,000.
  Product must have stock available.
  Sort products by price in ascending order.
  Return only Id, Name, and Price.
  */

            var filteredProducts = products.Where(p => p.IsActive && p.Price > 1000 && p.Stock > 0).OrderBy(p => p.Price).Select(p => new
            {
                p.Id,
                p.Name,
                p.Price
            }).ToList();

            foreach (var p in filteredProducts)
            {
                // Console.WriteLine(p);
                Console.WriteLine(p.Id +" "+ p.Name +" "+ p.Price);
            }
        }
    }
}