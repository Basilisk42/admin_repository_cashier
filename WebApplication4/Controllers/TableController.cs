using Microsoft.AspNetCore.Mvc;
using BBL;
using model;
using Asp.Versioning;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class TableController : ControllerBase
{
    private readonly ITableBusiness _tableBusiness;

    public TableController(ITableBusiness tableBusiness)
    {
        _tableBusiness = tableBusiness;
    }

    [HttpGet("GetAll")]
    public ActionResult<IEnumerable<TableModel>> GetAll()
    {
        return Ok(_tableBusiness.GetDataAll());
    }

    [HttpGet("GetById/{id}")]
    public ActionResult<TableModel> GetById(Guid id)
    {
        var data = _tableBusiness.GetById(id.ToString());
        if (data == null) return NotFound($"Không tìm thấy bàn có mã '{id}'.");
        return Ok(data);
    }
}
