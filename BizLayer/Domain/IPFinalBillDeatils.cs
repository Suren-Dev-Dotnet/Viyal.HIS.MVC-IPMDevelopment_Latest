using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPFinalBillDeatils
    {
        public int HIS_IP_FINALTRANSDTL_ID { get; set; }
        public int HIS_IP_FINALORDERID { get; set; }
        public string? HIS_IP_FINALBILLID { get; set; }
        public string? HIS_IP_FINALORDERStartDate { get; set; }
        public string? HIS_IP_FINALOrderPatID { get; set; }
        public int HIS_IP_FINALADMISSIONID { get; set; }
        public string? HIS_IP_FINALORDERTYPE { get; set; }
        public string? HIS_IP_FINALOrderDt { get; set; }
        public bool HIS_IP_FINALORDER_PayFlag { get; set; }
        public int HIS_IP_FINALFirstAdmitBedID { get; set; }
        public int HIS_IP_FINALCurrentBedID { get; set; }
        public bool HIS_IP_FINALOrdersClosed_Status { get; set; }
        public string? HIS_IP_FINALOrdersClosedDttime { get; set; }
        public string? HIS_IP_FINALOrderCreateDttime { get; set; }
        public bool HIS_IP_FINALOrderIsActive { get; set; }
        public string? HIS_IP_FINALLocationId { get; set; }
        public int LIS_TestID { get; set; }
        public string? TestName { get; set; }
        public int HIS_IP_Final_BillNo { get; set; }
        public decimal HIS_IP_Disc { get; set; }
        public decimal HIS_IP_without_Disc_Amount { get; set; }
        public decimal HIS_IP_with_Disc_Amount { get; set; }
        public bool HIS_Autobed { get; set; }
        public bool HIS_DtldReport { get; set; }//485
        public bool HIS_Header { get; set; }//485
        public string? HIS_IP_CreateDTtm { get; set; }
        public int DoctorID { get; set; }
        public decimal DoctorAmt { get; set; }
        public int OrderID { get; set; }
        public decimal InsuranceAmt { get; set; }
        public long BedId { get; set; }
        public long TotalBedAmount { get; set; }
        public decimal BilledRate { get; set; }
    }
}
