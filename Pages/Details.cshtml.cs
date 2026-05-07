using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AdvancedRazorApp.Models;

namespace AdvancedRazorApp.Pages
{
    public class DetailsModel : PageModel
    {
        public Product? DisplayProduct { get; set; }

        // The "id" inside the parenthesis comes directly from the URL!
        public void OnGet(int id)
        {
            // Search our list for the product with the matching ID
            DisplayProduct = ProductsModel._productList.Find(p => p.ProductID == id);
        }
    }
}