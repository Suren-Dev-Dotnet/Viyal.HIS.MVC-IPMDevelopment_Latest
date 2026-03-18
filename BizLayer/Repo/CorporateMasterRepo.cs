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
    public class CorporateMasterRepo : ICorporateMasterRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public CorporateMasterRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<CorporateTypeMaster> GetCorporateTypeByHospitalId(long HospitalId)
        {
            List<CorporateTypeMaster> lstResult = new List<CorporateTypeMaster>();
            try
            {
                string spName = "GetCorporateTypeByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateTypeMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<CorporateTypeMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long CreateNewCorporateMaster(CorporateMaster corporateMaster)
        {
            long retValue = 0;
            try
            {
                string spName = "CreateNewCroporateMaster";
                var param = new DynamicParameters();
                param.Add("@CorporateName", corporateMaster.CorporateName);
                param.Add("@CorporateAddress", corporateMaster.CorporateAddress);
                param.Add("@CorporateAddress2", corporateMaster.CorporateAddress2);
                param.Add("@CorporatePinCode", corporateMaster.CorporatePinCode);
                param.Add("@CorporateArea", corporateMaster.CorporateArea);
                param.Add("@CorporateCityId", corporateMaster.CorporateCityId);
                param.Add("@CorporateStateId", corporateMaster.CorporateStateId);
                param.Add("@CorporateCountryId", corporateMaster.CorporateCountryId);
                param.Add("@CorporateEmailId", corporateMaster.CorporateEmailId);
                param.Add("@CorporateMobileNo", corporateMaster.CorporateMobileNo);
                param.Add("@CorporateFax", corporateMaster.CorporateFax);
                param.Add("@CorporatePhone", corporateMaster.CorporatePhone);
                param.Add("@CorporatePanNo", corporateMaster.CorporatePanNo);
                param.Add("@CorporateGST", corporateMaster.CorporateGST);
                param.Add("@CorporateType", corporateMaster.CorporateType);
                param.Add("@IsActive", corporateMaster.IsActive);
                param.Add("@IsBillCredit", corporateMaster.IsBillCredit);
                param.Add("@CreatedBy", corporateMaster.CreatedBy);
                param.Add("@CreatedDatetime", corporateMaster.CreatedDatetime);
                param.Add("@HospitalID", corporateMaster.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        retValue = Convert.ToInt64(result);
                    }

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        public int UpdateCroporateMaster(CorporateMaster corporateMaster)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateCorporateMasterByCorpId";
                var param = new DynamicParameters();
                param.Add("@CorporateId", corporateMaster.CorporateId);
                param.Add("@CorporateName", corporateMaster.CorporateName);
                param.Add("@CorporateAddress", corporateMaster.CorporateAddress);
                param.Add("@CorporateAddress2", corporateMaster.CorporateAddress2);
                param.Add("@CorporatePinCode", corporateMaster.CorporatePinCode);
                param.Add("@CorporateArea", corporateMaster.CorporateArea);
                param.Add("@CorporateCityId", corporateMaster.CorporateCityId);
                param.Add("@CorporateStateId", corporateMaster.CorporateStateId);
                param.Add("@CorporateCountryId", corporateMaster.CorporateCountryId);
                param.Add("@CorporateEmailId", corporateMaster.CorporateEmailId);
                param.Add("@CorporateMobileNo", corporateMaster.CorporateMobileNo);
                param.Add("@CorporateFax", corporateMaster.CorporateFax);
                param.Add("@CorporatePhone", corporateMaster.CorporatePhone);
                param.Add("@CorporatePanNo", corporateMaster.CorporatePanNo);
                param.Add("@CorporateGST", corporateMaster.CorporateGST);
                param.Add("@CorporateType", corporateMaster.CorporateType);
                param.Add("@IsActive", corporateMaster.IsActive);
                param.Add("@IsBillCredit", corporateMaster.IsBillCredit);
                param.Add("@HospitalID", corporateMaster.HospitalID);
                param.Add("@ModifiedBy", corporateMaster.ModifiedBy);
                param.Add("@ModifiedDatetime", corporateMaster.ModifiedDatetime);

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
        public List<CorporateMaster> GetCorporateMasterCorpId(long HospitalId, long CorporateId)
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                string SpName = "GetCorporateMasterCorpId";
                var param = new DynamicParameters();
                param.Add("@CorporateId", CorporateId);
                param.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<OrderHeader> GetReferralDueBillByHospitalId(long HospitalId)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string SpName = "GetReferralDueBillByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<OrderHeader> GetReferralDueByDate(long CorporateId, string FDate, string TDate, long Hospitalid)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string SpName = "GetReferralDueBillByDate";
                var param = new DynamicParameters();
                param.Add("@CorporateId", CorporateId);
                param.Add("@Fromdate", FDate);
                param.Add("@ToDate", TDate);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CorporateMaster> GetReferralDueBySearch(string Search, string FDate, string TDate, long Hospitalid)
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                string SpName = "GetReferralDueBillBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@Fromdate", FDate);
                param.Add("@ToDate", TDate);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CorporateMaster> GetReferralClaimSearch(string Search, long Hospitalid)
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                string SpName = "GetReferralClaimSearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }

        #region Habib
        public List<CorporateMaster> GetAllCorporateMaster(long HospitalId)
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                string SpName = "GetAllCorporateMaster";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }

        public List<CorporateMaster> GetCorporateDetailsByID(long ReferredByID)
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                string SpName = "GetCorporateDetailsByID";
                var param = new DynamicParameters();
                param.Add("@ReferredByID", ReferredByID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CorporateMaster>();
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
