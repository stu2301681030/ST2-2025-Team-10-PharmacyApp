using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using PharmacyApp.Models;

namespace PharmacyApp.Services
{
    public interface ICartService
    {
        void AddToCart(Medicine medicine);
        List<Medicine> GetCart();
        void ClearCart();
    }

    public class CartService : ICartService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CartSessionKey = "Cart";

        public CartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void AddToCart(Medicine medicine)
        {
            var cart = GetCart();
            cart.Add(medicine);
            SaveCart(cart);
        }

        public List<Medicine> GetCart()
        {
            var session = _httpContextAccessor.HttpContext.Session;
            var data = session.GetString(CartSessionKey);
            return data == null ? new List<Medicine>() : JsonConvert.DeserializeObject<List<Medicine>>(data)!;
        }

        public void ClearCart()
        {
            _httpContextAccessor.HttpContext.Session.Remove(CartSessionKey);
        }

        private void SaveCart(List<Medicine> cart)
        {
            var session = _httpContextAccessor.HttpContext.Session;
            session.SetString(CartSessionKey, JsonConvert.SerializeObject(cart));
        }
    }
}
