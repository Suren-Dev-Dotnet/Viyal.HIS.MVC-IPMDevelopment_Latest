using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class HsnCodeReportInfo
    {
        public string PH_ITEM_HSNCODE { get; set; }
        public string PH_ITEM_DRUGNAME_BRAND { get; set; }
        public int PH_ITEM_DrugCode { get; set; }
        public int TotalQty { get; set; }
        public decimal TotalValue { get; set; }
        public decimal TaxPrec { get; set; }
        public decimal TaxDivided { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalTaxValue { get; set; }
        public string PH_ITEM_DRUG_UOM { get; set; }
    }
}
