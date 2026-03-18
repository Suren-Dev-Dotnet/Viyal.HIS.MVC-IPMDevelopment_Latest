using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IHISAccountPostingRepo
    {
        List<OPAccountPosting> GetOPAccountPostingByDate(string StartDate, string EndDate, long HospitalID);
        List<IPAccountPosting> GetIPAccountPostingByDate(string StartDate, string EndDate, long HospitalID, long UserID);
        string GetTallyXmlByName(string TempleateName, long HospitalID);
        List<IPCollectionInfo> GetIPFinalBillCollectionByHospital(string StartDate, string EndDate, long HospitalID, int UserID);
        List<IPAdvanceCollectionInfo> GetAdvanceCollectionByHospitalAndUser(string StartDate, string EndDate, long HospitalID, int UserID);
        List<RefundCollectionInfo> GetIPRefundByHospitalAndUser(string StartDate, string EndDate, long HospitalID, int UserID);
        List<DueHeader> GetIPDueByHospitalAndUser(string StartDate, string EndDate, long HospitalID, int UserID);
        List<IPAccountPosting> GetIPAccountPostingByDateByClinicID(string StartDate, string EndDate, long HospitalID, long ClinicID, long UserID);
        List<IPCollectionInfo> GetIPFinalBillCollectionByClinicID(string StartDate, string EndDate, long HospitalID, int UserID, long ClinicID);
        List<IPAdvanceCollectionInfo> GetAdvanceCollectionByHospitalAndUserAndClinicID(string StartDate, string EndDate, long HospitalID, int UserID, long ClinicID);
        List<RefundCollectionInfo> GetIPRefundByHospitalAndUserAndClinicID(string StartDate, string EndDate, long HospitalID, int UserID, long ClinicID);
        List<DueHeader> GetIPDueByHospitalAndUserAndClinicID(string StartDate, string EndDate, long HospitalID, int UserID, long ClinicID);
    }
}
