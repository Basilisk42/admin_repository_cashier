namespace Model
{
    // Đơn hàng hiển thị cho thu ngân
    public class CashierOrderModel
    {
        public Guid orderid { get; set; }
        public string? ordertype { get; set; }
        public string? orderstatus { get; set; }
        public DateTime? createdat { get; set; }
        public DateTime? finishedat { get; set; }
        public Guid? tableid { get; set; }
        public string? tablename { get; set; }
        public Guid? waiter { get; set; }
        public string? waitername { get; set; }
        public long amount { get; set; }
        public Guid? invoiceid { get; set; }
        public string? method { get; set; }
        public List<BillItemModel>? listjson_items { get; set; }
    }
}
