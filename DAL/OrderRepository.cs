using System.Data;
using System.Text.Json.Serialization;
using DAL.Helper;
using Model;

namespace DAL
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IDatabaseHelper _dbHelper;

        private sealed class Row : CashierOrderModel
        {
            [JsonIgnore] public string? json_items { get; set; }
        }

        public OrderRepository(IDatabaseHelper dbHelper) => _dbHelper = dbHelper;

        public List<CashierOrderModel> GetBills(DateTime? fromdate, DateTime? todate, string? orderstatus, Guid? tableid, bool? paid) =>
            _dbHelper.Query<Row>("sp_searchorder",
                new { fromdate, todate, orderstatus, tableid, paid, pagesize = 0 }, CommandType.StoredProcedure)
                .Select(row => ToModel(row)!).ToList<CashierOrderModel>();

        public CashierOrderModel GetBill(Guid orderid) =>
            ToModel(_dbHelper.QueryFirstOrDefault<Row>("sp_searchorder",
                new { orderid, pagesize = 0 }, CommandType.StoredProcedure));

        private static CashierOrderModel ToModel(Row row)
        {
            if (row != null && !string.IsNullOrWhiteSpace(row.json_items))
                row.listjson_items = row.json_items.DeserializeObject<List<BillItemModel>>();
            return row;
        }
    }
}
