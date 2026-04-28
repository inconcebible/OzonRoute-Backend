using DefaultSite.BLL;
using DefaultSite.DAL.Data;
using Moq;

namespace xUnitTestProjectTests;

public class ProductServiceGetFilteredTests
{
    [Theory]
    [InlineData(1, 3)]
    [InlineData(1, 2)]
    [InlineData(2, 2)]
    [InlineData(4, 1)]
    public void GetFilteredWhenFilterFieldsAreEmptyShouldReturnAllProductsWithPagination_Test(
        int page,
        int pageSize)
    {
        var repositoryMock = new Mock<IProductsRepository>();
        var service = new ProductService(repositoryMock.Object, null);

        var products = new[]
        {
            new ProductBll { Name = "A" },
            new ProductBll { Name = "B" },
            new ProductBll { Name = "C" },
        };

        var returnProducts = new[]
        {
            new ProductDto { Name = "A" },
            new ProductDto { Name = "B" },
            new ProductDto { Name = "C" },
        };

        var skip = (page - 1) * pageSize;
        var expectedProducts = products.Skip(skip).Take(pageSize).ToArray();
        returnProducts = returnProducts.Skip(skip).Take(pageSize).ToArray();

        repositoryMock
            .Setup(p => p.Filter(It.IsAny<FilterDto>()))
            .Returns(returnProducts);

        var filter = new FilterDto
        {
            Page = page,
            PageSize = pageSize,
        };

        var actualFilteredProducts = service.GetFiltered(filter).Value;

        Assert.NotNull(actualFilteredProducts);
        Assert.Equivalent(actualFilteredProducts, expectedProducts);
        repositoryMock.Verify(repository => repository.Filter(filter), Times.Once);
    }

    [Fact]
    public void GetFilteredShouldFilterByDate_Test()
    {
        var fromTicks = 2;
        var toTicks = 3;

        var repositoryMock = new Mock<IProductsRepository>();
        var service = new ProductService(repositoryMock.Object, null);

        var returnProducts = new[]
        {
            new ProductDto { Name = "A", CreatedAt = 1 },
            new ProductDto { Name = "B", CreatedAt = 2 },
            new ProductDto { Name = "C", CreatedAt = 3 },
            new ProductDto { Name = "D", CreatedAt = 4 },
        };

        returnProducts = returnProducts
            .Where(product => product.CreatedAt >= fromTicks
                && product.CreatedAt <= toTicks)
            .ToArray();

        repositoryMock
            .Setup(product => product.Filter(It.IsAny<FilterDto>()))
            .Returns(returnProducts);

        var filter = new FilterDto
        {
            Page = 1,
            PageSize = returnProducts.Length,
            FromTicks = fromTicks,
            ToTicks = toTicks,
        };

        var actualFilteredProducts = service.GetFiltered(filter).Value;

        Assert.NotNull(actualFilteredProducts);
        Assert.All(
            actualFilteredProducts,
            product => Assert.InRange(product.CreatedAt, fromTicks, toTicks));
        repositoryMock.Verify(repository => repository.Filter(filter), Times.Once);
    }

    [Fact]
    public void GetFilteredShouldFilterByWarehouseId_Test()
    {
        var warehouseId = 1;

        var repositoryMock = new Mock<IProductsRepository>();
        var service = new ProductService(repositoryMock.Object, null);

        var returnProducts = new[]
        {
            new ProductDto { Name = "A", WarehouseId = 1 },
            new ProductDto { Name = "B", WarehouseId = 1 },
            new ProductDto { Name = "C", WarehouseId = 2 },
            new ProductDto { Name = "D", WarehouseId = 3 },
        };

        returnProducts = returnProducts
            .Where(product => product.WarehouseId == warehouseId)
            .ToArray();

        repositoryMock
            .Setup(p => p.Filter(It.IsAny<FilterDto>()))
            .Returns(returnProducts);

        var filter = new FilterDto
        {
            Page = 1,
            PageSize = returnProducts.Length,
            WarehouseId = warehouseId,
        };

        var actualFilteredProducts = service.GetFiltered(filter).Value;

        Assert.NotNull(actualFilteredProducts);
        Assert.All(
            actualFilteredProducts,
            product => Assert.Equal(product.WarehouseId, warehouseId));
        repositoryMock.Verify(repository => repository.Filter(filter), Times.Once);
    }

    [Fact]
    public void GetFilteredShouldFilterByProductType_Test()
    {
        var productType = 1;

        var repositoryMock = new Mock<IProductsRepository>();
        var service = new ProductService(repositoryMock.Object, null);

        var returnProducts = new[]
        {
            new ProductDto { Name = "A", ProductType = 1 },
            new ProductDto { Name = "B", ProductType = 1 },
            new ProductDto { Name = "C", ProductType = 2 },
            new ProductDto { Name = "D", ProductType = 3 },
        };

        returnProducts = returnProducts
            .Where(product => product.ProductType == productType)
            .ToArray();

        repositoryMock
            .Setup(p => p.Filter(It.IsAny<FilterDto>()))
            .Returns(returnProducts);

        var filter = new FilterDto
        {
            Page = 1,
            PageSize = returnProducts.Length,
            ProductType = productType,
        };

        var actualFilteredProducts = service.GetFiltered(filter).Value;

        Assert.NotNull(actualFilteredProducts);
        Assert.All(
            actualFilteredProducts,
            product => Assert.Equal(product.ProductType, productType));
        repositoryMock.Verify(repository => repository.Filter(filter), Times.Once);
    }
}
