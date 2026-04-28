using DefaultSite.DAL.Data;

namespace DefaultSite.DAL;

public class ProductsRepository : IProductsRepository
{
    private readonly Dictionary<Guid, ProductDto>  _products = new();

    public Guid AddProduct(ProductDto product)
    {
        var index = Guid.NewGuid();
        product.Id = index;
        _products.Add(index, product);
        
        return index;
    }

    public ProductDto GetProdyctById(Guid id)
    {
        if(!_products.ContainsKey(id))
        {
            throw new NotFoundExceptionException();
        }

        return _products[id];
    }

    public void UpdatePrice(Guid id, double price)
    {
        var item = GetProdyctById(id);
        item.Price = price;
    }

    public IReadOnlyList<ProductDto> Filter(FilterDto filterDto)
    {
        var filteredProducts = _products.Values.AsEnumerable();

        if (filterDto.FromTicks != null)
        {
            filteredProducts = filteredProducts
                .Where(product => product.CreatedAt >= filterDto.FromTicks);
        }

        if (filterDto.ToTicks != null)
        {
            filteredProducts = filteredProducts
                .Where(product => product.CreatedAt <= filterDto.ToTicks);
        }

        if (filterDto.WarehouseId != null)
        {
            filteredProducts = filteredProducts
                .Where(product => product.WarehouseId == filterDto.WarehouseId);
        }

        if (filterDto.ProductType != null)
        {
            filteredProducts = filteredProducts
                .Where(product =>product.ProductType.Equals(filterDto.ProductType));
        }

        return filteredProducts
            .Skip((filterDto.Page - 1) * filterDto.PageSize)
            .Take(filterDto.PageSize).ToArray();
    }
}
