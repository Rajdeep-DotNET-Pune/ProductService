using ProductService.Models;

namespace ProductService.Data
{
    public static class ProductRepository
    {
        public static List<Product> Products = new List<Product>
        {
            new Product { Id = 101, Name = "Notebook", Price = 50, StockAvailable = 10 },
            new Product { Id = 102, Name = "Ball pen", Price = 10, StockAvailable = 200 },
            new Product { Id = 103, Name = "Pencil", Price = 5, StockAvailable = 0 }
        };
    }
}
