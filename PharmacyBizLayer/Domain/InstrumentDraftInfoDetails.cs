using System;
using System.Collections.Generic;
using System.Text;

namespace PharmacyBizLayer.Domain
{
    public class InstrumentDraftInfoDetails
    {
        public long DtlSeqID { get; set; }
        public long DraftSeqID { get; set; }
        public string Instrumentame { get; set; }
        public int InstrumentCode { get; set; }
        public string ModelName { get; set; }
        public string ModelNo { get; set; }
        public string CompanyName { get; set; }
        public decimal Rate { get; set; }
        public decimal MRP { get; set; }
        public int Qty { get; set; }
        public int FreeQty { get; set; }
        public decimal Amount { get; set; }
        public decimal Tax { get; set; }
        public decimal NetAmount { get; set; }
        public decimal TaxPrecentage { get; set; }
        public decimal Discount { get; set; }
    }
}
