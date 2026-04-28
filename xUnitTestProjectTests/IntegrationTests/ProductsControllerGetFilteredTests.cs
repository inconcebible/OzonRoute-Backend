using System.Net.Http.Json;
using AutoFixture;
using DefaultSite.DTO;
using Microsoft.AspNetCore.Mvc.Testing;

namespace xUnitTestProjectTests;

public class ProductsControllerGetFilteredTests
{
    [Theory]
    [InlineData(10, 1, 10)]
    [InlineData(10, 1, 2)]
    [InlineData(10, 2, 2)]
    [InlineData(10, 10, 2)]
    public async Task GetFilteredReturnsAllProductsWhenFilterFieldsAreEmpty_Test(
        int productsCount,
        int page,
        int pageSize)
    {
        var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        
        var products = await SetUpWithInitialProducts(client, productsCount);
        
        var filterRequest = new FilterProductsRequest
        {
            Page = page,
            PageSize = pageSize,
        };

        var expectedFilteredProducts = products
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        var result = await client.PostAsJsonAsync("Product/filter", filterRequest);
        Assert.True(result.IsSuccessStatusCode);
        
        var response = await result.Content.ReadFromJsonAsync<FilterProductsResponse>();
        Assert.NotNull(response);
        Assert.NotNull(response.FilteredProducts);
        Assert.Equivalent(response.FilteredProducts, expectedFilteredProducts);
    }

    [Fact]
    public async Task GetFilteredFiltersByDate_Test()
    {
        var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        
        var productsCount = 4;
        var addProductRequests = GetRandomAddProductRequests(productsCount)
            .ToArray();
        var products = new Product[productsCount];

        products[0] = await GetProductAfterAddProductRequest(client, addProductRequests[0]);
        Thread.Sleep(100);
        
        var fromTicks = DateTime.Now.Ticks;
        
        products[1] = await GetProductAfterAddProductRequest(client, addProductRequests[1]);
        Thread.Sleep(100);
        
        products[2] = await GetProductAfterAddProductRequest(client, addProductRequests[2]);
        
        var toTicks = DateTime.Now.Ticks;
        Thread.Sleep(100);
        
        products[3] = await GetProductAfterAddProductRequest(client, addProductRequests[3]);

        var filterRequest = new FilterProductsRequest
        {
            Page = 1,
            PageSize = productsCount,
            FromTicks = fromTicks,
            ToTicks = toTicks,
        };
        
        var result = await client.PostAsJsonAsync("Product/filter", filterRequest);
        Assert.True(result.IsSuccessStatusCode);

        var response = await result.Content.ReadFromJsonAsync<FilterProductsResponse>();
        Assert.NotNull(response);
        Assert.NotNull(response.FilteredProducts);
        Assert.Equal(response.FilteredProducts.Count, 2);
        Assert.Equivalent(response.FilteredProducts.ElementAt(0), products[1]);
        Assert.Equivalent(response.FilteredProducts.ElementAt(1), products[2]);
    }

    [Fact]
    public async Task GetFilteredFiltersByWarehouseId_Test()
    {
        var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        
        var warehouseId = 1;

        var addProductRequests = new[]
        {
            new AddProductRequest { Name = "A", Price = 1, Weight = 1, WarehouseId = 1 },
            new AddProductRequest { Name = "B", Price = 1, Weight = 1, WarehouseId = 1 },
            new AddProductRequest { Name = "C", Price = 1, Weight = 1, WarehouseId = 2 },
            new AddProductRequest { Name = "D", Price = 1, Weight = 1, WarehouseId = 3 },
        };

        var products = await SetUpWithInitialProducts(client, addProductRequests);

        var filterRequest = new FilterProductsRequest
        {
            Page = 1,
            PageSize = addProductRequests.Length,
            WarehouseNumber = warehouseId,
        };

        var result = await client.PostAsJsonAsync("Product/filter", filterRequest);
        Assert.True(result.IsSuccessStatusCode);

        var response = await result.Content.ReadFromJsonAsync<FilterProductsResponse>();
        Assert.NotNull(response);
        Assert.NotNull(response.FilteredProducts);
        Assert.Equivalent(
            response.FilteredProducts,
            products.Where(product => product.WarehouseId == warehouseId));
    }

    [Fact]
    public async Task GetFilteredFiltersByProductType_Test()
    {
        var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        
        var productType = 1;

        var addProductRequests = new[]
        {
            new AddProductRequest { Name = "A", Price = 1, Weight = 1, ProductType = 1 },
            new AddProductRequest { Name = "B", Price = 1, Weight = 1, ProductType = 1 },
            new AddProductRequest { Name = "C", Price = 1, Weight = 1, ProductType = 2 },
            new AddProductRequest { Name = "D", Price = 1, Weight = 1, ProductType = 3 },
        };

        var products = await SetUpWithInitialProducts(client, addProductRequests);

        var filterRequest = new FilterProductsRequest
        {
            Page = 1,
            PageSize = addProductRequests.Length,
            Type = productType,
        };

        var result = await client.PostAsJsonAsync("Product/filter", filterRequest);
        Assert.True(result.IsSuccessStatusCode);

        var response = await result.Content.ReadFromJsonAsync<FilterProductsResponse>();
        Assert.NotNull(response);
        Assert.NotNull(response.FilteredProducts);
        Assert.Equivalent(
            response.FilteredProducts,
            products.Where(product => product.ProductType == productType));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetFilteredThrowsExceptionWhenPageIsZeroOrNegative_Test(
        int page)
    {
        var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        
        var productsCount = 4;
        await SetUpWithInitialProducts(client, productsCount);
        
        var filterRequest = new FilterProductsRequest
        {
            Page = page,
            PageSize = productsCount,
        };
        
        await Assert.ThrowsAsync<Exception>(
            async () => await client.PostAsJsonAsync("Product/filter", filterRequest));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetFilteredThrowsExceptionWhenPageSizeIsZeroOrNegative_Test(
        int pageSize)
    {
        var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        
        var productsCount = 4;
        await SetUpWithInitialProducts(client, productsCount);
        
        var filterRequest = new FilterProductsRequest
        {
            Page = 1,
            PageSize = pageSize,
        };
        
        await Assert.ThrowsAsync<Exception>(
            async () => await client.PostAsJsonAsync("Product/filter", filterRequest));
    }

    private async Task<Product[]> SetUpWithInitialProducts(
        HttpClient client,
        int productsCount)
    {
        var addProductRequests = GetRandomAddProductRequests(productsCount).ToArray();
        return await SetUpWithInitialProducts(client, addProductRequests);
    }

    private async Task<Product[]> SetUpWithInitialProducts(
        HttpClient client,
        AddProductRequest[] addProductRequests)
    {
        var products = new Product[addProductRequests.Length];
        
        for (var i = 0; i < addProductRequests.Length; i++)
        {
            products[i] = await GetProductAfterAddProductRequest(client, addProductRequests[i]);
        }

        return products;
    }

    private static async Task<Product> GetProductAfterAddProductRequest(
        HttpClient client,
        AddProductRequest addProductRequest)
    {
        var addResult = await client.PostAsJsonAsync("Product/add-product", addProductRequest);
        var addProductResponse = await addResult.Content.ReadFromJsonAsync<AddProductResponse>();
        Assert.NotNull(addProductResponse);
        
        var getByIdResult = await client.GetAsync($"Product/get-product/{addProductResponse.Id}");
        var getByIdResponse = await getByIdResult.Content.ReadFromJsonAsync<GetProductByIdResponse>();
        Assert.NotNull(getByIdResponse);
        
        return getByIdResponse.Product!;
    }

    private static IEnumerable<AddProductRequest> GetRandomAddProductRequests(
        int count)
    {
        var fixture = new Fixture();

        for (var i = 0; i < count; i++)
        {
            yield return fixture.Create<AddProductRequest>();
        }
    }
}
