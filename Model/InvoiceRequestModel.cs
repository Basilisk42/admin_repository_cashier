namespace Model
{
    public class InvoicePreviewModel
    {
        public Guid cashier { get; set; }
        public List<IvcDetailModel> listjson_ivcdetail { get; set; }
    }
    public class InvoicePayModel
    {
        public Guid invoiceid { get; set; }
        public Guid cashier { get; set; }
        public string method { get; set; }
    }
}
