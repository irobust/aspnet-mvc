using DemoWebApp.Models;

namespace DemoWebApp.Abstract
{
    internal interface IMenuItemRepository
    {
        //public IList<Product> products { get; }

        Product saveProduct(IProductRepository product);

        bool deleteProduct(int productId);

        IList<Product> getProducts();
    }
}