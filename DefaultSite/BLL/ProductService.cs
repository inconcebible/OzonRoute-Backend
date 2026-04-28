using System.ComponentModel.DataAnnotations;
using Google.Protobuf.WellKnownTypes;
using DefaultSite.DAL.Data;
using Microsoft.AspNetCore.Mvc;

namespace DefaultSite.BLL;

public class ProductService(
    IProductsRepository productsRepository,
    IHttpClient? client)
    : IProductService
{
    public ActionResult<Guid> AddProduct(
        ProductBll productBll)
    {
        var productDto = ConvertToProductDto(productBll);

        client?.GetValue();
        return productsRepository.AddProduct(productDto);
    }

    public ActionResult<ProductBll> GetById([FromRoute, Required] Guid id)
    {
        var productDto = productsRepository.GetProdyctById(id)
            ?? throw new Exception("Product not found");
        var response = ConvertToProductBll(productDto);

        client?.GetValue();
        return response;
    }

    public ActionResult<Empty> UpdateProductPrice(Guid id, double price)
    {
        var item = productsRepository.GetProdyctById(id)
            ?? throw new Exception("Item not found");
        productsRepository.UpdatePrice(id, price);

        client?.GetValue();
        return new Empty();
    }

    public ActionResult<IReadOnlyList<ProductBll>> GetFiltered(FilterDto filter)
    {
        var response = productsRepository
            .Filter(filter)
            .Select(ConvertToProductBll)
            .ToArray();

        client?.GetValue();
        return response;
    }

    public ProductDto ConvertToProductDto(
        ProductBll productBll)
    {
        return new ProductDto
        {
            Name = productBll.Name,
            Price = productBll.Price,
            Weight = productBll.Weight,
            CreatedAt = productBll.CreatedAt,
            WarehouseId = productBll.WarehouseId,
            ProductType = productBll.ProductType,
        };
    }

    public ProductBll ConvertToProductBll(
        ProductDto productDto)
    {
        return new ProductBll
        {
            Id = productDto.Id,
            Name = productDto.Name,
            Price = productDto.Price,
            Weight = productDto.Weight,
            CreatedAt = productDto.CreatedAt,
            WarehouseId = productDto.WarehouseId,
            ProductType = productDto.ProductType,
        };
    }
}