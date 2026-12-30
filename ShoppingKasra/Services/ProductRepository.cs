using ShoppingKasra.Dtos.Product;
using ShoppingKasraAPI.Data;
using ShoppingKasraAPI.Interfaces;

namespace ShoppingKasraAPI.Services
{
    public class ProductRepository : IProductService
    {
        private readonly CatalugeDbContext _dbContext;
        public ProductRepository(CatalugeDbContext dbContext)
        {
            this._dbContext = dbContext;
        }
        public ProductRersponseDto Get(string barcode)
        {
            var product = _dbContext.Products.FirstOrDefault(x=>x.Barcode == barcode);
            var productResponse = new ProductRersponseDto
            {
               Barcode = product.Barcode??string.Empty,
               Description  = product.Description??string.Empty,
               Discount=$"{product.Discount}%"??string.Empty,
               Price=product.Price,
               ProductName=product.Name,
               UnitPrice =product.Price * (product.Discount /100)
            };
            return productResponse;
        }
    }
}
