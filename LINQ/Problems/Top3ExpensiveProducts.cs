using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LINQ.Model;

namespace LINQ.Problems
{
    public static class Top3ExpensiveProducts
    {
        public static void top3ExpensiveProducts(List<Product> products)
        {
            /*
                2-
                am e-commerce application needs to display the top 3 most expensive active products. 
                Requirements: 
                Include only active products.
                Include only products with stock greater than zero.
                Sort by price in descending order.
                Return only the top 3 products.
                Return only Name and Price.
                Handle collections containing fewer than 3 products.
            */

            var top3ExpensiveProducts = products.Where(p => p.IsActive && p.Stock > 0).OrderByDescending(p => p.Price).Take(3).Select(p => new
            {
                p.Name,
                p.Price
            }).ToList();

            foreach (var p in top3ExpensiveProducts)
            {
                Console.WriteLine( p.Name +" "+ p.Price);
            }
        }
    }
}