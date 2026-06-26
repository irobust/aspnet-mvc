using DemoWebApp.Abstract;

namespace DemoWebApp.Models
{
    public class Product : IProductRepository
    {
        public string name { get; set; }

        public decimal? price { get; set; }

        public int? id { get; set; }
    }
}