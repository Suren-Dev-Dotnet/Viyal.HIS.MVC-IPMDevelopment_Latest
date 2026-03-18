using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;

namespace BizLayer.Interface
{
    public interface IClinicRepo
    {
        List<HospitalMaster> GetHospitalList();
        bool InsertNewClinic(ClinicMaster clinicMaster);
        long InsertNewClinic_FromLicence(ClinicMaster clinicMaster);
        Task<IEnumerable<ClinicMaster>> GetAllClinic(string Hospitalid);
        bool UpdateClinic(ClinicMaster clinicMaster);
        int GetClinicCount(long Licenceid);
        int GetClinicCountByHospital(long Hospitalid);
        List<ClinicMaster> GetClinicDetails(long Hospitalid,long Clinicid);
        List<TimezoneMaster> GetAlltimezone1();
        long UpdateReferenceNumber(long HospitalID, long ClinicID);
    }
}
