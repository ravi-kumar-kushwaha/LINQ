
using LINQ.Data;
using LINQ.Problems;

var products = ProductService.GetProducts();
// -----------------------Filter Active and In-Stock Products----------
// FilteredProducts.filteredProducts(products);

// -------------------------Retrieve Top Three Most Expensive Products---------------------
// Top3ExpensiveProducts.top3ExpensiveProducts(products);

// --------------------------Filter Products Within a Price Range-----------------------------
// FilterProductsByPriceRange.filterProductsByPriceRange(products,1000,15000);

// --------------------------------FilterProductsByCategories---------------
List<string> categories = new()
{
    "Electronics",
    "Accessories"
};

// FilterProductsByCategories.filterProductsByCategories(products,categories);

// --------------------------------------------GetMostExpensiveProductByCategory-----------------------
// GetMostExpensiveProductByCategory.FindExpensiveProduct(products);

// ----------------------------------FilterProductsByDynamicCriteria--------------------
FilterProductsByDynamicCriteria.Execute(products,"Electronics",1000,50000,"Monitor");