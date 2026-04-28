using AutoFixture;
using DefaultSite.DTO;
using Microsoft.AspNetCore.Mvc.Testing;
using Moq;
using System.Net.Http.Json;
using GrpcService;

namespace xUnitTestProjectTests;

public class ProductsControllerTests_WithCustomFactory
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ProductsControllerTests_WithCustomFactory(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

   /* [Fact]
    public async Task Test_AddProduct()
    {
        _factory.HttpMock
            .Setup(x => x.GetValue())
            .Throws(new Exception());

        var client = _factory.CreateClient();
        
        var fixture = new Fixture();
        var item = fixture.Create<AddProductRequest>();

        await Assert.ThrowsAsync<Exception>(() => client.PostAsJsonAsync("product/add-product", item));
    }*/
}
