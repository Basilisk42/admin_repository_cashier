using Model;

namespace BBL
{
    public partial interface IOrderBusiness
    {
        List<CashierOrderModel> GetBills(DateTime? fromdate, DateTime? todate, string? orderstatus, Guid? tableid, bool? paid);
        CashierOrderModel GetBill(Guid orderid);
    }
}
