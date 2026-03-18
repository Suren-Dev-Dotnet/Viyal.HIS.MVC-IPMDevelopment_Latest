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
    public class LicenceRepo : ILicenceRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public LicenceRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public string GetHospitalPrefix()
        {
            string Prefix = "";
            try
            {
                string spName = "GetHospitalPrefix";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, null, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Prefix = retValue.ToString();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Prefix;
        }
        public string RandomvalExist(string Rndnumber)
        {
            string Random = "";
            try
            {
                string spName = "CheckRandomvalExist";
                var param = new DynamicParameters();
                param.Add("@Rndnumber", Rndnumber);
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
        public long InsertLicence(LicenceView licenceView)
        {
            long retval = 0;
            try
            {
                string spName = "InsertNewLicence";
                var param = new DynamicParameters();
                param.Add("@HospitalID", licenceView.HospitalID);
                param.Add("@UserTypeID", licenceView.UserTypeID);
                param.Add("@PrimaryUserName", licenceView.PrimaryUserName);
                param.Add("@MobileNo", licenceView.MobileNo);
                param.Add("@EmailID", licenceView.EmailID);
                param.Add("@ClinicsCount", licenceView.ClinicsCount);
                param.Add("@UsersCount", licenceView.UsersCount);
                param.Add("@SearchType", licenceView.SearchType);
                param.Add("@OtherNotes", licenceView.OtherNotes);
                param.Add("@AgentMobileNo", licenceView.AgentMobileNo);
                param.Add("@IsActive", true);
                param.Add("@IsSendEmail", licenceView.IsSendEmail);
                param.Add("@OtherComments", licenceView.OtherComments);
                param.Add("@PreferredTime", licenceView.PreferredTime);
                param.Add("@IsLicenceActivated", licenceView.IsLicenceActivated);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    retval = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retval;
        }
        public List<Config> GetConfigDetails()
        {
            List<Config> lstResult = new List<Config>();
            try
            {
                string spName = "GetLicenceConfigDetails";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Config>(spName, null,
                    commandType: CommandType.StoredProcedure).AsList<Config>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public async Task<IEnumerable<LicenceView>> GetAllLicence()
        {
            try
            {
                string spName = "GetAllLicence";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<LicenceView>(spName, null, commandType: CommandType.StoredProcedure);
                    return list;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public bool UpdateLicence(long Licenceid)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateLicence";
                var param = new DynamicParameters();
                param.Add("@LicenceSeqid", Licenceid);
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
        public long GetLicenceidByUser(string Username)
        {
            long retval = 0;
            try
            {
                string spName = "GetLicenceidByUser";
                var param = new DynamicParameters();
                param.Add("@Username", Username);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    retval = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retval;
        }
        public long GetRoleidByUserType(long Usertypeid)
        {
            long retval = 0;
            try
            {
                string spName = "GetRoleidByUserType";
                var param = new DynamicParameters();
                param.Add("@Usertypeid", Usertypeid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    retval = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retval;
        }
        public List<QuestionMaster> GetQuestions()
        {
            List<QuestionMaster> list = new List<QuestionMaster>();
            try
            {
                string spName = "GetQuestions";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<QuestionMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<QuestionMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<MenuGroupDetail> GetMenuGroupByRoleid(long Roleid)
        {
            List<MenuGroupDetail> list = new List<MenuGroupDetail>();
            try
            {
                string spName = "GetMenuGroupByRoleid";
                var param = new DynamicParameters();
                param.Add("@Roleid", Roleid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<MenuGroupDetail>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<MenuGroupDetail>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<EmailMaster> GetEmailByTitle(string Title)
        {
            List<EmailMaster> list = new List<EmailMaster>();
            try
            {
                string spName = "GetEmailByTitle";
                var param = new DynamicParameters();
                param.Add("@Title", Title);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<EmailMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<EmailMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public bool InsertUserReqLicenceMapping(UserReqLicenceMapping userReqLicenceMapping)
        {
            bool isResult = false;
            try
            {
                string spName = "InsertUserReqLicenceMapping";
                var param = new DynamicParameters();
                param.Add("@UserRequirementID", userReqLicenceMapping.UserRequirementID);
                param.Add("@LicenceID", userReqLicenceMapping.LicenceID);
                param.Add("@IsActive", userReqLicenceMapping.IsActive);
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
        public DataSet GetAllMenus()
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllMenus", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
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
    }
}
