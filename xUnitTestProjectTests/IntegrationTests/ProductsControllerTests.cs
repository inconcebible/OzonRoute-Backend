using System.Net.Http.Json;
using AutoFixture;
using DefaultSite.DTO;
using Google.Protobuf.WellKnownTypes;
using GrpcService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;

namespace xUnitTestProjectTests;

public class ProductsControllerTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProductsControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task AddProductRequest_Test()
    {
        var client = _factory.CreateClient();
        var product = new Fixture().Create<AddProductRequest>();

        var result = await client.PostAsJsonAsync("Product/add-product", product);
        Assert.True(result.IsSuccessStatusCode);

        var response = await result.Content.ReadFromJsonAsync<AddProductResponse>();
        Assert.NotNull(response);
    }
    [Fact]
    public async Task GetById_WhenExists_ShouldReturnProduct()
    {
        
        var client = _factory.CreateClient();
        var product = new Fixture().Create<AddProductRequest>();
        
        var result = await client.PostAsJsonAsync("Product/add-product", product);
        var response = await result.Content.ReadFromJsonAsync<AddProductResponse>();

        var resultGet = await client.GetAsync($"Product/get-product/{response.Id.ToString()}");
        var responseGet = await resultGet.Content.ReadFromJsonAsync<GetProductByIdResponse>();

        Assert.True(resultGet.IsSuccessStatusCode);
        Assert.NotNull(responseGet);
        Assert.Equivalent(product, responseGet.Product);
    }
    
    [Fact]
    public async Task UpdateProduct_WhenExists_ShouldUpdateProduct()
    {
        var client = _factory.CreateClient();
        var product = new Fixture().Create<AddProductRequest>();
        var updateProduct = new Fixture().Create<UpdatePriceRequest>();
        
        var result = await client.PostAsJsonAsync("Product/add-product", product);
        var response = await result.Content.ReadFromJsonAsync<AddProductResponse>();
        updateProduct.Id = response.Id.ToString();
        
        var resultUpdate = await client.PutAsJsonAsync("Product/update-product", updateProduct);
        var resultGet = await client.GetAsync($"Product/get-product/{updateProduct.Id}");
        var responseGet = await resultGet.Content.ReadFromJsonAsync<GetProductByIdResponse>();
        
        Assert.True(resultUpdate.IsSuccessStatusCode);
        Assert.Equivalent(responseGet.Product.Price, updateProduct.Price);
    }
}