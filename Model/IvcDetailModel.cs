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
        public string name { get; set; }
    }
}
