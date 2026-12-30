using Model;

namespace DAL
{
    public partial interface IOrderRepository
    {
        List<CashierOrderModel> GetBills(DateTime? fromdate, DateTime? todate, string? orderstatus, Guid? tableid, bool? paid);
        CashierOrderModel GetBill(Guid orderid);
    }
}
