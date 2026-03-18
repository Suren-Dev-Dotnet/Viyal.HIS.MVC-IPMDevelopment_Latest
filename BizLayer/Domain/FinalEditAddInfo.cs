using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class FinalEditAddInfo
    {
        public int FinalBillNo { get; set; }
        public string IPFinalBill { get; set; }
        public string PatientID { get; set; }
        public int AdmitID { get; set; }
        public int ServiceID { get; set; }
        public int DoctorID { get; set; }
        public int Qty { get; set; }
        public decimal Rate { get; set; }
        public decimal TotalAmt { get; set; }
        public bool IsInsurance { get; set; }
        public int InsuranceID { get; set; }
        public bool IsCompany { get; set; }
        public int CompanyID { get; set; }
        public bool IsDoctorOnly { get; set; }
    }
}
