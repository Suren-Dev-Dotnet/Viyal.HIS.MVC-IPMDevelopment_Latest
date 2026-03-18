using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface ICorporateMasterRepo
    {
        List<CorporateTypeMaster> GetCorporateTypeByHospitalId(long HospitalId);
        long CreateNewCorporateMaster(CorporateMaster corporateMaster);
        int UpdateCroporateMaster(CorporateMaster corporateMaster);
        List<CorporateMaster> GetAllCorporateMaster(long HospitalId);
        List<CorporateMaster> GetCorporateMasterCorpId(long HospitalId , long CorporateId);
        List<CorporateMaster> GetCorporateDetailsByID(long ReferredByID);
        List<OrderHeader> GetReferralDueBillByHospitalId(long HospitalId);
        List<OrderHeader> GetReferralDueByDate(long CorporateId, string FDate, string TDate, long Hospitalid);
        List<CorporateMaster> GetReferralDueBySearch(string Search ,string FDate, string TDate, long Hospitalid);
        List<CorporateMaster> GetReferralClaimSearch(string Search, long Hospitalid);
    }
}
