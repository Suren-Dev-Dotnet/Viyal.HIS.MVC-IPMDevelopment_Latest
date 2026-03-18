using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CorporateInvoiceView
    {
        public long CorporateId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public List<CorporateDtlViewe> CorporateDtls { get; set; }
    }
    public class CorporateDtlViewe
    {
        public int OrderID { get; set; }
        public decimal BillAmount { get; set; }
        public string OrderPatientID { get; set; }
    }
}
