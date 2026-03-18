using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class OrderDetails
    {
        public long SNo { get; set; }
        public long OrderlistID { get; set; }
        public long OrderId { get; set; }
        public string? PatOrderID { get; set; }
        public long TestID { get; set; }
        public long DoctorID { get; set; }
        public long DepartmentID { get; set; }
        public bool IsOrderListActive { get; set; }
        public string CreatedDt { get; set; }
        public int CreatedBy { get; set; }
        public string ModifiedDt { get; set; }
        public int ModifiedBy { get; set; }
        public bool ISStat { get; set; }
        public decimal Ordqty { get; set; }
        public decimal Ordprice { get; set; }
        public decimal RECIEVEDAMT { get; set; }
        public decimal Orddiscount { get; set; } 
        public decimal Ordtotal { get; set; }
        public decimal Ord_nettotal { get; set; }
        public int HospitalID { get; set; }
        public int PackageID { get; set; }
        public string CancelReason { get; set; }
        public string TestName { get; set; }
        public decimal TestRateCommon { get; set; }
        public bool IsCancelled { get; set; }
        public int CancelledBy { get; set; }
        public string CancelledDate { get; set; }
        public decimal TestAmount { get; set; }
        public string ServiceName { get; set; }
        public decimal Ord_Granddiscount { get; set; }
        public long CorporateId { get; set; }
        public int PerformingDoctorID { get; set; }
        public int RefferalDoctorID { get; set; }
        public decimal PerformingDoctorAmt { get; set; }
        public decimal RefferalDoctorAmt { get; set; }
        public decimal Currentpendingamount { get; set; }       
        public bool IsInsurance { get; set; }
        public string InsuranceID { get; set; }
        public long GroupId { get; set; }
        public bool IsCompany { get; set; }
        public long CompanyID { get; set; }

        public string? ProcedureNames { get; set; }

        
    }   
}
