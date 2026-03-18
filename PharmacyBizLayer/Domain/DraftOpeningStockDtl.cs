using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DraftOpeningStockDtl
    {
        public long DtlSeqId { get; set; }
        public long HdrSeqId { get; set; }
        public int DrugCode { get; set; }
        public string DrugBrandName { get; set; }
        public string DrugStrength { get; set; }
        public string DrugBatchNo { get; set; }
        public string DrugExpiryDt { get; set; }
        public string DrugUOM { get; set; }
        public int DrugStoreId { get; set; }
        public string DrugCatName { get; set; }
        public string DrugItemBrand { get; set; }
        public string DrugSpecNo { get; set; }
        public string DrugModel { get; set; }
        public string DrugModelNo { get; set; }
        public decimal StockQty { get; set; }
        public decimal StockRate { get; set; }
        public decimal StockValue { get; set; }
        public decimal MRP { get; set; }
        public string CreatedUser { get; set; }
        public string ModifiedUser { get; set; }
        public string CreatedDatetime { get; set; }
        public string ModifiedDatetime { get; set; }
        public bool IsActive { get; set; }
    }
}
