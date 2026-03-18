using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public  class ServiceWiseInfo
    {
        public string PatientID { get; set; }
        public string TestName { get; set; }
        public string HIS_IP_FINALBILLID { get; set; }
        public int HIS_IP_FINALADMISSIONID { get; set; }
        public string FinalBillDate { get; set; }
        public decimal HIS_IP_without_Disc_Amount { get; set; }
        public int LIS_TestID { get; set; }
        public int OrderID { get; set; }
        public string PatOrderID { get; set; }
        public string OrderPatID { get; set; }
        public string OrderType { get; set; }
        public decimal Ordtotal { get; set; }
        public string PatientName { get; set; }
        
        public string CreatedDt { get; set; } 
        public int NumOfCount { get; set; }
        public decimal Ordprice { get; set; }
        public decimal TotalAmt { get; set; }
    }
}
