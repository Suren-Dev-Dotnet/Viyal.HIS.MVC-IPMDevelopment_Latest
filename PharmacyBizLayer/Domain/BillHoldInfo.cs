using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class BillHoldInfo
    {
        public string PH_CUR_DRUGBRANDNAME { get; set; }
        public string PH_CUR_STOCK_EXPIRYDT { get; set; }
        public decimal PH_CUR_STOCK_BILLINGPRICE { get; set; }
        public string PH_CUR_STOCK_BATCHNO { get; set; }
        public int PH_CUR_STOCK { get; set; }
        public int PH_CUR_DRUGCODE { get; set; }
        public decimal PH_ITEM_DRUG_VAT { get; set; }
        public string PH_CUR_STOCKUOM { get; set; }
        public string PH_ITEM_HSNCODE { get; set; }
        public decimal PH_CUR_STOCK_PURCHCOST { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }
        public int Qty { get; set; }
        public string ExpiryDt { get; set; }
        public string PH_ITEM_DRUG_GENERIC { get; set; }
        public string PH_CUR_STOCK_STORENAME { get; set; }
        public string PH_ITEM_DRUG_UOM { get; set; }
        public int PH_ITEM_DRUG_QTY { get; set; }
        public string PH_ITEM_STRENGTH { get; set; }
        public string PH_ItemCatShortCode { get; set; }
        public string DispenseExpiry { get; set; }
        public string PH_ITEM_RACK { get; set; }
        public decimal DiscountPre { get; set; }

        public decimal DiscountAmt { get; set; }
        public decimal DiscoutRowAmt { get; set; }
        public decimal DiscountTax { get; set; }
        public decimal DicountRowTatal { get; set; }
        public decimal RowAmt { get; set; }
        public decimal RowTax { get; set; }
        public decimal RowTotalAmt { get; set; }
        public decimal DiscountTotal { get; set; }
    }
}
