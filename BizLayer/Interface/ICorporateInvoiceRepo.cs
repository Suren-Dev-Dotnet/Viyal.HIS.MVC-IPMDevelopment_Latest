using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;
namespace BizLayer.Interface
{
    public interface ICorporateInvoiceRepo
    {
        bool InsertNewCorporateInvoice(CorporateInvoiceHdrInfo corporateInvoiceHdrInfo);
        int InsertCorporateDtl(CorporateInvoiceDtlInfo corporateInvoiceDtl);
        List<CorporateInvoiceDtlInfo> GetPrintDeatilsByInvoiceBill(long BillNo, long Hospitalid);
        List<CorporateInvoiceDtlInfo> GetPrintInvioceDetailByBatchId(string BatchId, long Hospitalid);

        List<OrderDetails> GetPrintOrderDeatilsByOrderId(long OrderId ,long HospitalId);
        long InvoiceMaxNumber();
        List<CorporateInvoiceHdrInfo> GetCorporateInvoiceMasterByHospital(long Hospitalid, string FromDate, string ToDate);
        List<CorporateInvoiceDtlInfo> GetCorporateInvoiceDtlByBatch(string Batch);
        List<CorporateInvoiceHdrInfo> GetCorporateInvoiceMasterByCorporate(long Hospitalid, string FromDate, string ToDate, long Corporate);
        List<CorporateInvoiceHdrInfo> GetCorporateInvoiceDueByCompanyID(long Hospitalid, long CompanyID, string FromDate, string ToDate);

        List<CorporateMaster> GetCorporateMastersDeatilsBySearch(string Search, long Hospitalid);
        long UpdateInvoiceMasterByTransID(CorporateInvoiceHdrInfo corporateInvoiceHdrInfo);
        string GetCorporateFromDateByCompany(long CompanyID);
        List<CorporateInvoiceDtlInfo> GetCorporateBillNoByBatchId( long TransId , long Hospitalid);
        long UpdateCorporateBillByTransID(long ClaimAmt, long OrderId,string PaymentType, long HospitalId);
        long CreateCorporateClaimBillDetailsByBillno(CompanyTransactionDetails companyTransactionDetails);
    }
}
