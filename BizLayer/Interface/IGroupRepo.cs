using BizLayer.Domain;
using BizLayer.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IGroupRepo
    {
        List<GroupTypeMaster> GetGroupTypeMaster();
        long CreateNewGroupMaster(GroupMaster groupMaster);
        long UpdateGroupMaster(GroupMaster groupMaster);
        long UpdateReversedClaimGroupMaster(GroupMaster groupMaster);
        List<GroupMaster> GetAllGroupMasterByScreen(string Search, int GroupTypeId, long ClinicID, long HospitalID);
        List<GroupMaster> GetAllGroupMasterBySearch(string Search, int GroupTypeId, long ClinicID, long HospitalID);
        List<GroupMaster> GetAllGroupBillByDate(string Search, string FromDate,string ToDate,string BillType,
            long ClinicID, long HospitalID,string ClinicIds);
        List<GroupMaster> GetGroupMasterById(long GroupId, long ClinicID, long HospitalID);
        GroupMaster CheckGroupNameExists(long GroupId, string GroupName, string GroupGST, int GroupTypeId, string GroupTypeName, long HospitalID);
        bool IsGroupTestMappingExists(long TestId, long GroupId, long HospitalId,long ClinicID);
        int CreateNewGroupTestMapping(GroupTestMapping groupTestMapping);
        int UpdateGroupTestMappingbyID(GroupTestMapping groupTestMapping);
        bool ApplyPercentageToAll(GroupTestMapping groupTestMapping);
        int DeleteGroupMappedService(long GroupId, long TestId,long HospitalID);
        List<GroupMaster> GetMappedGroupMaster(long GroupId, int GroupTypeId, long ClinicID, long HospitalID);
        bool CopyTestMapping(GroupTestMapping groupTestMapping);
        List<GroupMaster> GetInsuranceCompanyByHospital(long HospitalID);
        List<PatientRegistrationDetails> GetGroupDetailsByPatientID(string PatientID, long HospitalID);

        List<OrderHeader> GetCompanyDueBillByDate(long GroupId, string FDate, string TDate, long HospitalID,string ClinicIds);
        List<OrderHeader> GetCompanyDueBillByDateFromIP(long GroupId, string FDate, string TDate, long HospitalID, string ClinicIds);
        List<OrderHeader> GetCompanyDueBillByDateFromPharmacy(long GroupId, string FDate, string TDate, long HospitalID, string ClinicIds);
        List<OrderHeader> GetCorporateDueBillByDate(long GroupId, string FDate, string TDate, long HospitalID, string ClinicIds);
        long CompanyInvoiceMaxNumber(long HospitalID);
        bool InsertNewCompanyInvoice(CompanyInvoiceHdrInfo companyInvoiceHdrInfo);
        int InsertCompanyInvoiceDtl(CompanyInvoiceDtlInfo companyInvoiceDtl);
        List<CompanyInvoiceHdrInfo> GetCompanyInvoiceMasterByID(long Hospitalid, string FromDate, string ToDate, long CompanyID, string ClaimType, long ClinicID);
        List<CompanyInvoiceHdrInfo> GetCompanyInvoiceMasterByIDForBillingClinic(long Hospitalid, string FromDate, string ToDate, long CompanyID, string ClaimType, long ClinicID);
        List<CompanyInvoiceHdrInfo> GetCompanyInvoiceMasterByHospital(long Hospitalid, string FromDate, string ToDate, string ClaimType, long ClinicID);
        List<CompanyInvoiceHdrInfo> GetCompanyInvoiceMasterByHospitalForBillingClinic(long Hospitalid, string FromDate, string ToDate, string ClaimType, long ClinicID);
        string GetCompanyFromDateByID(long CompanyID,long HospitalID);
        List<CompanyInvoiceDtlInfo> GetBatchClinicId(string Batch, long HospitalID);
        List<CompanyInvoiceDtlInfo> GetPrintCompanyInvioceDetailByBatchIdForBillingClinic(string Batch, long HospitalID, long ClinicId);
        List<CompanyInvoiceDtlInfo> GetCompanyInvoiceDtlByBatch(string Batch,long HospitalID);
        List<CompanyInvoiceDtlInfo> GetCompanyInvoiceDtlByBatchForBillingClinic(string Batch, long HospitalID, long ClinicID);
        List<CompanyInvoiceDtlInfo> GetPrintCompanyInvioceDetailByBatchId(string BatchId, long Hospitalid);
        List<CompanyInvoiceDtlInfo> GetPrintPharmacyCompanyInvioceDetailByBatchId(string BatchId, long Hospitalid);
        List<CompanyInvoiceHdrInfo> GetCompanyInvoiceDueByID(long Hospitalid, long CompanyID, string FromDate, string ToDate, long ClinicID);
        List<CompanyInvoiceHdrInfo> GetCompanyInvoiceDueByIDForBillingClinic(long Hospitalid, long CompanyID, string FromDate, string ToDate, long ClinicID);
        List<CompanyInvoiceDtlInfo> GetCompanyclaimInvoiceDueByID(string Batch, long HospitalID);
        List<CompanyInvoiceDtlInfo> GetCompanyclaimInvoiceDueByIDforBillingclinic(string Batch, long HospitalID, long ClinicId);
        long UpdateCompanyInvoiceMasterByTransID(CompanyInvoiceHdrInfo companyInvoiceHdrInfo);
        long UpdateCompanyClaimBillInvoiceMasterByTransID(CompanyInvoiceHdrInfo companyInvoiceHdrInfo);
        long CreateClaimBilldtl(CompanyInvoiceDtlInfo companyInvoiceDtl);
        long updateClaimBillsettlementDtl(CompanyInvoiceDtlInfo CompanyInvoiceDtlInfo);
        long UpdateClaimBillpendingAmt(string BatchID);
        List<CompanyInvoiceDtlInfo> GetCompanyInvioceDetailByBillNo(long BillNo, long Hospitalid);
        string GetInsuranceFromDateByID(long InsuranceID, long HospitalID);
        List<HIS_Insurance_Claim> GetInsuranceInvoiceDueByID(long Hospitalid, long InsuranceID, string FromDate, string ToDate, long ClinicID);
        bool InsertNewInsuranceInvoice(HIS_Insurance_Claim hIS_Insurance_Claim);
        int UpdateInsuranceInvoiceMasterByClaimID(HIS_Insurance_Claim insurance_Claim);
        int ReverseClaimByCompanyBatchNo(CompanyInvoiceHdrInfo companyInvoiceHdrInfo);
        List<CompanyInvoiceHdrInfo> GetCompanyDetailsByBatchNo(long Hospitalid, string batchNo, long ClinicID);
        int UpdateReuseByCompanyBatch(string BatchID,long HospitalID);
        List<CompanyInvoiceHdrInfo> ForBillingView(long Hospitalid, long ClinicID);
        List<CompanyInvoiceHdrInfo> GetAllReuseBatchByCompanyID(long CompanyID, long HospitalID);
        long CreateCompanyInvoiceTransactionDetails(CompanyInvoiceTransactionDetails transactionDetails);
        List<CompanyInvoiceHdrInfo> GetCompanyInvoiceTransactionDetails(string BatchID, long HospitalID);
        List<CompanyInvoiceHdrInfo> GetCompanyInvoiceTransactionDetailsForBillingClinic(string Batch, long HospitalID, long ClinicId);
        List<CompanyInvoiceDtlInfo> GetCompanyBillNoByBatchId(long TransID,string ClaimType, long Hospitalid);
        List<CompanyInvoiceDtlInfo> GetCompanyClaimBillNoByBatchId(string HIS_BatchID, string ClaimType, long Hospitalid);
        long UpdateCompanyBillByTransID(long ClaimAmt, long OrderId, string PaymentType, string ClaimType, long HospitalId);
        List<CompanyInvoiceDtlInfo> UpdateCompanyPatientByClaimType(long TransID, string Batch);
        List<CompanyInvoiceDtlInfo> GetClaimdetails(string Batch);
        List<CompanyInvoiceDtlInfo> GetClaimbilldetails(string Batch, long TransID);
        List<CompanyInvoiceDtlInfo> GetIPClaimdetails(string Batch, long Hospitalid);
        List<CompanyInvoiceDtlInfo> GetIPClaimdetailspart(string Batch, long Hospitalid, long TransID);
        List<CompanyInvoiceDtlInfo> UpdateCompanyClaimbillPatientByClaimType(long TransID, string Batch);
        long CreateCompanyTrasactionDetailsByBillno(CompanyTransactionDetails companyTransactionDetails);
        int CreateclaimbillDueCollection(DueClaimInfos DueClaimInfo);
        int UpdateMappingInIPOrderDtl(GroupTestMapping groupTestMapping);
        List<GroupMaster> GetEditGroupMasterByHospital(long HospitalID);
        long GenerateOtpforCompanyClaim(CompanyOtpInfo companyOtpInfo);
        long ValidateCompanyOTP(CompanyOtpInfo companyOtpInfo);
        int CheckCompanyOTPExists(CompanyOtpInfo companyOtpInfo);
        List<StaffDepartmentMaster> GetAllCompanyDepartment(string Search, long GroupId, long ClinicID, long HospitalID);
        List<StaffDesignationMaster> GetAllCompanyDesignation(string Search, long GroupId, long ClinicID, long HospitalID);
        //Clinic Mapping
        int CreateNewClinicMapping(ClinicTestMapping clinicTestMapping);
        bool ClinicApplyPercentageToAll(long ClinicID, decimal Percentage, string? OPIP, string? Operator);
        List<CompanyInvoiceDtlInfo> GetPrintIPCompanyInvioceDetailByBatchId(string BatchId, long Hospitalid);
        List<CompanyInvoiceDtlInfo> GetPrintIPCompanyInvioceDetailByBatchIdForBillingClinic(string Batch, long HospitalID, long ClinicId);
        List<ClinicMaster> GetGrouperandBillingClinic(long ClinicID);
        List<ClinicMaster> GetGrouperClinicType(long ClinicID);
        List<ClinicMaster> GetCompanyBatchGrouperByHospitalID(long Hospitalid, long ClinicID);
        List<ClinicMaster> GetGrouperByHospitalID(long Hospitalid, long ClinicID);
        long GetGrouperIDByHospitalID(long Hospitalid, long ClinicID);
        string GetCompanyDueDateByHospital(long HospitalID, long ClinicID, string ClinicIds);
    }
}
