using Swashbuckle.AspNetCore.Annotations;

namespace DefaultSite.DTO;

public class FilterProductsRequest
{
    [SwaggerSchema("Сколько пропустить")]
    public int PageSize { get; set; }

    [SwaggerSchema("Сколько взять")]
    public int Page { get; set; }

    [SwaggerSchema("Номер склада")]
    public int? WarehouseNumber { get; set; }

    [SwaggerSchema("Время создания (от)")]
    public long? FromTicks { get; set; }

    [SwaggerSchema("Время создания (до)")]
    public long? ToTicks { get; set; }

    [SwaggerSchema("Вид товара")]
    public int? Type { get; set; }
}
