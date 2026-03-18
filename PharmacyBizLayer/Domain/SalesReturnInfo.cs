using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class SalesReturnInfo
    {
        public long BillNo { get; set; }
        public string StoreName { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal RoundAmount { get; set; }
        public decimal DisCount { get; set; }
        public decimal NetAmount { get; set; }
        public ReturnDrugInfo[] returnDrugInfos { get; set; }
    }
    public class ReturnDrugInfo
    {
        public int DrugCode { get; set; }
        public string DrugName { get; set; }
        public string Batch { get; set; }
        public string ExpiryDate { get; set; }
        public int Qty { get; set; }
        public int ReturnQty { get; set; }
        public decimal MRP { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal TaxPrecentage { get; set; }
        public decimal NetAmount { get; set; }
    }
}
