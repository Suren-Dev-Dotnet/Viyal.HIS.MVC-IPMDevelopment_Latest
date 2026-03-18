using BizLayer.Domain;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Data.SqlClient;

using System.Data;

namespace BizLayer.Interface
{
    public interface IFinalBillRepo
    {
        bool CreateNewFinalBillHdr(IPFinalBillHeader iPFinalBillHeader);
        int UpdateIPInsuranceOderDetails(IPFinalBillDeatils iPFinalBillOrderRateDetails);
        int CreateIpFinalBillDtl(IPFinalBillDeatils iPFinalBillDeatils);
        int UpdateIpInsuranceFinalBillDtl(IPFinalBillDeatils iPFinalBillDeatils, long FinalBill);
        List<IPOrderDtl> GetIporderDtlByAdmitID(int AdmitID);
        int GetCurrentBedID(int AdmitID);
        int UpdateDischrageStatusByAdmitID(int AdmitID, long HospitalID, bool IsInsurance);
        int UpdateInsurnaceClaimStatusByAdmitID(int AdmitID, long HospitalID);
        List<IPFinalBillHeader> GetFinalBillHeaderByAdmintID(int AdmitID, long HospitalID);
        List<IPFinalBillHeader> GetIPMFinalBillHeaderByAdmissionID(int AdmitID, long HospitalID);

        List<IPFinalBillHeader> GetCompanyFinalBillHeaderByAdmitID(int AdmitID, long HospitalID);
        List<IPFinalBillHeader> GetInsuranceFinalBillHeaderByAdmitID(int AdmitID, long HospitalID);
        List<IPFinalBillDeatils> GetFinalBillDetailsByBillNo(long FinalBillNo, long HospitalID);
        List<IPFinalBillHeader> GetAllFinalBillList(string Search, long HospitalID, long ClinicID);
        List<IPFinalBillHeader> GetFinalBillDueAmountByDate(string StartDate, string EndDate, long HospitalID, long ClinicID, string RowCount, int pageIndex, out int RecordCount, string Search = null);
        List<IPFinalBillHeader> GetIPDuePatientsByDate(string StartDate, string EndDate, long HospitalID, long ClinicID, string RowCount, int pageIndex, out int RecordCount, string Search = null);
        int UpdateFinalBillDueByBillNo(int BillNon, decimal DueAmount, decimal due_discount,decimal Collected);
        List<IPFinalBillHeader> GetFinalRefundAmountByDate(string StartDate,string EndDate,long HospitalID,long CliniID,string RowCount,int pageIndex,out int RecordCount,string Search);//ticket no 443
        List<IPFinalBillHeader> GetRefundReprintDetailsByDate(string StartDate, string EndDate, long HospitalID, long ClinicID, string RowCount, int pageIndex, out int RecordCount, string Search);

        int UpdateFinalBillRefundByBillNo(int BillNon, decimal RefundAmount);
        List<IPFinalBillHeader> GetFinalBillByHospital(string Search, long HospitalID, long ClinicID);
        List<IPFinalBillHeader> GetFinalBillByID(int FinalBill);
        List<IPFinalBillHeader> GetFinalBillByIDByAdmitID(long AdmitID, long HospitalID,long FinalBill);
        int CancelFinalBillByID(long BillNo, string Comments);
        int CancelDischrageStatusByAdmitID(int AdmitID, long HospitalID);
        List<IPFinalBillHeader> IsIPFinalBillIDExist(string BillID, long HospitalID);
        int UpdateFinalBillHdr(IPFinalBillHeader iPFinalBillHeader);
        int DeleteFinalBillDtl(int FinalBillNo);
        List<IPFinalBillHeader> GetUnAunthoriseBillByAdmitID(int AdmitID);
        List<IPFinalBillHeader> GetIPFinalBillCollectionByDate(string StartDate, string EndDate, long HospitalID, string Department, string User);
        List<AdvanceInfo> GetIPAdvanceByDate(string StartDate, string EndDate, long HospitalID, string Department, string User);
        List<DueHeader> GetDueCollectionByDate(string StartDate, string EndDate, long HospitalID, string Department, string User);
        List<Refund> GetIPRefundByDate(string StartDate, string EndDate, long HospitalID, string Department, string User);
        int GetInsuranceAmtByAdmitID(int AdmitID, long HospitalID);
        int GetCompanyAmtByAdmitID(int AdmitID, long HospitalID);
        int UpdateFinalBillClaimByBillNo(long BillNo, bool IsClaim, string BatchID, decimal Amount);
        List<IPFinalBillHeader> GetAllInsuranceBills(string Search, string FromDate, string ToDate, long HospitalID, long ClinicID);
        List<IPFinalBillHeader> GetInsuranceBillsByBillNo(long BillNo, long HospitalID);
        string GetInsuraceFromDate(long InsuranceID, long HospitalID);
        List<IpFinalBillDtlEditInfo> IpFinalBillDtlEdit(long BillNo);
        List<IPCollectionInfo> GetIPFinalBillEditHeaderByID(int SeqID);
        int UpdateFinalBillHdrByBillID(IPFinalBillHeader iPFinalBillHeader);
        int UpdateIpOrderDtlBySeqID(IpFinalBillDtlEditInfo ipFinalBillDtlEditInfo);
        int UpdateIporderDtlByAdmitID(IPOrderDtl iPOrderDtl);
        int UpdateFinalBillSeqID(IpFinalBillDtlEditInfo ipFinalBillDtlEditInfo);
        List<ServiceWiseInfo> GetServicewiseAmount(int ServiceId, string FromDate, string ToDate, long HospitalID);
        List<OPServicewiseInfo> GetOPorderServicewise(int ServiceId, string FromDate, string ToDate, long HospitalID);
        long  CreateInsuranceBedDeatilsByAdmitId(string BedName, long AdmitId, decimal InsuranceAmt, string date ,long BedId, long HospitalId,long TotalBedAmount,bool HIS_IP_FINALOrderIsActive,int HIS_IP_FINALTRANSID,bool HIS_Ins_Claim);
        long UpdateInsuranceBedDeatilsByAdmitId(string BedName, long AdmitId, long InsuranceAmt, string date , long HospitalId ,long BedId , long TotalBedAmount);
        List<IPFinalBillHeader> GetInsFinalBillHeaderByAdmintID(int AdmitID, long HospitalID);
        List<IPFinalBillHeader> GetFinalBillHeaderForCompanyByAdmintID(int AdmitID, long HospitalID);
        string GetFinalBillDateByFinalNo(int FinalBillNo);
        List<ServiceWiseInfo> GetServiceWiseCountByDate(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type);
        List<ServiceWiseInfo> GetWeekServiceWiseCountByDate(int ServiceId, long HospitalID, string Type);
        List<ServiceWiseInfo> GetMonthServiceWiseCountByDate(int ServiceId, long HospitalID, string Type);
        List<ServiceWiseInfo> GetServiceWiseCountByDateByClinicID(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type, long ClinicID);
        List<ServiceWiseInfo> GetWeekServiceWiseCountByDateByClinicID(int ServiceId, long HospitalID, string Type, long ClinicID);
        List<ServiceWiseInfo> GetMonthServiceWiseCountByDateByClinicID(int ServiceId, long HospitalID, string Type, long ClinicID);
        List<IPFinalBillHeader> GetCompanyAmountbyTransId(int HIS_IP_FinalTransID, long HospitalID);
        List<ServiceWiseInfo> GetServicewiseDetailsByDate(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type, string ServiceName);
        List<ServiceWiseInfo> GetServiceDetailsByClinicAndDate(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type, string ServiceName, long ClinicID);

        List<ServiceWiseInfo> GetServiceDetailsForExcel(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type);
        List<ServiceWiseInfo> GetServiceDetailsForExcelByClinic(int ServiceId, string FromDate, string ToDate, long HospitalID, string Type, long ClinicID);
        List<AdmissionInfo> GetAdmissionInfoByAdmissionID(string AdmissionID, long HospitalID);

    }
}
