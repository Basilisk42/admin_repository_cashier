using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class IvcDetailModel
    {
        public Guid ivcdetailid { get; set; }
        public Guid invoiceid { get; set; }
        public Guid orderid { get; set; }
        // Chỉ dùng khi hiển thị
        public string? ordertype { get; set; }
        public string? tablename { get; set; }
        public long amount { get; set; }
        public List<BillItemModel>? listjson_items { get; set; }
    }
}
