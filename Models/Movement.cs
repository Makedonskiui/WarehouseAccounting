namespace WarehouseAccounting.Models;

public class Movement
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public int WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public string Type { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow;
    public string? Comment { get; set; }
}