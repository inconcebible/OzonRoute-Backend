
using DefaultSite.DAL.Data;

public interface IProductsRepository
{
    Guid AddProduct(ProductDto item);

    ProductDto GetProdyctById(Guid id);

    void UpdatePrice(Guid id, double price);

    IReadOnlyList<ProductDto> Filter(FilterDto filter);
}

