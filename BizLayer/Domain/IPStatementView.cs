using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPStatementView
    {
        public int SNO { get; set; }
        public string PARTICULARS { get; set; }
        public decimal AMOUNT { get; set; }
        public decimal TOTALAMOUNT { get; set; }
        public int HospitalID { get; set; }
        public decimal ADVANCEAMOUNT { get; set; }
        public decimal DEBITAMOUNT { get; set; }
        public decimal CREDITAMOUNT { get; set; }
        public decimal TOTALCREDITAMOUNT { get; set; }
        public string DATE { get; set; }
        public int AdmitID { get; set; }
        public string PatientID { get; set; }
        public int OrderID { get; set; }
        public string TestName { get; set; }
        public long ServiceID { get; set; }
        public string BedComments { get; set; }
        public decimal IPOrderQty { get; set; }
        public decimal ServiceRate { get; set; }
        public string HIS_IP_PatOrderID { get; set; }
        public string ServiceUom { get; set; }
        public int DoctorID { get; set; }
        public string DoctorName { get; set; }
        public string DoctorDegree { get; set; }
        public bool IsCompany { get; set; }
        public bool IsInsurance { get; set; }
        public bool HIS_Autobed { get; set; }
        public long TestId { get; set; }
        public long OPOrderId { get; set; }
        public decimal InsuranceAmt { get; set; }
        public string BedName { get; set; }
        public long BedClaimAmount { get; set; }
        public decimal TotalBedAmount { get; set; }
        public string HIS_IP_MOVEMENT_TYPE { get; set; }
        public int PackageID { get; set; }
        public int ProfileID { get; set; }

        public bool IsInsuranceFinalBill { get; set; }
        public long  BedId { get; set; }
        public long BedTotalClaimAmount { get; set; }
        public long PH_Bill_no { get; set; }
        public string? PharmacyType { get; set; }
        public string? OrderNumber { get; set; }
        public string? BillNumber { get; set; }

        //EVITAL
        public string? medicine_name { get; set; }
        public string? batch { get; set; }
        public double mrp { get; set; }
        public int loose_quantity { get; set; }
        public string? packing_size { get; set; }
        public double discount { get; set; }
        public double Subamount { get; set; }
        public decimal GRANDAMOUNT { get; set; }
        public decimal HIS_IP_OrdPrice { get; set; }
        public decimal DoctorAmt { get; set; }
        public double DiscountAmount { get; set; }
        public bool HIS_IP_ORDER_CancelFlag { get; set; }
        public bool IsDoctorOnly { get;set; }
        public List<TestView> Tests { get; set; }
    }
}
