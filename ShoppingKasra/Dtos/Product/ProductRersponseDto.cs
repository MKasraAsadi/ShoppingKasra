namespace ShoppingKasra.Dtos.Product;

public class ProductRersponseDto
{
    public string ProductName { get; set; } = string.Empty;
    public string Barcode { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal Price { get; set; }
    public string Discount { get; set; } = string.Empty; //For Example : 15%
}
