using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DueCollectionReport
    {
        public long BillNo { get; set; }
        public decimal DueAmount { get; set; }
        public decimal DueCollectedAmt { get; set; }
        public string CreatedDate { get; set; }
        public long HospitalID { get; set; }
        public string CreatedUser { get; set; }
        public decimal TotalAmount { get; set; }
        public string PH_CSH_PATID { get; set; }
        public string PH_CSH_PATNAME { get; set; }
        public decimal CurrentDue { get; set; }
        public decimal CollectedAmt { get; set; }
    }
}
