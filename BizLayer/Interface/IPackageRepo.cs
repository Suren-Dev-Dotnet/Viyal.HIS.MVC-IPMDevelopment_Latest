using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BizLayer.Domain;
namespace BizLayer.Interface
{
    public interface IPackageRepo
    {
        int CreateNewPackageNameMaster(IPPackageNameMaster iPPackageNameMaster);
        int CreateNewProcedureNameMaster(ProcedureNameMaster procedureNameMaster);
        List<SpecialityMaster> GetSpecilityAutocomplete(string Search);
        List<ProcedureNameMaster> GetProcedureAutocomplete(string Search, int ClinicId, int HospitalId);
        List<IPPackageNameMaster> GetPackageAutocomplete(string Search, int ClinicId, int HospitalId);
        bool CreateNewPackageMaster(IPPackageMaster iPPackageMaster);
        List<PackageCodeMaster> GetPackageCodeAutocomplete(string Search, int ClinicId, int HospitalId);
        List<ProcedureCodeMaster> GetProcedureCodeAutocomplete(string Search, int ClinicId, int HospitalId);
        List<IPPackaageMasterInfo> GetSavedPackage(int ClinicId, int HospitalId);
        int UpdateNewPackageMaster(IPPackageMaster iPPackageMaster);
        List<Diseases> GetDiseasesAutocomplete(string Search, int HospitalID);
        int CreateNewPackageCodeMaster(PackageCodeMaster packageCodeMaster);
        int CreateNewProcedureCodeMaster(ProcedureCodeMaster procedureCodeMaster);
        List<IPPackaageMasterInfo> GetSavedPackageByPackegeId(int PackageNameseqId, int ClinicId, int HospitalId);
        List<BedCategoryMasterInfo> GetBedCategoryAutocomplete(string Search, int ClinicId, int HospitalId);
        List<OutSidePackage> GetOutsidePack();
        int IsPackageExistsByPackId(int PackageNameseqId, int ClinicId, int HospitalId);
        int CreateNewPackageServiceDtl(PackageServiceDetails packageServiceDetails);
        int DeletePackageSeriveDtl(int PackageSeqId);
        List<PackageServiceDetails> GetPackageServiceDtlByPackageSeqID(int PackageSeqId);
        int UpdateNewPackageMasterOnly(IPPackageMaster iPPackageMaster);
        string GetNewPackageCodeBySeqId(int SeqId, int ClinicId, int HospitalId);
        string GetNewProcedureCodeBySeqId(int SeqId, int ClinicId, int HospitalId);
        List<PatientCategoryInfo> GetAllPatientCategory(long HospitalID, long ClinicID);
    }
}
