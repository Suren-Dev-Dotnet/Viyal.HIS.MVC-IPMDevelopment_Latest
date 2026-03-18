using System;
using System.Collections.Generic;
using System.Text;


namespace PharmacyBizLayer.Domain
{
   public class CollectionReport
    {
        public long PH_CSH_BILLNO { get; set; }
        public string PH_CSH_BILLDT { get; set; }
        public string PH_CSH_PATID { get; set; }
        public string PH_CSH_PATTYPE { get; set; }
        public string PH_CSH_PROCESSKEY { get; set; }
        public string PH_CSH_PATNAME { get; set; }
        public string PH_CSH_PATSALUTATION { get; set; }
        public string PH_CSH_PATSEX { get; set; }
        public decimal PH_CSH_PHONE { get; set; }
        public decimal PH_CSH_NETTAMOUNT { get; set; }
        public decimal PH_CSH_ROUNDOFF { get; set; }
        public decimal PH_CSH_TAXAMOUNT { get; set; }
        public decimal PH_CSH_CONCESSION { get; set; }
        public decimal PH_CSH_TOTAMOUNT { get; set; }
        public string PH_CSH_FINYEAR { get; set; }
        public string PH_CSH_PENDINGTOPAY { get; set; }
        public string PH_CSH_PAYMENTMODE { get; set; }
        public decimal PH_CSH_CASHRECIVEDAMT { get; set; }
        public decimal PH_CSH_CCARDRECIEVEDAMT { get; set; }
        public decimal CLAIM { get; set; }
        public string ClientName { get; set; }
        public string ClientName2 { get; set; }
        public string Address1 { get; set; }
        public string Email  { get; set; }


    }
}
