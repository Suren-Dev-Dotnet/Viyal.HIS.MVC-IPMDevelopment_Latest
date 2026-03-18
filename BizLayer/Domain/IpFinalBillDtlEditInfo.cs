using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
   public  class IpFinalBillDtlEditInfo
    {
        public string? TestName { get; set; }
        public int HIS_IP_OrdQty { get; set; }
        public decimal HIS_IP_Ord_RowTotal { get; set; }
        public int LIS_TestID { get; set; }
        public int AdmitID { get; set; }
        public int SeqID { get; set; }
        public decimal HIS_IP_OrdPrice { get; set; }
        public int DoctorID { get; set; }
        public bool IsCompany { get; set; }
        public bool IsInsurance { get; set; }
        public int FinalTrnsID { get; set; }
        public int IpTransID { get; set; }
    }
}
