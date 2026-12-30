using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class ModifierModel
    {
        public Guid modifierid { get; set; }
        public Guid itemid { get; set; }
        public string? itemname { get; set; } // Chỉ dùng khi hiển thị
        public string Modifiername { get; set; }
        public int Modifierprice { get; set; }
    }
}
