using DemoWebApp.Models;

namespace DemoWebApp.Extensions
{
    public static class TotalPricesExtension
    {
        public static decimal TotalPrice(this IShoppingCart cart)
        {
            decimal total = 0M;
            foreach(Product product in cart.getAllProducts())
            {
                if (product.price.HasValue)
                {
                    total += product.price ?? 0M;
                }
            }
            return total;
        }
    }
}
