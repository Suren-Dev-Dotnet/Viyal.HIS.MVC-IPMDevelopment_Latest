using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class ReturnBillDeatils
    {
        public long PH_RETDTL_TRANSID { get; set; }
        public string PH_ITEM_DRUGNAME_BRAND { get; set; }
        public long PH_RETDTL_BILLNO { get; set; }
        public long PH_RETDTL_DRUGCODE { get; set; }
        public long PH_RETDTL_DRUG_QTY { get; set; }
        public string PH_RETDTL_DRUGBATCHNO { get; set; }
        public string PH_RETDTL_DRUGEXPIRYDT { get; set; }
        public decimal PH_RETDTL_DRUG_AMTEACH { get; set; }
        public decimal PH_RETDTL_DRUG_ROWTOTALAMT { get; set; }
        public decimal PH_RETDTL_DRUG_CONCESSION_AMT { get; set; }
        public decimal PH_RETDTL_DRUG_TAXPERCENT { get; set; }
        public decimal PHRETDTL_DRUG_TAXVALUE { get; set; }
        public decimal PH_RETDTL_DRUG_NETTAMT { get; set; }
        public bool PH_RETDTL_DRUG_ISACTIVE { get; set; }
        public long PH_RETDTL_DRUGSTOCK_BEFOREDISPENSE { get; set; }
        public string PH_ITEM_HSNCODE { get; set; }
        public decimal DiscountPrecenatge { get; set; }
    }
}
