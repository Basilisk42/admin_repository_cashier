using DAL;
using Model;

namespace BBL
{
    public partial class OrderBusiness : IOrderBusiness
    {
        private IOrderRepository _res;

        public OrderBusiness(IOrderRepository res)
        {
            _res = res;
        }

        public List<CashierOrderModel> GetBills(DateTime? fromdate, DateTime? todate, string? orderstatus, Guid? tableid, bool? paid) =>
            _res.GetBills(fromdate, todate, orderstatus, tableid, paid);
        public CashierOrderModel GetBill(Guid orderid) => _res.GetBill(orderid);
    }
}
