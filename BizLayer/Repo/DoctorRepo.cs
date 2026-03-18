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

namespace BizLayer.Repo
{
    public class DoctorRepo : IDoctorRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public DoctorRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public async Task<IEnumerable<DoctorMaster>> GetAllDoctor(long HospitalID)
        {
            try
            {
                string spName = "GetAllDoctors";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<DoctorMaster>(spName, param, commandType: CommandType.StoredProcedure);

                    return list;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public long CreateNewDoctor(DoctorMaster doctorMaster)
        {
            long result = 0;
            try
            {
                //string spName = "CreateNewDoctor";
                string spName = "CreateNewDoctorDetails";
                var param = new DynamicParameters();
                param.Add("@DoctorName", doctorMaster.DoctorName);
                param.Add("@DoctorDegree", doctorMaster.DoctorDegree);
                param.Add("@DepartmentID", doctorMaster.DepartmentID);
                param.Add("@SpecialityID", doctorMaster.SpecialityID);
                param.Add("@CreatedDatetime", doctorMaster.CreatedDate);
                param.Add("@ModifiedDatetime", doctorMaster.ModifyDate);
                param.Add("@CreatedUser", doctorMaster.CreatedUser);
                param.Add("@ModifiedUser", doctorMaster.ModifiedUser);
                param.Add("@IsActive", doctorMaster.Isactive = true);
                param.Add("@HospitaID", doctorMaster.HospitalID);
                param.Add("@HISDoctorID", doctorMaster.HISDoctorID);
                param.Add("@ConsultingFees", doctorMaster.ConsultingFees);
                param.Add("@RegistrationNumber", doctorMaster.RegistrationNumber);
                param.Add("@RegistrationCouncil", doctorMaster.RegistrationCouncil);
                param.Add("@PassedOutYear", doctorMaster.PassedOutYear);
                param.Add("@City", doctorMaster.City);
                param.Add("@Country", doctorMaster.Country);
                param.Add("@Gender", doctorMaster.Gender);
                param.Add("@PostGraduationDegree", doctorMaster.PostGraduationDegree);
                param.Add("@SuperSpecialityDegree", doctorMaster.SuperSpecialityDegree);
                param.Add("@BankAccountNumber", doctorMaster.BankAccountNumber);
                param.Add("@IFSC_Code", doctorMaster.IFSC_Code);
                param.Add("@SpecialityExperience", doctorMaster.SpecialityExperience);
                param.Add("@OverallExperience", doctorMaster.OverallExperience);
                param.Add("@Others", doctorMaster.Others);
                param.Add("@Comments", doctorMaster.Comments);
                param.Add("@AlternativeNumber", doctorMaster.Alternative_Number);
                param.Add("@EmailId", doctorMaster.EmailId);
                param.Add("@Resume", doctorMaster.Resume);
                param.Add("@MobileNumber", doctorMaster.MobileNumber);
                param.Add("@CountryCode", doctorMaster.CountryCode);
                param.Add("@DoctorAddress1", doctorMaster.DoctorAddress1);
                param.Add("@DoctorAddress2", doctorMaster.DoctorAddress2);
                param.Add("@Area", doctorMaster.Area);
                param.Add("@Pincode", doctorMaster.Pincode);
                param.Add("@Clinic_HospitalName", doctorMaster.Clinic_HospitalName);
                param.Add("@IsConfirmRegistration", doctorMaster.IsConfirmRegistration);
                param.Add("@GatewayCharges", doctorMaster.GatewayCharges);
                param.Add("@NetConsultFees", doctorMaster.NetConsultFees);
                param.Add("@BankName", doctorMaster.BankName);
                param.Add("@DirectConsultFees", doctorMaster.DirectConsultFees);
                param.Add("@DirectNetFees", doctorMaster.DirectNetFees);
                param.Add("@DirectGatewayCharges", doctorMaster.DirectGatewayCharges);
                param.Add("@GatewayPercentage", doctorMaster.GatewayPercentage);
                param.Add("@GatewayAmount", doctorMaster.GatewayAmount);
                param.Add("@Type", doctorMaster.DoctorType);
                if (doctorMaster.DoctorPhoto != null)
                    param.Add("@DoctorPhoto", doctorMaster.DoctorPhoto);
                if (doctorMaster.DoctorSignature != null)
                    param.Add("@DoctorSignature", doctorMaster.DoctorSignature);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retvalue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retvalue != null)
                        result = Convert.ToInt64(retvalue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public int UpdateDoctor(DoctorMaster doctorMaster)
        {
            int retvalue = 0;
            try
            {
                //string spName = "UpdateDoctor";
                string spName = "UpdateDoctorDetails";
                var param = new DynamicParameters();
                param.Add("@DoctorSeqID", doctorMaster.DoctorSeqID);
                param.Add("@DoctorName", doctorMaster.DoctorName);
                param.Add("@DoctorDegree", doctorMaster.DoctorDegree);
                param.Add("@DepartmentID", doctorMaster.DepartmentID);
                param.Add("@SpecialityID", doctorMaster.SpecialityID);
                //param.Add("@SpecialityID", doctorMaster.SpecialityID);
                param.Add("@ModifiedDatetime", doctorMaster.ModifyDate);
                param.Add("@ModifiedUser", doctorMaster.ModifiedUser);
                param.Add("@HISDoctorID", doctorMaster.HISDoctorID);
                param.Add("@IsActive", doctorMaster.Isactive);
                param.Add("@ConsultingFees", doctorMaster.ConsultingFees);
                param.Add("@RegistrationNumber", doctorMaster.RegistrationNumber);
                param.Add("@RegistrationCouncil", doctorMaster.RegistrationCouncil);
                param.Add("@PassedOutYear", doctorMaster.PassedOutYear);
                param.Add("@City", doctorMaster.City);
                param.Add("@Country", doctorMaster.Country);
                param.Add("@Gender", doctorMaster.Gender);
                param.Add("@PostGraduationDegree", doctorMaster.PostGraduationDegree);
                param.Add("@SuperSpecialityDegree", doctorMaster.SuperSpecialityDegree);
                param.Add("@BankAccountNumber", doctorMaster.BankAccountNumber);
                param.Add("@IFSC_Code", doctorMaster.IFSC_Code);
                param.Add("@SpecialityExperience", doctorMaster.SpecialityExperience);
                param.Add("@OverallExperience", doctorMaster.OverallExperience);
                param.Add("@Others", doctorMaster.Others);
                param.Add("@Comments", doctorMaster.Comments);
                param.Add("@AlternativeNumber", doctorMaster.Alternative_Number);
                param.Add("@EmailId", doctorMaster.EmailId);
                param.Add("@Resume", doctorMaster.Resume);
                param.Add("@MobileNumber", doctorMaster.MobileNumber);
                param.Add("@CountryCode", doctorMaster.CountryCode);
                param.Add("@DoctorAddress1", doctorMaster.DoctorAddress1);
                param.Add("@DoctorAddress2", doctorMaster.DoctorAddress2);
                param.Add("@Area", doctorMaster.Area);
                param.Add("@Pincode", doctorMaster.Pincode);
                param.Add("@Clinic_HospitalName", doctorMaster.Clinic_HospitalName);
                param.Add("@GatewayCharges", doctorMaster.GatewayCharges);
                param.Add("@NetConsultFees", doctorMaster.NetConsultFees);
                param.Add("@BankName", doctorMaster.BankName);
                param.Add("@DirectConsultFees", doctorMaster.DirectConsultFees);
                param.Add("@DirectNetFees", doctorMaster.DirectNetFees);
                param.Add("@DirectGatewayCharges", doctorMaster.DirectGatewayCharges);
                param.Add("@GatewayPercentage", doctorMaster.GatewayPercentage);
                param.Add("@GatewayAmount", doctorMaster.GatewayAmount);
                if (doctorMaster.DoctorPhoto != null)
                    param.Add("@DoctorPhoto", doctorMaster.DoctorPhoto);
                if (doctorMaster.DoctorSignature != null)
                    param.Add("@DoctorSignature", doctorMaster.DoctorSignature);
                param.Add("@DoctorPhotoUrl", doctorMaster.DoctorPhotoUrl);
                param.Add("@DoctorSignUrl", doctorMaster.DoctorSignUrl);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }

        public async Task<IEnumerable<DoctorMaster>> GetAllHISDoctor()
        {
            try
            {
                string spName = "GetHISDoctor";

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    var list = await db.QueryAsync<DoctorMaster>(spName, null, commandType: CommandType.StoredProcedure);
                    return list;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public long GetHISDocid(long Doctorid)
        {
            long Result = 0;
            try
            {
                string spName = "GetHISDocid";
                var param = new DynamicParameters();
                param.Add("@Doctorid", Doctorid);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Result = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int GetDeptidByDocid(int Doctorid)
        {
            int Result = 0;
            try
            {
                string spName = "GetDeptidByDocid";
                var param = new DynamicParameters();
                param.Add("@Doctorid", Doctorid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Result = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public bool Check_MedicalCouncilExist(string MedicalCouncil)
        {
            bool result = false;
            try
            {
                string spName = "Check_MedicalCouncilExist";
                var param = new DynamicParameters();
                param.Add("@MedicalCouncil", MedicalCouncil.Trim());
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        result = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public long InsertMedicalCouncil(MedicalCouncilMaster medicalCouncilMaster)
        {
            long result = 0;
            try
            {
                string spName = "CreateNewMedicalCouncil";
                var param = new DynamicParameters();
                param.Add("@CouncilName", medicalCouncilMaster.CouncilName.Trim());
                param.Add("@CreatedUser", medicalCouncilMaster.CreatedUser);
                param.Add("@ModifiedUser", medicalCouncilMaster.ModifiedUser);
                param.Add("@CreatedDatetime", medicalCouncilMaster.CreatedDatetime);
                param.Add("@ModifiedDatetime", medicalCouncilMaster.ModifiedDatetime);
                param.Add("@IsActive", medicalCouncilMaster.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        result = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public async Task<IEnumerable<DoctorMaster>> GetAllDoctorofAllHospital()
        {
            try
            {
                string spName = "GetAllDoctorofAllHospital";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<DoctorMaster>(spName, null, commandType: CommandType.StoredProcedure);
                    return list;

                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }

        public bool ApproveDoctor(long DoctorSeqID, string Approvedby)
        {
            bool result = false;
            try
            {
                string spName = "ApproveDoctor";
                DynamicParameters param = new DynamicParameters();
                param.Add("@DoctorSeqID", DoctorSeqID);
                param.Add("@ApprovedBy", Approvedby);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                }
                result = true;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool CheckDoctorEmailId(string EmailId)
        {
            bool result = false;
            try
            {
                string spName = "CheckDoctorEmailId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@EmailId", EmailId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        result = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public List<EmployeeEmailMaster> GetEmployeeEmailList()
        {
            List<EmployeeEmailMaster> lst = new List<EmployeeEmailMaster>();
            try
            {
                string spName = "GetEmployeeEmail";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<EmployeeEmailMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<EmployeeEmailMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lst;
        }
        public List<MedicalCouncilMaster> GetMedicalCouncilDetails(long CouncilID)
        {
            List<MedicalCouncilMaster> lst = new List<MedicalCouncilMaster>();
            try
            {
                string spName = "GetMedicalCouncilDetails";
                DynamicParameters param = new DynamicParameters();
                param.Add("@CouncilID", CouncilID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<MedicalCouncilMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<MedicalCouncilMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lst;
        }
        public long GetLicenceIDByEmail(string Email)
        {
            long Result = 0;
            try
            {
                string spName = "GetLicenceIDByEmail";
                var param = new DynamicParameters();
                param.Add("@Email", Email);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public bool CheckWith_LicenceEmail(string EmailId)
        {
            bool result = false;
            try
            {
                string spName = "CheckDoctorEmailId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@EmailId", EmailId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        result = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool UpdateDoctorID_Login(string Userid, long DoctorID)
        {
            bool result = false;
            try
            {
                string spName = "UpdateDoctorID_Login";
                var param = new DynamicParameters();
                param.Add("@Userid", Userid);
                param.Add("@DoctorID", DoctorID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    _errorlog.WriteErrorLog("Inside Repo,DoctorID:" + DoctorID.ToString());
                    _errorlog.WriteErrorLog("Inside Repo,UserID:" + Userid);
                    _errorlog.WriteErrorLog("Inside Repo,Return Value:" + retValue.ToString());
                    if (retValue != null)
                        result = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool UpdateProfileRejection(long DoctorID, string Reason, string RejectedBy, string CreatedDatetime)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateProfileRejection";
                var param = new DynamicParameters();
                param.Add("@DoctorID", DoctorID);
                param.Add("@Reason", Reason);
                param.Add("@RejectedBy", RejectedBy);
                param.Add("@CreatedDatetime", CreatedDatetime);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        DoctorID = Convert.ToInt64(retValue);
                        isResult = DoctorID > 0;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int UpdateDoctorPhotoUrl(string DoctorPhoto, string DoctorSign, long DoctorSeqID)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateDoctorPhotoUrl";
                var param = new DynamicParameters();
                param.Add("@DoctorSeqID", DoctorSeqID);
                param.Add("@DoctorPhotoUrl", DoctorPhoto);
                param.Add("@DoctorSignUrl", DoctorSign);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public long UpdateDoctorEmailId(long DoctorSeqID, string EmailId)
        {
            long result = 0;

            try
            {
                string SpName = "UpdateDoctorEmailId";
                var param = new DynamicParameters();
                param.Add("@DoctorSeqID", DoctorSeqID);
                param.Add("@EmailId", EmailId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public async Task<IEnumerable<DoctorMaster>> GetAllLabDoctor(long HospitalID)
        {
            try
            {
                string spName = "GetAllLabDoctor";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<DoctorMaster>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public int UpdateLabDoctor(DoctorMaster doctorMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateLabDoctorDetails";
                var param = new DynamicParameters();
                param.Add("@DoctorSeqID", doctorMaster.DoctorSeqID);
                param.Add("@DoctorName", doctorMaster.DoctorName);
                param.Add("@DoctorDegree", doctorMaster.DoctorDegree);
                param.Add("@ModifiedDatetime", doctorMaster.ModifyDate);
                param.Add("@ModifiedUser", doctorMaster.ModifiedUser);
                param.Add("@IsActive", doctorMaster.Isactive);
                param.Add("@City", doctorMaster.City);
                param.Add("@Country", doctorMaster.Country);
                param.Add("@Gender", doctorMaster.Gender);
                param.Add("@EmailId", doctorMaster.EmailId);
                param.Add("@MobileNumber", doctorMaster.MobileNumber);
                param.Add("@DoctorAddress1", doctorMaster.DoctorAddress1);
                param.Add("@DoctorAddress2", doctorMaster.DoctorAddress2);
                param.Add("@Area", doctorMaster.Area);
                param.Add("@Pincode", doctorMaster.Pincode);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<DoctorMaster> GetDoctorBySearch(string Search, long HospitalId)
        {
            List<DoctorMaster> lstresult = new List<DoctorMaster>();
            try
            {
                string SpName = "GetDoctorBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<DoctorMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstresult;
        }
    }
}
