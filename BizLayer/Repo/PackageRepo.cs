using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;
using BizLayer.Utilities;
using Dapper;
using System.Data.SqlClient;
using System.Data.Common;
using System.Data;
using BizLayer.Interface;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Linq;

namespace BizLayer.Repo
{
    public class PackageRepo : IPackageRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public PackageRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public int CreateNewPackageNameMaster(IPPackageNameMaster iPPackageNameMaster)
        {
            string spName = "CreateNewPackageNameMaster";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@PackageName", iPPackageNameMaster.PackageName);
                param.Add("@CreatedBy", iPPackageNameMaster.CreatedBy);
                param.Add("@CreatedDatetime", iPPackageNameMaster.CreatedDatetime);
                param.Add("@ClinicId", iPPackageNameMaster.ClinicId);
                param.Add("@HospitalId", iPPackageNameMaster.HospitalId);
                param.Add("@IsActive", iPPackageNameMaster.IsActive);


                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public int CreateNewProcedureNameMaster(ProcedureNameMaster procedureNameMaster)
        {
            string spName = "CreateNewProcedureNameMaster";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@ProcedureName", procedureNameMaster.ProcedureName);
                param.Add("@CreatedBy", procedureNameMaster.CreatedBy);
                param.Add("@CreatedDatetime", procedureNameMaster.CreatedDatetime);
                param.Add("@ClinicId", procedureNameMaster.ClinicId);
                param.Add("@HospitalId", procedureNameMaster.HospitalId);
                param.Add("@IsActive", procedureNameMaster.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<SpecialityMaster> GetSpecilityAutocomplete(string Search)
        {
            List<SpecialityMaster> lstResult = new List<SpecialityMaster>();
            try
            {
                string SpName = "GetSpecilityAutocomplete";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SpecialityMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<SpecialityMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<ProcedureNameMaster> GetProcedureAutocomplete(string Search, int ClinicId, int HospitalId)
        {
            List<ProcedureNameMaster> lstResult = new List<ProcedureNameMaster>();
            try
            {
                string SpName = "GetProcedureAutocomplete";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@ClinicId", ClinicId);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ProcedureNameMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<ProcedureNameMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<IPPackageNameMaster> GetPackageAutocomplete(string Search, int ClinicId, int HospitalId)
        {
            List<IPPackageNameMaster> lstResult = new List<IPPackageNameMaster>();
            try
            {
                string SpName = "GetPackageAutocomplete";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@ClinicId", ClinicId);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPPackageNameMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<IPPackageNameMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public bool CreateNewPackageMaster(IPPackageMaster iPPackageMaster)
        {
            bool isResult = false;
            string spName = "CreateNewPackageMaster";
            var param = new DynamicParameters();
            param.Add("@PackageNameseqId", iPPackageMaster.PackageNameseqId);
            param.Add("@PackageCodeSeqId", iPPackageMaster.PackageCodeSeqId);
            param.Add("@ProcedureSeqId", iPPackageMaster.ProcedureSeqId);
            param.Add("@ProcedureCodeSeqId", iPPackageMaster.ProcedureCodeSeqId);
            param.Add("@Price", iPPackageMaster.Price);
            param.Add("@SepicaltyId", iPPackageMaster.SepicaltyId);
            param.Add("@GroupTypeId", iPPackageMaster.GroupTypeId);
            param.Add("@GroupNameSeqId", iPPackageMaster.GroupNameSeqId);
            param.Add("@ReasonAdmissionID", iPPackageMaster.ReasonAdmissionID);
            param.Add("@StayDays", iPPackageMaster.StayDays);
            param.Add("@DrugPackageInclude", iPPackageMaster.DrugPackageInclude);
            param.Add("@DrugPackageValue", iPPackageMaster.DrugPackageValue);
            param.Add("@Discount", iPPackageMaster.Discount);
            param.Add("@EffectiveDatetime", iPPackageMaster.EffectiveDatetime);
            param.Add("@DiscountType", iPPackageMaster.DiscountType);
            param.Add("@StatusID", iPPackageMaster.StatusID);
            param.Add("@CreatedBy", iPPackageMaster.CreatedBy);
            param.Add("@CreatedDatetime", iPPackageMaster.CreatedDatetime);
            param.Add("@ClinicID", iPPackageMaster.ClinicID);
            param.Add("@HospitalID", iPPackageMaster.HospitalID);
            param.Add("@IsActive", iPPackageMaster.IsActive);
            param.Add("@OutsidePackage", iPPackageMaster.OutsidePackage);
            param.Add("@PackageCode", iPPackageMaster.PackageCode);
            param.Add("@ProcedureCode", iPPackageMaster.ProcedureCode);
            param.Add("@CategoryCode", iPPackageMaster.CategoryCode);
            param.Add("@CategoryID", iPPackageMaster.CategoryID);

            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    iPPackageMaster.SeqId = Convert.ToInt32(retValue);
                    isResult = iPPackageMaster.SeqId > 0;
                }
            }
            return isResult;
        }
        public List<PackageCodeMaster> GetPackageCodeAutocomplete(string Search, int ClinicId, int HospitalId)
        {
            List<PackageCodeMaster> lstResult = new List<PackageCodeMaster>();
            try
            {
                string SpName = "GetPackageCodeAutocomplete";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@ClinicId", ClinicId);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PackageCodeMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PackageCodeMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<ProcedureCodeMaster> GetProcedureCodeAutocomplete(string Search, int ClinicId, int HospitalId)
        {
            List<ProcedureCodeMaster> lstResult = new List<ProcedureCodeMaster>();
            try
            {
                string SpName = "GetProcedureCodeAutocomplete";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@ClinicId", ClinicId);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ProcedureCodeMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<ProcedureCodeMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<IPPackaageMasterInfo> GetSavedPackage(int ClinicId, int HospitalId)
        {
            List<IPPackaageMasterInfo> lstResult = new List<IPPackaageMasterInfo>();
            try
            {
                string SpName = "GetSavedPackage";
                var param = new DynamicParameters();
                param.Add("@ClinicId", ClinicId);
                param.Add("@HospitalId", HospitalId);

                using IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr"));
                lstResult = db.Query<IPPackaageMasterInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<IPPackaageMasterInfo>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdateNewPackageMaster(IPPackageMaster iPPackageMaster)
        {
            int Result = 0;
            string spName = "UpdateNewPackageMaster";
            var param = new DynamicParameters();
            param.Add("@seqId", iPPackageMaster.SeqId);
            param.Add("@PackageCodeSeqId", iPPackageMaster.PackageCodeSeqId);
            param.Add("@ProcedureSeqId", iPPackageMaster.ProcedureSeqId);
            param.Add("@ProcedureCodeSeqId", iPPackageMaster.ProcedureCodeSeqId);
            param.Add("@Price", iPPackageMaster.Price);
            param.Add("@SepicaltyId", iPPackageMaster.SepicaltyId);
            param.Add("@GroupTypeId", iPPackageMaster.GroupTypeId);
            param.Add("@GroupNameSeqId", iPPackageMaster.GroupNameSeqId);
            param.Add("@ReasonAdmissionID", iPPackageMaster.ReasonAdmissionID);
            param.Add("@StayDays", iPPackageMaster.StayDays);
            param.Add("@DrugPackageInclude", iPPackageMaster.DrugPackageInclude);
            param.Add("@DrugPackageValue", iPPackageMaster.DrugPackageValue);
            param.Add("@Discount", iPPackageMaster.Discount);
            param.Add("@EffectiveDatetime", iPPackageMaster.EffectiveDatetime);
            param.Add("@DiscountType", iPPackageMaster.DiscountType);
            param.Add("@StatusID", iPPackageMaster.StatusID);
            param.Add("@ModifiedBy", iPPackageMaster.ModifiedBy);
            param.Add("@ModifiedDatetime", iPPackageMaster.ModifiedDatetime);
            param.Add("@OutsidePackage", iPPackageMaster.OutsidePackage);
            param.Add("@@CategoryCode", iPPackageMaster.CategoryCode);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public List<Diseases> GetDiseasesAutocomplete(string Search, int HospitalID)
        {
            List<Diseases> lstResult = new List<Diseases>();
            try
            {
                string SpName = "GetDiseasesAutocomplete";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Diseases>(SpName, param, commandType: CommandType.StoredProcedure).AsList<Diseases>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public int CreateNewPackageCodeMaster(PackageCodeMaster packageCodeMaster)
        {
            string spName = "CreateNewPackageCodeMaster";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@PackageCode", packageCodeMaster.PackageCode);
                param.Add("@CreatedBy", packageCodeMaster.CreatedBy);
                param.Add("@CreatedDatetime", packageCodeMaster.CreatedDatetime);
                param.Add("@ClinicId", packageCodeMaster.ClinicId);
                param.Add("@HospitalId", packageCodeMaster.HospitalId);
                param.Add("@IsActive", packageCodeMaster.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public int CreateNewProcedureCodeMaster(ProcedureCodeMaster procedureCodeMaster)
        {
            string spName = "CreateNewProcedureCodeMaster";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@ProcedureCode", procedureCodeMaster.ProcedureCode);
                param.Add("@CreatedBy", procedureCodeMaster.CreatedBy);
                param.Add("@CreatedDatetime", procedureCodeMaster.CreatedDatetime);
                param.Add("@ClinicId", procedureCodeMaster.ClinicId);
                param.Add("@HospitalId", procedureCodeMaster.HospitalId);
                param.Add("@IsActive", procedureCodeMaster.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<IPPackaageMasterInfo> GetSavedPackageByPackegeId(int PackageNameseqId, int ClinicId, int HospitalId)
        {
            List<IPPackaageMasterInfo> lstResult = new List<IPPackaageMasterInfo>();
            try
            {
                string SpName = "GetSavedPackageByPackegeId";
                var param = new DynamicParameters();
                param.Add("@PackageNameseqId", PackageNameseqId);
                param.Add("@ClinicId", ClinicId);
                param.Add("@HospitalId", HospitalId);

                using IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr"));
                lstResult = db.Query<IPPackaageMasterInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<IPPackaageMasterInfo>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<BedCategoryMasterInfo> GetBedCategoryAutocomplete(string Search, int ClinicId, int HospitalId)
        {
            List<BedCategoryMasterInfo> lstResult = new List<BedCategoryMasterInfo>();
            try
            {
                string SpName = "GetBedCategoryAutocomplete";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@ClinicId", ClinicId);
                param.Add("@HospitalId", HospitalId);

                using IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr"));
                lstResult = db.Query<BedCategoryMasterInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<BedCategoryMasterInfo>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<OutSidePackage> GetOutsidePack()
        {
            List<OutSidePackage> lstResult = new List<OutSidePackage>();
            try
            {
                string SpName = "GetOutsidePack";
                using IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr"));
                lstResult = db.Query<OutSidePackage>(SpName, null, commandType: CommandType.StoredProcedure).AsList<OutSidePackage>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int IsPackageExistsByPackId(int PackageNameseqId, int ClinicId, int HospitalId)
        {
            int isResult = 0;
            string SpName = "IsPackageExistsByPackId";
            var param = new DynamicParameters();
            param.Add("@PackageNameseqId", PackageNameseqId);
            param.Add("@ClinicId", ClinicId);
            param.Add("@HospitalId", HospitalId);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    int SeqId = Convert.ToInt32(retValue);
                    isResult = SeqId;
                }
            }
            return isResult;
        }
        public int CreateNewPackageServiceDtl(PackageServiceDetails packageServiceDetails)
        {
            int Result = 0;
            string spName = "CreateNewPackageServiceDtl";
            var param = new DynamicParameters();
            param.Add("@PackageSeqId", packageServiceDetails.PackageSeqId);
            param.Add("@ServiceSeqId", packageServiceDetails.ServiceSeqId);
            param.Add("@Rate", packageServiceDetails.Rate);
            param.Add("@Qty", packageServiceDetails.Qty);
            param.Add("@Uom", packageServiceDetails.UOM);
            param.Add("@Discount", packageServiceDetails.Discount);
            param.Add("@IsChangeQty", packageServiceDetails.IsChangeQty);
            param.Add("@PackageRate", packageServiceDetails.PackageRate);
            param.Add("@IsActive", packageServiceDetails.IsActive);
            param.Add("@IsBedService", packageServiceDetails.IsBedService);
            param.Add("@DiscountType", packageServiceDetails.DiscountType);
            param.Add("@DiscountAmount", packageServiceDetails.DiscountAmount);
            param.Add("@DiscountRate", packageServiceDetails.DiscountRate);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public int DeletePackageSeriveDtl(int PackageSeqId)
        {
            int Result = 0;
            string spName = "DeletePackageSeriveDtl";
            var param = new DynamicParameters();
            param.Add("@PackageSeqId", PackageSeqId);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public List<PackageServiceDetails> GetPackageServiceDtlByPackageSeqID(int PackageSeqId)
        {
            List<PackageServiceDetails> lstResult = new List<PackageServiceDetails>();
            try
            {
                string SpName = "GetPackageServiceDtlByPackageSeqID";
                var param = new DynamicParameters();
                param.Add("@PackageSeqId", PackageSeqId);
                using IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr"));
                lstResult = db.Query<PackageServiceDetails>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PackageServiceDetails>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdateNewPackageMasterOnly(IPPackageMaster iPPackageMaster)
        {
            int Result = 0;
            string spName = "UpdateNewPackageMasterOnly";
            var param = new DynamicParameters();
            param.Add("@seqId", iPPackageMaster.SeqId);
            param.Add("@PackageCodeSeqId", iPPackageMaster.PackageCodeSeqId);
            param.Add("@ProcedureSeqId", iPPackageMaster.ProcedureSeqId);
            param.Add("@ProcedureCodeSeqId", iPPackageMaster.ProcedureCodeSeqId);
            param.Add("@Price", iPPackageMaster.Price);
            param.Add("@SepicaltyId", iPPackageMaster.SepicaltyId);
            param.Add("@GroupTypeId", iPPackageMaster.GroupTypeId);
            param.Add("@GroupNameSeqId", iPPackageMaster.GroupNameSeqId);
            param.Add("@ModifiedBy", iPPackageMaster.ModifiedBy);
            param.Add("@ModifiedDatetime", iPPackageMaster.ModifiedDatetime);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public string GetNewPackageCodeBySeqId(int SeqId, int ClinicId, int HospitalId)
        {
            string? PackageCode = "";
            string SpName = "GetNewPackageCodeBySeqId";
            var param = new DynamicParameters();
            param.Add("@SeqId", SeqId);
            param.Add("@ClinicId", ClinicId);
            param.Add("@HospitalId", HospitalId);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    PackageCode = retValue?.ToString();

                }
            }
            return PackageCode;
        }
        public string GetNewProcedureCodeBySeqId(int SeqId, int ClinicId, int HospitalId)
        {
            string? ProcCode = "";
            string SpName = "GetNewProcedureCodeBySeqId";
            var param = new DynamicParameters();
            param.Add("@SeqId", SeqId);
            param.Add("@ClinicId", ClinicId);
            param.Add("@HospitalId", HospitalId);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    ProcCode = retValue?.ToString();

                }
            }
            return ProcCode;
        }
        public List<PatientCategoryInfo> GetAllPatientCategory(long HospitalID, long ClinicID)
        {
            List<PatientCategoryInfo> lstResult = new List<PatientCategoryInfo>();
            try
            {
                string spName = "GetAllPatientCategory";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientCategoryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientCategoryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
    }
}
