using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class DrugCalculation
    {
        public decimal NewBilling { get; set; }
        public decimal Tax { get; set; }
        public decimal TotalAmt { get; set; }
        public decimal BillingCost { get; set; }
        public decimal DiscountPrize { get; set; }
        public decimal DisTotalAmount { get; set; }
    }
}
