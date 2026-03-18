using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;
namespace BizLayer.Interface
{
    public interface IMedicalExaminationRepo
    {
        int CreateNewMedicalExamination(MedicalExaminationInfo medicalExaminationInfo);
        List<MedicalExaminationInfo> GetAllExaminationByHospitalID(string PatinetID);
        List<MedicalExaminationInfo> GetMedicalExaminationBySeqID(long SeqID);
        List<MedicalExaminationInfo> GetMedicalExaminationByPatientID(string PatientID);
        int IsExmainationPatientExits(string PatientID);
        int UpdateMedicalExaminationByPa(MedicalExaminationInfo medicalExaminationInfo);
    }
}
