using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BizLayer.Repo
{

    public class SymptonRepo : ISymptonRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public SymptonRepo(IDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public bool CreateNewSymptom(SymptomsMaster symptoms)
        {
            bool isResult = false;
            try
            {
                string symptom = symptoms.Symptoms.Trim();
                string spName = "CreateNewSymptom";
                var param = new DynamicParameters();
                param.Add("@Symptoms", symptom);
                param.Add("@CreatedUser", symptoms.CreatedUser);
                param.Add("@CreateDatetime", symptoms.CreateDatetime);
                param.Add("@ModifieDatetime", symptoms.ModifieDatetime);
                param.Add("@ModifiedUser", symptoms.ModifiedUser);
                param.Add("@HospitalID", symptoms.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        symptoms.SymSeqID = Convert.ToInt64(retValue);
                        isResult = symptoms.SymSeqID > 0;
                        CreateNewCommonSymptom(symptoms);
                    }
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool CreateNewCommonSymptom(SymptomsMaster symptoms)
        {
            bool isResult = false;
            try
            {
                string symptom = symptoms.Symptoms.Trim();
                string sp = "CheckCommonSymptoms";
                var parameter = new DynamicParameters();
                parameter.Add("@Symptoms", symptom);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue1 = db.ExecuteScalar(sp, parameter, commandType: CommandType.StoredProcedure);
                    if (retValue1 == null || Convert.ToInt32(retValue1) == 0)
                    {
                        string spName = "CreateNewCommonSymptom";
                        var param = new DynamicParameters();
                        param.Add("@Symptoms", symptom);
                        param.Add("@CreatedUser", symptoms.CreatedUser);
                        param.Add("@ModifieDatetime", symptoms.ModifieDatetime);
                        param.Add("@ModifiedUser", symptoms.ModifiedUser);
                        param.Add("@HospitalID", symptoms.HospitalID);
                        object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                        if (retValue != null)
                        {

                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public List<SymptomView> GetAllSymptom(long Hospitalid)
        {
            List<SymptomView> lstResult = new List<SymptomView>();
            try
            {
                string spName = "GetSymptomBySerarch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SymptomView>(spName, param, commandType: CommandType.StoredProcedure).AsList<SymptomView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SymptomView> GetSymptomByFilltering(long Hospitalid, string SearchTerm)
        {
            List<SymptomView> lstResult = new List<SymptomView>();
            try
            {
                string spName = "GetSymptomByFilltering";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@SearchTerm", SearchTerm);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SymptomView>(spName, param, commandType: CommandType.StoredProcedure).AsList<SymptomView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool CreateNewPickListHeader(PickListHeader header)
        {
            bool isResult = false;
            try
            {
                string spName = "CreateNewPickListHeader";
                var param = new DynamicParameters();
                param.Add("@PickListName", header.PickListName);
                param.Add("@CreateUser", header.CreateUser);
                param.Add("@CreateDatetime", header.CreateDatetime);
                param.Add("@ModifieDatetime", header.ModifieDatetime);
                param.Add("@ModifiedUser", header.ModifiedUser);
                param.Add("@HospitalID", header.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        header.SymPSeqID = Convert.ToInt64(retValue);
                        isResult = header.SymPSeqID > 0;
                    }
                }
                
            }
            catch (Exception ex)
            {
            }
            return isResult;
        }
        public int CreateNewPickListDetails(PicklistDeatils deatils)
        {
            string spName = "CreateNewPickListDetails";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@symPickID", deatils.symPickID);
                param.Add("@symptomId", deatils.symptomId);
                param.Add("@CreateUser", deatils.CreateUser);
                param.Add("@CreateDatetime", deatils.CreateDatetime);
                param.Add("@ModifieDatetime", deatils.ModifieDatetime);
                param.Add("@ModifiedUser", deatils.ModifiedUser);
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
        public int IsPicNameExists(string PicName, long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "IsPickHedaerExits";
                var param = new DynamicParameters();
                param.Add("@PickListName", PicName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt16(retValue);
                        Result = count;
                    }
                }
                
                return Result;
            }
            catch (Exception ex)
            {
                return Result;
            }
        }
        public List<PickListView> GetPickListHeaderSearch(string Search, long HospitalId)
        {
            List<PickListView> lstResult = new List<PickListView>();
            try
            {
                string spName = "GetPickListHeaderSearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PickListView>(spName, param, commandType: CommandType.StoredProcedure).AsList<PickListView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SymptomView> GetAllSymptomByDefault(string DefaultValue, long Hospitalid)
        {
            List<SymptomView> lstResult = new List<SymptomView>();
            try
            {
                string spName = "getDeafultSympotmPickList";
                var param = new DynamicParameters();
                param.Add("@DefaultValue", DefaultValue);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SymptomView>(spName, param, commandType: CommandType.StoredProcedure).AsList<SymptomView>();
                }
            }
            catch (Exception)
            {
                throw;
            }
            return lstResult;
        }
        public bool IsSympotomExists(long SymPickId, long symptomId)
        {
            bool isResult = false;
            try
            {
                string spName = "IsSympotomExists";
                var param = new DynamicParameters();
                param.Add("@SymptomId", symptomId);
                param.Add("@SymPicId", SymPickId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int Result = Convert.ToInt16(retValue);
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
        public bool CreateNewPatSymHeader(PatientSympotmHeader sympotmHeader)
        {
            bool isResult = false;
            try
            {
                string spName = "CreateNewPatSymHeader";
                var param = new DynamicParameters();
                param.Add("@PatientId", sympotmHeader.PatientId);
                param.Add("@VisitId", sympotmHeader.VisitId);
                param.Add("@HistoryNotes", sympotmHeader.HistoryNotes);
                param.Add("@PainScale", sympotmHeader.PainScale);
                param.Add("@CreatedUser", sympotmHeader.CreatedUser);
                param.Add("@CreateDatetime", sympotmHeader.CreateDatetime);
                param.Add("@ModifieDatetime", sympotmHeader.ModifieDatetime);
                param.Add("@ModifiedUser", sympotmHeader.ModifiedUser);
                param.Add("@IsVerified", sympotmHeader.IsVerified);
                param.Add("@HospitalID", sympotmHeader.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        sympotmHeader.PshSeqID = Convert.ToInt64(retValue);
                        isResult = sympotmHeader.PshSeqID > 0;
                    }
                }
                
            }
            catch (Exception ex)
            {
            }
            return isResult;
        }
        public int CreateNewPatSymDtl(PatientSympotmDetails details)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatSymDtl";
                var param = new DynamicParameters();
                param.Add("@SymHeaderSeqId", details.SymHeaderSeqId);
                param.Add("@SymptomName", details.SymptomName);
                param.Add("@duration", details.duration);
                param.Add("@SymptomId", details.SymptomId);
                param.Add("@Remarks", details.Remarks);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
            }
            return Result;
        }
        public int DeletePatsymDtl(long SeqID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatsymDtl";
                var param = new DynamicParameters();
                param.Add("@SymHeaderSeqId", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int UpdatePatSymHeader(PatientSympotmHeader sympotmHeader)
        {
            int Result = 0;
            try
            {
                string spName = "UpdatePatSymHeader";
                var param = new DynamicParameters();
                param.Add("@VisitId", sympotmHeader.VisitId);
                param.Add("@HistoryNotes", sympotmHeader.HistoryNotes);
                param.Add("@PainScale", sympotmHeader.PainScale);
                param.Add("@ModifieDatetime", sympotmHeader.ModifieDatetime);
                param.Add("@ModifiedUser", sympotmHeader.ModifiedUser);
                param.Add("@IsVerified", sympotmHeader.IsVerified);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long IsPatSymVisitIDExists(string VisitId,string CurrentDatetime)
        {
            long Result = 0;
            try
            {
                string spName = "IsPatSymVisitIDExists";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                param.Add("@StartDatetime", CurrentDatetime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt64(retValue);
                    }
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<OldSymptomView> GetSymptomViewByID(long SeqID)
        {
            List<OldSymptomView> lstResult = new List<OldSymptomView>();
            try
            {
                string spName = "GetLatestPatSymptomByID";
                var param = new DynamicParameters();
                param.Add("@SymHeader", SeqID);
                using(IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OldSymptomView>(spName, param, commandType: CommandType.StoredProcedure).AsList<OldSymptomView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientSympotmHeader> GetSymptomHeaderByVisit(string PatientId, long HospitalID)
        {
            List<PatientSympotmHeader> lstResult = new List<PatientSympotmHeader>();
            try
            {
                string spName = "GetSymptomHeaderByVist";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientSympotmHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientSympotmHeader>();
                }
            }
            catch (Exception)
            {
            }
            return lstResult;
        }
        public List<PatientSympotmHeader> GetReportSymptomHeaderByVist(string VisitId)
        {
            List<PatientSympotmHeader> lstResult = new List<PatientSympotmHeader>();
            try
            {
                string spName = "GetReportSymptomHeaderByVist";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientSympotmHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientSympotmHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientSympotmDetails> GetSymptomDetailsByVisit(string PatientID)
        {
            List<PatientSympotmDetails> lstResult = new List<PatientSympotmDetails>();
            try
            {
                string spName = "GetSymptomDeatilByVist";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                using(IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientSympotmDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientSympotmDetails>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString());}
            return lstResult;
        }
        public List<PatientSympotmDetails> GetReportSymptomDeatilByVist(string VisitID)
        {
            List<PatientSympotmDetails> lstResult = new List<PatientSympotmDetails>();
            try
            {
                string spName = "GetReportSymptomDeatilByVist";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientSympotmDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientSympotmDetails>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<PatientFunctionalStatusHeader> PatFunStatusHdrByPatID(string PatientID)
        {
            List<PatientFunctionalStatusHeader> lstResult = new List<PatientFunctionalStatusHeader>();
            try
            {
                string spName = "PatFunStatusHdrByPatID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientFunctionalStatusHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientFunctionalStatusHeader>();
                }
            }
            catch (Exception ex) { _errorlog.WriteErrorLog(ex.ToString()); }
            return lstResult;
        }
        public List<PatientFunctionalStatusDetails> PatFunStatusDtlByPatID(string PatientID)
        {
            List<PatientFunctionalStatusDetails> lstResult = new List<PatientFunctionalStatusDetails>();
            try
            {
                string spName = "PatFunStatusDtlByPatID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientFunctionalStatusDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientFunctionalStatusDetails>();
                }
            }
            catch (Exception)
            {
            }
            return lstResult;
        }
        public int DeletePatFunStatusDtl(long SeqID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatFunStatusDtl";
                var param = new DynamicParameters();
                param.Add("@HeaderSeqID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeleteSymPicDetails(long SeqID)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteSymPicDetails";
                var param = new DynamicParameters();
                param.Add("@symPickID", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<OldSymptomView> GetCurrentComplaint(string PatientID)
        {
            List<OldSymptomView> lstResult = new List<OldSymptomView>();
            try
            {
                string spName = "GetCurrentComplaint";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OldSymptomView>(spName, param, commandType: CommandType.StoredProcedure).AsList<OldSymptomView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public DataSet GetComplaintsLastData(string Patientid, string Visitid)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetComplaintsLastData", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Patientid", SqlDbType.VarChar).Value = Patientid;
                        cmd.Parameters.Add("@Visitid", SqlDbType.VarChar).Value = Visitid;
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        ds.Tables[0].TableName = "LastCompliantsDetails";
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
