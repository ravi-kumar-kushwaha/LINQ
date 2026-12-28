using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LINQ.Model;

namespace LINQ.Problems
{
    public static class GetMostExpensiveProductByCategory
    {

        public static void FindExpensiveProduct(List<Product> products)
        {
            /*
            Include only active products.
            Include only products with stock greater than zero.
            Group products by category.
            Find the most expensive product in each category.
            Return only Category, Name, and Price.
            Sort the final results by category alphabetically.
            */

            var expensiveProduct = products.Where(p => p.IsActive && p.Stock > 0).GroupBy(p => p.Category).Select(group => group
            .OrderByDescending(p => p.Price)
            .ThenBy(p => p.Id)
            .First()).Select(p => new
            {
                p.Category,
                p.Name,
                p.Price
            }).OrderBy(p => p.Category).ToList();

            foreach (var p in expensiveProduct)
            {
                Console.WriteLine(p.Category + " " + p.Name + " " + p.Price);
            }
        }
    }
}