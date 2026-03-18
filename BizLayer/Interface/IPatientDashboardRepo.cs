using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BizLayer.Interface
{
    public interface IPatientDashboardRepo
    {
        List<PatientDashboard> GetPatientByHospitalId(string HospitalID);
        List<PatientDashboard> GetPatientDetailsById(string PatientId);
        DataTable GetPatientVitals(string PatientId);
        List<PatientDashboard> GetPatientDiagnosis(string PatientId);
        List<PatientDashboard> GetSymptomLatestVisit(string PatientId);
        List<PatientDashboard> GetInvestigationLatestVisit(string PatientId);
        List<PatientDashboard> GetTreatmentLatestVisit(string PatientId);
        List<PatientDashboard> GetCoMorbitiesLatestVisit(string PatientId);
        List<PatientDashboard> GetMedicationLatestVisit(string PatientId);
        List<PatientDashboard> GetSurgicalHxLatestVisit(string PatientId);
        List<PatientDashboard> GetGenitalHxLatestVisit(string PatientId);
        List<PatientDashboard> GetDiagnosisByVisitId(string VisitId);
        List<PatientDashboard> GetSymptomsByVisitId(string VisitId);
        List<PatientDashboard> GetInvestigationByVisitId(string VisitId);
        List<PatientDashboard> GetTreatmentByVisitId(string VisitId);
        List<PatientDashboard> GetCoMorbitiesByVisitId(string VisitId);
        List<PatientDashboard> GetMedicationByVisitId(string VisitId);
        List<PatientDashboard> GetSurgicalHistoryByVisitId(string VisitId);
        List<VitalsView> GetVitalsByVisitId(string VisitId);
        List<PatientDashboard> GetGenitalHxByVisitId(string VisitId);

    }
}
