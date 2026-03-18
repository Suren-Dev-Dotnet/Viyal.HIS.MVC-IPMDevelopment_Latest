using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class StockMovementDetails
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
    }
}
