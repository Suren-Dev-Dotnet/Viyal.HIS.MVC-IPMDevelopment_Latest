using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
   public class OPCollectionReport
    {
        public decimal GrandTotal { get; set; }
        public decimal RecivedAmt { get; set; }
        public decimal Due_CollectedAmt { get; set; }
        public decimal RefundAmt { get; set; }
        public string UserName { get; set; }
        public long CreatedBy { get; set; }
        public string DoctorName { get; set; }
        public long DoctorID { get; set; }
        public decimal Currentpendingamount { get; set; }
        public decimal Ord_nettotal { get; set; }
        public string CorporateName{ get; set; }
        public long RefferdById { get; set; }
    }
}
