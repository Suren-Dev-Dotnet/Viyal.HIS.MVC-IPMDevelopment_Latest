using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface IDoctorRepo
    {
        Task<IEnumerable<DoctorMaster>> GetAllDoctor(long HospitalID);
        Task<IEnumerable<DoctorMaster>> GetAllDoctorofAllHospital();
        long CreateNewDoctor(DoctorMaster doctorMaster);
        int UpdateDoctor(DoctorMaster doctorMaster);
        Task<IEnumerable<DoctorMaster>> GetAllHISDoctor();
        long GetHISDocid(long Doctorid);
        int GetDeptidByDocid(int Doctorid);
        bool Check_MedicalCouncilExist(string MedicalCouncil);
        long InsertMedicalCouncil(MedicalCouncilMaster medicalCouncilMaster);
        bool ApproveDoctor(long DoctorSeqID,string Approvedby);
        bool CheckDoctorEmailId(string EmailId);
        List<EmployeeEmailMaster> GetEmployeeEmailList();
        List<MedicalCouncilMaster> GetMedicalCouncilDetails(long CouncilID);
        long GetLicenceIDByEmail(string EmailID);
        bool UpdateDoctorID_Login(string Userid, long DoctorID);
        bool UpdateProfileRejection(long DoctorID,string Reason,string RejectedBy,string CreatedDatetime);
        int UpdateDoctorPhotoUrl(string DoctorPhoto,string DoctorSign,long DoctorSeqID);
        long UpdateDoctorEmailId(long DoctorSeqID, string EmailId);
        Task<IEnumerable<DoctorMaster>> GetAllLabDoctor(long HospitalID);
        int UpdateLabDoctor(DoctorMaster doctorMaster);
        List<DoctorMaster> GetDoctorBySearch(string Search, long HospitalId);
    }
}
