namespace ShoppingKasraAPI.Dtos.Product;

public class ProductResultDto
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public  int Descount { get; set; }
    public  string Description { get; set; }
    public  string Barcode { get; set; }
    public int Quantity { get; set; }
    public bool IsAvalable { get; set; }
}
