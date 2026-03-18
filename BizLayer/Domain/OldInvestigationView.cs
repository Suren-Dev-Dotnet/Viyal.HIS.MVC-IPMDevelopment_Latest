using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BizLayer.Domain
{
    public class OldInvestigationView
    {
        public string InvestigationNotes { get; set; }
        public string Department { get; set; }
        public string DepartmentRefNotes { get; set; }
        public string Doctor { get; set; }
        public string DoctorRefNotes { get; set; }
        public bool IsVerified { get; set; }
        public long InvestigationSeqid { get; set; }
        public string InvestigationName { get; set; }
        public decimal InvestigationTotal { get; set; }
        public decimal InvestigationDiscount { get; set; }
        public decimal InvestigationNetAmt { get; set; }
        public string LIS_RESULT { get; set; }
        public int HIS_Orderid { get; set; }
        public int LIS_Profileid { get; set; }
        public int LIS_Packageid { get; set; }
    }
}
