using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public  class DuePatient
    {
        public string PH_CSH_PATID { get; set;  }
        public string PH_CSH_PATNAME { get; set; }
        public decimal PendingAmount { get; set; }
        public string PH_CSH_PAYMENTMODE { get; set; }
        public string PH_CSH_Company { get; set; }
        public string InsuranceName { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public decimal TotalDue {  get; set; }
    }
}
