using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class PatientInvestDetails
    {
        public int SNO { get; set; }
        public long PatInvestDetSeqid { get; set; }
        public long PatInvestHeaderSeqid { get; set; }
        public long InvestigationSeqid { get; set; }
        public string InvestigationName { get; set; }
        public decimal InvestigationTotal { get; set; }
        public decimal InvestigationDiscount { get; set; }
        public decimal InvestigationNetAmt { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public bool IsActive { get; set; }
        public bool IsVerified { get; set; }
        public string Visitid { get; set; }
        public int HIS_Orderid { get; set; }
        public string LIS_RESULT { get; set; }
        public bool HIS_PackageActive { get; set; }
        public int LIS_Profileid { get; set; }
        public int LIS_Packageid { get; set; }
        public long HospitalID { get; set; }
    }
}
