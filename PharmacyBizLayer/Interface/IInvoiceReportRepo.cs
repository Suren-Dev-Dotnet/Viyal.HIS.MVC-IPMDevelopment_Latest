using System;
using System.Collections.Generic;
using System.Text;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
  public interface IInvoiceReportRepo
    {
        List<InvoiceReport> GetInvoiceReportsDeatislByDate(string FromDate, string ToDate, string invoiceVatType, string invoiceType,long HospitalId);
    }
}
