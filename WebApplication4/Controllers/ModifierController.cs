using Microsoft.AspNetCore.Mvc;
using BLL;
using Model;
using Asp.Versioning;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class ModifierController : ControllerBase
{
    private readonly IModifierBusiness _modifierBusiness;

    public ModifierController(IModifierBusiness modifierBusiness)
    {
        _modifierBusiness = modifierBusiness;
    }

    [HttpGet("GetAll")]
    public ActionResult<IEnumerable<ModifierModel>> GetAll()
    {
        return Ok(_modifierBusiness.GetDataAll());
    }

    [HttpGet("GetById/{id}")]
    public ActionResult<ModifierModel> GetById(Guid id)
    {
        var data = _modifierBusiness.GetDatabyID(id.ToString());
        if (data == null) return NotFound($"Không tìm thấy biến thể có mã '{id}'.");
        return Ok(data);
    }
}
