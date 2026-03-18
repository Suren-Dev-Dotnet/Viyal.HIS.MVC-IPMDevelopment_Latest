using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class ReturnBillHeader
    {
        public long PH_RET_BILLNO { get; set; }
        public string PH_RET_BILLDT { get; set; }
        public string PH_RET_PATID { get; set; }
        public string PH_RET_PATTYPE { get; set; }
        public string PH_RET_PROCESSKEY { get; set; }
        public string PH_RET_PATNAME { get; set; }
        public string PH_RET_PATSALUTATION { get; set; }
        public string PH_RET_PATSEX { get; set; }
        public long PH_RET_PHONE { get; set; }
        public decimal PH_RET_NETTAMOUNT { get; set; }
        public decimal PH_RET_ROUNDOFF { get; set; }
        public decimal PH_RET_TAXAMOUNT { get; set; }
        public decimal PH_RET_CONCESSION { get; set; }
        public decimal PH_RET_TOTAMOUNT { get; set; }
        public string PH_RET_FINYEAR { get; set; }
        public string PH_RET_PAYMENTMODE { get; set; }
        public decimal PH_RET_CASHRECIVEDAMT { get; set; }
        public decimal PH_RET_CCARDRECIEVEDAMT { get; set; }
        public decimal PH_RET_PENDINGTOPAY { get; set; }
        public decimal PH_RET_ADVANCEADJUSTED { get; set; }
        public decimal PH_RET_ADVANCEVOUCHERNO { get; set; }
        public string PH_RET_CURRENTPENDING_AMOUNT { get; set; }
        public bool PH_RET_ISactive { get; set; }
        public string PH_RET_CreateDUser { get; set; }
        public string PH_RET_PRECRIPTIONID { get; set; }
        public decimal PH_RET_REFUNDAMT { get; set; }
        public decimal PH_RET_CURREFUNDAMT { get; set; }
        public string PH_REF_DOCTOR { get; set; }
        public string PH_FreeGroupName { get; set; }
        public bool IsFree { get; set; }
        public int PH_CSH_BILLNO { get; set; }
        public string PH_CSH_BILLDT { get; set; }
        //Non Table Columns
        //To show warehouse information in sales return print - Habib 14/09/2021
        public string RET_STORENAME { get; set; }
        public string CSH_STORENAME { get; set; }
        public string RET_GST { get; set; }
    }
}
