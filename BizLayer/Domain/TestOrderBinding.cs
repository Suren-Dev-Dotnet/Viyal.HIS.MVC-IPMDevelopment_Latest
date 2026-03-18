using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public  class TestOrderBinding
    {
        public long TestId { get; set; }
        public string TestName { get; set; }
        public decimal TestRateCommon { get; set; } 
        public string ServiceName { get; set; }
        public string TypeImageUrl { get; set; }
        public bool QTY_Enable { get; set; }
        public bool RATE_Enable { get; set; }
        public bool IsTestExist { get; set; }
        public string CurrentDate { get; set; }
        public decimal IPRate { get; set; }
        public string Ordqty { get; set; }
        public string Ordprice { get; set; }
        public string Ordtotal { get; set; }
        public string OrderID { get; set; }
        public bool IsPreDocRate { get; set; }
        public bool IsRefDocRate { get; set; }
        public decimal RefDoctorAmt { get; set; }
        public decimal PreDoctorAmt { get; set; }
        public decimal HospitalRate { get; set; }
        public int PerformingDoctorID { get; set; }
        public int RefferalDoctorID { get; set; }
        public bool IsDoctorOnly { get; set; }
        public bool IsInsurance { get; set; }
        public int InsuranceID { get; set; }
        public bool IsCompany { get; set; }
        public long CompanyID { get; set; }
        public int PackageID { get; set; }
        public bool TestDisallow { get; set; }
        public bool ISActive { get; set; }
    }
}
