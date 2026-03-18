using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InstrumentBillHeader
    {
        public long PH_CSH_BILLNO { get; set; }
        public string BillDt { get; set; }
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public decimal PH_CSH_NETTAMOUNT { get; set; }
        public decimal PH_CSH_ROUNDOFF { get; set; }
        public decimal PH_CSH_TAXAMOUNT { get; set; }
        public decimal PH_CSH_CONCESSION { get; set; }
        public decimal PH_CSH_TOTAMOUNT { get; set; }
        public decimal PH_CSH_CASHRECIVEDAMT { get; set; }
        public decimal PH_CSH_CURRENTPENDING_AMOUNT { get; set; }
        public string PH_CSH_PROCESSKEY { get; set; }
        public string PH_CSH_BILLDT { get; set; }
        public decimal PH_CSH_REFUNDAMT { get; set; }
    }
}
