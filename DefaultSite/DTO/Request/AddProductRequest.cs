using Swashbuckle.AspNetCore.Annotations;

namespace DefaultSite.DTO;

public class AddProductRequest
{
    [SwaggerSchema("Название продукта")]
    public string? Name { get; set; }

    [SwaggerSchema("Цена продукта")]
    public double Price { get; set; }

    [SwaggerSchema("Вес товара")]
    public double Weight { get; set; }

    [SwaggerSchema("Номер склада")]
    public int WarehouseId { get; set; }

    [SwaggerSchema("Вид товара: Общий, Бытовая химия, Техника, Продукты")]
    public int ProductType { get; set; }
}
