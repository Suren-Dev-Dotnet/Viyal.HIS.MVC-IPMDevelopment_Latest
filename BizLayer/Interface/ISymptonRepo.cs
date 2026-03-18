using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BizLayer.Interface
{
    public interface ISymptonRepo
    {
        bool CreateNewSymptom(SymptomsMaster symptoms);
        List<SymptomView> GetAllSymptom(long Hospitalid);
        List<SymptomView> GetSymptomByFilltering(long Hospitalid, string SearchTerm);
        bool CreateNewPickListHeader(PickListHeader header);
        int CreateNewPickListDetails(PicklistDeatils deatils);
        int IsPicNameExists(string PicName, long HospitalID);
        List<PickListView> GetPickListHeaderSearch(string Search,long HospitalId);
        List<SymptomView> GetAllSymptomByDefault(string DefaultValue,long HospitalId);
        bool IsSympotomExists(long SymPickId, long symptomId);
        bool CreateNewPatSymHeader(PatientSympotmHeader sympotmHeader);
        int CreateNewPatSymDtl(PatientSympotmDetails details);
        int DeletePatsymDtl(long SeqID);
        int UpdatePatSymHeader(PatientSympotmHeader sympotmHeader);
        long IsPatSymVisitIDExists(string VisitId, string CurrentDatetime);
        List<OldSymptomView> GetSymptomViewByID(long SeqID);
        List<PatientSympotmHeader> GetSymptomHeaderByVisit(string PatientId, long HospitalID);
        List<PatientSympotmDetails> GetSymptomDetailsByVisit(string VisitID);
        List<PatientSympotmHeader> GetReportSymptomHeaderByVist(string VisitId);
        List<PatientSympotmDetails> GetReportSymptomDeatilByVist(string VisitID);
        List<PatientFunctionalStatusHeader> PatFunStatusHdrByPatID(string PatientID);
        List<PatientFunctionalStatusDetails> PatFunStatusDtlByPatID(string PatientID);
        int DeletePatFunStatusDtl(long SeqID);
        int DeleteSymPicDetails(long SeqID);
        List<OldSymptomView> GetCurrentComplaint(string PatientID);
        DataSet GetComplaintsLastData(string Patientid, string Visitid);
    }
}
