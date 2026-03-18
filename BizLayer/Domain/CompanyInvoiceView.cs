using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Domain
{
    public class CompanyInvoiceView
    {
        public long CompanyId { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public string? HIS_ClaimType { get; set; }
        public List<CompanyDtlView> CompanyDtls { get; set; }
        public string? ReUseBatchID { get; set; }
    }
    public class CompanyDtlView
    {
        public int OrderID { get; set; }
        public decimal BillAmount { get; set; }
        public string? OrderPatientID { get; set; }
        public string? CreateDt { get; set; }
    }
}
