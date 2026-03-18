using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class StockTransfer
    {
     public string PH_CUR_DRUGBRANDNAME { get; set; }
     public decimal PH_CUR_STOCK { get; set; }
     public string PH_CUR_STOCKUOM { get; set; }
     public string PH_ItemCatShortCode { get; set; }
     public string PH_CUR_STOCK_EXPIRYDT { get; set; }
     public decimal PH_CUR_STOCK_BILLINGPRICE { get; set; }
     public string PH_CUR_STOCK_BATCHNO { get; set; }
     public decimal PH_CUR_DRUGCODE { get; set; }
     public decimal PH_ITEM_DRUG_VAT { get; set; }
     public string PH_ITEM_DRUG_MFGID { get; set; }
     public string PH_ITEM_HSNCODE { get; set; }
     public decimal BillCost { get; set; }
     public string BrandCurstock { get; set; }
     public string PH_TRAN_PROCESSIDKEY { get; set; }
     public string PH_TRAN_PROCESSCOMPLETED { get; set; }
     public bool PH_TRAN_ISACTIVE { get; set; }
     public decimal PH_TRAN_STOCKTOTRANSFER { get; set; }
     public decimal PH_TRAN_STOCKTRANSFER { get; set; }
     public decimal PH_TRAN_STOCKBALANCE { get; set; }

        
    }
}
