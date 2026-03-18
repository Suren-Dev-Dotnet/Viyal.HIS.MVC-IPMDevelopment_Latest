using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BizLayer.Interface
{
    public interface IVitlasRepo
    {
        bool CreateNewVitalsHeader(VitalsHeader vitals);
        int CreateNewVitals(VitalsDetails details);
        long IsVerfiedVitals(string VisitSeqID, string CurrentDateTime);
        int UpdateVitlas(VitalsDetails details);
        List<VitalsView> GetVitalsByVisitID(string PatientID,long HospitalID);
        List<VitalsView> GetVitalsByLatestVisit(string PatientID);
        List<VitalsView> GetReportVitalsbyVisitID(string VisitID);
        List<string> GetVitalsDateByPatID(string PatientId);
        List<string> GetVitalsDateByLastVisit(string PatientId);
        List<string> GetVitalsDateByVisitId(string VisitId);
        List<decimal> GetBloodSugarByPatID(string PatientId);
        List<decimal> GetBPSystolicByPatID(string PatientId);
        List<decimal> GetBPSystolicByLastVisit(string PatientId);
        List<decimal> GetBPSystolicByVisitId(string VisitId);
        List<decimal> GetBPDiastolicByPatID(string PatientId);
        List<decimal> GetBPDiastolicByLastVisit(string PatientId);
        List<decimal> GetBPDiastolicByVisitId(string VisitId);
        List<decimal> GetTemperatureByPatID(string PatientId);
        List<decimal> GetTemperatureByLastVisit(string PatientId);
        List<decimal> GetTemperatureByVisitId(string VisitId);
        List<VitalsView> GetAllVitalsByVisitID(string PatientID);
        List<decimal> GetBloodSugarByLastVisit(string PatientId);
        List<decimal> GetBloodSugarByVisitId(string VisitId);
        List<decimal> GetRespirationByLastVisit(string PatientId);
        List<decimal> GetRespirationByVisitId(string VisitId);
        List<decimal> GetPulseByLastVisit(string PatientId);
        List<decimal> GetPulseByVisitId(string VisitId);
        List<decimal> GetOxygenSaturationByLastVisit(string PatientId);
        List<decimal> GetOxygenSaturationByVisitId(string VisitId);
        DataSet GetLastNotVerifyVitals(string PatSeqid, string Visitid);
        List<VitalsView> GetToponeReportVitalsbyVisitID(string VisitID);
    }
}
