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
using System.Linq.Expressions;
using System.Linq;

namespace BizLayer.Repo
{
    public class HospitalRepo : IHospitalRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public HospitalRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public bool InsertNewHospital(HospitalMaster hospitalMaster)
        {
            bool isResult = false;
            try
            {
                string spName = "InsertNewHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalName", hospitalMaster.HospitalName);
                param.Add("@HospitalMobileNo", hospitalMaster.HospitalMobileNo);
                param.Add("@HospitalLandlineNo", hospitalMaster.HospitalLandlineNo);
                param.Add("@HospitalLandlineNo1", hospitalMaster.HospitalLandlineNo1);
                param.Add("@HospitalAddress", hospitalMaster.HospitalAddress);
                param.Add("@HospitalAddress1", hospitalMaster.HospitalAddress1);
                param.Add("@HospitalAddress2", hospitalMaster.HospitalAddress2);
                param.Add("@City", hospitalMaster.City);
                param.Add("@Country", hospitalMaster.Country);
                param.Add("@Pin", hospitalMaster.Pin);
                if (hospitalMaster.HospitalLogo != null)
                    param.Add("@HospitalLogo", hospitalMaster.HospitalLogo);
                if (hospitalMaster.HospitalOtherLogo != null)
                    param.Add("@OtherLogo", hospitalMaster.HospitalOtherLogo);
                param.Add("@ModifiedDatetime", hospitalMaster.ModifiedDatetime);
                param.Add("@CreatedUser", hospitalMaster.CreatedUser);
                param.Add("@ModifiedUser", hospitalMaster.ModifiedUser);
                param.Add("@IsActive", hospitalMaster.Isactive);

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
        public long InsertHospital(HospitalMaster hospitalMaster)
        {
            long retval = 0;
            try
            {
                string spName = "InsertNewHospital";
                var param = new DynamicParameters();
                param.Add("@Hospital_Uniqueno", hospitalMaster.Hospital_Uniqueno);
                param.Add("@HospitalName", hospitalMaster.HospitalName);
                param.Add("@HospitalMobileNo", hospitalMaster.HospitalMobileNo);
                param.Add("@HospitalLandlineNo", hospitalMaster.HospitalLandlineNo);
                param.Add("@HospitalLandlineNo1", hospitalMaster.HospitalLandlineNo1);
                param.Add("@HospitalAddress", hospitalMaster.HospitalAddress);
                param.Add("@HospitalAddress1", hospitalMaster.HospitalAddress1);
                param.Add("@HospitalAddress2", hospitalMaster.HospitalAddress2);
                param.Add("@City", hospitalMaster.City);
                param.Add("@Country", hospitalMaster.Country);
                param.Add("@Pin", hospitalMaster.Pin);
                param.Add("@Prefix", hospitalMaster.Prefix);
                if (hospitalMaster.HospitalLogo != null)
                    param.Add("@HospitalLogo", hospitalMaster.HospitalLogo);
                if (hospitalMaster.HospitalOtherLogo != null)
                    param.Add("@OtherLogo", hospitalMaster.HospitalOtherLogo);
                param.Add("@CreatedDatetime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                param.Add("@ModifiedDatetime", hospitalMaster.ModifiedDatetime);
                param.Add("@CreatedUser", hospitalMaster.CreatedUser);
                param.Add("@ModifiedUser", hospitalMaster.ModifiedUser);
                param.Add("@IsActive", hospitalMaster.Isactive);
                param.Add("@HospitalLogoUrl", hospitalMaster.HospitalLogoUrl);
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
        public bool UpdateHospital(HospitalMaster hospitalMaster)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", hospitalMaster.HospitalID);
                param.Add("@HospitalMobileNo", hospitalMaster.HospitalMobileNo);
                param.Add("@HospitalLandlineNo", hospitalMaster.HospitalLandlineNo);
                param.Add("@HospitalLandlineNo1", hospitalMaster.HospitalLandlineNo1);
                param.Add("@HospitalAddress", hospitalMaster.HospitalAddress);
                param.Add("@HospitalAddress1", hospitalMaster.HospitalAddress1);
                param.Add("@HospitalAddress2", hospitalMaster.HospitalAddress2);
                param.Add("@City", hospitalMaster.City);
                param.Add("@Country", hospitalMaster.Country);
                param.Add("@Bankname", hospitalMaster.Bankname);
                param.Add("@AccountName", hospitalMaster.AccountName);
                param.Add("@AccountNumber", hospitalMaster.AccountNumber);
                param.Add("@IFSC", hospitalMaster.IFSC);
                param.Add("@Swift", hospitalMaster.Swift);
                param.Add("@UPI", hospitalMaster.UPI);
                param.Add("@HospitalPanNo", hospitalMaster.HospitalPanNo);
                param.Add("@StateSeqID", hospitalMaster.StateSeqID);
                param.Add("@Pin", hospitalMaster.Pin);
                param.Add("@Prefix", hospitalMaster.Prefix);
                param.Add("@TimezoneSeqID", hospitalMaster.TimezoneSeqID);
                if (hospitalMaster.HospitalLogo != null)
                    param.Add("@HospitalLogo", hospitalMaster.HospitalLogo);
                if (hospitalMaster.HospitalOtherLogo != null)
                    param.Add("@OtherLogo", hospitalMaster.HospitalOtherLogo);
                param.Add("@CreatedDatetime", hospitalMaster.CreatedDatetime);
                param.Add("@ModifiedDatetime", hospitalMaster.ModifiedDatetime);
                param.Add("@CreatedUser", hospitalMaster.CreatedUser);
                param.Add("@ModifiedUser", hospitalMaster.ModifiedUser);
                param.Add("@IsActive", hospitalMaster.Isactive);
                param.Add("@HospitalLogoUrl", hospitalMaster.HospitalLogoUrl);
                param.Add("@HospitalEmail", hospitalMaster.HospitalEmail);
                param.Add("@HospitalWebsite", hospitalMaster.HospitalWebsite);
                param.Add("@NoOfBeds", hospitalMaster.NoOfBeds);
                param.Add("@GraceTime", hospitalMaster.GraceTime);
                param.Add("@OPOrderPrefix", hospitalMaster.OPOrderPrefix);
                param.Add("@IPOrderPrefix", hospitalMaster.IPOrderPrefix);
                param.Add("@DueVoucherPrefix", hospitalMaster.DueVoucherPrefix);
                param.Add("@RefundVoucherPrefix", hospitalMaster.RefundVoucherPrefix);
                param.Add("@IPFinalBillPrefix", hospitalMaster.IPFinalBillPrefix);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }


                if (hospitalMaster.HospitalSeal != null)
                {
                    param = new DynamicParameters();
                    spName = "UpdateHospitalSeal";
                    param.Add("@HospitalSeal", hospitalMaster.HospitalSeal);
                    param.Add("@HospitalID", hospitalMaster.HospitalID);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                        if (retValue != null)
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
        public async Task<IEnumerable<HospitalMaster>> GetAllHospital(string Hospitalid)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@HospitalID", Convert.ToInt64(Hospitalid));
                string spName = "GetAllHospital";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<HospitalMaster>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public List<HospitalMaster> GetHospitalDetails(long Hospitalid)
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                string spName = "GetHospitalDetails";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HospitalMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<ClinicInfo> GetGroupingClincbyClinicID(long Hospitalid) // 350
        {
            List<ClinicInfo> lstResult = new List<ClinicInfo>();
            try
            {
                string spName = "GetGroupingClincbyClinicID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ClinicInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ClinicInfo>();
                    
                }
               
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;


        }

        public List<ClinicInfo> GetBillingClinicByClinicID(long GrouperId, long Hospitalid) // 350
        {
            List<ClinicInfo> lstResult = new List<ClinicInfo>();
            try
            {
                string spName = "GetBillingClinicByClinicID";
                var param = new DynamicParameters();
                param.Add("@GrouperID", GrouperId);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ClinicInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ClinicInfo>();

                }

            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;


        }

        public long InsertGrouperClinic(Grouperclinic grouperclinic)
        {
            long retval = 0;
            try
            {
                string spName = "InsertGrouperClinic";
                var param = new DynamicParameters();
                param.Add("@GrouperID", grouperclinic.GrouperID);
                param.Add("@BillingClinicID", grouperclinic.BillingClinicID);
                param.Add("@IsActive", grouperclinic.IsActive);
                param.Add("@HospitalID", grouperclinic.HospitalID);
                param.Add("@CreatedDateTime", grouperclinic.CreateDateTime);
                param.Add("@CreatedBy", grouperclinic.CreatedBy);
                param.Add("@ModifiedDateTime", grouperclinic.ModifiedDateTime);
                param.Add("@ModifiedBy", grouperclinic.ModifiedBy);
                
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retval = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retval;
        }

        //public long DeleteGrouperclinic(int GrouperID)
        //{
        //    int Result = 0;
        //    try
        //    {
        //        string spName = "DeleteGrouperclinic";
        //        var param = new DynamicParameters();
        //        param.Add("@GrouperID", GrouperID);

        //        using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
        //        {
        //            Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
        //        }
        //    }
        //    catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
        //    return Result;
        //}


        public long DeleteGrouperclinic(int GrouperID)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteGrouperclinic";
                var param = new DynamicParameters();
                param.Add("@GrouperID", GrouperID);

                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }



        public List<HospitalMaster> GetClinicList(long Hospitalid, long ClinicID)
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                string spName = "GetClinicList";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HospitalMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        public List<HospitalMaster> GetHospitalDetails(long Hospitalid,string PatientID)
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                string spName = "GetHospitalDetailsOrderPrint";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@PatientID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HospitalMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long GetHospIDByUniqueno(string Hospitaluniqueno)
        {
            long retval = 0;
            try
            {
                string spName = "GetHospIDByUniqueno";
                var param = new DynamicParameters();
                param.Add("@Hospital_Uniqueno", Hospitaluniqueno);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName,param, commandType: CommandType.StoredProcedure);
                    retval = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retval;
        }
        public long GetCityStatePin(long Hospitalid)
        {
            long retval = 0;
            try
            {
                string spName = "GetCityStatePin";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName,param, commandType: CommandType.StoredProcedure);
                    retval = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retval;
        }
        public bool UpdateCityStatePin(long StateCode, long Hospitalid)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateCityStatePin";
                var param = new DynamicParameters();
                param.Add("@StateCode", StateCode);
                param.Add("@HospitalID", Hospitalid);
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
        public bool UpdateCityCountryPin(long CountryCode, long Hospitalid)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateCityCountryPin";
                var param = new DynamicParameters();
                param.Add("@CountryCode", CountryCode);
                param.Add("@HospitalID", Hospitalid);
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
        public List<HospitalMaster> GetPins(long Hospitalid)
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                string spName = "GetCityPins";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HospitalMaster>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool UpdateStateCountryPin(long CountryCode, long Hospitalid)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateStateCountryPin";
                var param = new DynamicParameters();
                param.Add("@CountryCode", CountryCode);
                param.Add("@HospitalID", Hospitalid);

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
        public List<HospitalMaster> GetStatePins(long Hospitalid)
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                string spName = "GetStatePins";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HospitalMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<HospitalMaster> GetCityChangeDetails(long Cityid)
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                string spName = "GetCityChangeDetails";
                var param = new DynamicParameters();
                param.Add("@Cityid", Cityid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HospitalMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<HospitalMaster> GetStateChangeDetails(long StateId)
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                string spName = "GetStateChangeDetails";
                var param = new DynamicParameters();
                param.Add("@StateId", StateId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HospitalMaster>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<HospitalMaster> GetCountryChangeDetails(long CountryId)
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                string spName = "GetCountryChangeDetails";
                var param = new DynamicParameters();
                param.Add("@CountryId", CountryId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HospitalMaster>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool UpdateClinicPin(long ClinicCode, long Hospitalid)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateClinicPin";
                var param = new DynamicParameters();
                param.Add("@ClinicCode", ClinicCode);
                param.Add("@HospitalID", Hospitalid);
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
        public List<HospitalMaster> GetClinicPins(long Hospitalid)
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                string spName = "GetClinicPins";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HospitalMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TimezoneMaster> GetAlltimezone()
        {
            List<TimezoneMaster> lstResult = new List<TimezoneMaster>();
            try
            {
                string spName = "GetAlltimezone";
                var param = new DynamicParameters();
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TimezoneMaster>(spName, null,
                    commandType: CommandType.StoredProcedure).AsList<TimezoneMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<HospitalMaster> GetHospitalImagebytes(long HospitalID)
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                string spName = "GetHospitalImagebytes";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HospitalMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #region Habib
        public int GetMaxProfileId(long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "GetMaxProfileId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt32(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;

        }
        public int UpdateMaxProfileId(int ProfileId, long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateMaxProfileId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ProfileId", ProfileId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt32(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;

        }
        public int GetMaxPackageId(long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "GetMaxPackageId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt32(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int UpdateMaxPackageId(int PackageId, long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateMaxPackageId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@PackageId", PackageId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt32(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;

        }
        public HospitalMaster GetMaxIDByHospital(long HospitalID)
        {
            HospitalMaster result = new HospitalMaster();

            try
            {
                string spName = "GetMaxOPOrderIDByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.QueryFirstOrDefault<HospitalMaster>(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public HospitalMaster GetMaxOPOrderIDByTimeStamp(byte[] LastTimeStamp, long HospitalID)
        {
            HospitalMaster result = new HospitalMaster();

            try
            {
                string spName = "GetMaxOPOrderIDByTimeStamp";
                var param = new DynamicParameters();
                param.Add("@LastTimeStamp", LastTimeStamp);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.QueryFirstOrDefault<HospitalMaster>(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public long UpdateMaxOrderIDByHospital(long OrderID, long HospitalID, string Type)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateMaxOPOrderID";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Type", Type);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt64(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<HospitalMaster> CheckPrefixExists(string Prefix, string Type, long HospitalID)
        {
            List<HospitalMaster> lstresult = new List<HospitalMaster>();
            try
            {
                string SpName = "CheckPrefixExists";
                var param = new DynamicParameters();
                param.Add("@Prefix", Prefix);
                param.Add("@Type", Type);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<HospitalMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public List<HospitalMaster> GetClinicByClinicID(long ClinicID)
        {
            List<HospitalMaster> lstresult = new List<HospitalMaster>();
            try
            {
                string SpName = "GetClinicByClinicID";
                var param = new DynamicParameters();
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<HospitalMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public List<ClinicInfo> GetClinicDetailsByHospitalID(int Hospitalid) 
        {
            List<ClinicInfo> lstResult = new List<ClinicInfo>();
            try
            {
                string spName = "GetClinicDetailsByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ClinicInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ClinicInfo>();

                }

            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;


        }
        public List<ClinicInfoQueue> GetClinicDetailsForQueue()
        {
            List<ClinicInfoQueue> lstResult = new List<ClinicInfoQueue>();
            try
            {
                string spName = "GetClinicDetailsForQueue";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ClinicInfoQueue>(spName, commandType: CommandType.StoredProcedure).AsList<ClinicInfoQueue>();
                }

            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;


        }
        #endregion
    }
}
