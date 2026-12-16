namespace WarehouseAccounting.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Article { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
}