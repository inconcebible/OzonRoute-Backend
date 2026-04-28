using Swashbuckle.AspNetCore.Annotations;

namespace DefaultSite.DTO;

public class UpdateProductPriceRequest
{
    [SwaggerSchema("ID товара")]
    public Guid Id { get; set; }

    [SwaggerSchema("Цена продукта")]
    public double Price { get; set; }
}
