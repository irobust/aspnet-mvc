namespace DemoWebApp.Models
{
    public class ShoppingCart: IShoppingCart
    {
        public List<Product> products = new List<Product>();
        public Dictionary<string, int> quantity = new Dictionary<string, int>
        {
            { "Product A", 3 }, { "Product B", 10}
        };

        public List<Product> getAllProducts()
        {
            return this.products;
        }
    }
}