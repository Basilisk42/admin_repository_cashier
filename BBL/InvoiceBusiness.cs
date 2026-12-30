using DAL;
using Model;

namespace BBL
{
    public partial class InvoiceBusiness : IInvoiceBusiness
    {
        private IInvoiceRepository _res;
        public InvoiceBusiness(IInvoiceRepository res)
        {
            _res = res;
        }
        public List<IvcDetailModel> GetUnpaidOrders(Guid? tableid) =>
            _res.GetUnpaidOrders(tableid);
        public InvoiceModel Preview(InvoicePreviewModel model) => _res.Preview(model);
        public Guid Create(InvoiceModel model)
        {
            model.listjson_ivcdetail.ForEach(x => x.ivcdetailid = Guid.NewGuid());
            return _res.Create(model);
        }
        public bool Pay(InvoicePayModel model) => _res.Pay(model);
        public List<InvoiceModel> GetDataAll(string? method, DateTime? fromdate, DateTime? todate) =>
            _res.GetDataAll(method, fromdate, todate);
        public InvoiceModel GetDataByID(string id) => _res.GetDataByID(id);
    }
}
