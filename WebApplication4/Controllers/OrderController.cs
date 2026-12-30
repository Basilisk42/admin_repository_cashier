using Microsoft.AspNetCore.Mvc;
using BBL;
using Model;
using Asp.Versioning;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class OrderController : ControllerBase
{
    private readonly IOrderBusiness _orderBusiness;

    public OrderController(IOrderBusiness orderBusiness)
    {
        _orderBusiness = orderBusiness;
    }

    // Thu ngân chỉ xem đơn hàng, không tạo, sửa hay hủy
    [HttpGet("GetAll")]
    public ActionResult<IEnumerable<CashierOrderModel>> GetAll(
        [FromQuery] DateTime? fromdate,
        [FromQuery] DateTime? todate,
        [FromQuery] string? orderstatus,
        [FromQuery] Guid? tableid,
        [FromQuery] bool? paid)
    {
        return Ok(_orderBusiness.GetBills(fromdate, todate, orderstatus, tableid, paid));
    }

    [HttpGet("GetById/{id}")]
    public ActionResult<CashierOrderModel> GetById(Guid id)
    {
        var data = _orderBusiness.GetBill(id);
        if (data == null) return NotFound($"Không tìm thấy đơn hàng có mã '{id}'.");
        return Ok(data);
    }
}
