using System.ComponentModel.DataAnnotations;
using DefaultSite.BLL;
using DefaultSite.DAL;
using DefaultSite.DAL.Data;
using DefaultSite.DTO;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.Annotations;

namespace DefaultSite.Controllers;

[ApiController]
[Route("Product")]
public class ProductsController(
    ILogger<ProductsController> logger,
    IProductService productService,
    IOptions<MyOptions> options,
    IValidator<AddProductRequest> addProductValidator,
    IValidator<UpdateProductPriceRequest> updateProductPriceValidator,
    IValidator<FilterProductsRequest> filterProductsValidator)
    : ControllerBase
{
    [HttpPost("add-product")]
    [SwaggerOperation("метод добавления товара")]
    public ActionResult AddProduct([FromBody, Required] AddProductRequest request)
    {
        logger.LogInformation("Запрос на добавление продукта в репозиторий.");

        var validationResult = addProductValidator.Validate(request);

        if (!validationResult.IsValid)
        {
            logger.LogError(
                "Неревантный запрос, потому что: {0}",
                string.Join("\n", validationResult.Errors.Select(e => e.ErrorMessage)));
            throw new Exception("Not Ok.");
        }
        
        logger.LogInformation("Продукт успешно создан");

        var productBll = new ProductBll
        {
            Name = request.Name,
            Price = request.Price,
            Weight = request.Weight,
            CreatedAt = DateTime.Now.Ticks,
            WarehouseId = request.WarehouseId,
            ProductType = request.ProductType,
        };

        var id = productService.AddProduct(productBll).Value;
        var response = new AddProductResponse
        {
            Id = id,
        };

        return Ok(response);
    }

    [HttpGet("get-product/{id:guid}")]
    [SwaggerOperation("метод поиска товара по id")]
    public ActionResult GetById( [FromRoute, Required] Guid id)
    {
        logger.LogInformation("Запрос на получение продукта с ID из репозитория.");

        var productBll = productService.GetById(id).Value!;

        logger.LogInformation("Продукт успешно получен");

        var product = new Product
        {
            Name = productBll.Name,
            Price = productBll.Price,
            Weight = productBll.Weight,
            CreatedAt = productBll.CreatedAt,
            WarehouseId = productBll.WarehouseId,
            ProductType = productBll.ProductType
        };

        var response = new GetProductByIdResponse
        {
            Product = product,
        };

        return Ok(response);
    }

    [HttpPut("update-product")]
    [SwaggerOperation("Обновление цены товара")]
    public ActionResult UpdatePrice([FromBody, Required] UpdateProductPriceRequest request)
    {
        logger.LogInformation("Запрос на обновление цены продукта.");

        var validationResult = updateProductPriceValidator.Validate(request);

        if (!validationResult.IsValid)
        {
            logger.LogError(
                "Неревантный запрос, потому что: {0}",
                string.Join("\n", validationResult.Errors.Select(e => e.ErrorMessage)));
            throw new Exception("Not Ok.");
        }

        productService.UpdateProductPrice(request.Id, request.Price);
        return Ok();
    }

    [HttpPost("filter")]
    [SwaggerOperation("Фильтрация данных")]
    public ActionResult GetFiltered([FromBody, Required] FilterProductsRequest request)
    {
        logger.LogInformation("Запрос на получение продуктов из репозитория согласно фильтру.");

        var validationResult = filterProductsValidator.Validate(request);

        if (!validationResult.IsValid)
        {
            logger.LogError(
                "Неревантный запрос, потому что: {0}",
                string.Join("\n", validationResult.Errors.Select(e => e.ErrorMessage)));
            throw new Exception("Not Ok.");
        }
        
        logger.LogInformation("Запрос успешно обработан");

        var filterDto = new FilterDto
        {
            PageSize = request.PageSize,
            Page = request.Page,
            WarehouseId = request.WarehouseNumber,
            FromTicks = request.FromTicks,
            ToTicks = request.ToTicks,
            ProductType = request.Type,
        };

        var filteredProducts = productService
            .GetFiltered(filterDto)
            .Value!
            .Select(product => new Product
                {
                    Name = product.Name,
                    Price = product.Price,
                    CreatedAt = product.CreatedAt,
                    ProductType = product.ProductType,
                    WarehouseId = product.WarehouseId,
                    Weight = product.Weight,
                })
            .ToArray();

        var response = new FilterProductsResponse
        {
            FilteredProducts = filteredProducts,
        };

        return Ok(response);
    }
}