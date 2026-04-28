using AutoFixture;
using DefaultSite.BLL;
using Moq;
using DefaultSite.DAL.Data;

namespace xUnitTestProjectTests;

public class ProductServiceTests
{
    private static void SetupWithInitialProducts(
        int productsCount,
        out Mock<IProductsRepository> repositoryMock,
        out ProductService service,
        out ProductBll[] products)
    {
        repositoryMock = new Mock<IProductsRepository>();
        service = new ProductService(repositoryMock.Object, null);
        products = GetRandomProducts(productsCount).ToArray();

        foreach (var product in products)
        {
            service.AddProduct(product);
        }
    }

    private static IEnumerable<ProductBll> GetRandomProducts(
        int count)
    {
        var fixture = new Fixture();

        for (var i = 0; i < count; i++)
        {
            yield return fixture.Create<ProductBll>();
        }
    }

    [Fact]
    public void AddProduct_WhenItemExists_ShouldReturnProduct()
    {
        //Arrange
        SetupWithInitialProducts(1, out var repositoryMock, out var service, out var products);
        var expectedId = Guid.NewGuid();
        repositoryMock.Setup(repo => repo.AddProduct(It.IsAny<ProductDto>())).Returns(expectedId);

        //Act
        var result = service.AddProduct(new Fixture().Create<ProductBll>());

        //Assert
        Assert.Equivalent(expectedId, result);
    }
    [Fact]
    public void GetById_WhenExists_ShouldReturnProduct()
    {
        // Arrange
        SetupWithInitialProducts(1, out var repositoryMock, out var service, out var products);
        var id = Guid.NewGuid();
        var expectedItem = new Fixture().Create<ProductDto>();

        repositoryMock.Setup(repo => repo.GetProdyctById(id)).Returns(expectedItem);

        // Act
        var actualItem = service.GetById(id).Value;

        // Assert
        Assert.NotNull(actualItem);
        Assert.Equivalent(expectedItem, actualItem);
    }
    [Fact]
    public void GetById_WhenDoesNotExist_ShouldThrowNotFoundExeption()
    {
        // Arrange
        SetupWithInitialProducts(1, out var repositoryMock, out var service, out var products);
        var id = Guid.NewGuid();

        repositoryMock.Setup(repo => repo.GetProdyctById(id)).Returns((ProductDto)null);

        // Act 
        var exception = Assert.Throws<Exception>(() => service.GetById(id));

        //Assert
        Assert.Equal("Product not found", exception.Message);
    }

    [Fact]
    public void UpdatePrice_WhenDoesNotExist_ShouldReturnUpdatePrice()
    {
        // Arrange
        SetupWithInitialProducts(1, out var repositoryMock, out var service, out var products);
        var id = Guid.NewGuid();
        var item = new Fixture().Create<ProductDto>();
        var updatedPrice = 100;

        repositoryMock.Setup(repo => repo.GetProdyctById(id)).Returns(item);
        repositoryMock.Setup(repo => repo.UpdatePrice(id, updatedPrice)).Callback(() => item.Price = updatedPrice);

        // Act
        service.UpdateProductPrice(id, updatedPrice);

        // Assert
        Assert.Equal(updatedPrice, item.Price);
    }

    [Fact]
    public void UpdateProduct_WhenNotFound_ShouldThrowNotFoundExeption()
    {
        SetupWithInitialProducts(1, out var repositoryMock, out var service, out var products);

        // Arrange
        var id = Guid.NewGuid();
        var updatedPrice = 100;

        repositoryMock.Setup(repo => repo.GetProdyctById(id)).Returns((ProductDto)null);

        // Act 
        var exception = Assert.Throws<Exception>(() => service.UpdateProductPrice(id, updatedPrice));

        //Assert
        Assert.Equal("Item not found", exception.Message);
    }
}