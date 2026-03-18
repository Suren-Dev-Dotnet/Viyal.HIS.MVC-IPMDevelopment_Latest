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
    public class ClinicRepo : IClinicRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;

        public ClinicRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<HospitalMaster> GetHospitalList()
        {
            List<HospitalMaster> list = new List<HospitalMaster>();
            try
            {
                string spName = "getAllHospitalMaster";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<HospitalMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<TimezoneMaster> GetAlltimezone1()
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
        public bool InsertNewClinic(ClinicMaster clinicMaster)
        {
            bool isResult = false;
            try
            {
                string spName = "InsertNewClinic";
                var param = new DynamicParameters();
                param.Add("@HospitalID", clinicMaster.HospitalID);
                param.Add("@ClinicIdentifier", clinicMaster.ClinicIdentifier);
                param.Add("@ClinicName", clinicMaster.ClinicName);
                param.Add("@ClinicMobileNo", clinicMaster.ClinicMobileNo);
                param.Add("@ClinicLandlineNo", clinicMaster.ClinicLandlineNo);
                param.Add("@ClinicLandlineNo1", clinicMaster.ClinicLandlineNo1);
                param.Add("@ClinicAddress", clinicMaster.ClinicAddress);
                param.Add("@ClinicAddress1", clinicMaster.ClinicAddress1);
                param.Add("@ClinicAddress2", clinicMaster.ClinicAddress2);
                param.Add("@Bankname", clinicMaster.Bankname); 
                param.Add("@AccountName", clinicMaster.AccountName); 
                param.Add("@AccountNumber", clinicMaster.AccountNumber); 
                param.Add("@IFSC", clinicMaster.IFSC); 
                param.Add("@Swift", clinicMaster.Swift); 
                param.Add("@UPI", clinicMaster.UPI); 
                param.Add("@PanNumber", clinicMaster.PanNumber); 
                param.Add("@GraceTime", clinicMaster.ClinicGraceTime); 
                param.Add("@TimezoneSeqID", clinicMaster.TimezoneSeqID); 
                param.Add("@Hospitalwebsite1", clinicMaster.HospitalWebsite1); 
                param.Add("@StateSeqID", clinicMaster.StateSeqID);
                param.Add("@clientName", clinicMaster.ClientName);
                param.Add("@City", clinicMaster.City);
                param.Add("@Country", clinicMaster.Country);
                param.Add("@Pin", clinicMaster.Pin);
                if (clinicMaster.CliniclLogo != null)
                    param.Add("@CliniclLogo", clinicMaster.CliniclLogo);
                if (clinicMaster.OtherLogo != null)
                    param.Add("@OtherLogo", clinicMaster.OtherLogo);
                if (clinicMaster.CliniclSeal != null) 
                    param.Add("@CliniclSeal", clinicMaster.CliniclSeal);
                param.Add("@CreatedDatetime", clinicMaster.CreatedDatetime);
                param.Add("@ModifiedDatetime", clinicMaster.ModifiedDatetime);
                param.Add("@CreatedUser", clinicMaster.CreatedUser);
                param.Add("@ModifiedUser", clinicMaster.ModifiedUser);
                param.Add("@IsActive", clinicMaster.Isactive);
                param.Add("@ICMR", clinicMaster.Icmr);
                param.Add("@ClinicEmailAddress", clinicMaster.EmailAddress);
                param.Add("@ClinicEmailPassword", clinicMaster.EmailPassword);
                param.Add("@Prefix", clinicMaster.Prefix);
                param.Add("@OPPrefix", clinicMaster.OPPrefix);
                param.Add("@IPPrefix", clinicMaster.IPPrefix);
                //param.Add("@eVitalRxAPIKey", clinicMaster.EVitalRxAPIKey);
                param.Add("@eVitalRxAPIKey", clinicMaster.EVitalRxAPIKey);
                param.Add("@IsBedCalc", clinicMaster.IsBedCalc);
                param.Add("@IsAmenity", clinicMaster.IsAmenity);
                param.Add("@PrimaryEmailAddress", clinicMaster.PrimaryEmailAddress);
                param.Add("@SecondaryEmailAddress",clinicMaster.SecondaryEmailAddress);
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
        public long InsertNewClinic_FromLicence(ClinicMaster clinicMaster)
        {
            long value = 0;
            try
            {
                string spName = "InsertNewClinicFromLicence";
                var param = new DynamicParameters();
                param.Add("@HospitalID", clinicMaster.HospitalID);
                param.Add("@ClinicIdentifier", clinicMaster.ClinicIdentifier);
                param.Add("@ClinicName", clinicMaster.ClinicName);
                param.Add("@ClinicMobileNo", clinicMaster.ClinicMobileNo);
                param.Add("@ClinicLandlineNo", clinicMaster.ClinicLandlineNo);
                param.Add("@ClinicLandlineNo1", clinicMaster.ClinicLandlineNo1);
                param.Add("@ClinicAddress", clinicMaster.ClinicAddress);
                param.Add("@ClinicAddress1", clinicMaster.ClinicAddress1);
                param.Add("@ClinicAddress2", clinicMaster.ClinicAddress2);
                param.Add("@City", clinicMaster.City);
                param.Add("@Country", clinicMaster.Country);
                param.Add("@Pin", clinicMaster.Pin);
                if (clinicMaster.CliniclLogo != null)
                    param.Add("@CliniclLogo", clinicMaster.CliniclLogo);
                if (clinicMaster.OtherLogo != null)
                    param.Add("@OtherLogo", clinicMaster.OtherLogo);
                param.Add("@CreatedDatetime", clinicMaster.CreatedDatetime);
                param.Add("@ModifiedDatetime", clinicMaster.ModifiedDatetime);
                param.Add("@CreatedUser", clinicMaster.CreatedUser);
                param.Add("@ModifiedUser", clinicMaster.ModifiedUser);
                param.Add("@IsActive", clinicMaster.Isactive);
                param.Add("@TeleConsultation", clinicMaster.TeleConsultation);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        value = Convert.ToInt64(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return value;
        }
        public async Task<IEnumerable<ClinicMaster>> GetAllClinic(string Hospitalid)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@HospitalID", Convert.ToInt64(Hospitalid));
                string spName = "GetAllClinics";

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<ClinicMaster>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public bool UpdateClinic(ClinicMaster clinicMaster)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateClinic";
                var param = new DynamicParameters();
                param.Add("@HospitalID", clinicMaster.HospitalID);
                param.Add("@ClinicID", clinicMaster.ClinicID);
                param.Add("@ClinicIdentifier", clinicMaster.ClinicIdentifier);
                param.Add("@ClinicName", clinicMaster.ClinicName);
                param.Add("@ClinicMobileNo", clinicMaster.ClinicMobileNo);
                param.Add("@ClinicLandlineNo", clinicMaster.ClinicLandlineNo);
                param.Add("@ClinicLandlineNo1", clinicMaster.ClinicLandlineNo1);
                param.Add("@ClinicAddress", clinicMaster.ClinicAddress);
                param.Add("@ClinicAddress1", clinicMaster.ClinicAddress1);
                param.Add("@ClinicAddress2", clinicMaster.ClinicAddress2);
                param.Add("@Bankname", clinicMaster.Bankname); 
                param.Add("@AccountName", clinicMaster.AccountName); 
                param.Add("@AccountNumber", clinicMaster.AccountNumber); 
                param.Add("@IFSC", clinicMaster.IFSC); 
                param.Add("@Swift", clinicMaster.Swift); 
                param.Add("@UPI", clinicMaster.UPI); 
                param.Add("@PanNumber", clinicMaster.PanNumber);
                param.Add("@GraceTime", clinicMaster.ClinicGraceTime); 
                param.Add("@TimezoneSeqID", clinicMaster.TimezoneSeqID); 
                param.Add("@Hospitalwebsite1", clinicMaster.HospitalWebsite1); 
                param.Add("@StateSeqID", clinicMaster.StateSeqID);
                param.Add("@clientName", clinicMaster.ClientName);
                param.Add("@NoOfBeds", clinicMaster.NoOfBeds);
                param.Add("@City", clinicMaster.City);
                param.Add("@Country", clinicMaster.Country);
                param.Add("@Pin", clinicMaster.Pin);
                if (clinicMaster.CliniclLogo != null)
                    param.Add("@CliniclLogo", clinicMaster.CliniclLogo);
                if (clinicMaster.OtherLogo != null)
                    param.Add("@OtherLogo", clinicMaster.OtherLogo);
                if (clinicMaster.CliniclSeal != null) 
                    param.Add("@CliniclSeal", clinicMaster.CliniclSeal);
                param.Add("@ModifiedDatetime", clinicMaster.ModifiedDatetime);
                param.Add("@ModifiedUser", clinicMaster.ModifiedUser);
                param.Add("@IsActive", clinicMaster.Isactive);
                param.Add("@ICMR", clinicMaster.Icmr);
                param.Add("@ClinicEmailAddress", clinicMaster.EmailAddress);
                param.Add("@ClinicEmailPassword", clinicMaster.EmailPassword);
                param.Add("@EVitalRxAPIKey", clinicMaster.EVitalRxAPIKey);
                param.Add("@IsBedCalc", clinicMaster.IsBedCalc);
                param.Add("@IsAmenity", clinicMaster.IsAmenity);
                param.Add("@PrimaryEmailAddress", clinicMaster.PrimaryEmailAddress);
                param.Add("@SecondaryEmailAddress", clinicMaster.SecondaryEmailAddress);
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
        public long UpdateReferenceNumber(long HospitalID, long ClinicID)
        {
            long Result = 0;
            string spName = "UpdateReferenceNumber";
            var param = new DynamicParameters();
            param.Add("@HospitalID", HospitalID);
            param.Add("@ClinicID", ClinicID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public int GetClinicCount(long Licenceid)
        {
            int Result = 0;
            try
            {
                string spName = "GetClinicCount";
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
        public int GetClinicCountByHospital(long Hospitalid)
        {
            int Result = 0;
            try
            {
                string spName = "GetClinicCountByHospital";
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
        public List<ClinicMaster> GetClinicDetails(long Hospitalid, long Clinicid)
        {
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            try
            {
                string spName = "GetClinicDetails";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@Clinicid", Clinicid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ClinicMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<ClinicMaster>();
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
