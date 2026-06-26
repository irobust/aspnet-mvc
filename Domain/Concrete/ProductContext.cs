using Domain.Entities;
using System.Data.Entity;

namespace Domain.Concrete
{
    public class ProductContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        public ProductContext() : base("ProductContext")
        {
            Database.SetInitializer<ProductContext>(new CreateDatabaseIfNotExists<ProductContext>());
        }

    }
}
