
using LINQ.Data;
using LINQ.Problems;

var products = ProductService.GetProducts();
// -----------------------Filter Active and In-Stock Products----------
// FilteredProducts.filteredProducts(products);

// -------------------------Retrieve Top Three Most Expensive Products---------------------
// Top3ExpensiveProducts.top3ExpensiveProducts(products);

// --------------------------Filter Products Within a Price Range-----------------------------
FilterProductsByPriceRange.filterProductsByPriceRange(products,1000,15000);