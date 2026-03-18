using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DueBills
    {
        public int PH_CSH_BILLNO { get; set; }
        public string PH_CSH_BILLDT { get; set; }
        public decimal PH_CSH_NETTAMOUNT { get; set; }
        public decimal PH_CSH_PENDINGTOPAY { get; set; }
        public string PH_CSH_PAYMENTMODE { get; set; }
    }
}
