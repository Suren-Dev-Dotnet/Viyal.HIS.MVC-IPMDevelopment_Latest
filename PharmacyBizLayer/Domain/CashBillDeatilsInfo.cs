using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class CashBillDeatilsInfo
    {
        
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
        public decimal DiscountPrecenatge { get; set; }
    }
}
