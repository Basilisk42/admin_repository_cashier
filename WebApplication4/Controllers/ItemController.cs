using Microsoft.AspNetCore.Mvc;
using BBL;
using Model;
using Asp.Versioning;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class ItemController : ControllerBase
{
    private readonly IItemBusiness _itemBusiness;

    public ItemController(IItemBusiness itemBusiness)
    {
        _itemBusiness = itemBusiness;
    }

    [HttpGet("GetAll")]
    public ActionResult<IEnumerable<Menu_ItemModel>> GetAll()
    {
        return Ok(_itemBusiness.GetDataAll());
    }

    [HttpGet("GetById/{id}")]
    public ActionResult<Menu_ItemModel> GetById(Guid id)
    {
        var data = _itemBusiness.GetDataByID(id.ToString());
        if (data == null) return NotFound($"Không tìm thấy món có mã '{id}'.");
        return Ok(data);
    }
}
