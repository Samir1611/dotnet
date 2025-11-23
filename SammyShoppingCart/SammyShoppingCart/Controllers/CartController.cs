using Microsoft.AspNetCore.Mvc;
using SammyShoppingCart.Models;
using SammyShoppingCart.Services;

namespace SammyShoppingCart.Controllers
{
    public class CartController : Controller
    {
        private readonly ShoppingCartService _cartService;

        public CartController(ShoppingCartService cartService)
        {
            _cartService = cartService;
        }

        private static readonly List<Product> Products = new()
        {
            new Product { Id = 1, Name = "Laptop", Price = 1000 },
            new Product { Id = 2, Name = "Phone", Price = 600 },
            new Product { Id = 3, Name = "Headphones", Price = 120 }
        };

        public IActionResult Index()
        {
            var cart = _cartService.GetCart();
            ViewBag.Products = Products;
            return View(cart);
        }

        public IActionResult Add(int id)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            if (product != null)
                _cartService.AddToCart(product);
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            _cartService.RemoveFromCart(id);
            return RedirectToAction("Index");
        }
    }
}