using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPOrderDtl
    {
        public int SNO { get; set; }
        public int HIS_IP_ORDER_TRANSID { get; set; }
        public int HIS_IP_PatAdmissionID { get; set; }
        public int HIS_IP_ORDERID { get; set; }
        public string HIS_IP_PatOrderID { get; set; }
        public int HIS_IP_BedID_whileOrder { get; set; }
        public long HIS_IP_ORDER_TestID { get; set; }
        public string HIS_IP_Order_Trans_Dt { get; set; }
        public bool HIS_IP_ORDER_isStat { get; set; }
        public decimal HIS_IP_OrdQty { get; set; }
        public decimal HIS_IP_OrdPrice { get; set; }
        public decimal HIS_IP_Ord_RowTotal { get; set; }
        public bool HIS_IP_ORDER_CancelFlag { get; set; }
        public int HIS_IP_OrderCreatedUserCode { get; set; }
        public string HIS_IP_OrderCreatedDttime { get; set; }
        public bool ISPACKAGE { get; set; }
        public string UPDATE_USER { get; set; }
        public string UPDATE_DATETIME { get; set; }
        public int HIS_OP_Orderid { get; set; }
        public string TestName { get; set; }
        public int HIS_IP_Order_DocID { get; set; }
        public decimal DiscountAmount { get; set; }
        public string PatientID { get; set; }
        public int OrderID { get; set; }
        public bool IsInsurance { get; set; }
        public int InsuranceID { get; set; }
        public bool IsCompany { get; set; }
        public long CompanyID { get; set; }
        public int DoctorID { get; set; }
        public  decimal DoctorAmt { get; set; }
        public long? PharmacyDetailId { get; set; }
        public bool IsDoctorOnly { get; set; }
        public string? ProcedureName { get; set; }
    }
}