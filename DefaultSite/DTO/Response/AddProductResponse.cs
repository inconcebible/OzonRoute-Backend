using Swashbuckle.AspNetCore.Annotations;

namespace DefaultSite.DTO;

public class AddProductResponse
{
    [SwaggerSchema("ID товара")]
    public Guid Id { get; set; }
}
