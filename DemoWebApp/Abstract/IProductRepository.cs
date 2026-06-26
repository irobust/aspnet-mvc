using DemoWebApp.Models;

namespace DemoWebApp.Abstract
{
    public interface IProductRepository
    {
        public string name { get; set; }
        public decimal? price { get; set; }
    }
}
