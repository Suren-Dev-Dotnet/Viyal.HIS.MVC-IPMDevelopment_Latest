using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPAdvanceCollectionInfo
    {
        public string AdvanceDate { get; set; }
        public string PatName  { get; set; }
        public string AdvanceAmt { get; set; }
        public int HIS_OPIP_AdvanceID { get; set; }
        public string HIS_OPIP_PatiendID { get; set; }
        public string HIS_OPIP_CASH { get; set; }
        public string HIS_OPIP_CCARD { get; set; }
        public string HIS_OPIP_DCARD { get; set; }
        public string BankAmt { get; set; }
        public string HIS_Cheq_Amt { get; set; }
    }
}
