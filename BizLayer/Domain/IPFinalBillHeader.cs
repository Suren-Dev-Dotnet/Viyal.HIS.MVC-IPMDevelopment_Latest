using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class IPFinalBillHeader
    {
        public int SNO { get; set; }
        public int HIS_IP_FinalTransID { get; set; }
        public string HIS_IP_Final_BillID { get; set; }
        public string HIS_IP_Final_PatID { get; set; }
        public int HIS_IP_Final_AdmitID { get; set; }
        public int HIS_IP_Final_BillNo { get; set; }
        public string HIS_IP_Final_Prefix { get; set; }
        public decimal HIS_IP_Final_Amount { get; set; }
        public decimal HIS_IP_Final_Tot_Disc { get; set; }
        public decimal HIS_Granddiscount { get; set; }
        public decimal HIS_IP_Final_NetAmt { get; set; }
        public string HIS_IP_GranddisType { get; set; }
        public string HIS_FINYEAR { get; set; }
        public decimal HIS_CASHRECIEVEDAMT { get; set; }
        public decimal HIS_CCARDRECIEVEDAMT { get; set; }
        public decimal HIS_DCARDRECEIVEDAMT { get; set; }
        public decimal HIS_PENDINGTOPAY { get; set; }
        public decimal HIS_ADVANCEADJUSTED { get; set; }
        public string HIS_CCARDNO { get; set; }
        public string HIS_DCARDNO { get; set; }
        public decimal HIS_CurrentPendingAmount { get; set; }
        public bool HIS_IP_FinalIsActive { get; set; }
        public string HIS_IP_CreateDTtm { get; set; }
        public int HIS_IP_CreatedUSer { get; set; }
        public string HIS_IP_DISCOUNT_TYPE { get; set; }
        public bool HIS_IP_HasRefund { get; set; }
        public decimal HIS_IP_RefundAmt { get; set; }
        public bool HIS_IP_RefundSettled { get; set; }
        public decimal HIS_IP_Current_Refund { get; set; }
        public string DISCHARGE_DATE { get; set; }
        public string Physical_Discharge_Date { get; set; }

        public decimal HIS_IPFINALBILL { get; set; }
        public decimal HIS_INS_TOTALBILLAMT { get; set; }
        public bool HIS_IsClaim { get; set; }
        public string HIS_BatchID { get; set; }
        public bool HIS_IS_THROUGHBANK { get; set; }
        public decimal HIS_THROUGHBANKAMT { get; set; }
        public string HIS_TRANSATIONID { get; set; }
        public string HIS_ServiceTax { get; set; }
        public decimal HIS_ServiceTaxAmt { get; set; }
        public string HIS_Chqno { get; set; }
        public long HospitalID { get; set; }
        public decimal ChqAmount { get; set; }
        public string ReceivedAmount { get; set; }
        public bool HIS_Autobed { get; set; }
        public bool HIS_DtldReport { get; set; }
        public bool HIS_Header{ get; set; }
        public string PatinetName { get; set; }
        public int HIS_IsSentForAuthorise { get; set; }
        public int HIS_AuthoriseUserCode { get; set; }
        public string Name { get; set; }
        public string HIS_M_BEDCONCATALL { get; set; }
        public decimal AdvanceTotal { get; set; }
        public decimal Advance { get; set; }
        public string InsuranceName { get; set; }
        public decimal InsuranceAmt { get; set; }
        public decimal InsuranceApprovedAmt { get; set; }
        public decimal CompanyAmt { get; set; }
        public string UserName { get; set; }
        public long HIS_CompanyID { get; set; }
        public string RELATION_NAME { get; set; }
        public long HIS_INS_ClaimID { get; set; }
        public long HIS_InsuranceCompanyID { get; set; }
        public int ModifiedUser { get; set; }
        public string ModifiedDatetime { get; set; }
        public string Admit_DATE { get; set; } //This code already here we just use it
        public string AdmissionID { get; set; }

        public string BillNO { get; set; } //add new Bill 
        public decimal FirstCollectedamt { get; set; } // ticket 407

        public bool IsInsurance { get; set; }
        public int HIS_INS_Claim { get; set; }

        public long ClinicID { get; set; }


        public int Result { get; set; }
        public int OrderID { get; set; }
        public string Payment_Mode { get; set; }
        public string Payment_Amounts { get; set; }
        public string RefundCreatedTime { get; set; }

        public int CurrentIndex { get; set; }
        public int TotalPageCount { get; set; }
        public int TotalRecordCount { get; set; }
    }
}
