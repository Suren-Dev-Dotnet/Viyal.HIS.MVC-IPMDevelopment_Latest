using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InstrumentInvoiceHeader
    {
        public long PH_IN_SEQID { get; set; }
        public string PH_IN_DOCNO { get; set; }
        public int PH_IN_SUPID { get; set; }
        public string PH_IN_POREFNO { get; set; }
        public string PH_IN_UniqueKey { get; set; }
        public string PH_IN_ENTRYDATE { get; set; }
        public int PH_IN_ITEMCOUNT { get; set; }
        public bool PH_IN_ISTOINVOICEDONE { get; set; }
        public int PH_IN_INVOiCENO { get; set; }
        public string PH_IN_SUPP_INVNO { get; set; }
        public string PH_IN_INV_CONVERTDT { get; set; }
        public decimal PH_IN_TOTAL_AMOUNT { get; set; }
        public string PH_IN_CreatedUser { get; set; }
        public string PH_IN_ModifiedBy { get; set; }
        public string PH_IN_ModifiedDTtime { get; set; }
        public string PH_INReceivedBy { get; set; }
        public string PH_INWareHouse { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmount { get; set; }
        public long HospitalID { get; set; }
        public string DisType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal DiscountAmt { get; set; }
        public string InvoiceType { get; set; }
        public string InvoiceGSTType { get; set; }
        public string PH_SupplierName { get; set; }
    }
}
