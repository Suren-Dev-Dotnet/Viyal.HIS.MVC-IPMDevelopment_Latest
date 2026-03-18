namespace PharmacyBizLayer.Domain
{
    public class BillHeader
    {
        public long PH_CSH_BILLNO { get; set; }
        public string BillDt { get; set; }
        public string PH_CSH_PATID { get; set; }
        public string PH_CSH_PATNAME { get; set; }
        public string PH_CSH_PATSEX { get; set; }
        public decimal PH_CSH_NETTAMOUNT { get; set; }
        public decimal PH_CSH_ROUNDOFF { get; set; }
        public decimal PH_CSH_TAXAMOUNT { get; set; }
        public decimal PH_CSH_CONCESSION { get; set; }
        public decimal PH_CSH_TOTAMOUNT { get; set; }
        public decimal PH_CSH_CASHRECIVEDAMT { get; set; }
        public decimal PH_CSH_CURRENTPENDING_AMOUNT { get; set; }
        public string PH_CSH_PROCESSKEY { get; set; }
        public string PH_CSH_BILLDT { get; set; }
        public decimal PH_CSH_REFUNDAMT { get; set; }
        public string PH_REF_DOCTOR { get; set; }
        public string PH_CSH_PHONE { get; set; }
        public string PH_CSH_Relation { get; set; }
        public string StoreName { get; set; }
        public string PH_CSH_PATTYPE { get; set; }
        public decimal PH_CSH_PENDINGTOPAY { get; set; }
        public string PatinetAge { get; set; }
        public long Mobile { get; set; }
        public bool IsIntent { get; set; }
        public string UserName { get; set; }
        public string PH_CSH_Company { get; set; }
        public bool IsCompanyBill { get; set; }
        public int PH_CSH_CompanyId { get; set; }
        public decimal CashAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
        public decimal ChequeAmt { get; set; }
        public string PH_CSH_Department { get; set; }
        public string PH_CSH_StaffCode { get; set; }
        public bool IsInsuranceBill { get; set; }
        public int InsuranceId { get; set; }
        public string InsuranceName { get; set; }
        public string PH_CSH_PAYMENTMODE { get; set; }
        public int CurrentIndex { get; set; }
        public int TotalPageCount { get; set; }
        public int TotalRecordCount { get; set; }
        public int RowNumber { get; set; }
        public long ClinicID { get; set; }
        public bool HIS_Active { get; set; }


    }
}
