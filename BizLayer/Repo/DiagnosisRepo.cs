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
    public class DiagnosisRepo : IDiagnosisRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public DiagnosisRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public async Task<IEnumerable<DiagnosisMaterCls>> GetAllDiagnosis(long HospitalID)
        {
            try
            {
                string spName = "GetAllDiagnosis";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<DiagnosisMaterCls>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public int CreateNewDiagnosis(DiagnosisMaterCls diagnosisMaterCls)
        {

            int retvalue = 0;
            try
            {
                string diagnosis = diagnosisMaterCls.Diagnosis_Name.Trim();
                string spName = "CreateNewDiagnosisMaster";
                var param = new DynamicParameters();
                param.Add("@Diagnosis_Name", diagnosis);
                param.Add("@ICD10", diagnosisMaterCls.ICD10);
                param.Add("@CreatedDatetime", diagnosisMaterCls.CreatedDatetime);
                param.Add("@ModifiedDatetime", diagnosisMaterCls.ModifiedDatetime);
                param.Add("@CreatedUser", diagnosisMaterCls.CreatedUser);
                param.Add("@ModifiedUser", diagnosisMaterCls.ModifiedUser);
                param.Add("@HospitalID", diagnosisMaterCls.HospitalID);
                param.Add("@IsActive", diagnosisMaterCls.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                CreateNewCommonDiagnosis(diagnosisMaterCls);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int CreateNewCommonDiagnosis(DiagnosisMaterCls diagnosisMaterCls)
        {
            int retvalue = 0;
            try
            {
                string diagnosis = diagnosisMaterCls.Diagnosis_Name.Trim();
                string sp = "CheckCommonDiagnosis";
                var parameter = new DynamicParameters();
                parameter.Add("@Diagnosis_Name", diagnosis);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object retValue1 = db.ExecuteScalar(sp, parameter, commandType: CommandType.StoredProcedure);

                    if (retValue1 == null || Convert.ToInt32(retValue1) == 0)
                    {
                        string spName = "CreateNewCommonDiagnosis";
                        var param = new DynamicParameters();
                        param.Add("@Diagnosis_Name", diagnosis);
                        param.Add("@CreatedDatetime", diagnosisMaterCls.CreatedDatetime);
                        param.Add("@ModifiedDatetime", diagnosisMaterCls.ModifiedDatetime);
                        param.Add("@CreatedUser", diagnosisMaterCls.CreatedUser);
                        param.Add("@ModifiedUser", diagnosisMaterCls.ModifiedUser);
                        param.Add("@HospitalID", diagnosisMaterCls.HospitalID);
                        param.Add("@IsActive", diagnosisMaterCls.IsActive);
                        using (IDbConnection db1 = new SqlConnection(_configuration.GetConnectionString("Emr")))
                        {
                            retvalue = db1.Execute(spName, param, commandType: CommandType.StoredProcedure);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int UpdateDiagnosis(DiagnosisMaterCls diagnosisMaterCls)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateDiagnosisMaster";
                var param = new DynamicParameters();
                param.Add("@Diagnosis_Seqid", diagnosisMaterCls.Diagnosis_Seqid);
                param.Add("@Diagnosis_Name", diagnosisMaterCls.Diagnosis_Name);
                param.Add("@ICD10", diagnosisMaterCls.ICD10);
                param.Add("@ModifiedDatetime", diagnosisMaterCls.ModifiedDatetime);
                param.Add("@ModifiedUser", diagnosisMaterCls.ModifiedUser);
                param.Add("@IsActive", diagnosisMaterCls.IsActive);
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
        public List<DiagnosisMaterCls> GetAllDiagnosisMaster(long Hospitalid)
        {
            List<DiagnosisMaterCls> lstResult = new List<DiagnosisMaterCls>();
            try
            {
                string spName = "GetDiagnosisBySerarch";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DiagnosisMaterCls>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<DiagnosisMaterCls>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DiagnosisMaterCls> GetDiagnosisByFilltering(long Hospitalid, string Search)
        {
            List<DiagnosisMaterCls> lstResult = new List<DiagnosisMaterCls>();
            try
            {
                string spName = "GetDiagnosisByFilltering";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@SearchTerm", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DiagnosisMaterCls>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<DiagnosisMaterCls>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool CreateNewDiagnosisMaster(DiagnosisMaterCls diagnosisMaterCls)
        {
            bool isResult = false;
            try
            {
                string diagnosis = diagnosisMaterCls.Diagnosis_Name.Trim();
                string spName = "CreateNewDiagnosis";
                var param = new DynamicParameters();
                param.Add("@Diagnosis_Name", diagnosis);
                param.Add("@CreatedDatetime", diagnosisMaterCls.CreatedDatetime);
                param.Add("@CreatedUser", diagnosisMaterCls.CreatedUser);
                param.Add("@ModifiedDatetime", diagnosisMaterCls.ModifiedDatetime);
                param.Add("@ModifiedUser", diagnosisMaterCls.ModifiedUser);
                param.Add("@HospitalID", diagnosisMaterCls.HospitalID);
                param.Add("@IsActive", true);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        diagnosisMaterCls.Diagnosis_Seqid = Convert.ToInt64(retValue);
                        isResult = diagnosisMaterCls.Diagnosis_Seqid > 0;
                        CreateNewCommonDiagnosis(diagnosisMaterCls);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public long IsPatDiagVisitIDExists(string VisitId)
        {
            long Result = 0;
            try
            {
                string spName = "IsPatDiagVisitIDExists";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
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
        public int UpdatePatDiagHeader(PatientDiagnosisHeader patientDiagnosisHeader)
        {
            int Result = 0;
            try
            {
                string spName = "UpdatePatDiagnosisHeader";
                var param = new DynamicParameters();
                param.Add("@VisitId", patientDiagnosisHeader.VisitId);
                param.Add("@Comments", patientDiagnosisHeader.Comments);
                param.Add("@ModifiedDatetime", patientDiagnosisHeader.ModifieDatetime);
                param.Add("@ModifiedUser", patientDiagnosisHeader.ModifiedUser);
                param.Add("@IsVerified", patientDiagnosisHeader.IsVerified);
                param.Add("@DignosisType", patientDiagnosisHeader.DignosisType);
                param.Add("@TreatmentHdrSeqID", patientDiagnosisHeader.TreatmentHdrSeqID);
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
        public long CreateNewPatDiagHeader(PatientDiagnosisHeader patientDiagnosisHeader)
        {
            long isResult = 0;
            try
            {
                string spName = "CreateNewPatDiagHeader";
                var param = new DynamicParameters();
                param.Add("@PatientId", patientDiagnosisHeader.PatientId);
                param.Add("@VisitId", patientDiagnosisHeader.VisitId);
                param.Add("@HospitalID", patientDiagnosisHeader.HospitalID);
                param.Add("@ClinicID", patientDiagnosisHeader.ClinicID);
                param.Add("@Comments", patientDiagnosisHeader.Comments);
                param.Add("@CreatedDatetime", patientDiagnosisHeader.CreateDatetime);
                param.Add("@CreatedUser", patientDiagnosisHeader.CreatedUser);
                param.Add("@ModifiedDatetime", patientDiagnosisHeader.ModifieDatetime);
                param.Add("@ModifiedUser", patientDiagnosisHeader.ModifiedUser);
                param.Add("@IsActive", true);
                param.Add("@IsVerified", patientDiagnosisHeader.IsVerified);
                param.Add("@DignosisType", patientDiagnosisHeader.DignosisType);
                param.Add("@TreatmentHdrSeqID", patientDiagnosisHeader.TreatmentHdrSeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        patientDiagnosisHeader.Seqid = Convert.ToInt64(retValue);
                        isResult = patientDiagnosisHeader.Seqid;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int DeletePatDiagnosisDtl(long SeqID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatDiagnosisDtl";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqID);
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
        public int CreateNewPatDiagnosisDtl(PatientDiagnosisDetail details)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatDiagnosisDtl";
                var param = new DynamicParameters();
                param.Add("@HeaderSeqid", details.HeaderSeqid);
                param.Add("@DiagnosisId", details.DiagnosisId);
                param.Add("@DiagnosisName", details.DiagnosisName);
                param.Add("@IsActive", details.IsActive);
                param.Add("@Remarks", details.Remarks);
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
        public List<OldDiagnosisView> GetDiagnosisViewByID(long SeqID)
        {
            List<OldDiagnosisView> lstResult = new List<OldDiagnosisView>();
            try
            {
                string spName = "GetLatestPatDiagnosisByID";
                var param = new DynamicParameters();
                param.Add("@HeaderSeqid", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OldDiagnosisView>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<OldDiagnosisView>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public DataSet GetLastDiagnosis(long PatSeqid, string Visitid)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetLastDiagnosis", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Patientid", SqlDbType.BigInt).Value = PatSeqid;
                        cmd.Parameters.Add("@Visitid", SqlDbType.VarChar).Value = Visitid;
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        ds.Tables[0].TableName = "LastDiagDetails";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return ds;
        }
        public long GetDiagnosisHeaderSeqid(long Patseqid)
        {
            long Result = 0;
            try
            {
                string spName = "GetDiagnosisHeaderSeqid";
                var param = new DynamicParameters();
                param.Add("@Patseqid", Patseqid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        long count = Convert.ToInt64(retValue);
                        Result = count;
                    }
                }

                return Result;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return Result;
            }
        }
        public List<PatientDiagnosisHeader> GetDiagnosisByPatid(long PatSeqid)
        {
            List<PatientDiagnosisHeader> lstResult = new List<PatientDiagnosisHeader>();
            try
            {
                string spName = "GetDiagnosisHeaderByPatid";
                var param = new DynamicParameters();
                param.Add("@PatSeqid", PatSeqid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientDiagnosisHeader>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<PatientDiagnosisHeader>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientDiagnosisDetail> GetDiagDetailsByPatid(long PatSeqid)
        {
            List<PatientDiagnosisDetail> lstResult = new List<PatientDiagnosisDetail>();
            try
            {
                string spName = "GetDiagDetailsByPatid";
                var param = new DynamicParameters();
                param.Add("@PatSeqid", PatSeqid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientDiagnosisDetail>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<PatientDiagnosisDetail>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientDiagnosisHeader> GetDiagnosisByVisit(string Visitid)
        {
            List<PatientDiagnosisHeader> lstResult = new List<PatientDiagnosisHeader>();
            try
            {
                string spName = "GetDiagnosisHeaderByVisit";
                var param = new DynamicParameters();
                param.Add("@Visitid", Visitid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientDiagnosisHeader>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<PatientDiagnosisHeader>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientDiagnosisDetail> GetDiagDetailsByVisit(string Visitid)
        {
            List<PatientDiagnosisDetail> lstResult = new List<PatientDiagnosisDetail>();
            try
            {
                string spName = "GetDiagDetailsByVisit";
                var param = new DynamicParameters();
                param.Add("@Visitid", Visitid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientDiagnosisDetail>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<PatientDiagnosisDetail>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DiagnosisMaterCls> GetDiagnosisByName(string DiagnosisName)
        {
            List<DiagnosisMaterCls> lstResult = new List<DiagnosisMaterCls>();
            try
            {
                string spName = "GetDiagnosisByName";
                var param = new DynamicParameters();
                param.Add("@DiagnosisName", DiagnosisName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DiagnosisMaterCls>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<DiagnosisMaterCls>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientDiagnosisDetail> GetDiagDetailsByDigHdrID(long HeaderSeqId)
        {
            List<PatientDiagnosisDetail> lstResult = new List<PatientDiagnosisDetail>();
            try
            {
                string spName = "GetDiagDetailsByDigHdrID";
                var param = new DynamicParameters();
                param.Add("@HeaderSeqID", HeaderSeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientDiagnosisDetail>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<PatientDiagnosisDetail>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TreatmentDiagnostic> GetTreatmentDignostic(long HeaderSeqId)
        {
            List<TreatmentDiagnostic> lstResult = new List<TreatmentDiagnostic>();
            try
            {
                string spName = "GetTreatmentDignostic";
                var param = new DynamicParameters();
                param.Add("@TreatmentHdrSeqID", HeaderSeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TreatmentDiagnostic>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<TreatmentDiagnostic>();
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
