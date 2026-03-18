using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class CashBillHeaderInfo
    {
        public string PH_CSH_BILLNO { get; set; }
        public string PH_CSH_BILLDT { get; set; }
        public string PH_CSH_PATID { get; set; }
        public string PH_CSH_PATTYPE { get; set; }
        public string PH_CSH_PATNAME { get; set; }
        public string PH_CSH_PATSALUTATION { get; set; }
        public string PH_CSH_PATSEX { get; set; }
        public string PH_CSH_PHONE { get; set; }
        public decimal PH_CSH_NETTAMOUNT { get; set; }
        public decimal PH_CSH_ROUNDOFF { get; set; }
        public decimal PH_CSH_TAXAMOUNT { get; set; }
        public decimal PH_CSH_CONCESSION { get; set; }
        public decimal PH_CSH_TOTAMOUNT { get; set; }
        public string PH_CSH_FINYEAR { get; set; }
        public string PH_CSH_PAYMENTMODE { get; set; }
        public decimal PH_CSH_CASHRECIVEDAMT { get; set; }
        public decimal PH_CSH_CCARDRECIEVEDAMT { get; set; }
        public string PH_CSH_PROCESSKEY { get; set; }
        public decimal PH_CSH_PENDINGTOPAY { get; set; }
        public decimal PH_CSH_ADVANCEADJUSTED { get; set; }
        public decimal PH_CSH_ADVANCEVOUCHERNO { get; set; }
        public decimal PH_CSH_CURRENTPENDING_AMOUNT { get; set; }
        public bool PH_CSH_ISactive { get; set; }
        public string PH_CSH_CreateDUser { get; set; }
        public string PH_CSH_PRECRIPTIONID { get; set; }
        public decimal PH_CSH_REFUNDAMT { get; set; }
        public decimal PH_CSH_CURREFUNDAMT { get; set; }
        public string PH_REF_DOCTOR { get; set; }
        public string PH_CSH_Relation { get; set; }
        public string StoreName { get; set; }
        public decimal CashAmt { get; set; }
        public decimal CreditCardAmt { get; set; }
        public decimal DebitCardAmt { get; set; }
        public decimal ThroughBankAmt { get; set; }
    }
}
