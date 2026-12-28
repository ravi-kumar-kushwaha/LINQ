using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LINQ.Model;

namespace LINQ.Problems
{
    public static class FilterProductsByPriceRange
    {
        public static void filterProductsByPriceRange(List<Product> products,decimal p1,decimal p2)
        {
            /*
                an e-commerce application needs a price filter. 
                Requirements: 
                Return products priced between ₹1,000 and ₹15,000, inclusive.
                Include only active products.
                Include only products with available stock.
                Sort by price in ascending order.
                Return only Id, Name, and Price.
            */

            var filteredProducts = products.Where(p=>p.IsActive && p.Price >= p1 && p.Price<=p2 && p.Stock > 0).OrderBy(p => p.Price).Select(p => new
            {
                p.Id,
                p.Name,
                p.Price
            }).ToList();

            foreach(var p in filteredProducts)
            {
                Console.WriteLine(p.Id +" "+ p.Name +" "+ p.Price);
            }
        }
    }
}