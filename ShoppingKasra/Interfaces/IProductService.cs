using ShoppingKasra.Dtos.Product;

namespace ShoppingKasraAPI.Interfaces;

public interface IProductService
{
    ProductRersponseDto Get(string barcode);
    
}
