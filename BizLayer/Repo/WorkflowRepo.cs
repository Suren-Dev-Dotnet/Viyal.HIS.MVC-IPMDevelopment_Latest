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
using System.Globalization;
using System.Xml.Linq;
using System.Linq;

namespace BizLayer.Repo
{
    public class WorkflowRepo : IWorkflowRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public WorkflowRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<WorkFlowInfo> GetAllOrderOnWorkflow(long HospitalID,long ClinicID)
        {
            List<WorkFlowInfo> lstResult = new List<WorkFlowInfo>();
            try
            {
                string fromdate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                string todate = DateTime.Now.ToString("yyyy-MM-dd 23:59:59");
                string spName = "GetAllOrderOnWorkflow";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@FromDate", fromdate);
                param.Add("@ToDate", todate);
                param.Add("@ClincID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<WorkFlowInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<WorkFlowInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<WorkFlowInfo> GetAllRadiologyOrderOnWorkflow(long HospitalID, long ClinicID) // add clinicId ticket no 225
        {
            List<WorkFlowInfo> lstResult = new List<WorkFlowInfo>();
            try
            {
                string fromdate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                string todate = DateTime.Now.ToString("yyyy-MM-dd 23:59:59");
                string spName = "GetAllRadiologyOrderOnWorkflow";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@FromDate", fromdate);
                param.Add("@ToDate", todate);
                param.Add("@ClinicID", ClinicID); // add clinicId ticket no 225
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<WorkFlowInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<WorkFlowInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<WorkFlowInfo> GetAllOrderOnWorkflowByType(long HospitalID, string Type, string fromdate, string todate, long ClinicID)
        {
            List<WorkFlowInfo> lstResult = new List<WorkFlowInfo>();
            try
            {
                string spName = "GetAllOrderOnWorkflowByType";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@FromDate", fromdate);
                param.Add("@ToDate", todate);
                param.Add("@Type", Type);
                param.Add("@ClincID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<WorkFlowInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<WorkFlowInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestView> GetTestDeatailsByOrderID_Unauth(long OrderID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestDeatailsByOrderID_Unauth";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<TestView> GetTestDeatailsByOrderID(long OrderID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestDeatailsByOrderID";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestView> GetRadiologyTestDeatailsByOrderID(long OrderID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetRadiologyTestDeatailsByOrderID";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestView> GetRadiologyQueueTestDeatailsByOrderID(long OrderID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetRadiologyQueueTestDeatailsByOrderID";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<ResultEntryInfo> GetTestByProfileID(int ProfileID, long HospitalID)
        {
            List<ResultEntryInfo> lstResult = new List<ResultEntryInfo>();
            try
            {
                string spName = "GetTestByProfileID";
                var param = new DynamicParameters();
                param.Add("@LIS_ProfileID", ProfileID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ResultEntryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ResultEntryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ReferenceValueMappings> GetRefRangeByTestId(long Testid, string Gender, string Method)
        {
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                string spName = "GetRefRangeByTestId";
                var param = new DynamicParameters();
                param.Add("@LIS_TESTID", Testid);
                param.Add("@LIS_GENDER", Gender);
                param.Add("@Method", Method);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ReferenceValueMappings>(spName, param, commandType: CommandType.StoredProcedure).AsList<ReferenceValueMappings>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PickList> GetPickListDetailsByTestId(long HospitalId, long Testid)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                string spName = "GetPickListDetailsByTestId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@LIS_PICKLIST_TESTID", Testid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PickList>(spName, param, commandType: CommandType.StoredProcedure).AsList<PickList>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long SaveResultEntry(ResultValues resultValues)
        {
            long Result = 0;
            try
            {
                string spName = "SaveResultEntry";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", resultValues.LIS_ORDERID);
                param.Add("@LIS_TESTID", resultValues.LIS_TESTID);
                param.Add("@LIS_PROFILEID", resultValues.LIS_PROFILEID);
                param.Add("@LIS_PACKAGEID", resultValues.LIS_PACKAGEID);
                param.Add("@LIS_RESULT_PARAGRAPH", resultValues.LIS_RESULT_PARAGRAPH);
                param.Add("@LIS_RESULT", resultValues.LIS_RESULT);
                param.Add("@LIS_REMARKS", resultValues.LIS_REMARKS);
                param.Add("@LIS_MACHINEVALUE", resultValues.LIS_MACHINEVALUE);
                param.Add("@LIS_MACHINEVALUE1", resultValues.LIS_MACHINEVALUE1);
                param.Add("@LIS_MACHINEVALUE2", resultValues.LIS_MACHINEVALUE2);
                param.Add("@LMM_ID", resultValues.LMM_ID);
                param.Add("@LIS_MAXVALUE", resultValues.LIS_MAXVALUE);
                param.Add("@LIS_MINVALUE", resultValues.LIS_MINVALUE);
                param.Add("@LIR_AGEVALUE", resultValues.LIR_AGEVALUE);
                param.Add("@LIS_AGE", resultValues.LIS_AGE);
                param.Add("@LIS_AGETYPE", resultValues.LIS_AGETYPE);
                param.Add("@LIS_GENDER", resultValues.LIS_GENDER);
                param.Add("@LIS_UNITS", resultValues.LIS_UNITS);
                param.Add("@LIS_REFRANGE", resultValues.LIS_REFRANGE);
                param.Add("@LIS_CREATEBY", resultValues.LIS_CREATEBY);
                param.Add("@CREATEDDTTM", resultValues.CREATEDDTTM);
                param.Add("@LIS_MODIFYBY", resultValues.LIS_MODIFYBY);
                param.Add("@MODIFYDTTM", resultValues.MODIFYDTTM);
                param.Add("@RESULTENTERED", resultValues.RESULTENTERED);
                param.Add("@RESULTENTERED_DATETIME", resultValues.RESULTENTERED_DATETIME);
                param.Add("@RESULT_VERIFIED", resultValues.RESULT_VERIFIED);
                param.Add("@Lis_Result_Range", resultValues.Lis_Result_Range);
                param.Add("@LIS_VERIFYDTTM", resultValues.LIS_VERIFYDTTM);
                param.Add("@LIS_VERIFYBY", resultValues.LIS_VERIFYBY);
                param.Add("@LIS_AUTHBY", resultValues.LIS_AUTHBY);
                param.Add("@LIS_AUTHDTTM", resultValues.LIS_AUTHDTTM);
                param.Add("@HospitalID", resultValues.HospitalID);
                param.Add("@LIS_Testcomment", resultValues.LIS_Testcomment);
                param.Add("@LIS_RID", resultValues.LIS_RID);
                param.Add("@LIS_Result_value_remarks", resultValues.LIS_Result_value_remarks);
                param.Add("@Ref_comments", resultValues.Ref_comments);
                param.Add("@LIS_ICMR_RegNo", resultValues.LIS_ICMR_RegNo);
                param.Add("@LIS_SRF_ID", resultValues.LIS_SRF_ID);
                param.Add("@LIS_PicklistID", resultValues.LIS_PicklistID);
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
        public long UpdateResultEntry(ResultValues resultValues)
        {
            long Result = 0;
            string spName = "UpdateResultEntry";
            try
            {
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", resultValues.LIS_ORDERID);
                param.Add("@LIS_TESTID", resultValues.LIS_TESTID);
                param.Add("@LIS_RESULT_PARAGRAPH", resultValues.LIS_RESULT_PARAGRAPH);
                param.Add("@LIS_RESULT", resultValues.LIS_RESULT);
                param.Add("@LIS_UNITS", resultValues.LIS_UNITS);
                param.Add("@LIS_REFRANGE", resultValues.LIS_REFRANGE);
                param.Add("@LIS_MODIFYBY", resultValues.LIS_MODIFYBY);
                param.Add("@MODIFYDTTM", resultValues.MODIFYDTTM);
                param.Add("@RESULTENTERED", resultValues.RESULTENTERED);
                param.Add("@RESULTENTERED_DATETIME", resultValues.RESULTENTERED_DATETIME);
                param.Add("@RESULTENTEREDBY", resultValues.RESULTENTEREDBY);
                param.Add("@RESULT_VERIFIED", resultValues.RESULT_VERIFIED);
                param.Add("@Lis_Result_Range", resultValues.Lis_Result_Range);
                param.Add("@LIS_VERIFYDTTM", resultValues.LIS_VERIFYDTTM);
                param.Add("@LIS_VERIFYBY", resultValues.LIS_VERIFYBY);
                param.Add("@LIS_PicklistID", resultValues.LIS_PicklistID);
                param.Add("@MethodName", resultValues.MethodName);
                param.Add("@MachineName", resultValues.MachineName);
                param.Add("@LIS_Testcomment", resultValues.LIS_Testcomment);
                param.Add("@IsEdited", resultValues.IsEdited);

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
        public long UpdateRadiologyResultEntry(ResultValues resultValues)
        {
            long Result = 0;
            string spName = "UpdateRadiologyResultEntry";
            try
            {
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", resultValues.LIS_ORDERID);
                param.Add("@LIS_TESTID", resultValues.LIS_TESTID);
                param.Add("@LIS_RESULT_PARAGRAPH", resultValues.LIS_RESULT_PARAGRAPH);
                param.Add("@LIS_RESULT", resultValues.LIS_RESULT);
                param.Add("@LIS_UNITS", resultValues.LIS_UNITS);
                param.Add("@LIS_REFRANGE", resultValues.LIS_REFRANGE);
                param.Add("@LIS_MODIFYBY", resultValues.LIS_MODIFYBY);
                param.Add("@MODIFYDTTM", resultValues.MODIFYDTTM);
                param.Add("@RESULTENTERED", resultValues.RESULTENTERED);
                param.Add("@RESULTENTERED_DATETIME", resultValues.RESULTENTERED_DATETIME);
                param.Add("@RESULTENTEREDBY", resultValues.RESULTENTEREDBY);
                param.Add("@RESULT_VERIFIED", resultValues.RESULT_VERIFIED);
                param.Add("@Lis_Result_Range", resultValues.Lis_Result_Range);
                param.Add("@LIS_VERIFYDTTM", resultValues.LIS_VERIFYDTTM);
                param.Add("@LIS_VERIFYBY", resultValues.LIS_VERIFYBY);
                param.Add("@LIS_PicklistID", resultValues.LIS_PicklistID);
                param.Add("@MethodName", resultValues.MethodName);
                param.Add("@MachineName", resultValues.MachineName);
                param.Add("@IsReported", resultValues.IsReported);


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
        public long UpdateLandingScreenByOrderID(long ReportedCount, long PendingCount, long OrderID, int Userid, long SampleCount)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateLandingScreenByOrderID";
                var param = new DynamicParameters();
                param.Add("@LIS_PENDINGSAMPLE", PendingCount);
                param.Add("@LIS_RESULTVERIFIED", ReportedCount);
                param.Add("@HIS_ModifyDt", DateTime.Now.ToString("yyyy-MM-dd 00:00:00"));
                param.Add("@ModifiedBy", Userid);
                param.Add("@LIS_ORDERID", OrderID);
                param.Add("@LIS_COLLECTEDSAMPLE", SampleCount);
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
        public long UpdateRadiologyLandingScreenByOrderID(long ReportedCount, long PendingCount, long OrderID, int Userid, long SampleCount)
        {
            long Result = 0;
            try
            {

                string spName = "UpdateRadiologyLandingScreenByOrderID";
                var param = new DynamicParameters();
                param.Add("@LIS_PENDINGSAMPLE", PendingCount);
                param.Add("@LIS_RESULTVERIFIED", ReportedCount);
                param.Add("@HIS_ModifyDt", DateTime.Now.ToString("yyyy-MM-dd 00:00:00"));
                param.Add("@ModifiedBy", Userid);
                param.Add("@LIS_ORDERID", OrderID);
                param.Add("@LIS_COLLECTEDSAMPLE", SampleCount);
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
        public List<NumericResult> GetNumericResultByOrderID(long OrderID, long HospitalID)
        {
            List<NumericResult> lstResult = new List<NumericResult>();
            try
            {
                string spName = "GetNumericResultByOrderID";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<NumericResult>(spName, param, commandType: CommandType.StoredProcedure).AsList<NumericResult>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<NumericResult> GetRadiologyNumericResultByOrderID(long OrderID, long HospitalID)
        {
            List<NumericResult> lstResult = new List<NumericResult>();
            try
            {
                string spName = "GetRadiologyNumericResultByOrderID";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<NumericResult>(spName, param, commandType: CommandType.StoredProcedure).AsList<NumericResult>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<FormulaInfo> GetCalculatedFormaulaByTestAndProfile(long TestId, int ProfileID)
        {
            List<FormulaInfo> lstResult = new List<FormulaInfo>();
            try
            {
                string spName = "GetCalculatedFormaulaByTestAndProfile";
                var param = new DynamicParameters();
                param.Add("@Test_id", TestId);
                param.Add("@ProfileID", ProfileID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<FormulaInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<FormulaInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #region Raffi
        public List<Patient> GetAllPatientListsByHospital(long HospitalID)
        {
            List<Patient> lstResult = new List<Patient>();
            try
            {
                string spName = "GetAllPatientListsByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Patient>(spName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<WorkFlowInfo> GetLabPatientDetails(long HospitalID, WorkflowSearch workflowSearch,long ClinicID)
        {
            List<WorkFlowInfo> lstResult = new List<WorkFlowInfo>();
            try
            {
                string StrQuery = "";
                string? datefrom = workflowSearch.Fromdate;
                string? dateto = workflowSearch.Todate;
                string?OrderType = workflowSearch.OrderType;

                if (OrderType == "OP")
                {
                    StrQuery = @"select a.OrderID,Convert(varchar,a.CreateDt,103)as OrderDate,OrderPatID,a.CreateDt,               
                            isnull(FirstName,'')+' '+ISNULL(SecondName,'') as Name,
                            LIS_PENDINGSAMPLE,LIS_REPORTPRINTED,a.VisitID,
                            LIS_COLLECTEDSAMPLE as LIS_COLLECTEDSAMPLE,LIS_TOTALSAMPLE,OrderType,
                            ISNULL(a.PatOrderID,'') as PatOrderID,
                            case when S.Title is null then d.FirstName+' '+IsNull(d.SecondName,'')         
                            else S.Title+'.'+d.FirstName+' '+IsNull(d.SecondName,'') end as PatientName,
                            ISNULL(d.RelationType,'') +' '+ ISNULL(d.RelationName,'') AS RELATION_NAME
                            from OrderHeader as a    
                            inner join OrderDetails as b on a.OrderID=b.OrderId    
                            inner join PatientRegistrationDetails as c on a.VisitID=c.VisitID    
                            inner join Patient as d on c.PatSeqID=d.PatSeqID    
                            inner join LIS_LANDINGSCREEN as e on a.OrderID=e.LIS_ORDERID   
                            inner join TestParameter as t on t.TestId=b.TestID
                            left join dbo.DepartmentMaster as f on f.DeptSeqID=t.DeptType
                            LEFT JOIN salutationsMaster S ON S.SeqId=d.Salutation                                   
                            where d.IsActive=1 and OrderType=0 AND b.IsOrderListActive=1  and LIS_TOTALSAMPLE > 0 and 
a.ClinicID=" + ClinicID + " and d.HospitalID=" + HospitalID + @"";
                }
                else if (OrderType=="IP")
                {
                    StrQuery = @"select a.OrderID,Convert(varchar,a.CreateDt,103)as OrderDate,OrderPatID,a.CreateDt,               
                            isnull(FirstName,'')+' '+ISNULL(SecondName,'') as Name,
                            LIS_PENDINGSAMPLE,LIS_REPORTPRINTED,a.VisitID,
                            LIS_COLLECTEDSAMPLE as LIS_COLLECTEDSAMPLE,LIS_TOTALSAMPLE,OrderType,
                            ISNULL(a.PatOrderID,'') as PatOrderID,
                            case when S.Title is null then d.FirstName+' '+IsNull(d.SecondName,'')         
                            else S.Title+'.'+d.FirstName+' '+IsNull(d.SecondName,'') end as PatientName,
                            ISNULL(d.RelationType,'') +' '+ ISNULL(d.RelationName,'') AS RELATION_NAME
                            from OrderHeader as a    
                            inner join OrderDetails as b on a.OrderID=b.OrderId    
                            inner join PatientRegistrationDetails as c on a.VisitID=c.VisitID    
                            inner join Patient as d on c.PatSeqID=d.PatSeqID    
                            inner join LIS_LANDINGSCREEN as e on a.OrderID=e.LIS_ORDERID   
                            inner join TestParameter as t on t.TestId=b.TestID
                            left join dbo.DepartmentMaster as f on f.DeptSeqID=t.DeptType
                            LEFT JOIN salutationsMaster S ON S.SeqId=d.Salutation  
                            left join IP_OrderDtl as IP on IP.HIS_OP_Orderid=a.OrderID  

                            where d.IsActive=1 and OrderType=1 and  (IP.HIS_IP_ORDER_CancelFlag =0 or IP.HIS_IP_ORDER_CancelFlag is null) and LIS_TOTALSAMPLE >0 and 
a.ClinicID=" + ClinicID + " and d.HospitalID=" + HospitalID + @"";
                }

                else if (OrderType=="All")
                {
                    StrQuery = @"select a.OrderID,Convert(varchar,a.CreateDt,103)as OrderDate,OrderPatID,a.CreateDt,               
                            isnull(FirstName,'')+' '+ISNULL(SecondName,'') as Name,
                            LIS_PENDINGSAMPLE,LIS_REPORTPRINTED,a.VisitID,
                            LIS_COLLECTEDSAMPLE as LIS_COLLECTEDSAMPLE,LIS_TOTALSAMPLE,OrderType,
                            ISNULL(a.PatOrderID,'') as PatOrderID,
                            case when S.Title is null then d.FirstName+' '+IsNull(d.SecondName,'')         
                            else S.Title+'.'+d.FirstName+' '+IsNull(d.SecondName,'') end as PatientName,
                            ISNULL(d.RelationType,'') +' '+ ISNULL(d.RelationName,'') AS RELATION_NAME
                            from OrderHeader as a    
                            inner join OrderDetails as b on a.OrderID=b.OrderId    
                            inner join PatientRegistrationDetails as c on a.VisitID=c.VisitID    
                            inner join Patient as d on c.PatSeqID=d.PatSeqID    
                            inner join LIS_LANDINGSCREEN as e on a.OrderID=e.LIS_ORDERID   
                            inner join TestParameter as t on t.TestId=b.TestID
                            left join dbo.DepartmentMaster as f on f.DeptSeqID=t.DeptType
                            LEFT JOIN salutationsMaster S ON S.SeqId=d.Salutation      
                            left join IP_OrderDtl as IP on IP.HIS_OP_Orderid=a.OrderID  

                            where d.IsActive=1 and (IP.HIS_IP_ORDER_CancelFlag !=1 or IP.HIS_IP_ORDER_CancelFlag is null) and b.IsOrderListActive=1 and LIS_TOTALSAMPLE >0 and 
a.ClinicID=" + ClinicID + " and d.HospitalID=" + HospitalID + @"";
                }

                //LIS_COLLECTEDSAMPLE - LIS_REPORTPRINTED as LIS_COLLECTEDSAMPLE // Removed as it is already calculated value. - Habib 10/12/2021
                if (datefrom != "" && dateto != "" && datefrom != null && dateto != null)
                {
                    datefrom = getDataformat(datefrom, DateTime.Now).ToString("yyyy-MM-dd 00:00:00");
                    dateto = getDataformat(dateto, DateTime.Now).ToString("yyyy-MM-dd 23:59:59");
                    StrQuery += @" and a.CreateDt>='" + datefrom + "' and a.CreateDt<='" + dateto + "'";
                }
                if (workflowSearch.PatientName != "" && workflowSearch.PatientName != null && workflowSearch.PatientName != "0")
                {
                    //StrQuery += @" and d.FirstName like '%'+'" + workflowSearch.PatientName + "'+'%'";

                    StrQuery += @" and (d.FirstName like '%'+'" + workflowSearch.PatientName + "'+'%'" +
        @"or d.SecondName like '%' + '" + workflowSearch.PatientName + "' + '%' " +
        @"or (d.FirstName + d.SecondName) like '%' + '" + workflowSearch.PatientName + "' + '%' " +
        @"or (d.FirstName + ' ' + d.SecondName) like '%'+ '" + workflowSearch.PatientName + "' +'%')";


                }
                if (workflowSearch.PatientID != "" && workflowSearch.PatientID != null)
                {
                    StrQuery += @" and a.OrderPatID like '%'+'" + workflowSearch.PatientID + "'+'%'";
                }
                if (workflowSearch.DepartmentID != "" && workflowSearch.DepartmentID != null)
                {
                    StrQuery += @" and t.DeptType IN(" + workflowSearch.DepartmentID + ")";
                }
                if (workflowSearch.TestID != "" && workflowSearch.TestID != null && workflowSearch.TestID != "0")
                {
                    StrQuery += @" and b.TestID='" + workflowSearch.TestID + "'";
                }
                if (workflowSearch.OrderID != "" && workflowSearch.OrderID != null && workflowSearch.OrderID != "0")
                {
                    StrQuery += @" and a.PatOrderID like '%'+'" + workflowSearch.OrderID + "'+'%'";
                }
                StrQuery += @"group by a.OrderID,Convert(varchar,a.CreateDt,103),a.OrderPatID,  
                            isnull(FirstName,'')+' '+ISNULL(SecondName,''),LIS_PENDINGSAMPLE,LIS_REPORTPRINTED,a.VisitID,
                            a.CreateDt,LIS_COLLECTEDSAMPLE,LIS_TOTALSAMPLE,OrderType,a.PatOrderID,
                            case when S.Title is null then d.FirstName+' '+IsNull(d.SecondName,'')         
                            else S.Title+'.'+d.FirstName+' '+IsNull(d.SecondName,'') end,
                            ISNULL(d.RelationType,'') +' '+ ISNULL(d.RelationName,'')
                            order by a.CreateDt desc";

                using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = connection.Query<WorkFlowInfo>(StrQuery).AsList<WorkFlowInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<WorkFlowInfo> GetRadiologyLabPatientDetails(long HospitalID, WorkflowSearch workflowSearch, long ClinicID)
        {
            List<WorkFlowInfo> lstResult = new List<WorkFlowInfo>();
            try
            {
                string StrQuery = "";
                string datefrom = workflowSearch.Fromdate;
                string dateto = workflowSearch.Todate;
                StrQuery = @"select a.OrderID,Convert(varchar,a.CreateDt,103)as OrderDate,OrderPatID,a.CreateDt,               
                            isnull(FirstName,'')+' '+ISNULL(SecondName,'') as Name,
CASE 
                  WHEN LIS_PENDINGSAMPLE IS NULL THEN 0
                 ELSE LIS_PENDINGSAMPLE 
                 END AS LIS_PENDINGSAMPLE,
                 CASE 
                 WHEN LIS_REPORTPRINTED IS NULL THEN 0
                 ELSE LIS_REPORTPRINTED 
                 END AS LIS_REPORTPRINTED,
                 a.VisitID,
                   CASE 
               WHEN LIS_COLLECTEDSAMPLE IS NULL THEN 0
        ELSE LIS_COLLECTEDSAMPLE 
        END AS LIS_COLLECTEDSAMPLE,
                            LIS_TOTALSAMPLE,OrderType,RN.IsReported,
LIS_TOTALSAMPLE,OrderType,RN.IsReported,
                            ISNULL(a.PatOrderID,'') as PatOrderID,
                            case when S.Title is null then d.FirstName+' '+IsNull(d.SecondName,'')         
                            else S.Title+'.'+d.FirstName+' '+IsNull(d.SecondName,'') end as PatientName 
                            from OrderHeader as a    
                            inner join OrderDetails as b on a.OrderID=b.OrderId    
                            inner join PatientRegistrationDetails as c on a.VisitID=c.VisitID    
                            inner join Patient as d on c.PatSeqID=d.PatSeqID    
                            inner join RADIOLOGY_LANDINGSCREEN as e on a.OrderID=e.LIS_ORDERID   
                            inner join TestParameter as t on t.TestId=b.TestID
                            left join ServiceCategory as sc on sc.Category_ID = t.ServiceId
                            left join ModalityMaster as m on m.ServiceName = sc.Category_Name
                            left join RADIOLOGY_NUMERICRESULT as RN on RN.LIS_ORDERID = a.OrderID
                            LEFT JOIN salutationsMaster S ON S.SeqId=d.Salutation                       
                            where d.IsActive=1 and d.HospitalID=" + HospitalID +" and a.ClinicID = " + ClinicID + @"";
                //LIS_COLLECTEDSAMPLE - LIS_REPORTPRINTED as LIS_COLLECTEDSAMPLE // Removed as it is already calculated value. - Habib 10/12/2021
                if (datefrom != "" && dateto != "" && datefrom != null && dateto != null)
                {
                    datefrom = getDataformat(datefrom, DateTime.Now).ToString("yyyy-MM-dd 00:00:00");
                    dateto = getDataformat(dateto, DateTime.Now).ToString("yyyy-MM-dd 23:59:59");
                    StrQuery += @" and a.CreateDt>='" + datefrom + "' and a.CreateDt<='" + dateto + "'";
                }
                if (workflowSearch.PatientName != "" && workflowSearch.PatientName != null && workflowSearch.PatientName != "0")
                {
                    //StrQuery += @" and d.FirstName='" + workflowSearch.PatientName + "'";

                    StrQuery += @" and (d.FirstName like '%'+'" + workflowSearch.PatientName + "'+'%'" +
                          @"or d.SecondName like '%' + '" + workflowSearch.PatientName + "' + '%' " +
                          @"or (d.FirstName + d.SecondName) like '%' + '" + workflowSearch.PatientName + "' + '%' " +
                          @"or (d.FirstName + ' ' + d.SecondName) like '%'+ '" + workflowSearch.PatientName + "' +'%')";


                }
                if (workflowSearch.PatientID != "" && workflowSearch.PatientID != null)
                {
                    StrQuery += @" and a.OrderPatID='" + workflowSearch.PatientID + "'";
                }
                if (workflowSearch.TestID != "" && workflowSearch.TestID != null && workflowSearch.TestID != "0")
                {
                    StrQuery += @" and b.TestID='" + workflowSearch.TestID + "'";
                }
                if (workflowSearch.OrderID != "" && workflowSearch.OrderID != null && workflowSearch.OrderID != "0")
                {
                    StrQuery += @" and a.PatOrderID='" + workflowSearch.OrderID + "'";
                }
                if (workflowSearch.Modality != "" && workflowSearch.Modality != null && workflowSearch.Modality != "--Select--")
                {
                    StrQuery += @" and m.Modality='" + workflowSearch.Modality + "'";
                }
                StrQuery += @"group by a.OrderID,Convert(varchar,a.CreateDt,103),a.OrderPatID,  
                            isnull(FirstName,'')+' '+ISNULL(SecondName,''),LIS_PENDINGSAMPLE,LIS_REPORTPRINTED,a.VisitID,a.CreateDt,
                            LIS_COLLECTEDSAMPLE,LIS_TOTALSAMPLE,OrderType,RN.IsReported,a.PatOrderID,
                            case when S.Title is null then d.FirstName+' '+IsNull(d.SecondName,'')         
                            else S.Title+'.'+d.FirstName+' '+IsNull(d.SecondName,'') end
                            order by a.CreateDt desc";

                using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = connection.Query<WorkFlowInfo>(StrQuery).AsList<WorkFlowInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestView> GetAllOrderByOrderID(long HospitalID, string OrderID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetAllOrderByOrderID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestView> GetAllRadiologyOrderByOrderID(long HospitalID, string OrderID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetAllRadiologyOrderByOrderID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestView> GetProfileTestDetailsByProfileID(long HospitalID, long ProfileID, string OrderID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetProfileTestDetailsByProfileID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ProfileID", ProfileID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestView> GetPackageTestDetailsByProfileID(long HospitalID, long PackageID, string OrderID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetPackageTestDetailsByProfileID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@PackageID", PackageID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<TestView> GetRadiologyPackageTestDetailsByProfileID(long HospitalID, long PackageID, string OrderID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetRadiologyPackageTestDetailsByProfileID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@PackageID", PackageID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestView> GetPrintTestDeatailsByOrderID(long OrderID)//, long TestId)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                //string spName = "GetPrintTestDeatailsByOrderID";
                string spName = "GetTestDeatailsByOrderID_Print";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                //param.Add("@TestId", TestId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestView> GetRadiologyPrintTestDeatailsByOrderID(long OrderID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetRadiologyPrintTestDeatailsByOrderID";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<ResultEntryInfo> GetPrintTestByProfileID(int ProfileID, string OrderID, long HospitalID)
        {
            List<ResultEntryInfo> lstResult = new List<ResultEntryInfo>();
            try
            {
                string spName = "GetPrintTestByProfileID";
                var param = new DynamicParameters();
                param.Add("@LIS_ProfileID", ProfileID);
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ResultEntryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ResultEntryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<Patient> GetPatientDetailsByOrderID(long OrderID, string VisitID)
        {
            List<Patient> lstResult = new List<Patient>();
            try
            {
                string spName = "GetPatientDetailsByOrderID";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@VisitID", VisitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Patient>(spName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        //Ticket no 425 labworkflow consumed

        public List<LabReagentMapping> GetTestSampleTestWarehouse(long ClinicId)
        {
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                string spName = "GetSampleCollectionByStorename";
                var param = new DynamicParameters();

                param.Add("@ClinicId", ClinicId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("pharmacy")))
                {
                    lstResult = db.Query<LabReagentMapping>(spName, param, commandType: CommandType.StoredProcedure).AsList<LabReagentMapping>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }





        //Ticket no 425 labworkflow consumed

        //public List<LabReagentMapping> GetTestSampleTestWarehouse(long ClinicId)
        //{
        //    List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
        //    try
        //    {
        //        string spName = "GetSampleCollectionByStorename";
        //        var param = new DynamicParameters();

        //        param.Add("@ClinicId", ClinicId);
        //        using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("pharmacy")))
        //        {
        //            lstResult = db.Query<LabReagentMapping>(spName, param, commandType: CommandType.StoredProcedure).AsList<LabReagentMapping>();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return lstResult;
        //}



        public List<PickList> GetPrintPickListDetailsByTestId(long HospitalId, long Testid, string OrderID)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                string spName = "GetPrintPickListDetailsByTestId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@LIS_PICKLIST_TESTID", Testid);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PickList>(spName, param, commandType: CommandType.StoredProcedure).AsList<PickList>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PickList> GetRadiologyPrintPickListDetailsByTestId(long HospitalId, long Testid, string OrderID)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                string spName = "GetRadiologyPrintPickListDetailsByTestId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@LIS_PICKLIST_TESTID", Testid);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PickList>(spName, param, commandType: CommandType.StoredProcedure).AsList<PickList>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ResultEntryInfo> GetTestReults(long TestID, long OrderID)
        {
            List<ResultEntryInfo> lstResult = new List<ResultEntryInfo>();
            try
            {
                string spName = "GetTestReults";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ResultEntryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ResultEntryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ResultEntryInfo> GetRadiologyTestReults(long TestID, long OrderID)
        {
            List<ResultEntryInfo> lstResult = new List<ResultEntryInfo>();
            try
            {
                string spName = "GetRadiologyTestReults";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ResultEntryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ResultEntryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<NumericResult> GetTestStatusByTestID(long TestID, string OrderID)
        {
            List<NumericResult> lstResult = new List<NumericResult>();
            try
            {
                string spName = "GetTestStatusByTestID";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<NumericResult>(spName, param, commandType: CommandType.StoredProcedure).AsList<NumericResult>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<NumericResult> GetRadiologyTestStatusByTestID(long TestID, string OrderID)
        {
            List<NumericResult> lstResult = new List<NumericResult>();
            try
            {
                string spName = "GetRadiologyTestStatusByTestID";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<NumericResult>(spName, param, commandType: CommandType.StoredProcedure).AsList<NumericResult>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<OrderHeader> GetOrderIDList(string Search, long Hospitalid)
        {
            List<OrderHeader> lstOrderID = new List<OrderHeader>();
            try
            {
                string SpName = "GetOrderIDbySearch";
                var parm = new DynamicParameters();
                parm.Add("@Search", Search);
                parm.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstOrderID = db.Query<OrderHeader>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<OrderHeader>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstOrderID;
        }
        public List<OrderHeader> GetEmptyOrderIDList(string Search, long Hospitalid)
        {
            List<OrderHeader> lstPatID = new List<OrderHeader>();
            try
            {
                string SpName = "GetEmptyOrderIDList";
                var parm = new DynamicParameters();
                parm.Add("@Search", Search);
                parm.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatID = db.Query<OrderHeader>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<OrderHeader>();
                }

                return lstPatID;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatID;
            }
        }
        public long UpdateLabPrintHeader(bool IsLabHeader, long HospitalID, string ActionName)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateLabPrintHeader";
                var param = new DynamicParameters();
                param.Add("@IsLabHeader", IsLabHeader);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Action", ActionName);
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
        public long CreateFontSize(FontSize fontSize, long HospitalID, long ClinicID)
        {
            long Result = 0;
            try
            {
                string spName = "CreateFontSize";
                var param = new DynamicParameters();
                param.Add("@IsFontChecked", fontSize.IsFontChecked);
                param.Add("@Fontsize", fontSize.Fontsize);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@CreatedUser", fontSize.CreatedUser);
                param.Add("@ModifiedUser", fontSize.ModifiedUser);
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

        public List<FontSizeDtl> GetFontSize(long HospitalID, long ClinicID)
        {
            List<FontSizeDtl> lstFontSize = new List<FontSizeDtl>();
            try
            {
                string spName = "GetFontSize";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstFontSize = db.Query<FontSizeDtl>(spName, param, commandType: CommandType.StoredProcedure).AsList<FontSizeDtl>();
                    return lstFontSize;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstFontSize;
            }
        }
        public long UpdateFontSize(bool IsFontChecked, int FontSize, long HospitalID, long ClinicID)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateFontSize";
                var param = new DynamicParameters();
                param.Add("@IsFontChecked", IsFontChecked);
                param.Add("@Fontsize", FontSize);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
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

        public long CheckIfFontSizeExists(long HospitalID, long ClinicID)
        {
            long Result = 0;
            try
            {
                string spName = "CheckIfFontSizeExists";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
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
        public bool GetPrintLabHeader(long HospitalID)
        {
            bool Result = false;
            try
            {
                string SpName = "GetPrintLabHeader";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToBoolean(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public static DateTime getDataformat(string DateValue, DateTime date)
        {
            string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            try
            {
                if (DateValue != null || DateValue != "")
                {
                    IFormatProvider cultureDDMMYYYY = new CultureInfo("fr-Fr", true);
                    IFormatProvider cultureMMDDYYYY = new CultureInfo("en-US", true);
                    DateTime currentDate = DateTime.Now;
                    IFormatProvider culture = cultureDDMMYYYY;
                    DateTime.TryParse(DateValue, culture, DateTimeStyles.NoCurrentDateDefault, out date);
                }
            }
            catch (Exception ex)
            {
            }
            return date;
        }
        #endregion
        public long UpdateSampleCollection(int Pending, int Collect, long OrderID, int Userid)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateSampleCollection";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
                param.Add("@LIS_PENDINGSAMPLE", Pending);
                param.Add("@LIS_COLLECTEDSAMPLE", Collect);
                param.Add("@HIS_ModifyDt", DateTime.Now.ToString("yyyy-MM-dd 00:00:00"));
                param.Add("@ModifiedBy", Userid);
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

        public long UpdateSampleOrder(int Pending, int Collect, long OrderID, int Userid)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateSampleOrder";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
                param.Add("@LIS_PENDINGSAMPLE", Pending);
                param.Add("@LIS_COLLECTEDSAMPLE", Collect);
                param.Add("@HIS_ModifyDt", DateTime.Now.ToString("yyyy-MM-dd 00:00:00"));
                param.Add("@ModifiedBy", Userid);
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
        public long UpdateRadiologySampleCollection(int Pending, int Collect, long OrderID, int Userid)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateRadiologySampleCollection";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
                param.Add("@LIS_PENDINGSAMPLE", Pending);
                param.Add("@LIS_COLLECTEDSAMPLE", Collect);
                param.Add("@HIS_ModifyDt", DateTime.Now.ToString("yyyy-MM-dd 00:00:00"));
                param.Add("@ModifiedBy", Userid);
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
        public List<string> SearchMethodByText(string FreeText, long HospitalID)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "SearchMethodByText";
                var param = new DynamicParameters();
                param.Add("@FreeText", FreeText);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<string>(spName, param, commandType: CommandType.StoredProcedure).AsList<string>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long UpdateSampleCollectionInNumericResult(int TestID, long OrderID, int Userid)
        {
            long Result = 0;
            try
            {

                string spName = "UpdateSampleCollectionInNumericResult";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
                param.Add("@LIS_TESTID", TestID);
                param.Add("@IsSampleCollected", true);
                param.Add("@SampleCollecteDatetime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                param.Add("@SampleCollectedBy", Userid);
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

        public long InsertLabOrdersForOutsourcedLab(long TestID, long OrderID)
        {
            long Result = 0;
            try
            {

                string spName = "InsertLabOrdersForOutsourcedLab";
                var param = new DynamicParameters();
                param.Add("@LIS_TESTID", TestID);
                param.Add("@LIS_ORDERID", OrderID);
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
        public long UpdateRadiologySampleCollectionInNumericResult(int TestID, long OrderID, int Userid)
        {
            long Result = 0;
            try
            {

                string spName = "UpdateRadiologySampleCollectionInNumericResult";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
                param.Add("@LIS_TESTID", TestID);
                param.Add("@IsSampleCollected", true);
                param.Add("@SampleCollecteDatetime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                param.Add("@SampleCollectedBy", Userid);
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
        public List<NumericResult> GetNumericResultBySampleCollection(long OrderID, long HospitalID)
        {
            List<NumericResult> lstResult = new List<NumericResult>();
            try
            {
                string spName = "GetNumericResultBySampleCollection";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<NumericResult>(spName, param, commandType: CommandType.StoredProcedure).AsList<NumericResult>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<NumericResult> GetRadiologyNumericResultBySampleCollection(long OrderID, long HospitalID)
        {
            List<NumericResult> lstResult = new List<NumericResult>();
            try
            {
                string spName = "GetRadiologyNumericResultBySampleCollection";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<NumericResult>(spName, param, commandType: CommandType.StoredProcedure).AsList<NumericResult>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<Patient> GetEMailIdByOrderID(string PatientId, long HospitalID)
        {
            List<Patient> lstResult = new List<Patient>();
            try
            {
                string spName = "GetEmailIdByOrderID";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Patient>(spName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        public long GetSampleOrderCount(long OrderID)
        {
            long Result = 0;
            try
            {
                string spName = "GetSampleOrderCount";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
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



        public long GetReportedCount(long OrderID)
        {
            long Result = 0;
            try
            {
                string spName = "GetReportedCount";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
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
        public long GetSampleCollectionCount(long OrderID)
        {
            long Result = 0;
            try
            {
                string spName = "GetSampleCollectionCount";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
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

        //Ticket no  432 labworkflow

        public long GetLabReportCollectionCount(long OrderID)
        {
            long Result = 0;
            try
            {
                string spName = "GetLabReportCollectionCount";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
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


        //Ticket no 432 full flow-1

        public long GetLabReportpendingCollectionCount(long OrderID)
        {
            long Result = 0;
            try
            {
                string spName = "GetLabReportpendingCollectionCount";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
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

        //Ticket no 432 full flow-2

        public long GetLabsamplecollectionCount(long OrderID)
        {
            long Result = 0;
            try
            {
                string spName = "GetLabsamplecollectionCount";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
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


        //Ticket no 432 full flow-3

        public long GetLabReportedCountcollection(long OrderID)
        {
            long Result = 0;
            try
            {
                string spName = "GetLabReportedCountcollection";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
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
        public long GetRadiologySampleCollectionCount(long OrderID)
        {
            long Result = 0;
            try
            {
                string spName = "GetRadiologySampleCollectionCount";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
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
        public List<LandingScreen> GetLandingScreenDetailsByOrderId(long OrderID)
        {
            List<LandingScreen> lstResult = new List<LandingScreen>();

            try
            {
                string spName = "GetLandingScreenDetailsByOrderId";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<LandingScreen>(spName, param, commandType: CommandType.StoredProcedure).AsList<LandingScreen>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<LandingScreen> GetRadiologyLandingScreenDetailsByOrderId(long OrderID)
        {
            List<LandingScreen> lstResult = new List<LandingScreen>();

            try
            {
                string spName = "GetRadiologyLandingScreenDetailsByOrderId";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<LandingScreen>(spName, param, commandType: CommandType.StoredProcedure).AsList<LandingScreen>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<ResultEntryInfo> GetTestByPackageID(int PackageID, long HospitalID)
        {
            List<ResultEntryInfo> lstResult = new List<ResultEntryInfo>();
            try
            {
                string spName = "GetTestByPackageID";
                var param = new DynamicParameters();
                param.Add("@LIS_ProfileID", PackageID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ResultEntryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ResultEntryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ResultEntryInfo> GetRadiologyTestByPackageID(int PackageID, long HospitalID)
        {
            List<ResultEntryInfo> lstResult = new List<ResultEntryInfo>();
            try
            {
                string spName = "GetRadiologyTestByPackageID";
                var param = new DynamicParameters();
                param.Add("@LIS_ProfileID", PackageID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ResultEntryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ResultEntryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<ResultEntryInfo> GetRadiologyTestDeatilsByPackageID(int PackageID, long HospitalID, long OrderId)
        {
            List<ResultEntryInfo> lstResult = new List<ResultEntryInfo>();
            try
            {
                string spName = "GetRadiologyTestDeatilsByPackageID";
                var param = new DynamicParameters();
                param.Add("@LIS_ProfileID", PackageID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@OrderId", OrderId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ResultEntryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ResultEntryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ResultEntryInfo> GetPrintTestByPackageID(int PackageID, string OrderID, long HospitalID)
        {
            List<ResultEntryInfo> lstResult = new List<ResultEntryInfo>();
            try
            {
                string spName = "GetPrintTestByPackageID";
                var param = new DynamicParameters();
                param.Add("@PackageID", PackageID);
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ResultEntryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ResultEntryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ResultEntryInfo> GetPrintRadiologyTestByPackageID(int PackageID, string OrderID, long HospitalID)
        {
            List<ResultEntryInfo> lstResult = new List<ResultEntryInfo>();
            try
            {
                string spName = "GetPrintRadiologyTestByPackageID";
                var param = new DynamicParameters();
                param.Add("@PackageID", PackageID);
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ResultEntryInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ResultEntryInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public string GetSMSContentByIdentifier(string Identifier)
        {
            string Result = "";
            try
            {
                string spName = "GetSMSContentByIdentifier";
                var param = new DynamicParameters();
                param.Add("@Identifier", Identifier);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public string GetSMSTempID(int MessageID)
        {
            string Result = "";
            try
            {
                string spName = "GetSMSTempID";
                var param = new DynamicParameters();
                param.Add("@MessageID", MessageID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long UpdateMsgInPatient(long PatSeqId, long HospitalID)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateMsgInPatient";
                var param = new DynamicParameters();
                param.Add("@PatSeqId", PatSeqId);
                param.Add("@HospitalID", HospitalID);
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
        public bool GetMessageSent(long PatSeqId, long HospitalID)
        {
            bool Result = false;
            try
            {
                string SpName = "GetMessageSent";
                var param = new DynamicParameters();
                param.Add("@PatSeqId", PatSeqId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToBoolean(retValue);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewSMSUser(SMSUsers deatils)
        {
            string spName = "CreateNewSMSUser";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@SMSMobileno", deatils.SMSMobileno);
                param.Add("@SMSCreatedDatetime", deatils.SMSCreatedDatetime);
                param.Add("@ResponseMsg", deatils.ResponseMsg);
                param.Add("@TypeofMsg", deatils.TypeofMsg);
                param.Add("@IsActive", deatils.IsActive);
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
        public long UpdateBillingDate(long OrderID, string BillingDate, long HospitalID)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateBillingDate";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@BillingDate", BillingDate);
                param.Add("@HospitalID", HospitalID);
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
        public long UpdateCollectionDate(long OrderID, string CollectionDate, long HospitalID)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateCollectionDate";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@CollectionDate", CollectionDate);
                param.Add("@HospitalID", HospitalID);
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
        public long UpdateReportedDate(long OrderID, string ReportedDate, long HospitalID)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateReportedDate";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@ReportedDate", ReportedDate);
                param.Add("@HospitalID", HospitalID);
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
        public string GetCollectionDate(long OrderID, long HospitalID)
        {
            string Result = "";
            try
            {
                string spName = "GetCollectionDate";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public string GetReportedDate(long OrderID, long HospitalID)
        {
            string Result = "";
            try
            {
                string spName = "GetReportedDate";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public string GetBillingDate(long OrderID, long HospitalID)
        {
            string Result = "";
            try
            {
                string spName = "GetBillingDate";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<ClinicMaster> GetClinicDetailsByClinicId(long PatSeqID)
        {
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            try
            {
                string spName = "GetClinicDetailsByClinicId";
                var param = new DynamicParameters();
                param.Add("@PatSeqID", PatSeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ClinicMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<ClinicMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public string GetAdmitDoctorByPatID(string PatientID)
        {
            string Result = "";
            try
            {
                string spName = "GetAdmitDoctorByPatID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public string GetDoctorNameByVisitID(string VisitID)
        {
            string Result = "";
            try
            {
                string spName = "GetDoctorNameByVisitID";
                var param = new DynamicParameters();
                param.Add("@VisitID", VisitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }

        public List<Login> GetuserDetailsByHospitalId(long HospitalID, long ClinicID)
        {
            List<Login> lstResult = new List<Login>();
            try
            {
                string spName = "GetUserDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Login>(spName, param, commandType: CommandType.StoredProcedure).AsList<Login>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }

        public List<Login> GetuserDetailsByUserSeqId(long UserId)
        {
            List<Login> lstResult = new List<Login>();
            try
            {
                string spName = "GetUserDetailsByUserSeqId";
                var param = new DynamicParameters();
                param.Add("@Userid", UserId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Login>(spName, param, commandType: CommandType.StoredProcedure).AsList<Login>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }
        public int CreateNewReportingUser(long OrderId, long UserId, long HospitalID)
        {
            int retValue = 0;
            try
            {
                string spName = "CreateNewUsersLabReporting";
                var param = new DynamicParameters();
                param.Add("@OrderId", OrderId);
                param.Add("@UserId", UserId);
                param.Add("@HospitalId", HospitalID);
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

        public int UpdateNewReportingUser(long OrderId, long UserId, long HospitalID)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateUsersLabReporting";
                var param = new DynamicParameters();
                param.Add("@OrderId", OrderId);
                param.Add("@UserId", UserId);
                param.Add("@HospitalId", HospitalID);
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

        public List<Login> GetUserDetailsByOrderId(long OrderID)
        {
            List<Login> lstResult = new List<Login>();
            try
            {
                string spName = "GetUserDetailsByOrderId";
                var param = new DynamicParameters();
                param.Add("@OrderId", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Login>(spName, param, commandType: CommandType.StoredProcedure).AsList<Login>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public string GetBillNoByOrderID(long OrderID)
        {
            string Result = "";
            try
            {
                string spName = "GetBillNoByOrderID";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public string GetLabAdmitDoctorByOrderId(long OrderID)
        {
            string Result = "";
            try
            {
                string spName = "GetLabAdmitDoctorByOrderId";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewLabEditHistory(LabResultEditHistory labResultEditHistory)
        {
            string spName = "CreateNewLabEditHistory";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@OrderId", labResultEditHistory.OrderId);
                param.Add("@TestId", labResultEditHistory.TestId);
                param.Add("@LabTestBefer", labResultEditHistory.LabTestBefer);
                param.Add("@LabTestAfter", labResultEditHistory.LabTestAfter);
                param.Add("@CreatedBy", labResultEditHistory.CreatedBy);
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
        public string GetNumericResultByTest(int OrderID,int TestId)
        {
            string Result = "";
            try
            {
                string spName = "GetNumericResultByTest";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@TestId", TestId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int UpdateNumericResultEdit(int OrderID, int TestId,int UserId)
        {
            string spName = "UpdateNumericResultEdit";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@OrderId", OrderID);
                param.Add("@TestId", TestId);
                param.Add("@Edited", false);
                param.Add("@LIS_MODIFYBY", UserId);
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
        public bool CheckIsInteface(int TestId)
        {
            bool Result=false;
            try
            {
                string spName = "CheckIsInteface";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToBoolean(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }

        public string GetSampleCollectionByStorename(long ClinicID)  // reagent changes jun 30 suren 
        {
            string Result = "";
            try
            {
                string spName = "GetSampleCollectionByStorename";
                var param = new DynamicParameters();
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }





        public List<SampleCollectionInfo> GetSampleCollectionbyorderid(long OrderID, long HospitalID)   // suren add for sample collection test is already select 
        {
            List<SampleCollectionInfo> lstResult = new List<SampleCollectionInfo>();
            try
            {
                string spName = "GetSampleCollectionbyorderid";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SampleCollectionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SampleCollectionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }



        public List<LabReagentMapping> GetStockMovementBySampleCollection(long SeqId, long ClinicID)
        {
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                string spName = "GetStockMovementBySampleCollection";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqId);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<LabReagentMapping>(spName, param, commandType: CommandType.StoredProcedure).AsList<LabReagentMapping>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }



        //Ticket no 425
        public string GetSampleCollectionByBatchNo(long SeqId, string StoreName, long TestID, long ClinicID)
        {
            string Result = "";
            try
            {
                string spName = "GetSampleCollectionByBatchNo";
                var param = new DynamicParameters();
                param.Add("@SeqId", SeqId);
                param.Add("@StoreName", StoreName);
                param.Add("@ClinicID", ClinicID);
                param.Add("@TestID", TestID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = RetValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }

    }
}
