using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LINQ.Model;

namespace LINQ.Problems
{
    public static class FilterProductsByDynamicCriteria
    {
        public static void Execute(
            List<Product> products,
            string? category,
            decimal? minPrice,
            decimal? maxPrice,
            string? searchKeyword)
        {
            if (minPrice.HasValue &&
                maxPrice.HasValue &&
                minPrice.Value > maxPrice.Value)
            {
                Console.WriteLine("Invalid price range");
                return;
            }

            var filteredProducts = products
                .Where(p => p.IsActive && p.Stock > 0);

            if (!string.IsNullOrWhiteSpace(category))
            {
                filteredProducts = filteredProducts
                    .Where(p => p.Category.Equals(
                        category,
                        StringComparison.OrdinalIgnoreCase));
            }

            if (minPrice.HasValue)
            {
                filteredProducts = filteredProducts
                    .Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                filteredProducts = filteredProducts
                    .Where(p => p.Price <= maxPrice.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                filteredProducts = filteredProducts
                    .Where(p => p.Name.Contains(
                        searchKeyword,
                        StringComparison.OrdinalIgnoreCase));
            }

            foreach (var p in filteredProducts)
            {
                Console.WriteLine(
                    $"{p.Id} {p.Name} {p.Price} {p.Category}");
            }
        }
    }
}