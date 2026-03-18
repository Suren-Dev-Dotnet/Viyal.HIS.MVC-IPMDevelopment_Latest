using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class CashBillPatInfo
    {
        public long BillNo { get; set; }
        public string BillDate { get; set; }
        public string PatientID { get; set; }
        public string PatientType { get; set; }
        public string ProcessKey { get; set; }
        public string PatientName { get; set; }
        public string PatSaluation { get; set; }
        public string PatSex { get; set; }
        public long PhoneNumber { get; set; }
        public decimal NetAmount { get; set; }
        public decimal Roundoff { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal consession { get; set; }
        public decimal TotalAmount { get; set; }
        public string FinYear { get; set; }
        public string Paymentmode { get; set; }
        public decimal CashRecivedAmont { get; set; }
        public decimal CardRecivedAmount { get; set; }
        public decimal pendingtoPay { get; set; }
        public decimal CashAdvanceAdjusted { get; set; }
        public decimal CashAdvanceVoucherNo { get; set; }
        public decimal CurrentPendingAmount { get; set; }
        public bool IsActive { get; set; }
        public string CreatedUser { get; set; }
        public string PRECRIPTIONID { get; set; }
        public decimal RefoundAmount { get; set; }
        public decimal CurrentRefoundAmount { get; set; }
        public string StroeRoom { get; set; }
        public string PatPhone { get; set; }
        public decimal Grandroundtotal { get; set; }
        public string Patage { get; set; }
        public string RefDoctor { get; set; }
        public string GroupName { get; set; }
        public bool isFree { get; set; }
        public string Relation { get; set; }
        public string TidNumber { get; set; }
        public string Staffcode { get; set; }
        public string CompanyName { get; set; }
        public bool IsClaim { get; set; }
        public string Department { get; set; }
        public bool isResponse { get; set; }
        public string orderid { get; set; }
        public string claimip { get; set; }
        public string tempprocesskey { get; set; }
        public string Chequeno { get; set; }
        public string Bankname { get; set; }
        public string Chequedate { get; set; }
        public string Urnno { get; set; }
        public string fournum { get; set; }
        public string DiscountType { get; set; }
        public decimal DiscountRate { get; set; }
        public decimal CashAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
        public decimal ChequeAmt { get; set; }
        public string CreditCardNumber { get; set; }
        public string DebitCardNumber { get; set; }
        public string BankRefNum { get; set; }
        public int HospitalID { get; set; }
        public string StoreName { get; set; }
        public bool IsCompanyBill { get; set; }
        public int PH_CSH_CompanyId { get; set; }
        public string PH_CSH_Company { get; set; }
        public string PH_CSH_StaffCode { get; set; }
        public string PH_CSH_Department { get; set; }
        public bool PH_CSH_IsResponse { get; set; }
        public string HIS_BatchID { get; set; }
        public string PatinetAge { get; set; }
        public bool IsIntent { get; set; }
        public bool IsInsuranceBill { get; set; }
        public int InsuranceId { get; set; }
        public string InsuranceName { get; set; }
        public long ClinicID { get; set; }
        public bool Isroundoff { get; set; }

        #region CashBillDtl
        public long PH_CSHDTL_TRANSID { get; set; }
        public long PH_CSHDTL_BILLNO { get; set; }
        public string PH_CUR_DRUGBRANDNAME { get; set; }
        public int PH_CSHDTL_DRUGCODE { get; set; }
        public decimal PH_CSHDTL_DRUG_QTY { get; set; }
        public string PH_CSHDTL_DRUGBATCHNO { get; set; }
        public string PH_CSHDTL_DRUGEXPIRYDT { get; set; }
        public decimal PH_CSHDTL_DRUG_AMTEACH { get; set; }
        public decimal PH_CSHDTL_DRUG_ROWTOTALAMT { get; set; }
        public decimal PH_CSHDTL_DRUG_CONCESSION_AMT { get; set; }
        public decimal PH_CSHDTL_DRUG_TAXPERCENT { get; set; }
        public decimal PHCSHDTL_DRUG_TAXVALUE { get; set; }
        public decimal PH_CSHDTL_DRUG_NETTAMT { get; set; }
        public bool PH_CSHDTL_DRUG_ISACTIVE { get; set; }
        public decimal PH_CSHDTL_DRUGSTOCK_BEFOREDISPENSE { get; set; }
        public string Uom { get; set; }
        public string PH_ITEM_HSNCODE { get; set; }
        public string PH_ItemCatShortCode { get; set; }
        public string ExpiryDt { get; set; }
        public decimal PH_CUR_STOCK_PURCHCOST { get; set; }
        public string PH_ManufactureName { get; set; }
        #endregion
    }
}
