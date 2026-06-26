using DemoWebApp.Abstract;

namespace DemoWebApp.Models
{
    public class MenuItemRepository : IMenuItemRepository
    {
        public IList<Product> products = new List<Product>() {
            new Product{ name="Product A", id=1 },
            new Product{ name="Product B", id=2 },
            new Product{ name="Product C", id=3 },
            new Product{ name="Product D", id=4 }
        };

        public bool deleteProduct(int position)
        {
            products.RemoveAt(position);
            return true;
        }

        public IList<Product> getProducts()
        {
            return products;
        }

        public Product saveProduct(IProductRepository product)
        {
            products.Append<Product>((Product) product);
            return (Product) product;
        }

    }
}
