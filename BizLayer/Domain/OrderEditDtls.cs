using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OrderEditDtls
    {
        public long OrderId { get; set; }
        public long OrderlistID { get; set; }
        public string TestName { get; set; }
        public long TestID { get; set; }
        public int Ordqty { get; set; }
        public decimal Ordprice { get; set; }
        public decimal Ordtotal { get; set; }
        public string ModifyDt { get; set; }
        public int ModifiedBy { get; set; }
    }
}
