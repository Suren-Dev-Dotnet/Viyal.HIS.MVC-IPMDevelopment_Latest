using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
    public interface IInvoiceSummaryRepo
    {
        List<InvoiceSummaryHeader> NewInvoiceDetailedReportbySupplierID(string datefrom, string dateto, int SupplierId, string InvoiceType, long HospitalID);
        List<InvoiceSummaryDtl> NewSummaryInvoicebySupplierID(string datefrom, string dateto, int SupplierId, string InvoiceType, long HospitalID);
        List<InvoiceSummaryInfo> GetInvoiceSummaryByDate(string StartDt, string EndDt, long HospitalID, long ClinicID);
        List<InvoiceSumDtl> GetInvoiceTotalSummaryByDate(string StartDt, string EndDt, long HospitalID, long ClinicID);
        List<InvoiceSummaryInfo> GetInvoiceSummaryByInvoiceType(string StartDt, string EndDt, long HospitalID, string InvoiceType,long ClinicID);
        List<InvoiceSumDtl> GetInvoiceTotalSummaryByInvoiceType(string StartDt, string EndDt, long HospitalID, string InvoiceType, long ClinicID);
        List<InvoiceSummaryInfo> GetInvoiceSummaryBySupplier(string StartDt, string EndDt, long HospitalID, string InvoiceType, int Supplier, long ClinicID);
        List<InvoiceSumDtl> GetInvoiceTotalSummaryBySupplier(string StartDt, string EndDt, long HospitalID, string InvoiceType, int Supplier, long ClinicID);
        List<InvoiceSummaryInfo> GetInvoiceSummaryBySuppInvoice(string InvoiceNum, string GstType, long HospitalID);

        List<RetInvoiceHeaderSummary> GetRetInvoiceSummaryByDate(string StartDt, string EndDt, long HospitalID,long ClinicID);
        List<ReturnInvoiceSummaryDeatils> GetRetInvoiceTotalSummaryByDate(string StartDt, string EndDt, long HospitalID,long ClinicID);
        List<RetInvoiceHeaderSummary> GetRetInvoiceSummaryByInvoiceType(string StartDt, string EndDt, long HospitalID, string InvoiceType, long ClinicID);
        List<ReturnInvoiceSummaryDeatils> GetRetInvoiceTotalSummaryByInvoiceType(string StartDt, string EndDt, long HospitalID, string InvoiceType, long ClinicID);
        List<RetInvoiceHeaderSummary> GetRetInvoiceSummaryByInvoiceBySupplier(string StartDt, string EndDt, long HospitalID, string InvoiceType, int Supplier, long ClinicID);
        List<ReturnInvoiceSummaryDeatils> GetRetInvoiceTotalSummaryBySupplier(string StartDt, string EndDt, long HospitalID, string InvoiceType, int Supplier, long ClinicID);
    }
}
