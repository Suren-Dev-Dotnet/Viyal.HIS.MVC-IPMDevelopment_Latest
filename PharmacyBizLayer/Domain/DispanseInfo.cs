using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DispanseInfo
    {
        public string PatinetID { get; set; }
        public string Lis_PatFirstName { get; set; }
        public string Lis_Sex { get; set; }
        public string Lis_AgeDays { get; set; }
        public string Lis_AgeMonth { get; set; }
        public string Lis_AgeYear { get; set; }
        public string HIS_RELATION { get; set; }
        public string HIS_RELATIONNAME { get; set; }
        public string HIS_PHONE { get; set; }
        public string LisAddress { get; set; }
        public string LIS_RefDRNAME { get; set; }
        public string LIS_RefrDRid { get; set; }
        public List<DrugInfo> DrugInfos { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Roundoff { get; set; }
        public decimal Consession { get; set; }
        public string DiscountType { get; set; }
        public decimal DiscountRate { get; set; }
        public decimal PendingtoPay { get; set; }
        public decimal NetTotlaAmount { get; set; }

        public decimal CashReceivedAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
        public decimal ChequeAmt { get; set; }
        public string CreditCardNumber { get; set; }
        public string DebitCardNumber { get; set; }
        public string ChequeNo { get; set; }
        public string BankRefNum { get; set; }
        public string StoreName { get; set; }
        public long Mobile { get; set; }

        public long HoldBillId { get; set; }
        public string PaymentMode { get; set; }
        public bool IsCompanyBill { get; set; }
        public int PH_CSH_CompanyId { get; set; }
        public string PH_CSH_Company { get; set; }
        public string PH_CSH_StaffCode { get; set; }
        public string PH_CSH_Department { get; set; }
        public bool PH_CSH_IsResponse { get; set; }
        public string Lis_Pattype { get; set; }
        public string PatType { get; set; }
        public bool IsIntent { get; set; }
        public int RetrurntBill { get; set; }
        public bool IsInsuranceBill { get; set; }
        public int InsuranceId { get; set; }
        public string InsuranceName { get; set; }
        public bool Isroundoff { get; set; }
    }
}
