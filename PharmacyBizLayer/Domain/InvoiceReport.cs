using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
   public  class InvoiceReport
   {
        public string PH_IN_SUPP_INVNO { get; set; }
        public string PH_SupplierName { get; set; }
        public string PH_IN_INV_CONVERTDT { get; set; }
        public string Tax { get; set; }
        public string Amount { get; set; }
        public string NetAmount { get; set; }
        public string InvoiceGSTType { get; set; }
        public string InvoiceType { get; set; }
        public string SupIinvoiceDate { get; set; }
        public string PH_INReceivedBy { get; set; }
        public string PH_INWarehouse { get; set; }

   }
}
