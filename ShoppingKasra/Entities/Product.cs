namespace ShoppingKasra.Entities;

public class Product
{
    public int ProductID { get; set; }
    public string Name { get; set; }
    public int Price { get; set; }
    public string Description { get; set; }
    public string Barcode { get; set; }
    public int Discount { get; set; }
    public int Quantity { get; set; }
    public bool IsAvalable { get; set; }
}
