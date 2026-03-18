using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class StockMovementInfo
    {
        public string DrugName { get; set; }
        public long ID { get; set; }
        public long DrugCode { get; set; }
        public string BatchNum { get; set; }
        public decimal InWard { get; set; }
        public decimal OutWard { get; set; }
        public decimal NewStock { get; set; }
        public string StoreName { get; set; }
        public string Action { get; set; }
        public string Createdatetime { get; set; }
        public decimal OldStock { get; set; }
        public string Reference { get; set; }
        public int  PH_CUR_STOCK { get; set; }
        public decimal TotalStock { get; set; }
        public string BrandName { get; set; }
    }
}
