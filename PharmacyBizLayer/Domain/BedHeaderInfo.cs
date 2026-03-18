using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class BedHeaderInfo
    {
        public int Daycount { get; set; }
        public  decimal HIS_M_Category_Rate { get; set; }
        public decimal HIS_M_NursCharge_Rate { get; set; }
        public string ServiceName { get; set; }
        public int AdmitID { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
