using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IPatientDocmentsRepo
    {
        int CreateNewPatientDocment(PatientDocments patientDocments);
        int DeletePatientBySeqId(long SeqId);
        List<PatientDocments> GetPatientDocumentsByPatientID(string PatientID, long DoctorID, long HospitalID);
        List<PatientDocments> GetPatientDocumentsBySearch(string Search, string PatientID, long HospitalID);
        List<DocumentDescriptionMaster> GetDescriptionList();
        long GetDescriptionIDByName(string Descriptionname);
        long InsertDocumentMapping(PatientDocments patientDocments);
        List<PatientDocments> GetLabPatientDocumentsByPatientID(string PatientID);
        List<RadiologyOrderInfo> GetRaiologyTestByPatientID(string PatientID);
        List<PatientDocments> GetLabPatientDocumentsByOrderID(string PatientID, int OrderID);
    }
}
