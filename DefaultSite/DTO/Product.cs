namespace DefaultSite.DTO;

public class Product
{
    public string? Name { get; set; }

    public double Price { get; set; }

    public double Weight { get; set; }

    public long CreatedAt { get; set; }

    public int WarehouseId { get; set; }

    public int ProductType { get; set; }
}
