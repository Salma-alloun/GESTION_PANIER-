using GESTION_PANIER.Data;
using GESTION_PANIER.Models.Session;
using GESTION_PANIER.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using projetwebtestmigration.Models;

namespace GESTION_PANIER.Pages.Products
{
    public class PublicIndexModel : PageModel
    {
        private readonly GESTION_PANIERContext _context;
        private readonly CartSessionService _cartService;

        public PublicIndexModel(GESTION_PANIERContext context, CartSessionService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        public IList<Product> Product { get; set; } = new List<Product>();
        public int CartCount { get; set; }

        public async Task OnGetAsync(string? search)
        {
            IQueryable<Product> query = _context.Product.Include(p => p.Category);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search));
            }

            Product = await query.ToListAsync();

            var cart = _cartService.GetCart();
            CartCount = cart.Items.Where(i => !i.SavedForLater).Sum(i => i.Quantity);
        }

        public IActionResult OnPostAdd(int productId)
        {
            _cartService.AddToCart(productId);

            // Redirection vers le panier
            return RedirectToPage("/Carts/Index");
        }
    }
}
