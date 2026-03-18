using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using PharmacyBizLayer.Domain;

namespace PharmacyBizLayer.Interface
{
  public interface ICollectionReportRepo
    {
        List<CollectionReport> GetCollectionReportDetails(string FromDateTime, string ToDateTime , string Pharmacy);
        List<CollectionReport> GetClientAddress();
        DataTable GetCollectionReportbyIP(string StartDate, string EndDate);
        DataTable GetCollectionReportbyCashandOP(string StartDate, string EndDate);
        DataTable GetCollectionReportbyOPandIP(string StartDate, string EndDate,string StoreName,long HospitalID, long ClinicID);
        DataTable getFreegroup(long HospitalID);
        DataTable GetFreeCollectionReportbyCashandIP(string StartDate, string EndDate, string FreeType, long HospitalID);
        DataTable GetFreeCollectionReportbyCashandIPwithallfree(string StartDate, string EndDate, long HospitalID);
        DataTable GetFreeCollectionReportbyCashandOP(string StartDate, string EndDate, string FreeType, long HospitalID);
        DataTable GetFreeCollectionReportbyCashandOPwithallfree(string StartDate, string EndDate, long HospitalID);
        DataTable GetFreeCollectionReportbyIPandOP(string StartDate, string EndDate, string FreeType, long HospitalID);
        DataTable GetFreeCollectionReportbyIPandOPwithallfree(string StartDate, string EndDate, long HospitalID);
        DataTable GetCollectionReturnReportbyIP(string StartDate, string EndDate, long HospitalID);
        DataTable GetCollectionReturnReportbyCashandOP(string StartDate, string EndDate, long HospitalID);
        DataTable GetCollectionReturnReportbyIPandOP(string StartDate, string EndDate, long HospitalID);
        List<CashBillHeaderInfo> GetCollectionReportbyDate(string FromDate, string ToDate, string StoreName, long HospitalID, long ClinicID);
        List<SalesInfo> GetCollectionReturnReportbyDate(string FromDate, string ToDate, long HospitalID, long ClinicID);
        List<SalesInfo> GetCollectionReturnReportbyStoreName(string FromDate, string ToDate, long HospitalID, string StoreName);
        List<CollectionSummary> GetSummaryCollectionByDate(string FromDate, string ToDate, long HospitalID, string StoreName, long ClinicID);
        List<CollectionSummary> GetReturnSummaryByDate(string FromDate, string ToDate, long HospitalID, string StoreName, long ClinicID);
        List<CollectionSummary> GetDueCollectionSummaryByDate(string FromDate, string ToDate, long HospitalID, string StoreName, long ClinicID);
        List<PaymentModeSummary> GetSummaryPaymentModeByDate(string FromDate, string ToDate, long HospitalID, string StoreName, long ClinicID);
        List<CashBillHeaderInfo> GetFreeCollectionbyOPandIP(string FromDate, string ToDate, string StoreName, long HospitalID);
        List<FreeSummaryInfo> GetFreeSummaryReportByDate(string FromDate, string ToDate, string StoreName, long HospitalID, long ClinicID);
        List<FreeSummaryInfo> GetFreeSummaryByGroupByDate(string FromDate, string ToDate, string StoreName, long HospitalID);
    }
}
