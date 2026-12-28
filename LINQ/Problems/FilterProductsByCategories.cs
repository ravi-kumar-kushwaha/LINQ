using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using LINQ.Model;

namespace LINQ.Problems
{
    public static class FilterProductsByCategories
    {
        public static void filterProductsByCategories(List<Product> products, List<string> categories)
        {
            /*
            Requirements
                Accept a list of category names.
                Return products belonging to any specified category.
                Include only active products.
                Include only products with available stock.
                Sort by category alphabetically, then by price ascending.
                Return only Id, Name, Category, and Price.
            */

            var filteredProductByCategory = products
    .Where(p => p.IsActive
             && p.Stock > 0
             && categories.Contains(p.Category))
    .OrderBy(p => p.Category)
    .ThenBy(p => p.Price)
    .Select(p => new
    {
        p.Id,
        p.Name,
        p.Category,
        p.Price
    })
    .ToList();

            foreach (var p in filteredProductByCategory)
            {
                Console.WriteLine($"{p.Id} {p.Name} {p.Category} {p.Price}");
            }
        }
    }
}