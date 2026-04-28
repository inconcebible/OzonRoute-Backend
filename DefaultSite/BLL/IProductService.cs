using Google.Protobuf.WellKnownTypes;
using DefaultSite.DAL.Data;
using Microsoft.AspNetCore.Mvc;


namespace DefaultSite.BLL;

public interface IProductService
{
    ActionResult<Guid> AddProduct(ProductBll product);

    ActionResult<ProductBll> GetById(Guid id);

    ActionResult<Empty> UpdateProductPrice(Guid id, double price);

    ActionResult<IReadOnlyList<ProductBll>> GetFiltered(FilterDto filter);
}
