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
using Microsoft.Extensions.Configuration;
using System.Net;
using System.IO;

namespace BizLayer.Repo
{
    public class LoginRepo : ILoginRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public LoginRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public bool InsertNewUser(Login login)
        {
            bool isResult = false;
            try
            {
                string spName = "CreateNewUser";
                var param = new DynamicParameters();
                param.Add("@UserName", Encrypt_Decrypt.Encrypt(login.UserName));
                param.Add("@Userid", Encrypt_Decrypt.Encrypt(login.Userid));
                param.Add("@Password", Encrypt_Decrypt.Encrypt(login.Password));
                param.Add("@RoleID", login.RoleID);
                param.Add("@DoctorID", login.DoctorID);
                param.Add("@DepartmentID", login.DepartmentID);
                param.Add("@SpecialityID", login.SpecialityID);
                param.Add("@UserType", login.UserType);
                param.Add("@HospitalID", login.HospitalID);
                param.Add("@ClinicID", login.ClinicID);
                if (login.ForgotPwdEmail != null && login.ForgotPwdEmail != "")
                    param.Add("@ForgotPwdEmail", Encrypt_Decrypt.Encrypt(login.ForgotPwdEmail));
                param.Add("@ActivationKey", login.ActivationKey);
                param.Add("@ModifiedDatetime", login.ModifiedDatetime);
                param.Add("@CreatedUser", login.CreatedUser);
                param.Add("@ModifiedUser", login.ModifiedUser);
                param.Add("@IsActive", login.IsActive);
                param.Add("@IsPrimaryUser", login.IsPrimaryUser);
                param.Add("@LicenceID", login.LicenceID);
                param.Add("@IsTrailUser", login.IsTrailUser);
                param.Add("@TrailCreateDate", login.TrailCreateDate);
                param.Add("@TrailDays", login.TrailDays);
                param.Add("@QuestionID", login.QuestionID);
                param.Add("@QuestionAnswer", login.QuestionAnswer);
                param.Add("@Uname", login.Userid);
                param.Add("@MobileNumber", login.MobileNumber);
                param.Add("@OTSRoleID", login.OTSRoleID);
                if (login.Signature != null)
                    param.Add("@Signature", login.Signature);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool GetLogin(string Userid, string Password)
        {
            bool success = false;
            try
            {
                string spName = "CheckLogin";
                var param = new DynamicParameters();
                param.Add("@Userid", Encrypt_Decrypt.Encrypt(Userid));
                param.Add("@Password", Encrypt_Decrypt.Encrypt(Password));
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        success = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return success;
        }
        public List<Login> GetUserDetails(string Userid, string CurrentDatetime)
        {
            List<Login> list = new List<Login>();
            try
            {
                string EUserid = Encrypt_Decrypt.Encrypt(Userid);
                string spName = "GetUserDetails";
                var param = new DynamicParameters();
                param.Add("@Userid", EUserid);
                param.Add("@CurrentDatetime", CurrentDatetime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<Login>(spName, param, commandType: CommandType.StoredProcedure).AsList<Login>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public DataSet GetUserDetailsByUserid(long Roleid, long Userid)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetUserDetailsByRole", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Roleid", SqlDbType.BigInt).Value = Roleid;
                        cmd.Parameters.Add("@Userid", SqlDbType.BigInt).Value = Userid;
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        ds.Tables[0].TableName = "AllUsers";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return ds;
        }
        public bool UpdateUser(Login login)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateUser";
                var param = new DynamicParameters();
                param.Add("@UserName", Encrypt_Decrypt.Encrypt(login.UserName));
                param.Add("@UserSeqid", login.UserSeqid);
                param.Add("@RoleID", login.RoleID);
                param.Add("@DoctorID", login.DoctorID);
                param.Add("@DepartmentID", login.DepartmentID);
                param.Add("@SpecialityID", login.SpecialityID);
                param.Add("@UserType", login.UserType);
                param.Add("@HospitalID", login.HospitalID);
                param.Add("@ClinicID", login.ClinicID);
                param.Add("@ForgotPwdEmail", Encrypt_Decrypt.Encrypt(login.ForgotPwdEmail));
                param.Add("@ActivationKey", login.ActivationKey);
                param.Add("@ModifiedDatetime", login.ModifiedDatetime);
                param.Add("@ModifiedUser", login.ModifiedUser);
                param.Add("@OTSRoleID", login.OTSRoleID);
                //param.Add("@MobileNumber", login.MobileNumber);
                param.Add("@IsActive", login.IsActive);
                if (login.Signature != null)
                    param.Add("@Signature", login.Signature);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool UpdatePassword(string OldPassword, string Password)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateLoginPassword";
                var param = new DynamicParameters();
                param.Add("@OldPassword", Encrypt_Decrypt.Encrypt(OldPassword));
                param.Add("@Password", Encrypt_Decrypt.Encrypt(Password));
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int GetUserCount(long Licenceid)
        {
            int Result = 0;
            try
            {
                string spName = "GetUserCount";
                var param = new DynamicParameters();
                param.Add("@Licenceid", Licenceid);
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
        public int GetUserByHospital(long Hospitalid)
        {
            int Result = 0;
            try
            {
                string spName = "GetUserByHospital";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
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
        public bool IsUserNameExists(string UserName)
        {
            bool isResult = false;
            try
            {
                string spName = "IsUserNameExists";
                var param = new DynamicParameters();
                param.Add("@UserName", Encrypt_Decrypt.Encrypt(UserName));
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int Result = Convert.ToInt32(retValue);
                        isResult = Result > 0;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool UpdateActivationKey(string UserName, string rdnvalue)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateActivationKey";
                var param = new DynamicParameters();
                param.Add("@UserName", Encrypt_Decrypt.Encrypt(UserName));
                param.Add("@rdnvalue", rdnvalue);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        string Result = retValue.ToString();
                        if (Result != "")
                            isResult = true;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool UpdateTempPassword(string Userid, string Password, string TempPassword)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateTempPassword";
                var param = new DynamicParameters();
                param.Add("@UserName", Encrypt_Decrypt.Encrypt(Userid));
                param.Add("@Password", Encrypt_Decrypt.Encrypt(Password));
                param.Add("@TempPassword", TempPassword);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        string Result = retValue.ToString();
                        if (Result != "")
                            isResult = true;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool UpdateLoginPassword(string OldPassword, string Password, long Useseqid)
        {
            bool isResult = false;
            try
            {
                string spName = "ChangeLoginPassword";
                var param = new DynamicParameters();
                param.Add("@Useseqid", Useseqid);
                param.Add("@OldPassword", Encrypt_Decrypt.Encrypt(OldPassword));
                param.Add("@Password", Encrypt_Decrypt.Encrypt(Password));
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public long CheckUserExist(long Useseqid, string Password)
        {
            long isResult = 0;
            try
            {
                string spName = "CheckUserExist";
                var param = new DynamicParameters();
                param.Add("@Useseqid", Useseqid);
                param.Add("@Password", Encrypt_Decrypt.Encrypt(Password));
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public long GetTrialPeriod()
        {
            long isResult = 0;
            try
            {
                string spName = "GetTrialPeriod";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, null, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public List<Login> GetUserDetailsByID(long UserSeqid, string CurrentDatetime)
        {
            List<Login> list = new List<Login>();
            try
            {
                string spName = "GetUserDetailsByID";
                var param = new DynamicParameters();
                param.Add("@UserSeqid", UserSeqid);
                param.Add("@CurrentDatetime", CurrentDatetime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<Login>(spName, param, commandType: CommandType.StoredProcedure).AsList<Login>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public int InsertNewSpeciality(SpecialityMaster specialityMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewSpeciality";
                var param = new DynamicParameters();
                param.Add("@Speciality_Name", specialityMaster.Speciality_Name);
                param.Add("@Description", specialityMaster.Description);
                param.Add("@CreatedDatetime", specialityMaster.CreatedDatetime);
                param.Add("@CreatedUser", specialityMaster.CreatedUser);
                param.Add("@ModifiedUser", specialityMaster.ModifiedUser);
                param.Add("@Isactive", specialityMaster.Isactive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        retvalue = Convert.ToInt32(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int InsertNewTimezone(TimezoneMaster timezoneMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewTimezone";
                var param = new DynamicParameters();
                param.Add("@TimezoneName", timezoneMaster.TimezoneName);
                param.Add("@TimezoneID", timezoneMaster.TimezoneID);
                param.Add("@IsActive", true);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        retvalue = Convert.ToInt32(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        #region Raffi
        public bool CheckMobileNoExist(long Mobileno)
        {
            bool success = false;
            try
            {
                string spName = "CheckMobileNoExist";
                var param = new DynamicParameters();
                param.Add("@Mobileno", Mobileno);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        success = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return success;
        }
        public string Get_Message()
        {
            string SpName = "Get_MsgContent";
            string Msg;
            try
            {
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Msg = db.ExecuteScalar<object>(SpName, null, commandType: CommandType.StoredProcedure).ToString();
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return Msg;
        }
        public string Get_Api()
        {
            string Api = "";
            string SpName = "Get_SMSAPI";
            try
            {
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Api = db.ExecuteScalar<object>(SpName, null, commandType: CommandType.StoredProcedure).ToString();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return Api;
        }
        public List<Config> Get_SMSConfig()
        {
            string SpName = "Get_SMSConfig";
            List<Config> Config = new List<Config>();
            try
            {
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Config = db.Query<Config>(SpName, null, commandType: CommandType.StoredProcedure).AsList<Config>();

                }
            }
            catch (Exception exp)
            {
                throw exp;
            }

            return Config;
        }
        public bool UpdateOTP(long Mobileno, int OTP)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateOTP";
                var param = new DynamicParameters();
                param.Add("@Mobileno", Mobileno);
                param.Add("@OTP", OTP);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(
                    spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public string GetOTP(long Mobileno)
        {
            string OTP = "";
            try
            {
                string SpName = "GetOTP";
                var param = new DynamicParameters();
                param.Add("@Mobileno", Mobileno);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    OTP = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure).ToString();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return OTP;
        }
        public bool CreateNewSMSUser(SMSUsers sMSUsers)
        {
            bool isResult = false;
            try
            {
                string spName = "CreateNewSMSUsers";
                var param = new DynamicParameters();
                param.Add("@SMSMobileno", sMSUsers.SMSMobileno);
                param.Add("@SMSCreatedDatetime", sMSUsers.SMSCreatedDatetime);
                param.Add("@IsActive", sMSUsers.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        sMSUsers.SMSUserID = Convert.ToInt64(retValue);
                        isResult = sMSUsers.SMSUserID > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int InsertNewLogin(Login login)
        {
            int isResult = 0;
            try
            {
                string spName = "CreateNewUser";
                var param = new DynamicParameters();
                param.Add("@UserName", Encrypt_Decrypt.Encrypt(login.UserName));
                param.Add("@Userid", Encrypt_Decrypt.Encrypt(login.Userid));
                param.Add("@Password", Encrypt_Decrypt.Encrypt(login.Password));
                param.Add("@RoleID", login.RoleID);
                param.Add("@DoctorID", login.DoctorID);
                param.Add("@DepartmentID", login.DepartmentID);
                param.Add("@SpecialityID", login.SpecialityID);
                param.Add("@UserType", login.UserType);
                param.Add("@HospitalID", login.HospitalID);
                param.Add("@ClinicID", login.ClinicID);
                if (login.ForgotPwdEmail != null && login.ForgotPwdEmail != "")
                    param.Add("@ForgotPwdEmail", Encrypt_Decrypt.Encrypt(login.ForgotPwdEmail));
                param.Add("@ActivationKey", login.ActivationKey);
                param.Add("@ModifiedDatetime", login.ModifiedDatetime);
                param.Add("@CreatedUser", login.CreatedUser);
                param.Add("@ModifiedUser", login.ModifiedUser);
                param.Add("@IsActive", login.IsActive);
                param.Add("@IsPrimaryUser", login.IsPrimaryUser);
                param.Add("@LicenceID", login.LicenceID);
                param.Add("@IsTrailUser", login.IsTrailUser);
                param.Add("@TrailCreateDate", login.TrailCreateDate);
                param.Add("@TrailDays", login.TrailDays);
                param.Add("@QuestionID", login.QuestionID);
                param.Add("@QuestionAnswer", login.QuestionAnswer);
                param.Add("@Uname", login.Userid);
                param.Add("@MobileNumber", login.MobileNumber);
                param.Add("@OTSRoleID", login.OTSRoleID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = Convert.ToInt32(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public string GetTerms()
        {
            string Terms = "";
            try
            {
                string SpName = "GetTerms";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Terms = db.ExecuteScalar<object>(SpName, null, commandType: CommandType.StoredProcedure).ToString();
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
            return Terms;
        }
        public string GetPrivacyPolicy()
        {
            string Terms = "";
            try
            {
                string SpName = "GetPrivacyPolicy";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Terms = db.ExecuteScalar<object>(SpName, null, commandType: CommandType.StoredProcedure).ToString();
                }
            }
            catch (Exception exp)
            {
                throw exp;
            }
            return Terms;
        }
        public bool InsertNewTerms(TermsConditions termsConditions)
        {
            bool isResult = false;
            try
            {
                string spName = "CreateNewTerms";
                var param = new DynamicParameters();
                param.Add("@Userid", termsConditions.Userid);
                param.Add("@TermsandConditions", termsConditions.TermsandConditions);
                param.Add("@PrivacyPolicy", termsConditions.PrivacyPolicy); ;
                param.Add("@IsActive", termsConditions.IsActive);
                param.Add("@CreatedDttime", termsConditions.CreatedDttime);
                param.Add("@ModifiedDttime", termsConditions.ModifiedDttime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public long GetDoctorID(string Emailid, long HospitalID)
        {
            long isResult = 0;
            try
            {
                string spName = "GetDoctorID";
                var param = new DynamicParameters();
                param.Add("@Emailid", Emailid);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public string MobileUserExist(string Email, long Mobileno)
        {
            string Random = "";
            try
            {
                string spName = "CheckMobileUserExist";
                var param = new DynamicParameters();
                param.Add("@Email", Email);
                param.Add("@Mobileno", Mobileno);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Random = retValue.ToString();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Random;
        }
        public bool InsertNewNotification(NotificationList notificationList)
        {
            bool isResult = false;
            try
            {
                string spName = "CreateNewNotification";
                var param = new DynamicParameters();
                param.Add("@NotificationHeading", notificationList.NotificationHeading);
                param.Add("@NotificationContent", notificationList.NotificationContent);
                param.Add("@MobileNo", notificationList.MobileNo);
                param.Add("@UserType", notificationList.UserType);
                param.Add("@CreatedDatetime", notificationList.CreatedDatetime);
                param.Add("@ModifiedDatetime", notificationList.ModifiedDatetime);
                param.Add("@IsActive", notificationList.IsActive);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        #endregion
        #region Habib
        public List<MessageMaster> GetMessageInfo(string Identifier)
        {
            List<MessageMaster> lst = new List<MessageMaster>();
            string SpName;
            try
            {
                SpName = "GetMessageInfo";
                var param = new DynamicParameters();
                param.Add("@Identifier", Identifier);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<MessageMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<MessageMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lst;
        }

        public string SendPushNotification(string Heading, string Content, long Mobileno)
        {
            int count = 0;
            string Result = "";
            var request = WebRequest.Create("https://onesignal.com/api/v1/notifications") as HttpWebRequest;

            request.KeepAlive = true;
            request.Method = "POST";
            request.ContentType = "application/json; charset=utf-8";

            request.Headers.Add("authorization", "Basic OGNmYjY3NzktY2I2Zi00ZmJhLThiNTItOWU1MjIyMjM0MTIw");

            // This will send a notification to all mobile app users

            //byte[] byteArray = Encoding.UTF8.GetBytes("{"
            //                                       + "\"app_id\": \"5320a3e3-2401-48f6-915d-779fc12cebf0\","
            //                                        + "\"headings\": {\"en\": \"" + Heading + "\"},"
            //                                               + "\"contents\": {\"en\": \"" + Content + "\"},"
            //                                               + "\"included_segments\": [\"All\"]}");

            // This will send a message to mobile app based on filter 

            //byte[] byteArray = Encoding.UTF8.GetBytes("{"
            //                                        + "\"app_id\": \"5320a3e3-2401-48f6-915d-779fc12cebf0\","
            //                                        + "\"headings\": {\"en\": \"" + Heading + "\"},"
            //                                        + "\"contents\": {\"en\": \"" + Content + "\"},"
            //                                        + "\"filters\": [{\"field\": \"tag\",\"key\": \"usertype\", \"relation\": \"=\", \"value\": \"patient\"}]}");

            // This will send a message to particular mobile app

            byte[] byteArray = Encoding.UTF8.GetBytes("{"
                                                   + "\"app_id\": \"5320a3e3-2401-48f6-915d-779fc12cebf0\","
                                                   + "\"headings\": {\"en\": \"" + Heading + "\"},"
                                                   + "\"contents\": {\"en\": \"" + Content + "\"},"
                                                   + "\"filters\": [{\"field\": \"tag\", \"key\": \"mobile\", \"relation\": \"=\", \"value\": \"" + Mobileno + "\"}]}");

            string responseContent = null;

            try
            {
                using (var writer = request.GetRequestStream())
                {
                    writer.Write(byteArray, 0, byteArray.Length);
                }

                using (var response = request.GetResponse() as HttpWebResponse)
                {
                    using (var reader = new StreamReader(response.GetResponseStream()))
                    {
                        responseContent = reader.ReadToEnd();
                    }
                }
                count = 1;
                Result = "Success";
            }
            catch (WebException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                System.Diagnostics.Debug.WriteLine(new StreamReader(ex.Response.GetResponseStream()).ReadToEnd());
            }

            System.Diagnostics.Debug.WriteLine(responseContent);
            //return Json(new { status = count, statusText = Result });
            return Result;
        }

        public bool IsUserIdExistsInHospital(string UserID, long HospitalID)
        {
            bool IsExists = false;
            try
            {
                string SpName = "IsUserIdExistsInHospital";
                var param = new DynamicParameters();
                param.Add("UserID", UserID);
                param.Add("HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (Convert.ToInt32(result) == 1)
                        IsExists = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return IsExists;
        }
        //Suspend User - 21/10/2021
        public bool SuspendUser(Login login)
        {
            bool isResult = false;
            try
            {
                string spName = "SuspendUser";
                var param = new DynamicParameters();
                param.Add("@UserName", Encrypt_Decrypt.Encrypt(login.UserName));
                param.Add("@UserSeqid", login.UserSeqid);
                param.Add("@ModifiedDatetime", login.ModifiedDatetime);
                param.Add("@ModifiedUser", login.ModifiedUser);
                param.Add("@IsSuspend", login.IsSuspend);
                param.Add("@SuspendReason", login.SuspendReason);
                param.Add("@RevokeReason", login.RevokeReason);
                param.Add("@Action", login.Action);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.InnerException.ToString());
            }

            return isResult;
        }
        public int GetExtraUsersCount(long Licenceid)
        {
            int Result = 0;
            try
            {
                string spName = "GetExtraUsersCount";
                var param = new DynamicParameters();
                param.Add("@Licenceid", Licenceid);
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
        public bool InActiveUser(Login login)
        {
            bool Result = false;
            try
            {
                string spName = "InActiveUser";
                var param = new DynamicParameters();
                param.Add("@UserName", Encrypt_Decrypt.Encrypt(login.UserName));
                param.Add("@UserSeqid", login.UserSeqid);
                param.Add("@ModifiedDatetime", login.ModifiedDatetime);
                param.Add("@ModifiedUser", login.ModifiedUser);
                param.Add("@InActiveReason", login.InActiveReason);
                param.Add("@IsActive", login.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Result = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.InnerException.ToString());
            }

            return Result;
        }
        public bool UpdateIsLoggedIn(long UserSeqid, bool IsLoggedIn)
        {
            bool Result = false;
            try
            {
                string SpName = "UpdateIsLoggedIn";
                var param = new DynamicParameters();
                param.Add("@UserSeqid", UserSeqid);
                param.Add("@IsLoggedIn", IsLoggedIn);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Result = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Result;
        }
        #endregion
    }
}
