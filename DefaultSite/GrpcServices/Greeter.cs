using FluentValidation;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using GrpcService;
using DefaultSite.DAL.Data;

public class GreeterService(
    IProductsRepository goodsRepository)
    : Greeter.GreeterBase
{
    public override async Task<GetByIdResponce> GetById(GetByIdRequest request, ServerCallContext context)
    {
        if (Guid.TryParse(request.Id, out var id))
        {
            var product = goodsRepository.GetProdyctById(id);
            return await Task.FromResult(new GetByIdResponce
            {
                Name = product.Name,
                Price = product.Price,
                Weight = product.Weight,
                WarehouseId = product.WarehouseId,
                ProductType = product.ProductType
            });
        }

        return await Task.FromResult(new GetByIdResponce
        {
            Name = "Not FOUND",
            Price = 0,
            Weight = 0,
            WarehouseId = 0,
            ProductType = 0
        });
    }

    public override async Task<AddItemResponce> AddItem(AddItemRequest request, ServerCallContext context)
    {
        var product = new ProductDto
        {
            Name = request.Name,
            Price = request.Price,
            Weight = request.Weight,
            CreatedAt = DateTime.Now.Ticks,
            WarehouseId = request.WarehouseId,
            ProductType = request.ProductType
        };
        var id = goodsRepository.AddProduct(product);
        return await Task.FromResult(new AddItemResponce { Id = id.ToString() });
    }

    public override Task<Empty> UpdatePrice(UpdatePriceRequest request, ServerCallContext context)
    {
        if (Guid.TryParse(request.Id, out var id))
        {
            var product = goodsRepository.GetProdyctById(id);
            product.Price = request.Price;
        };
        return Task.FromResult(new Empty());
    }

    public override Task<GetFilteredResponce> GetFiltered(GetFilteredRequest request, ServerCallContext context)
    {
        var filter = new FilterDto
        {
            PageSize = request.PageSize,
            Page = request.Page,
            WarehouseId = request.WarehouseId,
            ProductType = request.ProductType,
            FromTicks = request.FromTicks,
            ToTicks = request.ToTicks
        };
        var filteredProducts = goodsRepository
            .Filter(filter)
            .Select(FromProductDto);
        var answer = new GetFilteredResponce
        {
            Items = { filteredProducts },
        };

        return Task.FromResult(answer);
    }

    public static AddItemRequest FromProductDto(
        ProductDto product)
    {
        return new AddItemRequest
        {
            Name = product.Name,
            Price = product.Price,
            Weight = product.Weight,
            WarehouseId = product.WarehouseId,
            ProductType = product.ProductType
        };
    }
}