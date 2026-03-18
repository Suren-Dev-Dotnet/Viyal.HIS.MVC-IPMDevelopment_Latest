using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface IDiagnosisRepo
    {
        Task<IEnumerable<DiagnosisMaterCls>> GetAllDiagnosis(long HospitalID);
        int CreateNewDiagnosis(DiagnosisMaterCls diagnosisMaterCls);
        int UpdateDiagnosis(DiagnosisMaterCls diagnosisMaterCls);
        List<DiagnosisMaterCls> GetAllDiagnosisMaster(long HospitalId);
        List<DiagnosisMaterCls> GetDiagnosisByFilltering(long Hospitalid, string Search);
        bool CreateNewDiagnosisMaster(DiagnosisMaterCls diagnosisMaterCls);
        long IsPatDiagVisitIDExists(string VisitId);
        int UpdatePatDiagHeader(PatientDiagnosisHeader patientDiagnosisHeader);
        long CreateNewPatDiagHeader(PatientDiagnosisHeader patientDiagnosisHeader);
        int DeletePatDiagnosisDtl(long SeqID);
        int CreateNewPatDiagnosisDtl(PatientDiagnosisDetail details);
        List<OldDiagnosisView> GetDiagnosisViewByID(long SeqID);
        DataSet GetLastDiagnosis(long PatSeqid, string Visitid);
        long GetDiagnosisHeaderSeqid(long Patseqid);
        List<PatientDiagnosisHeader> GetDiagnosisByPatid(long PatSeqid);
        List<PatientDiagnosisDetail> GetDiagDetailsByPatid(long PatSeqid);
        List<PatientDiagnosisHeader> GetDiagnosisByVisit(string Visitid);
        List<PatientDiagnosisDetail> GetDiagDetailsByVisit(string Visitid);
        List<DiagnosisMaterCls> GetDiagnosisByName(string DiagnosisName);
        List<PatientDiagnosisDetail> GetDiagDetailsByDigHdrID(long HeaderSeqId);
        List<TreatmentDiagnostic> GetTreatmentDignostic(long HeaderSeqId);
    }
}
