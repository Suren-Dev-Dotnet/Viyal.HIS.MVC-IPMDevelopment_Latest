using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class PurchaseOrderText
    {
        public long SeqID { get; set; }
        public string Sub { get; set; }
        public string Ref { get; set; }
        public string Body { get; set; }
        public string TINO { get; set; }
        public string Delivery { get; set; }
        public string Disposal { get; set; }
    }
}
