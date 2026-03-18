using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class ProfitMargin
    {
        public string DrugName { get; set; }
        public string Batch { get; set; }
        public string ExpiryDate { get; set; }
        public int SaleQty { get; set; }
        public decimal PurchaseRatePerUnit { get; set; }
        public decimal PurchaseValue { get; set; }
        public decimal SellingPricePerUnit { get; set; }
        public decimal SalesValue { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal NetSalevalue { get; set; }
        public decimal MarginPerUnit { get; set; }
        public decimal TotalMargin { get; set; }
        public double MarginPercentage { get; set; }
        public string ClientName { get; set; }
        public string Warehouse { get; set; }
        public string WarehouseID { get; set; }
        
    }
}
