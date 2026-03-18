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
   
    public class FunctionalStatusRepo:IFunctionalRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public FunctionalStatusRepo(IDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public int CreateNewFunctionalStatus(FunctionalStatusMaster functionalStatus)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewFunctionalStatus";
                var param = new DynamicParameters();
                param.Add("@FunctionalStatus", functionalStatus.FunctionalStatus);
                param.Add("@HospitalID", functionalStatus.HospitalID);
                param.Add("@ModifieDatetime", functionalStatus.ModifieDatetime);
                param.Add("@CreateUser", functionalStatus.CreateUser);
                param.Add("@ModifeUser", functionalStatus.ModifieUser);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt32(retValue);
                        functionalStatus.SeqID = Result;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<FunctionalStatusMaster> GetAllFunctionalStatus(long HospitalId)
        {
            List<FunctionalStatusMaster> lstResult = new List<FunctionalStatusMaster>();
            try
            {
                string spName = "GetAllFunctionalStatus";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<FunctionalStatusMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<FunctionalStatusMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool AddNewFunPicLstHdr(FunPickListHeader pickListHeader)
        {
            bool isResult = false;
            try
            {
                string spName = "AddNewFunPicLstHdr";
                var param = new DynamicParameters();
                param.Add("@PickListName", pickListHeader.PickListName);
                param.Add("@CreateUser", pickListHeader.CreateUser);
                param.Add("@HospitalID", pickListHeader.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        pickListHeader.SeqID = Convert.ToInt64(retValue);
                        isResult = pickListHeader.SeqID > 0;
                    }
                }
               
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int AddNewFuncationlDtl(FunPickListDetails pickListDetails)
        {
            string spName = "AddNewFuncationlDtl";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@HeaderSeqID", pickListDetails.HeaderSeqID);
                param.Add("@FuncationalStatus", pickListDetails.FuncationalStatus);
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
        public int DeleteFunPickLstDtl(long HeaderseqID)
        {
            string spName = "DeleteFunPickLstDtl";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@HeaderID", HeaderseqID);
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
        public List<FunPickListDetails> GetFunctionalStatusByPickListName(string DefaultValue, long Hospitalid)
        {
            List<FunPickListDetails> lstResult = new List<FunPickListDetails>();
            try
            {
                string spName = "GetFunctionalStatusByPickListName";
                var param = new DynamicParameters();
                param.Add("@PickListName", DefaultValue);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<FunPickListDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<FunPickListDetails>();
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
