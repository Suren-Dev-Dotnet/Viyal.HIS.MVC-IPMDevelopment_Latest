using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class CurrentStockInfo
    {
        public int PH_CUR_SEQID { get; set; }
        public int PH_CUR_DRUGCODE { get; set; }
        public string PH_CUR_OLDDRUGCODE { get; set; }
        public string PH_CUR_DRUGBRANDNAME { get; set; }
        public int PH_CUR_OPSEQID { get; set; }
        public int PH_CUR_STOCK { get; set; }
        public string PH_CUR_STOCKUOM { get; set; }
        public int PH_CUR_STOCK_INLOCK { get; set; }
        public string PH_CUR_STOCK_BATCHNO { get; set; }
        public string PH_CUR_STOCK_EXPIRYDT { get; set; }
        public decimal PH_CUR_STOCK_PURCHCOST { get; set; }
        public decimal PH_CUR_STOCK_BILLINGPRICE { get; set; }
        public bool PH_CUR_STOCKISZERO { get; set; }
        public string PH_CUR_STOCK_STORENAME { get; set; }
        public string PH_CUR_LAST_PROCESSKEY { get; set; }
        public string PH_CUR_LAST_TRANSID { get; set; }
        public bool PH_CUR_isROWACTIVE { get; set; }
        public string PH_CUR_LAST_TRANSDTTIME { get; set; }
        public string remarks { get; set; }
        public int HospitalID { get; set; }
        public long RowNumber { get; set; }
        public decimal AvgPurchaseCost { get; set; }
        public decimal TotalQty { get; set; }
        public decimal TotalValue { get; set; }
        public string Reference { get; set; }
        public decimal GrandQty { get; set; }
        public decimal GrandValue { get; set; }
        public decimal TotalPrice { get; set; }
        public string Totaldays { get; set; }
        public decimal StockQty { get; set; }
        public decimal Stockvalue { get; set; }
        public decimal TotalStockvalue { get; set; }
        public int WarehouseID { get; set; }
        public string? WarehouseName { get; set; }
        public string? Expirynotification { get; set; }
    }
}
