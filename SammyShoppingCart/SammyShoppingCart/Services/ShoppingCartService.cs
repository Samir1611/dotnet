using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using SammyShoppingCart.Models;

namespace SammyShoppingCart.Services
{
    public class ShoppingCartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string SessionKey = "Cart";

        public ShoppingCartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public List<CartItem> GetCart()
        {
            var session = _httpContextAccessor.HttpContext!.Session;
            var cartJson = session.GetString(SessionKey);
            return string.IsNullOrEmpty(cartJson)
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(cartJson)!;
        }

        public void SaveCart(List<CartItem> cart)
        {
            var session = _httpContextAccessor.HttpContext!.Session;
            var cartJson = JsonConvert.SerializeObject(cart);
            session.SetString(SessionKey, cartJson);
        }

        public void AddToCart(Product product)
        {
            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(x => x.Product.Id == product.Id);
            if (existingItem != null)
                existingItem.Quantity++;
            else
                cart.Add(new CartItem { Product = product, Quantity = 1 });
            SaveCart(cart);
        }

        public void RemoveFromCart(int productId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.Product.Id == productId);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }
        }
    }
}