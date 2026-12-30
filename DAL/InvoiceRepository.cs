using DAL.Helper;
using Model;
using System.Data;

namespace DAL
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly IDatabaseHelper _dbHelper;
        private sealed class OrderBills
        {
            public Guid orderid { get; set; }
            public string ordertype { get; set; }
            public string tablename { get; set; }
            public long amount { get; set; }
            public string listjson_items { get; set; }
        }
        private sealed class InvoiceDetails
        {
            public Guid invoiceid { get; set; }
            public Guid cashier { get; set; }
            public string cashiername { get; set; }
            public string method { get; set; }
            public DateTime invoicedate { get; set; }
            public long totalamount { get; set; }
            public string listjson_ivcdetail { get; set; }
        }
        public InvoiceRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;
        public List<IvcDetailModel> GetUnpaidOrders(Guid? tableid) =>
            _dbHelper.Query<OrderBills>("sp_sltcashierorders",
                new { tableid }, CommandType.StoredProcedure)
                .Select(row => new IvcDetailModel
                {
                    orderid = row.orderid,
                    ordertype = row.ordertype,
                    tablename = row.tablename,
                    amount = row.amount,
                    listjson_items = string.IsNullOrWhiteSpace(row.listjson_items)
                        ? null
                        : row.listjson_items.DeserializeObject<List<BillItemModel>>()
                }).ToList();
        public InvoiceModel Preview(InvoicePreviewModel model)
        {
            var row = _dbHelper.QueryFirstOrDefault<InvoiceDetails>("sp_previewinvoice",
                new
                {
                    model.cashier,
                    listjson_ivcdetail = MessageConvert.SerializeObject(model.listjson_ivcdetail)
                }, CommandType.StoredProcedure);
            return ToModel(row);
        }
        public Guid Create(InvoiceModel model) =>
    _dbHelper.ExecuteScalar<Guid>("sp_createinvoice",
        new
        {
            model.cashier,
            model.method,
            listjson_ivcdetail = MessageConvert.SerializeObject(model.listjson_ivcdetail)
        },
        CommandType.StoredProcedure);
        public bool Pay(InvoicePayModel model)
        {
            _dbHelper.Execute("sp_payinvoice",
                new { model.invoiceid, model.cashier, model.method }, CommandType.StoredProcedure);
            return true;
        }
        public List<InvoiceModel> GetDataAll(string? method, DateTime? fromdate, DateTime? todate) =>
            _dbHelper.Query<InvoiceDetails>("sp_searchinvoice",
                new { method, fromdate, todate, pagesize = 0 }, CommandType.StoredProcedure)
                .Select(row => ToModel(row)).ToList();
        public InvoiceModel GetDataByID(string id)
        {
            var row = _dbHelper.QueryFirstOrDefault<InvoiceDetails>("sp_sltinvoicedetail",
                new { invoiceid = id }, CommandType.StoredProcedure);
            return ToModel(row);
        }
        private static InvoiceModel ToModel(InvoiceDetails row)
        {
            if (row == null) return null;
            return new InvoiceModel
            {
                invoiceid = row.invoiceid,
                cashier = row.cashier,
                cashiername = row.cashiername,
                method = row.method,
                invoicedate = row.invoicedate,
                totalamount = row.totalamount,
                listjson_ivcdetail = string.IsNullOrWhiteSpace(row.listjson_ivcdetail)
                    ? null
                    : row.listjson_ivcdetail.DeserializeObject<List<IvcDetailModel>>()
            };
        }
    }
}
