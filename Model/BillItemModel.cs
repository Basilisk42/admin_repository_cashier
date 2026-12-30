namespace Model
{
    public class BillItemModel
    {
        public string? itemname { get; set; }
        public string? modifiername { get; set; }
        public int quantity { get; set; }
        public int price { get; set; }
        public long amount { get; set; }
        public string? orderitemstatus { get; set; }
    }
}
