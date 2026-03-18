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
   
    public class MediviewRepo:IMediviewRepo
    {
        private readonly IMDBConnection _mDBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public MediviewRepo(IMDBConnection mDBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _mDBConnection = mDBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public int CreateNewPatReg(MediviewPatientInfo patientInfo)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewPatReg";
                var param = new DynamicParameters();
                param.Add("@PatientID", patientInfo.PatientID);
                param.Add("@PatientIDIssuer", patientInfo.PatientIDIssuer);
                param.Add("@Name", patientInfo.Name);
                param.Add("@Sex", patientInfo.Sex);
                param.Add("@BirthDate", patientInfo.BirthDate);
                param.Add("@MotherName", patientInfo.MotherName);
                param.Add("@OtherPatientID", patientInfo.OtherPatientID);
                param.Add("@IsEmergency", patientInfo.IsEmergency);
                param.Add("@RegisteredDateTime", patientInfo.RegisteredDateTime);
                param.Add("@PatientAddress1", patientInfo.PatientAddress1);
                param.Add("@PatientAddress2", patientInfo.PatientAddress2);
                param.Add("@City", patientInfo.City);
                param.Add("@Country", patientInfo.Country);
                param.Add("@EthnicName", patientInfo.EthnicName);
                param.Add("@PatientPhoneNumber", patientInfo.PatientPhoneNumber);
                param.Add("@PatientComment", patientInfo.PatientComment);
                param.Add("@Custom1", patientInfo.Custom1);
                param.Add("@Custom2", patientInfo.Custom2);
                param.Add("@ZipCode", patientInfo.ZipCode);
                param.Add("@IsActive", patientInfo.IsActive);
                param.Add("@Email", patientInfo.Email);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Mediview")))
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
        public  string getStudyInsatnceUID()
        {
            string studyinstanceuid = "1.2.826.0.1.3680043.2.395" + "";
            DateTime now = DateTime.Now;
            studyinstanceuid += "." + now.Year.ToString() + now.Month.ToString()
                            + now.Day.ToString() + now.Hour.ToString() + now.Minute.ToString()
                            + now.Second.ToString() + now.Millisecond.ToString();
            studyinstanceuid += ".432";
            return studyinstanceuid;
        }
        public  string getStudyID()
        {
            string name = "Study-";
            DateTime now = DateTime.Now;
            name += now.ToString("ddMMyyyy") + "-" + now.ToString("hhmmss");
            return name;
        }
        public int CreateNewStudy(MediViewStudyInfo mediViewStudy)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewStudy";
                var param = new DynamicParameters();
                param.Add("@PatSeqID", mediViewStudy.PatSeqID);
                param.Add("@StudyInstanceUID", getStudyInsatnceUID());
                param.Add("@StudyDescription", mediViewStudy.StudyDescription);
                param.Add("@StudyID", getStudyID());
                param.Add("@StudyDateTime", mediViewStudy.StudyDateTime);
                param.Add("@StudyEndDateTime", mediViewStudy.StudyEndDateTime);
                param.Add("@AccessionNumber", mediViewStudy.AccessionNumber);
                param.Add("@PatientAge", mediViewStudy.PatientAge);
                param.Add("@PatientSize", mediViewStudy.PatientSize);
                param.Add("@PatientWeight", mediViewStudy.PatientWeight);
                param.Add("@ReferringPhysician", mediViewStudy.ReferringPhysician);
                param.Add("@AdmittingDiagnosesDescription", mediViewStudy.AdmittingDiagnosesDescription);
                param.Add("@PatientHistory", mediViewStudy.PatientHistory);
                param.Add("@IsEmergency", mediViewStudy.IsEmergency);
                param.Add("@IsPreRegistered", mediViewStudy.IsPreRegistered);
                param.Add("@IsClosed", mediViewStudy.IsClosed);
                param.Add("@IsLocked", mediViewStudy.IsLocked);
                param.Add("@ProcedureName", mediViewStudy.ProcedureName);
                param.Add("@Custom1", mediViewStudy.Custom1);
                param.Add("@Custom2", mediViewStudy.Custom2);
                param.Add("@IsActive", mediViewStudy.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Mediview")))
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
        public int CreateNewSeries(MediViewSeriesInfo mediViewSeries)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewSeries";
                var param = new DynamicParameters();
                param.Add("@StudySeqID", mediViewSeries.StudySeqID);
                param.Add("@SeriesInstanceUID", getStudyInsatnceUID());
                param.Add("@SeriesNumber", mediViewSeries.SeriesNumber);
                param.Add("@Modality",mediViewSeries.Modality);
                param.Add("@SeriesDateTime", mediViewSeries.SeriesDateTime);
                param.Add("@SeriesDescription", mediViewSeries.SeriesDescription);
                param.Add("@PerformingPhysician", mediViewSeries.PerformingPhysician);
                param.Add("@ProtocolName", mediViewSeries.ProtocolName);
                param.Add("@BodyPartExamined", mediViewSeries.BodyPartExamined);
                param.Add("@PatientPosition", mediViewSeries.PatientPosition);
                param.Add("@OperatorName", mediViewSeries.OperatorName);
                param.Add("@InstrumentName", mediViewSeries.InstrumentName);
                param.Add("@Custom1", mediViewSeries.Custom1);
                param.Add("@Custom2", mediViewSeries.Custom2);
                param.Add("@IsActive", mediViewSeries.IsActive);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Mediview")))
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
        public bool IsPatientExists(string PatientID)
        {
            bool isResult = false;
            try
            {
                string spName = "IsPatientExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Mediview")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt16(retValue);
                        isResult = count > 0;
                    }
                }
                
                return isResult;
            }
            catch (Exception ex)
            {
                return isResult;
                throw;
            }
        }
        public int GetPatinetSeqIDByID(string PatientID)
        {
            int Result = 0;
            try
            {
                string spName = "GetPatinetSeqIDByID";
                var param = new DynamicParameters();
                param.Add("@PatinetID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Mediview")))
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
        public DataTable GetReportsByPatientID(string PatientID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Mediview")))
                {
                    con.Open();
                    string SpName = "GetReportsByPatientID";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@PatientID", PatientID);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception)
            {
            }
            return dtResult;
        }
    }
}
