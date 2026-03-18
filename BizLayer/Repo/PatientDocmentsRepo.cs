using BizLayer.Interface;
using BizLayer.Utilities;
using System;
using System.Collections.Generic;
using System.Text;
using BizLayer.Domain;
using Dapper;
using System.Data;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace BizLayer.Repo
{

    public class PatientDocmentsRepo : IPatientDocmentsRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;

        public PatientDocmentsRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public int CreateNewPatientDocment(PatientDocments patientDocments)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatientDocment";
                var param = new DynamicParameters();
                param.Add("@PatientId", patientDocments.PatientId);
                param.Add("@PatientVisitId", patientDocments.PatientVisitId);
                param.Add("@DoctorID", patientDocments.DoctorID);
                //  param.Add("@PatientScanDocments", patientDocments.PatientScanDocments);
                param.Add("@PatientDocmentsPath", patientDocments.PatientDocmentsPath);
                param.Add("@ContentDisposition", patientDocments.ContentDisposition);
                param.Add("@ContentType", patientDocments.ContentType);
                param.Add("@FileName", patientDocments.FileName);
                param.Add("@FileSize", patientDocments.FileSize);
                param.Add("@TagName", patientDocments.TagName);
                param.Add("@DescriptionID", patientDocments.DescriptionID);
                param.Add("@IsActive", patientDocments.IsActive);
                param.Add("@CreateUser", patientDocments.CreateUser);
                param.Add("@ModifiedUser", patientDocments.ModifiedUser);
                param.Add("@CreatedDatetime", patientDocments.CreatedDatetime);
                param.Add("@ModifieDatetime", patientDocments.ModifieDatetime);
                param.Add("@MobileUserSeqID", patientDocments.MobileUserSeqID);
                param.Add("@FamilyMemberSeqID", patientDocments.FamilyMemberSeqID);
                param.Add("@DescriptionName", patientDocments.DescriptionName);
                param.Add("@OrderID", patientDocments.OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object ret = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (ret != null)
                    {
                        patientDocments.SeqId = Convert.ToInt32(ret);
                        Result = 1;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeletePatientBySeqId(long SeqId)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatientBySeqId";
                var param = new DynamicParameters();
                param.Add("@SeqID", SeqId);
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
        public List<PatientDocments> GetPatientDocumentsByPatientID(string PatientID, long DoctorID, long HospitalID)
        {
            List<PatientDocments> lstResult = new List<PatientDocments>();
            try
            {
                string spName = "GetPatientDocumentsByPatientID";
                var parm = new DynamicParameters();
                parm.Add("@PatientId", PatientID);
                parm.Add("@DoctorID", DoctorID);
                parm.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientDocments>(spName, parm, commandType: CommandType.StoredProcedure).AsList<PatientDocments>();
                }
            }
            catch (Exception)
            {
            }
            return lstResult;
        }
        //public List<DocumentList> GetPatientDocuments(string PatientID, long DoctorID)
        //{
        //    List<DocumentList> list = new List<DocumentList>();
        //    try
        //    {
        //        string spName = "GetPatientDocuments";
        //        var parm = new DynamicParameters();
        //        parm.Add("@PatientId", PatientID);
        //        parm.Add("@DoctorID", DoctorID);
        //        list = SqlMapper.Query<DocumentList>(_dBConnection.Connection(), spName, parm, commandType: CommandType.StoredProcedure).AsList<DocumentList>();
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return list;
        //}
        public List<PatientDocments> GetPatientDocumentsBySearch(string Search, string PatientID, long HospitalID)
        {
            List<PatientDocments> lstResult = new List<PatientDocments>();
            try
            {
                string spName = "GetPatientDocumentsBySearch";
                var parm = new DynamicParameters();
                parm.Add("@SearchText", Search);
                parm.Add("@PatientId", PatientID);
                parm.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientDocments>(spName, parm, commandType: CommandType.StoredProcedure).AsList<PatientDocments>();
                }
            }
            catch (Exception)
            {
            }
            return lstResult;
        }
        public List<DocumentDescriptionMaster> GetDescriptionList()
        {
            List<DocumentDescriptionMaster> list = new List<DocumentDescriptionMaster>();
            try
            {
                string spName = "GetAllDescription";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DocumentDescriptionMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<DocumentDescriptionMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public long GetDescriptionIDByName(string Descriptionname)
        {
            long Result = 0;
            try
            {
                string spName = "GetDescriptionIDByName";
                var param = new DynamicParameters();
                param.Add("@Descriptionname", Descriptionname);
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
        public long InsertDocumentMapping(PatientDocments patientDocments)
        {
            long result = 0;
            string SpName;

            try
            {
                SpName = "InsertDocumentMapping";
                var param = new DynamicParameters();
                param.Add("@DocumentSeqID", patientDocments.SeqId);
                param.Add("@PatientID", patientDocments.PatientId);
                param.Add("@DoctorID", patientDocments.DoctorID);
                param.Add("@CreatedDatetime", patientDocments.CreatedDatetime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        long count = Convert.ToInt64(retValue);
                        result = count;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public List<PatientDocments> GetLabPatientDocumentsByPatientID(string PatientID)
        {
            List<PatientDocments> lstResult = new List<PatientDocments>();
            try
            {
                string spName = "GetLabPatientDocumentsByPatientID";
                var parm = new DynamicParameters();
                parm.Add("@PatientId", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientDocments>(spName, parm, commandType: CommandType.StoredProcedure).AsList<PatientDocments>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<RadiologyOrderInfo> GetRaiologyTestByPatientID(string PatientID)
        {
            List<RadiologyOrderInfo> lstResult = new List<RadiologyOrderInfo>();
            try
            {
                string spName = "GetRaiologyTestByPatientID";
                var parm = new DynamicParameters();
                parm.Add("@OrderPatID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<RadiologyOrderInfo>(spName, parm, commandType: CommandType.StoredProcedure).AsList<RadiologyOrderInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientDocments> GetLabPatientDocumentsByOrderID(string PatientID, int OrderID)
        {
            List<PatientDocments> lstResult = new List<PatientDocments>();
            try
            {
                string spName = "GetLabPatientDocumentsByOrderID";
                var parm = new DynamicParameters();
                parm.Add("@PatientId", PatientID);
                parm.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientDocments>(spName, parm, commandType: CommandType.StoredProcedure).AsList<PatientDocments>();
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
