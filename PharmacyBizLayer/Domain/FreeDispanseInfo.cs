using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class FreeDispanseInfo
    {
        public int PH_CSH_BILLNO { get; set; }
        public string BillDt { get; set; }
        public string PH_CSH_PATNAME { get; set; }
        public string PH_CSH_TOTAMOUNT { get; set; }
        public string PH_CSH_TAXAMOUNT { get; set; }
    }
}
