using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class DueDetail
    {
        public long SeqID { get; set; }
        public long Due_HeaderID { get; set; }
        public string Due_VoucherID { get; set; }
        public long Due_OrderID { get; set; }
        public decimal Due_CollectAmt { get; set; }
        public bool Due_IsActive { get; set; }
    }
}
