using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class InvoiceModel
    {
        public Guid invoiceid {  get; set; }
        public Guid cashier {  get; set; }
        public string? cashiername { get; set; } // Chỉ dùng khi hiển thị
        public string method { get; set; }
        public DateTime invoicedate { get; set; }
        public long totalamount { get; set; } // Server tự tính
        public List<IvcDetailModel> listjson_ivcdetail { get; set; }
    }
}
