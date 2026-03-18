using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace BizLayer.Interface
{
    public interface IHospitalRepo
    {
        bool InsertNewHospital(HospitalMaster hospitalMaster);
        long InsertHospital(HospitalMaster hospitalMaster);
        bool UpdateHospital(HospitalMaster hospitalMaster);

        List<ClinicInfo> GetGroupingClincbyClinicID(long Hospitalid); // 350

        List<ClinicInfo> GetBillingClinicByClinicID(long GrouperId, long Hospitalid); // 350

        long DeleteGrouperclinic(int GrouperID); // 350

        long InsertGrouperClinic(Grouperclinic grouperclinic); // 350


        Task<IEnumerable<HospitalMaster>> GetAllHospital(string Hospitalid);
        List<HospitalMaster> GetHospitalDetails(long Hospitalid);
        List<HospitalMaster> GetClinicList(long Hospitalid, long ClinicID);  // 340 clinic 
        List<HospitalMaster> GetHospitalDetails(long Hospitalid, string PatientID);
        long GetHospIDByUniqueno(string Hospitaluniqueno);
        long GetCityStatePin(long Hospitalid);
        bool UpdateCityStatePin(long StateCode,long Hospitalid);
        bool UpdateCityCountryPin(long CountryCode, long Hospitalid);
        List<HospitalMaster> GetPins(long Hospitalid);
        bool UpdateStateCountryPin(long CountryCode, long Hospitalid);
        List<HospitalMaster> GetStatePins(long Hospitalid);
        List<HospitalMaster> GetCityChangeDetails(long CityId);
        List<HospitalMaster> GetStateChangeDetails(long StateId);
        List<HospitalMaster> GetCountryChangeDetails(long CountryId);
        bool UpdateClinicPin(long ClinicCode, long Hospitalid);
        List<HospitalMaster> GetClinicPins(long Hospitalid);
        List<TimezoneMaster> GetAlltimezone();
        List<HospitalMaster> GetHospitalImagebytes(long HospitalID);
        #region Habib
        int GetMaxProfileId(long HospitalID);
        int UpdateMaxProfileId(int ProfileId, long HospitalID);
        int GetMaxPackageId(long HospitalID);
        int UpdateMaxPackageId(int PackageId, long HospitalID);
        HospitalMaster GetMaxIDByHospital(long HospitalID);
        HospitalMaster GetMaxOPOrderIDByTimeStamp(byte[] LastTimeStamp, long HospitalID);
        long UpdateMaxOrderIDByHospital(long OrderID, long HospitalID,string Type);
        List<HospitalMaster> CheckPrefixExists(string Prefix, string Type, long HospitalID);
        List<HospitalMaster> GetClinicByClinicID(long ClinicID);
        List<ClinicInfo> GetClinicDetailsByHospitalID(int Hospitalid);

        List<ClinicInfoQueue> GetClinicDetailsForQueue();
        #endregion
    }
}
