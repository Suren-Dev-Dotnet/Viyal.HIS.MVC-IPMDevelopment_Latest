using BizLayer.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BizLayer.Interface
{
    public interface IBedMasterRepo
    {
        int CreateNewWardMaster(WardMasterInfo wardMasterInfo);
        long IsWardNameExists(string WardName, long HospitalId, long ClinicID);
        List<WardMasterInfo> GetAllWardNamneByHospital(long HospitalID, long ClinicID);
        int CreateNewBedCategory(BedCategoryMasterInfo bedCategoryMasterInfo);
        long IsBedCategoryExists(string CategoryName, long HospitalId, long ClinicID);
        List<BedCategoryMasterInfo> GetAllBedCategoryByHospital(long HospitalID, long ClinicID);
        long GetBedCategoryRateByID(int BedCategoryID);
        int CreateNewBedMaster(BedMasterInfo bedMasterInfo);
        long IsBedNameExists(string BedName, long HospitalId, long ClinicID);
        List<BedInfo> GetBedMasterByHospitalID(long HospitalID, long ClinicID);
        List<string> BedNameFreeSearch(string SearchTearm, long HospitalID, long ClinicID);
        int UpdateBedMasterByID(BedMasterInfo bedMasterInfo);
        List<BedInfo> GetBedMasterBySearch(long HospitalID, string SearchTearm, long ClinicID);
        long GetActiveBedCount(long HospitalId, long ClinicID);
        int UpdateBedCategory(BedCategoryMasterInfo bedCategoryMasterInfo);
        List<BedMasterInfo> GetBedMasterDetailsByGender(string Gender, long HospitalID, long ClinicID);
        #region BedManagement - Habib
        List<BedMasterInfo> GetBedDetailsByHospitalId(long HospitalID);
        List<AdmissionInfo> GetAdmissionDtlByID(int AdmitID, long HospitalID);
        int InsertBedPatMovement(Bedmovement bedmovement);
        int UpdateBedPatMovement(Bedmovement bedmovement);
        int UpdateIpAdmissionBedStatus(int AdmitID, int BedID, int SecondBedID);
        int GetStatusIDByDesc(string Description);
        int UpdateBedStatusByBedID(int StatusID, int BedID);
        List<BedMasterInfo> GetAllBedByAdmitID(int AdmitID, long HospitalID,long ClinicID);
        List<AdmissionInfo> GetAllBedManagementPatients(long HospitalID, long ClinicID);
        #endregion
        #region ABdullah
        List<BedMasterInfo> GetIPBedMasterDetails(long HospitalId, long ClinicID);
      // List<BedMasterInfo> GetWardWiseBeds(long HospitalId, string Ward, string Type); //comment  GetWardWiseBeds
        List<BedMasterInfo> GetBedDetailsBySearch(long HospitalId, string Search, string BedDESC, string Category, string Ward, string Type, long ClinicID);
        List<Patient> GetPatientDetailsByBeds(long HospitalID, long AdmissionId);

        #endregion

        #region IPBedResolve - Habib 23/06/2022
        List<BedResolve> GetConflictBedsByAdmitID(int AdmitID, long HospitalID);
        int CreateNewBedResolveDetail(IPBedResolveDetails iPBedResolveDetails);
        List<IPBedResolveDetails> GetIPBedResolveDetails(int AdmitID, long HospitalID);
        List<IPBedResolveDetails> GetIPBedResolveByMovement(int AdmitID, long HospitalID);
        // List<BedMasterInfo> GetBedDetailsByBedNumber(long hospitalID, string search);//RK comment the getbeddetailsbynumber
        #endregion
    }
}
