using Microsoft.AspNetCore.Mvc;
using BBL;
using Asp.Versioning;
using Model;
using System.Data.SqlClient;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class InvoiceController : ControllerBase
{
    private readonly IInvoiceBusiness _invoiceBusiness;
    private readonly ILogger<InvoiceController> _logger;

    public InvoiceController(
        IInvoiceBusiness invoiceBusiness,
        ILogger<InvoiceController> logger)
    {
        _invoiceBusiness = invoiceBusiness;
        _logger = logger;
    }

    // Đơn completed chưa lập hóa đơn, kèm số tiền
    [HttpGet("GetUnpaidOrders")]
    public ActionResult GetUnpaidOrders([FromQuery] Guid? tableid) =>
        Run(() => _invoiceBusiness.GetUnpaidOrders(tableid));

    // Xem tổng tiền trước khi lập hóa đơn, không lưu gì
    [HttpPost("Preview")]
    public ActionResult Preview([FromBody] InvoicePreviewModel model) =>
        Run(() => _invoiceBusiness.Preview(model));

    [HttpPost("Create")]
    public ActionResult Create([FromBody] InvoiceModel model) =>
        Run(() =>
        {
            var invoiceid = _invoiceBusiness.Create(model);
            _logger.LogInformation("Cashier {cashier} lập hóa đơn {invoiceid}", model.cashier, invoiceid);
            return _invoiceBusiness.GetDataByID(invoiceid.ToString());
        });

    // Thanh toán hóa đơn đang 'not done'
    [HttpPost("Pay")]
    public ActionResult Pay([FromBody] InvoicePayModel model) =>
        Run(() =>
        {
            _invoiceBusiness.Pay(model);
            _logger.LogInformation("Cashier {cashier} thanh toán hóa đơn {invoiceid}", model.cashier, model.invoiceid);
            return _invoiceBusiness.GetDataByID(model.invoiceid.ToString());
        });

    // Tất cả hóa đơn của mọi thu ngân
    [HttpGet("GetAll")]
    public ActionResult GetAll(
        [FromQuery] string? method,
        [FromQuery] DateTime? fromdate,
        [FromQuery] DateTime? todate) =>
        Run(() => _invoiceBusiness.GetDataAll(method, fromdate, todate));

    [HttpGet("GetById/{id}")]
    public ActionResult GetById(string id) =>
        Run(() => _invoiceBusiness.GetDataByID(id)
            ?? throw new KeyNotFoundException($"Không tìm thấy hóa đơn có mã '{id}'."));

    // Từ 50000 trở lên: lỗi nghiệp vụ trong stored procedure
    private ActionResult Run<T>(Func<T> action)
    {
        try
        {
            return Ok(action());
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return BadRequest(ex.Message);
        }
    }
}
