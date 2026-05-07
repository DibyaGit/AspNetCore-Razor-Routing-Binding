using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AdvancedRazorApp.Models;

namespace AdvancedRazorApp.Pages
{
    public class ProductsModel : PageModel
    {
        // A temporary invisible list to store our products 
        public static List<Product> _productList = new List<Product>();

        // The list we will actually display on the screen
        public List<Product> DisplayProducts { get; set; } = new List<Product>();

        // This links our HTML form to this specific Product
        [BindProperty]
        public Product NewProduct { get; set; } = new Product();

        // This allows users to type multiple categories separated by a comma
        [BindProperty]
        public string? CategoryNames { get; set; }

        public void OnGet()
        {
            // When the page loads, get the list ready to display
            DisplayProducts = _productList;
        }

        public IActionResult OnPost()
        {
            // When the "Add Product" button is clicked, do this:
            NewProduct.ProductID = _productList.Count + 1;

            // Chop up the comma-separated categories and add them
            if (!string.IsNullOrEmpty(CategoryNames))
            {
                var categories = CategoryNames.Split(',');
                foreach (var cat in categories)
                {
                    NewProduct.Categories.Add(new Category { Name = cat.Trim() });
                }
            }

            // Save the new product to our list
            _productList.Add(NewProduct);

            // Refresh the page
            return RedirectToPage();
        }
    }
}