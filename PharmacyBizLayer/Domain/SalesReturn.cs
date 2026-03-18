using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
  public  class SalesReturn
  {
   public long PH_RET_BILLNO { get; set; }
   public string PH_CSH_PATID { get; set; }
   public string PH_RET_BILLDT { get; set; }
   public string PH_CSH_PATNAME { get; set; }
   public string PH_CUR_DRUGBRANDNAME { get; set; }
   public string PH_CSHDTL_DRUGBATCHNO { get; set; }
   public string PH_CSHDTL_DRUGEXPIRYDT { get; set; }
   public decimal PH_CSHDTL_DRUG_QTY { get; set; }
   public decimal PH_CSHDTL_DRUG_AMTEACH { get; set; }
   public decimal PH_CSHDTL_DRUG_ROWTOTALAMT { get; set; }
   public decimal PHCSHDTL_DRUG_TAXVALUE { get; set; }
   public decimal PH_CSHDTL_DRUG_NETTAMT { get; set; }
   public int PH_CSHDTL_DRUGCODE { get; set; }
   public string PH_CUR_STOCK_STORENAME { get; set; }
   public decimal PH_ITEM_DRUG_VAT { get; set; }
   public long PH_ITEM_DrugCode { get; set; }
   public long RowNumber { get; set; }
   public decimal PH_CSH_ROUNDOFF { get; set; }
   public decimal PH_CSH_NETTAMOUNT { get; set; }
   public decimal PH_CSH_TAXAMOUNT { get; set; }
   public decimal PH_CSH_TOTAMOUNT { get; set; }
   public decimal PH_CSH_CASHRECIVEDAMT { get; set; }
   public string PH_CSH_PROCESSKEY { get; set; }
   public string HIS_PH_STORENAME { get; set; }
   public long HIS_PH_STOREMASTER { get; set; }
    public string HIS_PH_STORELOCATION { get; set; }
    public string HIS_PH_Address { get; set; }

    }
}
