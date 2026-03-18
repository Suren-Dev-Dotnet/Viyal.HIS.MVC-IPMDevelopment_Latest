using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using DinkToPdf;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace BizLayer.Repo
{
    public class OrderRepo : IOrderRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public OrderRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }

        public List<OrderPatient> GetTodayPatients(string StartDatetime, string EndDatetime, long HospitalID, long ClinicID,
            long StatusID, string Search, int PageIndex, int PageSize, out int RecordCount, long Speciality, long Department)
        {
            int Count = 0;// SS Add New
            List<OrderPatient> lstResult = new List<OrderPatient>();
            try
            {
                string spName = "GetTodayOrderPatients";
                var param = new DynamicParameters();
                param.Add("@StartDatetime", StartDatetime);
                param.Add("@EndDatetime", EndDatetime);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@StatusID", StatusID);
                param.Add("@Search", Search);

                param.Add("@PageIndex", PageIndex);//added// SS Add New
                param.Add("@PageSize", PageSize);// SS Add New
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                param.Add("@SpecialityID", Speciality);
                param.Add("@DeptID", Department);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<OrderPatient>();
                }
                Count = param.Get<int>("@RecordCount");// SS Add New
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            RecordCount = Count;// SS Add New
            return lstResult;// SS Add New
        }

        public List<OrderStatus> GetOrderStatus()
        {
            List<OrderStatus> list = new List<OrderStatus>();
            try
            {
                string spName = "GetOrderStatus";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OrderStatus>(spName, null, commandType: CommandType.StoredProcedure).AsList<OrderStatus>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<SpecialityMaster> GetAllSpeciality()
        {
            List<SpecialityMaster> list = new List<SpecialityMaster>();
            try
            {
                string spName = "GetAllSpeciality";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<SpecialityMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<SpecialityMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<DepartmentMaster> GetDepartmentByHospitalID()
        {
            List<DepartmentMaster> list = new List<DepartmentMaster>();
            try
            {
                string spName = "getAllDeptByHospitalId";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DepartmentMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<DepartmentMaster>();
                    return list;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<OrderPatient> GetTodayPatientsByStatus(string StartDatetime, string EndDatetime, long HospitalID, long StatusID, long ClinciID)
        {
            List<OrderPatient> lstResult = new List<OrderPatient>();
            try
            {
                string spName = "GetTodayPatientsByStatus";
                var param = new DynamicParameters();
                param.Add("@StartDatetime", StartDatetime);
                param.Add("@EndDatetime", EndDatetime);
                param.Add("@HospitalID", HospitalID);
                param.Add("@StatusID", StatusID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<OrderPatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<OrderPatient> GetTodayPatientsByRowCount(string StartDatetime, string EndDatetime, long HospitalID, long RowCount, long ClinicID)
        {
            List<OrderPatient> lstResult = new List<OrderPatient>();
            try
            {
                string spName = "GetTodayOrderPatientsByRowCount";
                var param = new DynamicParameters();
                param.Add("@StartDatetime", StartDatetime);
                param.Add("@EndDatetime", EndDatetime);
                param.Add("@HospitalID", HospitalID);
                param.Add("@RowCount", RowCount);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<OrderPatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<OrderPatient> GetTodayPatientsBySearch(string StartDatetime, string EndDatetime, long HospitalID, string Search, long ClinicID, int PageIndex, int PageSize)// SS Add New
        {
            List<OrderPatient> lstResult = new List<OrderPatient>();
            try
            {
                string spName = "GetTodayPatientsBySearch";
                var param = new DynamicParameters();
                param.Add("@StartDatetime", StartDatetime);
                param.Add("@EndDatetime", EndDatetime);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                param.Add("@ClinicID", ClinicID);

                param.Add("@PageIndex", PageIndex);// SS Add New
                param.Add("@PageSize", PageSize);// SS Add New

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<OrderPatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<OrderCancel> GetTodayOrderCancelPatients(string StartDatetime, string EndDatetime, long HospitalID)
        {
            List<OrderCancel> lstResult = new List<OrderCancel>();
            try
            {
                string spName = "GetTodayOrderCancelPatients";
                var param = new DynamicParameters();
                param.Add("@StartDatetime", StartDatetime);
                param.Add("@EndDatetime", EndDatetime);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderCancel>(spName, param, commandType: CommandType.StoredProcedure).AsList<OrderCancel>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<OrderCancel> GetTodayOrderCancelPatientsSearch(string Fromdate, string Todate, string Search, string Days,
            string PatientType, string RowCount,int PageIndex, out int RecordCount, long HospitalID, long ClinicID)
        {
            List<OrderCancel> lstResult = new List<OrderCancel>();
            int Count = 0;
            try
            {
                string StrQuery = @" SET NOCOUNT ON; Select ROW_NUMBER() OVER(ORDER BY OH.CreateDt desc) AS SNO,P.PatSeqID as PatSeqID,
                                    P.PatientID as PatientID,P.FirstName as FirstName,ISNULL(P.SecondName,'') as SecondName, 
                                    case when S.Title is null then P.FirstName+' '+IsNull(P.SecondName,'')         
                                    else S.Title+'.'+P.FirstName+' '+IsNull(P.SecondName,'') end as PatientName,
                                    Case when D.DoctorName is null then ''
                                     else 'Dr.'+D.DoctorName end as DoctorName,D.DoctorSeqID as DoctorID,/*D.DoctorSeqID as DoctorID,*/
                                    OH.Ord_nettotal as Nettotal,CONVERT(varchar,OH.CreateDt,103) as OrderDate,PR.VisitID as VisitID,
                                    OH.OrderID  as OrderID, ISNULL(Currentpendingamount,0) as Due,ISNULL(OH.PatOrderID,'') as PatOrderID,
                                    ISNULL(OH.CancelStatus,0) as CancelStatus,ISNULL(OH.IsCompanyBill,0) as IsCompanyBill,
                                    ISNULL(OH.GroupId,0) as GroupId,ISNULL(OH.IsCreditBill,0) as IsCreditBill, 
                                    ISNULL(OH.CorporateId,0) as CorporateId,MostRecentInvoice.HIS_Active        
                                    INTO #Results From Patient P 
                                    INNER JOIN PatientRegistrationDetails PR ON P.PatSeqID=PR.PatSeqID and PR.VisitID = 
                                    (Select Top 1 VisitID from PatientRegistrationDetails where PatSeqID=P.PatSeqID 
                                        order by VisitDatetime desc)
                                    INNER JOIN dbo.OrderHeader OH ON OH.OrderPatID=P.PatientID
                                   LEFT JOIN (
	                                       SELECT HIS_BillNO
		                                          ,HIS_Active
		                                           ,ROW_NUMBER() OVER (
			                                               PARTITION BY HIS_BillNO ORDER BY HIS_CreateDt DESC
				                                                  ,HIS_MODIFYDATE DESC
			                                                  ) AS RowNum
	                                               FROM CompanyInvoiceMaster_Dtl
	                                  ) MostRecentInvoice ON MostRecentInvoice.HIS_BillNO = OH.OrderID
	                                  AND MostRecentInvoice.RowNum = 1
                                    LEFT JOIN dbo.DoctorMaster D ON D.DoctorSeqID=PR.DoctorID
                                    LEFT JOIN salutationsMaster S ON S.SeqId=P.Salutation 
                                    where P.HospitalID=" + HospitalID + "  and OH.ClinicID=" + ClinicID + " and IsOrderActive=1 and OH.OrderType = 0 ";

                if (Search != "" && Search != null)
                {
                    StrQuery += @" and (P.PatientID LIKE '%" + Search + @"%' 
                            OR P.FirstName LIKE '%" + Search + @"%' 
                            OR P.SecondName like '%" + Search + @"%'
                            OR (P.FirstName + ' ' + P.SecondName) like '%" + Search + @"%'                                          
                            OR (P.FirstName + P.SecondName) like '%" + Search + @"%'
                            OR OH.OrderID LIKE '%" + Search + @"%' 
                            OR OH.PatOrderID LIKE '%" + Search + @"%' ) ";
                }
                if (Fromdate != "" && Todate != "" && Fromdate != null && Todate != null && (Search == "" || Search == null))
                {
                    StrQuery += @" and OH.CreateDt >= '" + Fromdate + "' and OH.CreateDt <= '" + Todate + "'";
                }

                StrQuery += @" Order By OH.CreateDt desc ";

                StrQuery += @"SELECT @RecordCount = COUNT(*) FROM #Results 
                                  SELECT * FROM #Results 
                                  WHERE SNO BETWEEN(@PageIndex -1) * @PageSize + 1 AND(((@PageIndex -1) * @PageSize + 1) + @PageSize) - 1 
                                  DROP TABLE #Results ";


                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTerm", Search);
                param.Add("@FromDate", Fromdate);
                param.Add("@ToDate", Todate);
                param.Add("@PageIndex", PageIndex);
                param.Add("@PageSize", RowCount);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = connection.Query<OrderCancel>(StrQuery, param, commandType: CommandType.Text).AsList<OrderCancel>();
                }
                Count = param.Get<int>("@RecordCount");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            RecordCount = Count;
            return lstResult;
        }
        public List<OrderCancel> GetTodayOrderReprintPatients(string StartDatetime, string EndDatetime, long HospitalID, long ClinicID)
        {
            List<OrderCancel> lstResult = new List<OrderCancel>();
            try
            {
                string spName = "GetTodayOrderReprintPatients";
                var param = new DynamicParameters();
                param.Add("@StartDatetime", StartDatetime);
                param.Add("@EndDatetime", EndDatetime);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderCancel>(spName, param, commandType: CommandType.StoredProcedure).AsList<OrderCancel>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<OrderCancel> GetTodayOrderReprintPatientsSearch(string Fromdate, string Todate, string Search, string Days,
            string PatientType, string RowCount, long HospitalID, int PageIndex,out int RecordCount, long ClinicID)
        {
            List<OrderCancel> lstResult = new List<OrderCancel>();
            int Count = 0;
            try
            {
                if (PatientType == "All" || PatientType == "Normal")
                {
                    string StrQuery = @" SET NOCOUNT ON; Select distinct  ROW_NUMBER() OVER(ORDER BY OH.OrderID desc) AS SNO,P.PatSeqID as PatSeqID,
                                    P.PatientID as PatientID,P.FirstName as FirstName,P.SecondName as SecondName,
                                    case when S.Title is null then P.FirstName+' '+IsNull(P.SecondName,'')         
                                        else S.Title+'.'+P.FirstName+' '+IsNull(P.SecondName,'') end as PatientName,
                                    '' as DoctorName,0 as DoctorID,
                                    '' as VisitID,OH.Ord_nettotal as Nettotal,CONVERT(varchar,OH.CreateDt,103) as OrderDate,
                                    OH.OrderID  as OrderID,ISNULL(OH.PatOrderID,'') as PatOrderID,
                                    ISNULL(OH.CancelStatus,0) as CancelStatus,ISNULL(CS.Status,'') as CancelStatusName  
                                    INTO #Results From Patient P 
                                    INNER JOIN dbo.OrderHeader OH ON OH.OrderPatID=P.PatientID
                                    LEFT JOIN salutationsMaster S ON S.SeqId=P.Salutation
                                    LEFT JOIN OrderCancelStatus CS ON CS.SeqID=OH.CancelStatus
                                    where OH.IsOrderActive=1 and P.HospitalID=" + HospitalID + "  and OH.ClinicID=" + ClinicID + " and OH.OrderType=0 and (OH.IsCreditBill=0 or OH.IsCreditBill is null) ";

                    if (Search != "" && Search != null)
                    {
                        StrQuery += @" and (P.PatientID LIKE '%'+ @SearchTerm + '%'                             


                                OR (CONCAT(P.FirstName, ' ', P.SecondName) LIKE '%' + @SearchTerm + '%')
                                OR P.FirstName LIKE '%'+ @SearchTerm + '%' 
                                OR P.SecondName LIKE '%'+ @SearchTerm + '%'                                 

                                OR OH.OrderID LIKE '%'+ @SearchTerm + '%' 
                                OR OH.PatOrderID LIKE '%'+ @SearchTerm + '%' ) ";
                    }

                    if (Fromdate != "" && Todate != "" && Fromdate != null && Todate != null)
                    {
                        StrQuery += @" and OH.CreateDt>=@FromDate and OH.CreateDt<=@ToDate";
                    }

                    StrQuery += @" Order By OH.OrderID desc ";

                    StrQuery += @"SELECT @RecordCount = COUNT(*) FROM #Results 
                                  SELECT * FROM #Results 
                                  WHERE SNO BETWEEN(@PageIndex -1) * @PageSize + 1 AND(((@PageIndex -1) * @PageSize + 1) + @PageSize) - 1 
                                  DROP TABLE #Results ";


                    var param = new DynamicParameters();
                    param.Add("@HospitalID", HospitalID);
                    param.Add("@SearchTerm", Search);
                    param.Add("@FromDate", Fromdate);
                    param.Add("@ToDate", Todate);
                    param.Add("@PageIndex", PageIndex);
                    param.Add("@PageSize", RowCount);
                    param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        //lstResult = connection.Query<OrderCancel>(StrQuery).AsList<OrderCancel>();
                        lstResult = connection.Query<OrderCancel>(StrQuery, param, commandType: CommandType.Text).AsList<OrderCancel>();
                    }
                    Count = param.Get<int>("@RecordCount");
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            RecordCount = Count;
            return lstResult;
        }

       public List<OrderTestDetails> GetTestStatusdetails(string OrderID,string HospitalID)
        {
            List<OrderTestDetails> list = new List<OrderTestDetails>();
            try
            {
                string spName = "GetTestStatusdetails";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OrderTestDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<OrderTestDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<MyPatient> GetOrderPatientlist(long OrderID, long HospitalID)
        {
            List<MyPatient> list = new List<MyPatient>();
            try
            {
                string spName = "GetOrderPatientlist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<MyPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<OrderReprint> GetRefundamtforReprint(string Patientid,long OrderID, long HospitalID, long ClinicID)
        {
            List<OrderReprint> list = new List<OrderReprint>();
            try
            {
                string spName = "GetRefundamtforReprint";
                var param = new DynamicParameters();
                param.Add("@OrderPatID", Patientid);
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OrderReprint>(spName, param, commandType: CommandType.StoredProcedure).AsList<OrderReprint>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<MyPatient> GetIPPatientlist(string PatientId, long HospitalID)
        {
            List<MyPatient> list = new List<MyPatient>();
            try
            {
                string spName = "GetIPPatientlist";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<MyPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public bool GetOverallDiscount(long OrderID, long HospitalID, long ClinicID)
        {
            bool isActive = false;
            try
            {
                string spName = "GetOverallDiscount";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalId", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    isActive = db.QuerySingleOrDefault<bool>(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isActive;
        }
        public bool GetOverallDiscountPrint(long OrderID, long HospitalID, long ClinicID)
        {
            bool isActive = false;
            try
            {
                string spName = "GetOverallDiscountPrint";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalId", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    isActive = db.QuerySingleOrDefault<bool>(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isActive;
        }
        public bool GetCurrentPendingamt(long OrderID, long HospitalID, long ClinicID)
        {
            bool isActive = false;
            try
            {
                string spName = "GetCurrentPendingamt";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalId", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    isActive = db.QuerySingleOrDefault<bool>(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isActive;
        }

        public List<OrderReprint> GetOrderslist(long OrderID, long HospitalID)
        {
            List<OrderReprint> list = new List<OrderReprint>();
            try
            {
                string spName = "GetOrderDetails";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OrderReprint>(spName, param, commandType: CommandType.StoredProcedure).AsList<OrderReprint>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<DuePatient> GetTodayDuePatients(string StartDatetime, string EndDatetime, string RowCount, int pageIndex, out int RecordCount,long HospitalID, long ClinicID)
        {
            List<DuePatient> lstResult = new List<DuePatient>();
            int Count = 0;
            try
            {
                string spName = "GetTodayDuePatients";
                var param = new DynamicParameters();
                param.Add("@StartDatetime", StartDatetime);
                param.Add("@EndDatetime", EndDatetime);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@PageIndex", pageIndex);
                param.Add("@PageSize", RowCount);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DuePatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<DuePatient>();
                }
                Count = param.Get<int>("@RecordCount");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            RecordCount = Count;
            return lstResult;
        }
        public List<DuePatient> GetTodayDuePatientsSearch(string Fromdate, string Todate, string Search, string Days, string PatientType, string RowCount, int pageIndex, out int RecordCount,long HospitalID, long ClinicID)
        {
            List<DuePatient> lstResult = new List<DuePatient>();
            int Count = 0;
            try
            {
                string StrQuery = @"Select ROW_NUMBER() OVER(ORDER BY OH.OrderID desc) AS SNO,P.PatSeqID as PatSeqID,
                                    P.PatientID as PatientID,P.FirstName as FirstName,P.SecondName as SecondName,
                                    case when S.Title is null then P.FirstName+' '+IsNull(P.SecondName,'')         
                                     else S.Title+'.'+P.FirstName+' '+IsNull(P.SecondName,'') end as PatientName,
                                    case when D.DoctorName is null then ''  
                                    else 'Dr.'+D.DoctorName end as DoctorName,D.DoctorSeqID as DoctorID,             
                                    PR.VisitID as VisitID,CONVERT(VARCHAR, OH.CreateDt, 103) + ' '+RIGHT(CONVERT(CHAR(26),CreateDt,100),14) AS OrderDate,
                                    OH.OrderID  as OrderID,OH.Ord_Grandtotal as TotalAmount,OH.Ord_Granddiscount as TotalDiscount,
                                    OH.Ord_nettotal as NetTotal,OH.RECIEVEDAMT as TotalPaid,OH.Currentpendingamount as Due,
                                    (OH.PENDINGTOPAY-OH.Currentpendingamount) as DueCollected,ISNULL(OH.PatOrderID,'') as PatOrderID 
                                    INTO #Results From Patient P 
                                    INNER JOIN PatientRegistrationDetails PR ON P.PatSeqID=PR.PatSeqID
                                    LEFT JOIN dbo.DoctorMaster D ON D.DoctorSeqID=PR.DoctorID
                                    INNER JOIN dbo.OrderHeader OH ON OH.OrderPatID=P.PatientID and PR.VisitID=OH.VisitID
                                    LEFT JOIN salutationsMaster S ON S.SeqId=P.Salutation                          
                                    where  OH.IsOrderActive=1 and OH.OrderType=0 and OH.Currentpendingamount!=0 and PR.GroupId=0 and (OH.IsCreditBill = 0 or OH.IsCreditBill is null) and P.HospitalID=" + HospitalID + " and PR.ClinicID=" + ClinicID + ""; 

                if (Search != "" && Search != null)
                {
                    StrQuery += @" and (D.DoctorName LIKE '%" + Search + @"%' OR P.PatientID LIKE '%" + Search + @"%' 
                              
                                 OR OH.OrderID LIKE '%" + Search + @"%' 
                                 OR OH.PatOrderID LIKE '%" + Search + @"%'

                                OR P.FirstName LIKE '%" + Search + @"%'
                                OR P.SecondName LIKE '%" + Search + @"%'
                                OR (CONCAT(P.FirstName, ' ', P.SecondName) LIKE '%" + Search + @"%'  )) ";
                }
                if (Fromdate != "" && Todate != "" && Fromdate != null && Todate != null)
                {                 
                    StrQuery += @" and OH.CreateDt >= '" + Fromdate + "' and OH.CreateDt <= '" + Todate + "'";                    
                }
                StrQuery += @" Order By OH.OrderID desc ";

                StrQuery += @"SELECT @RecordCount = COUNT(*) FROM #Results 
                                  SELECT * FROM #Results 
                                  WHERE SNO BETWEEN(@PageIndex -1) * @PageSize + 1 AND(((@PageIndex -1) * @PageSize + 1) + @PageSize) - 1 
                                  DROP TABLE #Results ";

                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@SearchTerm", Search);
                param.Add("@FromDate", Fromdate);
                param.Add("@ToDate", Todate);
                param.Add("@PageIndex", pageIndex);
                param.Add("@PageSize", RowCount);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = connection.Query<DuePatient>(StrQuery, param, commandType: CommandType.Text).AsList<DuePatient>();
                }
                Count = param.Get<int>("@RecordCount");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
             RecordCount = Count;
            return lstResult;
        }
        public List<RefundPatient> GetTodayRefundPatients(string StartDatetime, string EndDatetime, long HospitalID, long ClinicID, string RowCount,int pageIndex, out int RecordCount)
        {
            List<RefundPatient> lstResult = new List<RefundPatient>();
            int Count = 0;
            try
            {
                string spName = "GetTodayRefundPatients";
                var param = new DynamicParameters();
                param.Add("@StartDatetime", StartDatetime);
                param.Add("@EndDatetime", EndDatetime);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@PageIndex", pageIndex);
                param.Add("@PageSize", RowCount);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<RefundPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<RefundPatient>();
                }
                Count = param.Get<int>("@RecordCount");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            RecordCount = Count;
            return lstResult;
        }
        public List<RefundPatient> GetTodayRefundPatientsSearch(string Fromdate, string Todate, string Search, string Days, string PatientType, string RowCount, int PageIndex, out int RecordCount, long HospitalID, long ClinicID)
        {
            List<RefundPatient> lstResult = new List<RefundPatient>();
            int Count = 0;
            try
            {
                string StrQuery = @"SET NOCOUNT ON; Select ROW_NUMBER() OVER(ORDER BY OH.OrderID desc) AS SNO,P.PatSeqID as PatSeqID,
                                    P.PatientID as PatientID,P.FirstName as FirstName,P.SecondName as SecondName,
                                    case when S.Title is null then P.FirstName+' '+IsNull(P.SecondName,'')         
                                     else S.Title+'.'+P.FirstName+' '+IsNull(P.SecondName,'') end as PatientName,               
                                    0 as DoctorID,'' as VisitID, CONVERT(varchar,OH.CreateDt,103) as OrderDate,
                                    OH.OrderID  as OrderID,
                                    OH.OP_RefundAmt-OH.OP_Current_Refund as Refund, ISNULL(OH.PatOrderID,'') as PatOrderID,OH.Ord_nettotal    
                                    INTO #Results From Patient P 
                               
                                    INNER JOIN dbo.OrderHeader OH ON OH.OrderPatID=P.PatientID
                                    LEFT JOIN salutationsMaster S ON S.SeqId=P.Salutation                                   
                                    where  OH.IsOrderActive=1 and OH.OP_RefundAmt-OH.OP_Current_Refund!=0 and (OH.IsCreditBill = 0 or OH.IsCreditBill is null) and P.HospitalID=" + HospitalID + "  and OH.ClinicID=" + ClinicID + "";

                if (Search != "" && Search != null)
                {
                    StrQuery += @" and (P.PatientID LIKE '%" + Search + @"%' 

                                 OR OH.OrderID LIKE '%" + Search + @"%' 
                                 OR OH.PatOrderID LIKE '%" + Search + @"%' 
                                OR P.FirstName LIKE '%" + Search + @"%'
                                OR P.SecondName LIKE '%" + Search + @"%'

                                OR (CONCAT(P.FirstName, ' ', P.SecondName) LIKE '%" + Search + @"%')) ";
                }
                if (Fromdate != "" && Todate != "" && Fromdate != null && Todate != null)
                {
                    StrQuery += @" and OH.CreateDt>='" + Fromdate + "' and OH.CreateDt<='" + Todate + "'";
                }
                StrQuery += @" Order By OH.OrderID desc ";

                StrQuery += @"SELECT @RecordCount = COUNT(*) FROM #Results 
                                  SELECT * FROM #Results 
                                  WHERE SNO BETWEEN(@PageIndex -1) * @PageSize + 1 AND(((@PageIndex -1) * @PageSize + 1) + @PageSize) - 1 
                                  DROP TABLE #Results ";


                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTerm", Search);
                param.Add("@FromDate", Fromdate);
                param.Add("@ToDate", Todate);
                param.Add("@PageIndex", PageIndex);
                param.Add("@PageSize", RowCount);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = connection.Query<RefundPatient>(StrQuery, param, commandType: CommandType.Text).AsList<RefundPatient>();
                }
                Count = param.Get<int>("@RecordCount");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            RecordCount = Count;
            return lstResult;
        }
        public List<TestBinding> GetTestDetails(long HospitalID, long OrderID, string PatientID)
        {
            List<TestBinding> lstResult = new List<TestBinding>();
            try
            {
                string spName = "GetTestDetails";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@OrderID", OrderID);
                param.Add("@PatientID", PatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestBinding>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestBinding>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ClinicMaster> GetClinicIsBedCalc(long HospitalID, long ClinicID)
        {
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            try
            {
                string spName = "GetClinicIsBedCalc";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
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

        public List<ClinicMaster> GetClinicIsactiveDetails(long HospitalID, long ClinicID)
        {
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            try
            {
                string spName = "GetClinicIsactiveDetails";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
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
        public List<IPBillandAdvDtl> GetIpOrderandAdvanceAmtByAdmitID(int AdmintID, long HospitalID)
        {
            List<IPBillandAdvDtl> lstResult = new List<IPBillandAdvDtl>();
            try
            {
                string spName = "GetIpOrderandAdvanceAmtByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ADMISSIONID", AdmintID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPBillandAdvDtl>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPBillandAdvDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPOrderDtl> GetAllIporderDtlbyAdmitID(int AdmintID, long HospitalID)
        {
            List<IPOrderDtl> lstResult = new List<IPOrderDtl>();
            try
            {
                string spName = "GetAllIporderDtlbyAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_PatAdmissionID", AdmintID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPOrderDtl>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPOrderDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPOrderDtl> GetIPOrderDtlByOrderNo(int OrderID)
        {
            List<IPOrderDtl> lstResult = new List<IPOrderDtl>();
            try
            {
                string spName = "GetIPOrderDtlByOrderNo";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ORDERID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPOrderDtl>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPOrderDtl>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #region Raffi
        public bool UpdateOrderHeader(OrderHeader order)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateOrderHeader";
                var param = new DynamicParameters();
                param.Add("@OrderID", order.OrderID);
                param.Add("@OrderPatID", order.OrderPatID);
                param.Add("@VisitID", order.VisitID);
                param.Add("@OrderType", order.OrderType);
                param.Add("@OrderDocCode", order.OrderDocCode);
                param.Add("@IsOrderActive", order.IsOrderActive);
                param.Add("@Ord_Grandtotal", order.Ord_Grandtotal);
                param.Add("@Ord_Granddiscount", order.Ord_Granddiscount);
                param.Add("@Ord_GranddistypeID", order.Ord_GranddistypeID);
                param.Add("@Ord_nettotal", order.Ord_nettotal);
                param.Add("@Finyear", order.Finyear);
                param.Add("@RECIEVEDAMT", order.RECIEVEDAMT);
                param.Add("@PENDINGTOPAY", order.PENDINGTOPAY);
                param.Add("@HospitalID", order.HospitalID);
                param.Add("@Currentpendingamount", order.Currentpendingamount);
                param.Add("@IsSentforAuthorise", order.IsSentforAuthorise);
                param.Add("@AuthoriseUserCode", order.AuthoriseUserCode);
                param.Add("@OP_RefundAmt", order.OP_RefundAmt);
                param.Add("@OP_Current_Refund", order.OP_Current_Refund);
                param.Add("@CreateDt", order.CreateDt);
                param.Add("@CreatedBy", order.CreatedBy);
                param.Add("@ModifyDt", order.ModifyDt);
                param.Add("@ModifiedBy", order.@ModifiedBy);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        order.OrderID = Convert.ToInt64(retValue);
                        isResult = order.OrderID > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public long CheckTestIDExist(long TestID, long OrderID)
        {
            long Result = 0;
            try
            {
                string SpName = "CheckTestIDExist";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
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
        public long IPCheckTestIDExist(long TestID, long OrderID)
        {
            long Result = 0;
            try
            {
                string SpName = "IPCheckTestIDExist";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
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
        public int UpdateOrderDeatils(OrderDetails orderDetails)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateOrderDeatils";
                var param = new DynamicParameters();
                param.Add("@OrderId", orderDetails.OrderId);
                param.Add("@TestID", orderDetails.TestID);
                param.Add("@DoctorID", orderDetails.DoctorID);
                param.Add("@DepartmentID", orderDetails.DepartmentID);
                param.Add("@IsOrderListActive", orderDetails.IsOrderListActive);
                param.Add("@CreatedDt", orderDetails.CreatedDt);
                param.Add("@CreatedBy", orderDetails.CreatedBy);
                param.Add("@ModifiedDt", orderDetails.ModifiedDt);
                param.Add("@ModifiedBy", orderDetails.ModifiedBy);
                param.Add("@ISStat", orderDetails.ISStat);
                param.Add("@Ordqty", orderDetails.Ordqty);
                param.Add("@Ordprice", orderDetails.Ordprice);
                param.Add("@Orddiscount", orderDetails.Orddiscount);
                param.Add("@Ordtotal", orderDetails.Ordtotal);
                param.Add("@HospitalID", orderDetails.HospitalID);
                param.Add("@PackageID", orderDetails.PackageID);
                param.Add("@ModifiedBy", orderDetails.@ModifiedBy);
                param.Add("@PerformingDoctorID", orderDetails.PerformingDoctorID);
                param.Add("@RefferalDoctorID", orderDetails.RefferalDoctorID);
                param.Add("@PerformingDoctorAmt", orderDetails.PerformingDoctorAmt);
                param.Add("@RefferalDoctorAmt", orderDetails.RefferalDoctorAmt);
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
        public int UpdateOrderPayment(OrderPayments orderPayments)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateOrderPayment";
                var param = new DynamicParameters();
                param.Add("@OrderID", orderPayments.OrderID);
                param.Add("@CashReceivedAmt", orderPayments.CashReceivedAmt);
                param.Add("@CreditCardAmt", orderPayments.CreditCardAmt);
                param.Add("@DebitCardAmt", orderPayments.DebitCardAmt);
                param.Add("@ThroughBankAmt", orderPayments.ThroughBankAmt);
                param.Add("@ChequeAmt", orderPayments.ChequeAmt);
                param.Add("@CreditCardNumber", orderPayments.CreditCardNumber);
                param.Add("@DebitCardNumber", orderPayments.DebitCardNumber);
                param.Add("@CreditCardTransactionID", orderPayments.CreditCardTransactionID);
                param.Add("@DebitCardTransactionID", orderPayments.DebitCardTransactionID);
                param.Add("@BankName", orderPayments.BankName);
                param.Add("@BankTransactionID", orderPayments.BankTransactionID);
                param.Add("@ChequeNo", orderPayments.ChequeNo);
                param.Add("@ChequeDate", orderPayments.ChequeDate);
                param.Add("@IsActive", orderPayments.IsActive);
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
        public long CreateNewDueHeader(DueHeader order)
        {
            long isResult = 0;
            try
            {
                string spName = "CreateNewDueHeader";
                var param = new DynamicParameters();
                param.Add("@Due_VoucherID", order.Due_VoucherID);
                param.Add("@Due_PatientId", order.Due_PatientId);
                param.Add("@Due_OrderID", order.Due_OrderID);
                param.Add("@Due_CollectedAmt", order.Due_CollectedAmt);
                param.Add("@Due_DiscountAmt", order.Due_DiscountAmt);
                param.Add("@Due_NetAmt", order.Due_NetAmt);
                param.Add("@Due_PendingAmt", order.Due_PendingAmt);
                param.Add("@Due_Bycash", order.Due_Bycash);
                param.Add("@Due_ByCCard", order.Due_ByCCard);
                param.Add("@Due_ByDCard", order.Due_ByDCard);
                param.Add("@Due_ByBank", order.Due_ByBank);
                param.Add("@Due_ByCheque", order.Due_ByCheque);
                param.Add("@Due_CreditCardNo", order.Due_CreditCardNo);
                param.Add("@Due_DebitCardNo", order.Due_DebitCardNo);
                param.Add("@Due_BankTransactionID", order.Due_BankTransactionID);
                param.Add("@Due_ChequeNo", order.Due_ChequeNo);
                param.Add("@Due_CollectedBy", order.Due_CollectedBy);
                param.Add("@Due_CollectedDatetime", order.Due_CollectedDatetime);
                param.Add("@Due_HospitalID", order.Due_HospitalID);
                param.Add("@Due_IsActive", order.Due_IsActive);
                param.Add("@PatType", order.PatType);
                param.Add("@Due_PatOrderID", order.Due_PatOrderID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        isResult = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return isResult;
        }
        public long CreateNewDueDetail(DueDetail order)
        {
            long isResult = 0;
            try
            {
                string spName = "CreateNewDueDetail";
                var param = new DynamicParameters();
                param.Add("@Due_HeaderID", order.Due_HeaderID);
                param.Add("@Due_OrderID", order.Due_OrderID);
                param.Add("@Due_VoucherID", order.Due_VoucherID);
                param.Add("@Due_CollectAmt", order.Due_CollectAmt);
                param.Add("@Due_IsActive", order.Due_IsActive);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        isResult = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool UpdateOrderPendngAmt(decimal PendingAmt, long OrderID)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateOrderPendngAmt";
                var param = new DynamicParameters();
                param.Add("@PendingAmt", PendingAmt);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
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
        public bool UpdateOrderPendngAmtType(decimal PendingAmt,decimal due_discount, long OrderID, decimal CashReceivedAmt, decimal CreditCardAmt, decimal DebitCardAmt, decimal ThroughBankAmt, decimal ChequeAmt)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateOrderPendngAmtType";
                var param = new DynamicParameters();
                param.Add("@PendingAmt", PendingAmt);
                param.Add("@Due_discount", due_discount);
                param.Add("@CashReceivedAmt", CashReceivedAmt);
                param.Add("@CreditCardAmt", CreditCardAmt);
                param.Add("@DebitCardAmt", DebitCardAmt);
                param.Add("@ThroughBankAmt", ThroughBankAmt);
                param.Add("@ChequeAmt", ChequeAmt);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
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
        public List<DueHeader> GetDueOrderslist(long OrderID, long HospitalID)
        {
            List<DueHeader> list = new List<DueHeader>();
            try
            {
                string spName = "GetDueOrderslist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DueHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<DueHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<DueHeader> GetOPDueOrderslist(long OrderID, long HospitalID)
        {
            List<DueHeader> list = new List<DueHeader>();
            try
            {
                string spName = "GetOPDueOrderslist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DueHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<DueHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<DueHeader> GetIPDueOrderPrintlist(long OrderID, long HospitalID)
        {
            List<DueHeader> list = new List<DueHeader>();
            try
            {
                string spName = "GetIPDueOrderPrintlist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DueHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<DueHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        //----IPDUELIST
        /*public List<DueHeader>GetIPDueOrderslist (long OrderID, long HospitalID)
        {
            List<DueHeader> list = new List<DueHeader>();
            try
            {
                string spName = "GetIPDueOrderslist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DueHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<DueHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }*/

        public List<DuePatient> GetDuePatients(string StartDate,string EndDate, long HospitalID, long ClinicID, string PatType, string RowCount,int pageIndex, out int RecordCount, string Search)
        {
            List<DuePatient> lstResult = new List<DuePatient>();
            int Count = 0;
            try
            {
                string spName = "GetDuePatients";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@Search", Search);
                param.Add("@PageIndex", pageIndex);
                param.Add("@PageSize", RowCount);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DuePatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<DuePatient>();
                }
                Count = param.Get<int>("@RecordCount");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            RecordCount = Count;
            return lstResult;
        }
        public List<DuePatient> GetDuePatientsSearch(string StartDate,string EndDate, long HospitalID, string Search, long ClinicID)
        {
            List<DuePatient> lstResult = new List<DuePatient>();
            try
            {
                string spName = "GetDuePatientsSearch";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DuePatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<DuePatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public string GetServiceCategory(long TestID, long HospitalID)
        {
            string Result = "";
            try
            {
                string SpName = "GetServiceCategory";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = retValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public bool CheckTestIDExistToday(long TestID, long HospitalID, string StartDate, string EndDate, string PatientID)
        {
            bool Result = false;
            try
            {
                string SpName = "CheckTestIDExistToday";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@PatientID", PatientID);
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
        public bool CheckTestIDExistTodayIP(long TestID, long HospitalID, string StartDate, string EndDate, string PatientID)
        {
            bool Result = false;
            try
            {
                string SpName = "CheckTestIDExistTodayIP";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@PatientID", PatientID);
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
        #endregion

        #region OrderEntry Screen
        public bool CreateNewOrderHeader(OrderHeader order)
        {
            bool isResult = false;
            string spName = "CreateNewOrderHeader";
            var param = new DynamicParameters();
            param.Add("@PatOrderID", order.PatOrderID);
            param.Add("@OrderPatID", order.OrderPatID);
            param.Add("@VisitID", order.VisitID);
            param.Add("@OrderType", order.OrderType);
            param.Add("@OrderDocCode", order.OrderDocCode);
            param.Add("@IsOrderActive", order.IsOrderActive);
            param.Add("@Ord_Grandtotal", order.Ord_Grandtotal);
            param.Add("@Ord_Granddiscount", order.Ord_Granddiscount);
            param.Add("@granddiscount", order.granddiscount);
            param.Add("@Ord_GranddistypeID", order.Ord_GranddistypeID);
            param.Add("@Ord_nettotal", order.Ord_nettotal);
            param.Add("@Finyear", order.Finyear);
            param.Add("@RECIEVEDAMT", order.RECIEVEDAMT);
            param.Add("@PENDINGTOPAY", order.PENDINGTOPAY);
            param.Add("@HospitalID", order.HospitalID);
            param.Add("@Currentpendingamount", order.Currentpendingamount);
            param.Add("@IsSentforAuthorise", order.IsSentforAuthorise);
            param.Add("@AuthoriseUserCode", order.AuthoriseUserCode);
            param.Add("@OP_RefundAmt", order.OP_RefundAmt);
            param.Add("@OP_Current_Refund", order.OP_Current_Refund);
            param.Add("@CreateDt", order.CreateDt);
            param.Add("@CreatedBy", order.CreatedBy);
            param.Add("@ModifyDt", order.ModifyDt);
            param.Add("@ModifiedBy", order.ModifiedBy);
            param.Add("@IsCreditBill", order.IsCreditBill);
            param.Add("@CorporateId", order.CorporateId);
            param.Add("@IsCompanyBill", order.IsCompanyBill);
            param.Add("@GroupId", order.GroupId);
            param.Add("@IsCorporateBill", order.IsCorporateBill);
            param.Add("@AgreementDate", order.AgreementDate);
            param.Add("@AgreementTime", order.AgreementTime);
            param.Add("@ServiceFromDate", order.ServiceFromDate);
            param.Add("@ServiceToDate", order.ServiceToDate);
            param.Add("@Procedurename", order.Procdurename);
            param.Add("@OTReferenceID", order.OTReferenceID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    order.OrderID = Convert.ToInt64(retValue);
                    isResult = order.OrderID > 0;
                }
            }
            return isResult;
        }
        public int CreateNewOrderDeatils(OrderDetails orderDetails)
        {
            int Result = 0;
            string spName = "CreateNewOrderDeatils";
            var param = new DynamicParameters();
            param.Add("@OrderId", orderDetails.OrderId);
            param.Add("@PatOrderID", orderDetails.PatOrderID);
            param.Add("@TestID", orderDetails.TestID);
            param.Add("@DoctorID", orderDetails.DoctorID);
            param.Add("@DepartmentID", orderDetails.DepartmentID);
            param.Add("@IsOrderListActive", orderDetails.IsOrderListActive);
            param.Add("@CreatedDt", orderDetails.CreatedDt);
            param.Add("@CreatedBy", orderDetails.CreatedBy);
            param.Add("@ModifiedDt", orderDetails.ModifiedDt);
            param.Add("@ModifiedBy", orderDetails.ModifiedBy);
            param.Add("@ISStat", orderDetails.ISStat);
            param.Add("@Ordqty", orderDetails.Ordqty);
            param.Add("@Ordprice", orderDetails.Ordprice);
            param.Add("@Orddiscount", orderDetails.Orddiscount);
            param.Add("@Ordtotal", orderDetails.Ordtotal);
            param.Add("@HospitalID", orderDetails.HospitalID);
            param.Add("@PackageID", orderDetails.PackageID);
            param.Add("@ModifiedBy", orderDetails.ModifiedBy);
            param.Add("@PerformingDoctorID", orderDetails.PerformingDoctorID);
            param.Add("@RefferalDoctorID", orderDetails.RefferalDoctorID);
            param.Add("@PerformingDoctorAmt", orderDetails.PerformingDoctorAmt);
            param.Add("@RefferalDoctorAmt", orderDetails.RefferalDoctorAmt);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public int CreateNewOrderPayment(OrderPayments orderPayments)
        {
            int Result = 0;
            string spName = "CreateNewOrderPayment";
            var param = new DynamicParameters();
            param.Add("@OrderID", orderPayments.OrderID);
            param.Add("@CashReceivedAmt", orderPayments.CashReceivedAmt);
            param.Add("@CreditCardAmt", orderPayments.CreditCardAmt);
            param.Add("@DebitCardAmt", orderPayments.DebitCardAmt);
            param.Add("@ThroughBankAmt", orderPayments.ThroughBankAmt);
            param.Add("@ChequeAmt", orderPayments.ChequeAmt);
            param.Add("@CreditCardNumber", orderPayments.CreditCardNumber);
            param.Add("@DebitCardNumber", orderPayments.DebitCardNumber);
            param.Add("@CreditCardTransactionID", orderPayments.CreditCardTransactionID);
            param.Add("@DebitCardTransactionID", orderPayments.DebitCardTransactionID);
            param.Add("@BankName", orderPayments.BankName);
            param.Add("@BankTransactionID", orderPayments.BankTransactionID);
            param.Add("@ChequeNo", orderPayments.ChequeNo);
            param.Add("@ChequeDate", orderPayments.ChequeDate);
            param.Add("@IsActive", orderPayments.IsActive);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public List<TestBinding> GetOrderTestBySearch(string SearchTearm, long HospitalID)
        {
            List<TestBinding> lstResult = new List<TestBinding>();
            try
            {
                string spName = "GetOrderTestBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTearm", SearchTearm);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestBinding>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestBinding>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<TestBinding> GetCorporateOrderTestBySearch(string SearchTearm, long HospitalID)
        {
            List<TestBinding> lstResult = new List<TestBinding>();
            try
            {
                string spName = "GetCorporateOrderTestBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTearm", SearchTearm);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestBinding>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestBinding>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestOrderBinding> GetOrderTestByTestID(long TestId, long HospitalID, string Gender)
        {
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            try
            {
                string spName = "GetOrderTestByTestID";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Gender", Gender);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestOrderBinding>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestOrderBinding>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestOrderBinding> GetHospitalServiceActive(long TestId, long HospitalID, string Gender)
        {
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            try
            {
                string spName = "GetHospitalServiceActive";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Gender", Gender);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestOrderBinding>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestOrderBinding>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientCurrentPayments> GetOrderDueRefundAmountByPatID(string PatientId)
        {
            List<PatientCurrentPayments> lstResult = new List<PatientCurrentPayments>();
            try
            {
                string spName = "GetOrderDueRefundAmountByPatID";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientCurrentPayments>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientCurrentPayments>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PackageHeader> GetPackageBySearch(string SearchTearm, long HospitalID)
        {
            List<PackageHeader> lstResult = new List<PackageHeader>();
            try
            {
                string spName = "GetPackageBySearch";
                var param = new DynamicParameters();
                param.Add("@SearchTearm", SearchTearm);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PackageHeader>(spName, param, commandType: CommandType.StoredProcedure).AsList<PackageHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestOrderBinding> GetOrderTestByPackageID(long PakckageID, long HospitalID)
        {
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            try
            {
                string spName = "GetOrderTestByPackageID";
                var param = new DynamicParameters();
                param.Add("@PakckageID", PakckageID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestOrderBinding>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestOrderBinding>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdateAfterOrderCreate(int Staus, int HISOrderID, string VisitID)
        {
            int Result = 0;
            string spName = "UpdateAfterOrderCreate";
            var param = new DynamicParameters();
            param.Add("@Status", Staus);
            param.Add("@HIS_Orderid", HISOrderID);
            param.Add("@VisitID", VisitID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public List<TestView> GetTestStatus(long TestID)
        {
            List<TestView> list = new List<TestView>();
            try
            {
                string spName = "GetTestStatus";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public int CreateNewLabOrderDeatils(LaborderDetails orderDetails)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewLabOrderDeatils";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", orderDetails.LIS_ORDERID);
                param.Add("@LIS_VISITID", orderDetails.LIS_VISITID);
                param.Add("@LIS_TESTID", orderDetails.LIS_TESTID);
                param.Add("@LIS_PROFILEID", orderDetails.LIS_PROFILEID);
                param.Add("@LIS_PACKAGEID", orderDetails.LIS_PACKAGEID);
                param.Add("@LIS_DEPTID", orderDetails.LIS_DEPTID);
                param.Add("@LIS_BARCODEID", orderDetails.LIS_BARCODEID);
                param.Add("@LIS_SAMPLETYPEID", orderDetails.LIS_SAMPLETYPEID);
                param.Add("@LIS_CONTAINERID", orderDetails.LIS_CONTAINERID);
                //param.Add("@LIS_SAMPLECOLLECTED", orderDetails.LIS_SAMPLECOLLECTED);
                //param.Add("@LIS_SAMPLECOLLECTEDBY", orderDetails.LIS_SAMPLECOLLECTEDBY);
                //param.Add("@LIS_SAMPLECOLLECTEDDTTM", orderDetails.LIS_SAMPLECOLLECTEDDTTM);
                //param.Add("@LIS_BARCODEPRINTCOUNT", orderDetails.LIS_BARCODEPRINTCOUNT);
                //param.Add("@LIS_SAMPLERECEIVED", orderDetails.LIS_SAMPLERECEIVED);
                //param.Add("@LIS_SAMPLERECEIVEDBY", orderDetails.LIS_SAMPLERECEIVEDBY);
                //param.Add("@LIS_SAMPLERECEIVEDDTTM", orderDetails.LIS_SAMPLERECEIVEDDTTM);
                //param.Add("@LIS_SAMPLEDISCARD", orderDetails.LIS_SAMPLEDISCARD);
                //param.Add("@LIS_SAMPLEDISCAREDBY", orderDetails.LIS_SAMPLEDISCAREDBY);
                //param.Add("@LIS_SAMPLEDISCAREDDTTM", orderDetails.LIS_SAMPLEDISCAREDDTTM);
                //param.Add("@LIS_SAMPLEDISCARDCOMMENT", orderDetails.LIS_SAMPLEDISCARDCOMMENT);
                //param.Add("@LIS_SAMPLESTATUSFLAG", orderDetails.LIS_SAMPLESTATUSFLAG);
                param.Add("@LIS_ISStat", orderDetails.LIS_ISStat);
                //param.Add("@LIS_ISSAMPLERECOLLECTED", orderDetails.LIS_ISSAMPLERECOLLECTED);
                //param.Add("@LIS_SAMPLERECOLLECTDTTM", orderDetails.LIS_SAMPLERECOLLECTDTTM);
                //param.Add("@LIS_SAMPLERECOLLECTEDBY", orderDetails.LIS_SAMPLERECOLLECTEDBY);
                //param.Add("@LIS_SAMPLECANCELFLAG", orderDetails.LIS_SAMPLECANCELFLAG);
                param.Add("@HospitalID", orderDetails.HospitalID);
                //param.Add("@LIS_HistoFlag", orderDetails.LIS_HistoFlag);
                //param.Add("@HL7_Generated_Flag", orderDetails.HL7_Generated_Flag);
                //param.Add("@LIS_Outsource_Flag", orderDetails.LIS_Outsource_Flag);
                //param.Add("@LIS_Micro_Flag", orderDetails.LIS_Micro_Flag);
                param.Add("@HIS_CreatDt", orderDetails.HIS_CreatDt);
                param.Add("@CreatedBy", orderDetails.CreatedBy);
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
        public int CreateNewLandingScreenDeatils(LandingScreen orderDetails)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewLandingScreenDeatils";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", orderDetails.LIS_ORDERID);
                param.Add("@LIS_VISITID", orderDetails.LIS_VISITID);
                param.Add("@LIS_TOTALSAMPLE", orderDetails.LIS_TOTALSAMPLE);
                param.Add("@LIS_PENDINGSAMPLE", orderDetails.LIS_PENDINGSAMPLE);
                param.Add("@HospitalID", orderDetails.HospitalID);
                param.Add("@HIS_CreatDt", orderDetails.HIS_CreatDt);
                param.Add("@CreatedBy", orderDetails.CreatedBy);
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
        public int CreateNewRadiologyLandingScreenDeatils(LandingScreen orderDetails)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewRadiologyLandingScreenDeatils";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", orderDetails.LIS_ORDERID);
                param.Add("@LIS_VISITID", orderDetails.LIS_VISITID);
                param.Add("@LIS_TOTALSAMPLE", orderDetails.LIS_TOTALSAMPLE);
                param.Add("@LIS_PENDINGSAMPLE", orderDetails.LIS_PENDINGSAMPLE);
                param.Add("@HospitalID", orderDetails.HospitalID);
                param.Add("@HIS_CreatDt", orderDetails.HIS_CreatDt);
                param.Add("@CreatedBy", orderDetails.CreatedBy);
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
        public int CreateNewNumericResultDeatils(NumericResult orderDetails)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewNumericResultDeatils";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", orderDetails.LIS_ORDERID);
                param.Add("@LIS_TESTID", orderDetails.LIS_TESTID);
                param.Add("@LIS_PROFILEID", orderDetails.LIS_PROFILEID);
                param.Add("@LIS_PACKAGEID", orderDetails.LIS_PACKAGEID);
                param.Add("@HospitalID", orderDetails.HospitalID);
                param.Add("@LIS_CREATEBY", orderDetails.LIS_CREATEBY);
                param.Add("@CREATEDDTTM", orderDetails.CREATEDDTTM);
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
        public int CreateNewRadiologyNumericResultDeatils(NumericResult orderDetails)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewRadiologyNumericResultDeatils";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", orderDetails.LIS_ORDERID);
                param.Add("@LIS_TESTID", orderDetails.LIS_TESTID);
                param.Add("@LIS_PROFILEID", orderDetails.LIS_PROFILEID);
                param.Add("@LIS_PACKAGEID", orderDetails.LIS_PACKAGEID);
                param.Add("@HospitalID", orderDetails.HospitalID);
                param.Add("@LIS_CREATEBY", orderDetails.LIS_CREATEBY);
                param.Add("@CREATEDDTTM", orderDetails.CREATEDDTTM);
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
        public List<TestView> GetProfileTestDetails(long ProfileID, long HospitalID)
        {
            List<TestView> list = new List<TestView>();
            try
            {
                string spName = "GetProfileTestDetails";
                var param = new DynamicParameters();
                param.Add("@ProfileID", ProfileID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public long GetProfileIDByTestID(long TestID)
        {
            long Result = 0;
            try
            {
                string SpName = "GetProfileIdByTestId";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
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
        public List<TestView> GetPackageTestDetails(long PackageID, long HospitalID)
        {
            List<TestView> list = new List<TestView>();
            try
            {
                string spName = "GetPackageTestDetails";
                var param = new DynamicParameters();
                param.Add("@PackageID", PackageID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public bool CreateNewIPOrder(IPOrderHeader iPOrder)
        {
            bool isResult = false;
            try
            {
                string spName = "CreateNewIPOrder";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ORDERStartDate", iPOrder.HIS_IP_ORDERStartDate);
                param.Add("@HIS_IP_PatOrderID", iPOrder.HIS_IP_PatOrderID);
                param.Add("@HIS_IP_OrderPatID", iPOrder.HIS_IP_OrderPatID);
                param.Add("@HIS_IP_ADMISSIONID", iPOrder.HIS_IP_ADMISSIONID);
                param.Add("@HIS_IP_ORDERTYPE", iPOrder.HIS_IP_ORDERTYPE);
                param.Add("@HIS_IP_OrderDt", iPOrder.HIS_IP_OrderDt);
                param.Add("@HIS_IP_ORDER_PayFlag", iPOrder.HIS_IP_ORDER_PayFlag);
                param.Add("@HIS_IP_FirstAdmitBedID", iPOrder.HIS_IP_FirstAdmitBedID);
                param.Add("@HIS_IP_CurrentBedID", iPOrder.HIS_IP_CurrentBedID);
                param.Add("@HIS_IP_OrderIsActive", iPOrder.HIS_IP_OrderIsActive);
                param.Add("@PH_Grand_total", iPOrder.PH_Grand_total);
                param.Add("@HospitalID", iPOrder.HospitalID);
                param.Add("@PH_Bill_no", iPOrder.PH_Bill_no);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        iPOrder.HIS_IP_ORDERID = Convert.ToInt32(retValue);
                        isResult = iPOrder.HIS_IP_ORDERID > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int CreateNewIP_OrderDtl(IPOrderDtl iPOrderDtl)
        {
            int Result = 0;

            try
            {
                string spName = "CreateNewIP_OrderDtl";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_PatAdmissionID", iPOrderDtl.HIS_IP_PatAdmissionID);
                param.Add("@HIS_IP_ORDERID", iPOrderDtl.HIS_IP_ORDERID);
                param.Add("@HIS_IP_PatOrderID", iPOrderDtl.HIS_IP_PatOrderID);
                param.Add("@HIS_IP_BedID_whileOrder", iPOrderDtl.HIS_IP_BedID_whileOrder);
                param.Add("@HIS_IP_ORDER_TestID", iPOrderDtl.HIS_IP_ORDER_TestID);
                param.Add("@HIS_IP_Order_Trans_Dt", iPOrderDtl.HIS_IP_Order_Trans_Dt);
                param.Add("@HIS_IP_ORDER_isStat", iPOrderDtl.HIS_IP_ORDER_isStat);
                param.Add("@HIS_IP_OrdQty", iPOrderDtl.HIS_IP_OrdQty);
                param.Add("@HIS_IP_OrdPrice", iPOrderDtl.HIS_IP_OrdPrice);
                param.Add("@HIS_IP_Ord_RowTotal", iPOrderDtl.HIS_IP_Ord_RowTotal);
                param.Add("@HIS_IP_ORDER_CancelFlag", iPOrderDtl.HIS_IP_ORDER_CancelFlag);
                param.Add("@HIS_IP_OrderCreatedUserCode", iPOrderDtl.HIS_IP_OrderCreatedUserCode);
                param.Add("@HIS_IP_OrderCreatedDttime", iPOrderDtl.HIS_IP_OrderCreatedDttime);
                param.Add("@ISPACKAGE", iPOrderDtl.ISPACKAGE);
                param.Add("@UPDATE_USER", iPOrderDtl.UPDATE_USER);
                param.Add("@UPDATE_DATETIME", iPOrderDtl.UPDATE_DATETIME);
                param.Add("@HIS_OP_Orderid", iPOrderDtl.HIS_OP_Orderid);
                param.Add("@HIS_IP_Order_DocID", iPOrderDtl.HIS_IP_Order_DocID);
                param.Add("@IsInsurance", iPOrderDtl.IsInsurance);
                param.Add("@InsuranceID", iPOrderDtl.InsuranceID);
                param.Add("@IsCompany", iPOrderDtl.IsCompany);
                param.Add("@CompanyID", iPOrderDtl.CompanyID);
                param.Add("@DoctorID", iPOrderDtl.DoctorID);
                param.Add("@DoctorAmt", iPOrderDtl.DoctorAmt);
                param.Add("@PharmacyDetailId", iPOrderDtl.PharmacyDetailId);
                param.Add("@ProcedureName", iPOrderDtl.ProcedureName);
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
        public int UpdateIP_OrderDtl(IPOrderDtl iPOrderDtl)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateIP_OrderDtl";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_PatAdmissionID", iPOrderDtl.HIS_IP_PatAdmissionID);
                param.Add("@HIS_IP_ORDERID", iPOrderDtl.HIS_IP_ORDERID);
                param.Add("@HIS_IP_ORDER_TestID", iPOrderDtl.HIS_IP_ORDER_TestID);
                param.Add("@HIS_IP_ORDER_isStat", iPOrderDtl.HIS_IP_ORDER_isStat);
                param.Add("@HIS_IP_OrdQty", iPOrderDtl.HIS_IP_OrdQty);
                param.Add("@HIS_IP_OrdPrice", iPOrderDtl.HIS_IP_OrdPrice);
                param.Add("@HIS_IP_Ord_RowTotal", iPOrderDtl.HIS_IP_Ord_RowTotal);
                param.Add("@HIS_IP_ORDER_CancelFlag", iPOrderDtl.HIS_IP_ORDER_CancelFlag);
                param.Add("@UPDATE_USER", iPOrderDtl.UPDATE_USER);
                param.Add("@UPDATE_DATETIME", iPOrderDtl.UPDATE_DATETIME);
                param.Add("@DoctorID", iPOrderDtl.DoctorID);
                param.Add("@DoctorAmt", iPOrderDtl.DoctorAmt);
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
        public List<AdmissionInfo> GetAdmissionInfoByPatID(string PatientID, long HospitalID)
        {
            List<AdmissionInfo> list = new List<AdmissionInfo>();
            try
            {
                string spName = "GetAdmissionInfoByPatID";
                var param = new DynamicParameters();
                param.Add("@HIS_PatientID", PatientID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<AdmissionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<AdmissionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<AdmissionInfo> GetAdmissionInfoByAdmitID(long AdmitID, long HospitalID)
        {
            List<AdmissionInfo> list = new List<AdmissionInfo>();
            try
            {
                string spName = "GetAdmissionInfoByAdmitID";
                var param = new DynamicParameters();
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<AdmissionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<AdmissionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public long GetAdvanceTotalByAdmitID(int AdmitID, long HospitalID)
        {
            long Result = 0;
            try
            {
                string SpName = "GetAdvanceTotalByAdmitID";
                var param = new DynamicParameters();
                param.Add("@AdmissionID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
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
        public long GetIPTotalOrderAmtByAdmitID(int AdmitID, long HospitalID)
        {
            long Result = 0;
            try
            {
                string SpName = "GetIPTotalOrderAmtByAdmitID";
                var param = new DynamicParameters();
                param.Add("@AdmissionID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(SpName, param, commandType: CommandType.StoredProcedure);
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
        public int DeleteOrderByOrderID(int OrderID)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteOrderByOrderID";
                var param = new DynamicParameters();
                param.Add("@OrderId", OrderID);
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
        public int UpdateIporderDtlByTransID(IPOrderDtl iPOrderDtl)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateIporderDtlByTransID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ORDER_TRANSID", iPOrderDtl.HIS_IP_ORDER_TRANSID);
                param.Add("@HIS_IP_OrdQty", iPOrderDtl.HIS_IP_OrdQty);
                param.Add("@HIS_IP_OrdPrice", iPOrderDtl.HIS_IP_OrdPrice);
                param.Add("@HIS_IP_Ord_RowTotal", iPOrderDtl.HIS_IP_Ord_RowTotal);
                param.Add("@UPDATE_USER", iPOrderDtl.UPDATE_USER);
                param.Add("@UPDATE_DATETIME", iPOrderDtl.UPDATE_DATETIME);
                param.Add("@DiscountAmount", iPOrderDtl.DiscountAmount);
                param.Add("@DoctorID", iPOrderDtl.DoctorID);
                param.Add("@HIS_IP_Order_DocID", iPOrderDtl.HIS_IP_Order_DocID);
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
        public int UpdateIpOrderHdrByOrder(decimal NetAmt, int OrderId)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateIpOrderHdrByOrder";
                var param = new DynamicParameters();
                param.Add("@PH_Grand_total", NetAmt);
                param.Add("@HIS_IP_ORDERID", OrderId);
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
        public int UpdateIporderDtlBy_CshDtlId(IPOrderDtl iPOrderDtl)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateIporderDtlBy_CshDtlId";
                var param = new DynamicParameters();
                param.Add("@PharmacyDetailId", iPOrderDtl.PharmacyDetailId);
                param.Add("@HIS_IP_OrdQty", iPOrderDtl.HIS_IP_OrdQty);
                param.Add("@HIS_IP_Ord_RowTotal", iPOrderDtl.HIS_IP_Ord_RowTotal);
                param.Add("@UPDATE_USER", iPOrderDtl.UPDATE_USER);
                param.Add("@UPDATE_DATETIME", iPOrderDtl.UPDATE_DATETIME);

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
        #endregion

        #region Habib
        public int UpdateTestCancelDetails(OrderDetails orderDetails, bool IsRefundUpdate)
        {
            int row_affected = 0;
            try
            {
                string SpName = "UpdateTestCancelDetails";
                var param = new DynamicParameters();
                param.Add("@OrderID", orderDetails.OrderId);
                param.Add("@TestID", orderDetails.TestID);
                param.Add("@CancelReason", orderDetails.CancelReason);
                param.Add("@OrderAmount", orderDetails.TestAmount);
                param.Add("@ModifiedBy", orderDetails.ModifiedBy);
                param.Add("@ModifiedDt", orderDetails.ModifiedDt);
                param.Add("@IsRefundUpdate", IsRefundUpdate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        row_affected = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return row_affected;
        }
        public int UpdateDueTestCancelDetails(OrderDetails orderDetails,long GroupId, bool IsRefundUpdate)
        {
            int row_affected = 0;
            try
            {
                string SpName = "UpdateDueTestCancelDetails";
                var param = new DynamicParameters();
                param.Add("@OrderID", orderDetails.OrderId);
                param.Add("@TestID", orderDetails.TestID);
                param.Add("@CancelReason", orderDetails.CancelReason);
                param.Add("@OrderAmount", orderDetails.TestAmount);
                param.Add("@ModifiedBy", orderDetails.ModifiedBy);
                param.Add("@ModifiedDt", orderDetails.ModifiedDt);
                param.Add("@IsRefundUpdate", IsRefundUpdate);
                param.Add("@GroupId", GroupId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        row_affected = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return row_affected;
        }
        public int UpdateDueAndRefundAmount(OrderDetails orderDetails)
        {
            int row_affected = 0;
            try
            {
                string SpName = "UpdateDueAndRefundAmount";
                var param = new DynamicParameters();
                param.Add("@OrderID", orderDetails.OrderId);             
                param.Add("@OrderAmount", orderDetails.TestAmount);               
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        row_affected = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return row_affected;
        }

        public int UpdateCancelledTestsInNumericResult(OrderDetails orderDetails, long HospitalID)
        {
            int row_affected = 0;
            try
            {
                string SpName = "UpdateCancelledTestsInNumericResult";
                var param = new DynamicParameters();
                param.Add("@OrderID", orderDetails.OrderId);
                param.Add("@TestID", orderDetails.TestID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        row_affected = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return row_affected;
        }

        public int UpdateLandingScreenForCancelledTests(OrderDetails orderDetails, long HospitalID)
        {
            int row_affected = 0;
            try
            {
                string SpName = "UpdateLandingScreenForCancelledTests";
                var param = new DynamicParameters();
                param.Add("@OrderID", orderDetails.OrderId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        row_affected = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return row_affected;
        }

        public List<OrderDetails> GetOrderDetails(long OrderId)
        {
            List<OrderDetails> lst = new List<OrderDetails>();
            try
            {
                string SpName = "GetOrderDetailsById";
                var param = new DynamicParameters();
                param.Add("@OrderId", OrderId);
                using (IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = connection.Query<OrderDetails>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetOrderDetails " + ex.ToString());
            }

            return lst;
        }
        public long CreateNewRefund(Refund refund)
        {
            long result = 0;
            try
            {
                string SpName = "CreateNewRefund";
                var param = new DynamicParameters();
                param.Add("@OrderID", refund.OrderID);
                param.Add("@PatientId", refund.PatientId);
                param.Add("@Refund_CollectedAmt", refund.Refund_CollectedAmt);
                param.Add("@Refund_DiscountAmt", refund.Refund_DiscountAmt);
                param.Add("@RefundAmt", refund.RefundAmt);
                param.Add("@Refund_NetAmt", refund.Refund_NetAmt);
                param.Add("@Refund_PendingAmt", refund.Refund_PendingAmt);
                param.Add("@CASH_Payed", refund.CASH_Payed);
                param.Add("@CCARD_Payed", refund.CCARD_Payed);
                param.Add("@DCARD_Payed", refund.DCARD_Payed);
                param.Add("@Bank_Payed", refund.Bank_Payed);
                param.Add("@Cheque_Payed", refund.Cheque_Payed);
                param.Add("@CreditCardNo", refund.CreditCardNo);
                param.Add("@DebitCardNo", refund.DebitCardNo);
                param.Add("@CCardTransactionID", refund.CCardTransactionID);
                param.Add("@DCardTransactionID", refund.DCardTransactionID);
                param.Add("@BankName", refund.BankName);
                param.Add("@BankTransanctionID", refund.BankTransanctionID);
                param.Add("@ChequeNo", refund.ChequeNo);
                param.Add("@ChequeDate", refund.ChequeDate);
                param.Add("@HospitalID", refund.HospitalID);
                param.Add("@CreatedBy", refund.CreatedBy);
                param.Add("@CreatedDatetime", refund.CreatedDatetime);
                param.Add("@IsActive", refund.IsActive);
                param.Add("@PatOrderID", refund.PatOrderID);
                param.Add("@PatType", refund.PatType);
                param.Add("@RefundVoucherID", refund.RefundVoucherID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }

        public long CreateOrderCancelNewRefund(Refund refund)
        {
            long result = 0;
            try
            {
                string SpName = "CreateOrderCancelNewRefund";
                var param = new DynamicParameters();
                param.Add("@OrderID", refund.OrderID);
                param.Add("@PatientId", refund.PatientId);
                param.Add("@Refund_CollectedAmt", refund.Refund_CollectedAmt);
                param.Add("@Refund_DiscountAmt", refund.Refund_DiscountAmt);
                param.Add("@RefundAmt", refund.RefundAmt);
                param.Add("@Refund_NetAmt", refund.Refund_NetAmt);
                param.Add("@Refund_PendingAmt", refund.Refund_PendingAmt);
                param.Add("@CASH_Payed", refund.CASH_Payed);
                param.Add("@CCARD_Payed", refund.CCARD_Payed);
                param.Add("@DCARD_Payed", refund.DCARD_Payed);
                param.Add("@Bank_Payed", refund.Bank_Payed);
                param.Add("@Cheque_Payed", refund.Cheque_Payed);
                param.Add("@CreditCardNo", refund.CreditCardNo);
                param.Add("@DebitCardNo", refund.DebitCardNo);
                param.Add("@CCardTransactionID", refund.CCardTransactionID);
                param.Add("@DCardTransactionID", refund.DCardTransactionID);
                param.Add("@BankName", refund.BankName);
                param.Add("@BankTransanctionID", refund.BankTransanctionID);
                param.Add("@ChequeNo", refund.ChequeNo);
                param.Add("@ChequeDate", refund.ChequeDate);
                param.Add("@HospitalID", refund.HospitalID);
                param.Add("@CreatedBy", refund.CreatedBy);
                param.Add("@CreatedDatetime", refund.CreatedDatetime);
                param.Add("@IsActive", refund.IsActive);
                param.Add("@PatOrderID", refund.PatOrderID);
                param.Add("@PatType", refund.PatType);
                param.Add("@RefundVoucherID", refund.RefundVoucherID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public int CreateOrUpdateClinicPin(OrderScreenPin orderScreenPin)
        {
            int result = 0;
            try
            {
                string SpName = "CreateOrUpdateClinicPin";
                var param = new DynamicParameters();
                param.Add("@ClinicId", orderScreenPin.ClinicId);
                param.Add("@UserId", orderScreenPin.UserId);
                param.Add("@CreatedDatetime", orderScreenPin.CreatedDatetime);
                param.Add("@ModifiedDatetime", orderScreenPin.ModifiedDatetime);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public List<OrderScreenPin> GetPinnedClinic(long UserId)
        {
            List<OrderScreenPin> result = new List<OrderScreenPin>();
            try
            {
                string SpName = "GetOrderPinnedClinic";
                var param = new DynamicParameters();
                param.Add("@UserId", UserId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Query<OrderScreenPin>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderScreenPin>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public List<OrderPatient> GetIPPatients(long HospitalID, long ClinicID, long StatusID, string Search, int PageIndex, int PageSize, out int RecordCount,long Speciality,long Department)
        {
            int Count = 0;// SS Add New
            List<OrderPatient> lstResult = new List<OrderPatient>();
            try
            {
                string SpName = "GetIPPatientsByFilters";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@StatusID", StatusID);
                param.Add("@Search", Search);
                param.Add("@PageIndex", PageIndex);
                param.Add("@PageSize", PageSize);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                param.Add("@SpecialityID", Speciality);
                param.Add("@DeptID", Department);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderPatient>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderPatient>();
                }
                Count = param.Get<int>("@RecordCount");// SS Add New
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            RecordCount = Count;// SS Add New
            return lstResult;
        }
        public int UpdateRefundAmountInOrdHeader(long OrderId, decimal RefundCollectedAmt)
        {
            int row_affected = 0;
            try
            {
                string SpName = "UpdateRefundAmount";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderId);
                param.Add("@RefundCollectedAmt", RefundCollectedAmt);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        row_affected = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return row_affected;
        }
        public int UpdateDifferenceRefundAmount(long OrderId, decimal RefundCollectedAmt, decimal Amountopay)
        {
            int row_affected = 0;
            try
            {
                string SpName = "UpdateDifferenceRefundAmount";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderId);
                param.Add("@RefundCollectedAmt", RefundCollectedAmt);
                param.Add("@AmountToPay", Amountopay);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        row_affected = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return row_affected;
        }
        public List<OrderHeader> GetOrderHeaderById(long OrderId)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string SpName = "GetOrderHeaderById";
                var param = new DynamicParameters();
                param.Add("@OrderId", OrderId);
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
        #endregion

        #region Raffi for Refund
        public List<Refund> GetRefundOrderslist(long OrderID, long HospitalID)
        {
            List<Refund> list = new List<Refund>();
            try
            {
                string spName = "GetRefundOrderslist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<Refund>(spName, param, commandType: CommandType.StoredProcedure).AsList<Refund>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<Refund> GetCanelledRefundOrderslist(long OrderID, long HospitalID)
        {
            List<Refund> list = new List<Refund>();
            try
            {
                string spName = "GetCanelledRefundOrderslist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<Refund>(spName, param, commandType: CommandType.StoredProcedure).AsList<Refund>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<Refund> GetIPRefundOrderslist(long OrderID, long HospitalID)
        {
            List<Refund> list = new List<Refund>();
            try
            {
                string spName = "GetIPRefundOrderslist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<Refund>(spName, param, commandType: CommandType.StoredProcedure).AsList<Refund>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<Refund> GetOverallRefundOrderslist(long OrderID, long HospitalID)
        {
            List<Refund> list = new List<Refund>();
            try
            {
                string spName = "GetOverallRefundOrderslist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<Refund>(spName, param, commandType: CommandType.StoredProcedure).AsList<Refund>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<Refund> GetIPFinalBillRefundOrderslist(long OrderID, long HospitalID)
        {
            List<Refund> list = new List<Refund>();
            try
            {
                string spName = "GetIPFinalBillRefundOrderslist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<Refund>(spName, param, commandType: CommandType.StoredProcedure).AsList<Refund>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        //OP Refund List
        /*public List<Refund> GetRefundlist(long OrderID, long HospitalID)
        {
            List<Refund> list = new List<Refund>();
            try
            {
                string spName = "GetRefundlist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<Refund>(spName, param, commandType: CommandType.StoredProcedure).AsList<Refund>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }*/
        public List<RefundPatient> GetRefundPatients(string StartDate, string EndDate, long HospitalID, long ClinicID, string PatType, string RowCount,int pageIndex, out int RecordCount, string Search)
        {
            List<RefundPatient> lstResult = new List<RefundPatient>();
            int Count = 0;
            try
            {
                string spName = "GetRefundPatients";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@Search", Search);
                param.Add("@PageIndex", pageIndex);
                param.Add("@PageSize", RowCount);
                param.Add("@RecordCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<RefundPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<RefundPatient>();
                }
                Count = param.Get<int>("@RecordCount");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            RecordCount = Count;
            return lstResult;
        }
        public List<RefundPatient> GetRefundPatientsSearch(long HospitalID, string Search, long ClinicID)
        {
            List<RefundPatient> lstResult = new List<RefundPatient>();
            try
            {
                string spName = "GetRefundPatientsSearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<RefundPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<RefundPatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion

        #region Raffi for IP Statement
        public List<IPStatementView> GetIPStatementConsolidateView(string PatID, long AdmitID, long HospitalID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPStatementConsolidateView";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetIPStatementDiffConsolidateView(string PatID, long AdmitID, long HospitalID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPStatementDiffConsolidateView";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetIPStatementConsolidateDetail(string PatID, long AdmitID, long HospitalID, int OrderID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPStatementConsolidateDetail";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<BedDetailsView> GetIPStatementBedDetails(string PatID, long AdmitID, long HospitalID)
        {
            List<BedDetailsView> list = new List<BedDetailsView>();
            try
            {
                string spName = "GetIPStatementBedDetails";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<BedDetailsView>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedDetailsView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<BedDetailsView>GetIPStatementBedDetails_Nongrouped (string PatID, long AdmitID, long HospitalID)
        {
            List<BedDetailsView> list = new List<BedDetailsView>();
            try
            {
                string spName = "GetIPStatementBedDetails_Nongrouped";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<BedDetailsView>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedDetailsView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<BedDetailsView> GetIPStatementNoBedDetails(string PatID, long AdmitID, long HospitalID)
        {
            List<BedDetailsView> list = new List<BedDetailsView>();
            try
            {
                string spName = "GetIPStatementNoBedDetails";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<BedDetailsView>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedDetailsView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<BedDetailsView>GetIPStatementBedDetailsConsolidatedPrint(string PatID, long AdmitID, long HospitalID)
        {
            List<BedDetailsView> list = new List<BedDetailsView>();
            try
            {
                string spName = "GetIPStatementBedDetailsConsolidatedPrint";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<BedDetailsView>(spName, param, commandType: CommandType.StoredProcedure).AsList<BedDetailsView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetIPStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPStatementServicewiseView";
                var parm = new DynamicParameters();
                parm.Add("@PatID", PatID);
                parm.Add("@AdmitID", AdmitID);
                parm.Add("@HospitalID", HospitalID);
                parm.Add("@ServiceCategoryID", ServiceCategoryID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetIPStatementDiffServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPStatementDiffServicewiseView";
                var parm = new DynamicParameters();
                parm.Add("@PatID", PatID);
                parm.Add("@AdmitID", AdmitID);
                parm.Add("@HospitalID", HospitalID);
                parm.Add("@ServiceCategoryID", ServiceCategoryID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetIPFinalStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPFinalStatementServicewiseView";
                var parm = new DynamicParameters();
                parm.Add("@PatID", PatID);
                parm.Add("@AdmitID", AdmitID);
                parm.Add("@HospitalID", HospitalID);
                parm.Add("@ServiceCategoryID", ServiceCategoryID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetIPInsFinalStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPInsFinalStatementServicewiseView";
                var parm = new DynamicParameters();
                parm.Add("@PatID", PatID);
                parm.Add("@AdmitID", AdmitID);
                parm.Add("@HospitalID", HospitalID);
                parm.Add("@ServiceCategoryID", ServiceCategoryID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetIPFinalDetailedStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPFinalDetailedStatementServicewiseView";
                var parm = new DynamicParameters();
                parm.Add("@PatID", PatID);
                parm.Add("@AdmitID", AdmitID);
                parm.Add("@HospitalID", HospitalID);
                parm.Add("@ServiceCategoryID", ServiceCategoryID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetIPInsFinalDetailedStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPInsFinalDetailedStatementServicewiseView";
                var parm = new DynamicParameters();
                parm.Add("@PatID", PatID);
                parm.Add("@AdmitID", AdmitID);
                parm.Add("@HospitalID", HospitalID);
                parm.Add("@ServiceCategoryID", ServiceCategoryID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        public List<IPStatementView> GetIPFinalDetailedInsuranceStatementServicewiseView(string PatID, long AdmitID, long HospitalID, long ServiceCategoryID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPFinalDetailedInsuranceStatementServicewiseView";
                var parm = new DynamicParameters();
                parm.Add("@PatID", PatID);
                parm.Add("@AdmitID", AdmitID);
                parm.Add("@HospitalID", HospitalID);
                parm.Add("@ServiceCategoryID", ServiceCategoryID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetIPStatementAdvance(string PatID, long AdmitID, long HospitalID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPStatementAdvance";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<MyPatient> GetStatementPatientlist(string PatientID, long HospitalID, long AdmitID)
        {
            List<MyPatient> list = new List<MyPatient>();
            try
            {
                string spName = "GetStatementPatientlist";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@AdmitID", AdmitID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<MyPatient>(spName, param, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public IPOrderHeader GetIPOrderBy_CshBillNo(long CshBillNo,long HospitalID)
        {
            IPOrderHeader iPOrderHeader = new IPOrderHeader();
            try
            {
                string SpName = "GetIPOrderBy_CshBillNo";
                var param = new DynamicParameters();
                param.Add("@PH_Bill_no", CshBillNo);
                param.Add("@HospitalID", HospitalID);
                using(IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    iPOrderHeader = db.Query<IPOrderHeader>(SpName, param, commandType: CommandType.StoredProcedure).FirstOrDefault();
                    if(iPOrderHeader != null)
                        return iPOrderHeader;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return new IPOrderHeader();
        }
        #endregion

        #region Referral Order - Habib
        public List<TestOrderBinding> GetReferralOrderTestByTestID(long TestId, long HospitalID, string Gender, long ReferredByID)
        {
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            try
            {
                string spName = "GetReferralOrderTestByTestID";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Gender", Gender);
                param.Add("@ReferredByID", ReferredByID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestOrderBinding>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestOrderBinding>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
        public List<DueHeader> IsDueVoucherIDExist(string DueVoucherID, long HospitalID)
        {
            List<DueHeader> lstResult = new List<DueHeader>();
            try
            {
                string SpName = "IsDueVoucherIDExist";
                var param = new DynamicParameters();
                param.Add("@DueVoucherID", DueVoucherID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DueHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DueHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<OrderHeader> DuplicateValidation(string OrderPatID, string VisitID,long UserID,string CurrentDateTime,long HospitalID,long ClinicID)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string SpName = "DuplicateValidation";
                var param = new DynamicParameters();
                param.Add("@OrderPatID", OrderPatID);
                param.Add("@VisitID", VisitID);
                param.Add("@CreatedBy", UserID);
                param.Add("@CheckDateTime", CurrentDateTime);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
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
        public List<OrderHeader> CorporateDuplicateValidation(long GroupId, long UserID, string CurrentDateTime, long HospitalID, long ClinicID)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string SpName = "CorporateDuplicateValidation";
                var param = new DynamicParameters();
                param.Add("@GroupId", GroupId);
                param.Add("@CreatedBy", UserID);
                param.Add("@CheckDateTime", CurrentDateTime);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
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
        public List<OrderHeader> IsOPPatOrderIDExist(string PatOrderID, long HospitalID)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string SpName = "IsOPPatOrderIDExist"; 
                var param = new DynamicParameters();
                param.Add("@PatOrderID", PatOrderID);
                param.Add("@HospitalID", HospitalID);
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
        public List<OrderHeader> ISPatOrderIDExist(long OrderID, long HospitalID,long ClinicID,string OrderPatID,decimal TotalSum)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string SpName = "ISPatOrderIDExist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@OrderPatID", OrderPatID);
                param.Add("@Ord_Grandtotal", TotalSum);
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
        public List<IPOrderHeader> IsIPPatOrderIDExist(string PatOrderID, long HospitalID)
        {
            List<IPOrderHeader> lstResult = new List<IPOrderHeader>();
            try
            {
                string SpName = "IsIPPatOrderIDExist";
                var param = new DynamicParameters();
                param.Add("@IPPatOrderID", PatOrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPOrderHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<IPOrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<Refund> IsRefundVoucherIDExist(string RefundVoucherID, long HospitalID)
        {
            List<Refund> lstResult = new List<Refund>();
            try
            {
                string SpName = "IsRefundVoucherIDExist";
                var param = new DynamicParameters();
                param.Add("@RefundVoucherID", RefundVoucherID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Refund>(SpName, param, commandType: CommandType.StoredProcedure).AsList<Refund>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        //UnauthoriseOrder
        public List<TestOrderBinding> GetUnAuthoriseOrderbyID(int OrderID)
        {
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            try
            {
                string spName = "GetUnAuthoriseOrderbyID";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestOrderBinding>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestOrderBinding>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int GetSendToBillOrderByVistID(string VistID)
        {
            int Result = 0;
            string spName = "GetSendToBillOrderByVistID";
            var param = new DynamicParameters();
            param.Add("@VisitID", VistID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    Result = Convert.ToInt32(retValue);
                }
            }
            return Result;
        }
        public List<TestOrderBinding> GetInsuranceTestTestID(long TestId, long HospitalID, string Gender, long ReferredByID, long ClinicID)
        {
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            try
            {
                string spName = "GetInsuranceTestTestID";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Gender", Gender);
                param.Add("@InsuranceID", ReferredByID);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestOrderBinding>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestOrderBinding>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestOrderBinding> GetGroupOrderTestByTestID(long TestId, long HospitalID, string Gender, long GroupId, long ClinicID)
        {
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            try
            {
                string spName = "GetGroupOrderTestByTestID";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
                param.Add("@HospitalID", HospitalID);
                param.Add("@Gender", Gender);
                param.Add("@GroupId", GroupId);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestOrderBinding>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestOrderBinding>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public OrderHeader GetOPOrderIDByIPPatOrderID(string PatOrderID, long HospitalID)
        {
            OrderHeader Result = new OrderHeader();
            try
            {
                string SpName = "GetOPOrderIDByIPPatOrderID";
                var param = new DynamicParameters();
                param.Add("@PatOrderID", PatOrderID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.QueryFirstOrDefault<OrderHeader>(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Result;
        }
        public int ConvertToCompanyIPOrderByAdmitID(IPOrderDtl iPOrderDtl, long HospitalID)
        {
            int result = 0;
            try
            {
                string SpName = "ConvertToCompanyIPOrderByAdmitID";
                var param = new DynamicParameters();
                param.Add("@AdmissionID", iPOrderDtl.HIS_IP_PatAdmissionID);
                param.Add("@IsCompany", iPOrderDtl.IsCompany);
                param.Add("@CompanyID", iPOrderDtl.CompanyID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public int ConvertToInsuranceIPOrderByAdmitID(IPOrderDtl iPOrderDtl, long HospitalID)
        {
            int result = 0;
            try
            {
                string SpName = "ConvertToInsuranceIPOrderByAdmitID";
                var param = new DynamicParameters();
                param.Add("@AdmissionID", iPOrderDtl.HIS_IP_PatAdmissionID);
                param.Add("@IsInsurance", iPOrderDtl.IsInsurance);
                param.Add("@InsuranceId", iPOrderDtl.InsuranceID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public List<OrderEditHeader> GetOrderByEdit(string StartDate, string EndDate, long HospitalID, long ClinicID)
        {
            List<OrderEditHeader> lstResult = new List<OrderEditHeader>();
            try
            {
                string SpName = "GetOrderByEdit";
                var param = new DynamicParameters();
                param.Add("@StartDate", StartDate);
                param.Add("@EndDate", EndDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderEditHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderEditHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<OrderEditDtls> GetOrderDtlsByEdit(long OrderID)
        {
            List<OrderEditDtls> lstResult = new List<OrderEditDtls>();
            try
            {
                string SpName = "GetOrderDtlsByEdit";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderEditDtls>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderEditDtls>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<OrderEditHeader> GetOrderHdrByEdit(long OrderID)
        {
            List<OrderEditHeader> lstResult = new List<OrderEditHeader>();
            try
            {
                string SpName = "GetOrderHdrByEdit";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OrderEditHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderEditHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public int UpdateOrderHdrByID(OrderEditHeader orderEditHeader)
        {
            int row_affected = 0;
            try
            {
                string SpName = "UpdateOrderHdrByID";
                var param = new DynamicParameters();
                param.Add("@Ord_Grandtotal", orderEditHeader.Ord_Grandtotal);
                param.Add("@Ord_Granddiscount", orderEditHeader.Ord_Granddiscount);
                param.Add("@Ord_nettotal", orderEditHeader.Ord_nettotal);
                param.Add("@RECIEVEDAMT", orderEditHeader.RECIEVEDAMT);
                param.Add("@Currentpendingamount", orderEditHeader.Currentpendingamount);
                param.Add("@OP_Current_Refund", orderEditHeader.OP_Current_Refund);
                param.Add("@ModifyDt", orderEditHeader.ModifyDt);
                param.Add("@ModifiedBy", orderEditHeader.ModifiedBy);
                param.Add("@OrderID", orderEditHeader.OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    row_affected = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return row_affected;
        }
        public int UpdateOrderDtlBySeqID(OrderEditDtls orderEditDtls)
        {
            int row_affected = 0;
            try
            {
                string SpName = "UpdateOrderDtlBySeqID";
                var param = new DynamicParameters();
                param.Add("@OrderlistID", orderEditDtls.OrderlistID);
                param.Add("@Ordprice", orderEditDtls.Ordprice);
                param.Add("@Ordtotal", orderEditDtls.Ordtotal);
                param.Add("@ModifiedDt", orderEditDtls.ModifyDt);
                param.Add("@ModifiedBy", orderEditDtls.ModifiedBy);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    row_affected = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return row_affected;
        }
        public List<OrderReprint> GetCancelledOrderlist(long OrderID, long HospitalID)
        {
            List<OrderReprint> list = new List<OrderReprint>();
            try
            {
                string spName = "GetCancelledOrderlist";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OrderReprint>(spName, param, commandType: CommandType.StoredProcedure).AsList<OrderReprint>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public int UpdateOrderPaymentByOrderID(OrderPayments orderPayments)
        {
            int row_affected = 0;
            try
            {
                string SpName = "UpdateOrderPaymentByOrderID";
                var param = new DynamicParameters();
                param.Add("@CashReceivedAmt", orderPayments.CashReceivedAmt);
                param.Add("@CreditCardAmt", orderPayments.CreditCardAmt);
                param.Add("@DebitCardAmt", orderPayments.DebitCardAmt);
                param.Add("@ThroughBankAmt", orderPayments.ThroughBankAmt);
                param.Add("@ChequeAmt", orderPayments.ChequeAmt);
                param.Add("@OrderID", orderPayments.OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    row_affected = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return row_affected;
        }
        public List<AdmissionInfo> GetAdmissionInfoByFinalBillAdmitID(int AdmitID, long HospitalID)
        {
            List<AdmissionInfo> list = new List<AdmissionInfo>();
            try
            {
                string spName = "GetAdmissionInfoByFinalBillAdmitID";
                var param = new DynamicParameters();
                param.Add("@PatAdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<AdmissionInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<AdmissionInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPOrderHeader> GetLastIPOrderByAdmitID(int AdmitID)
        {
            List<IPOrderHeader> lstResult = new List<IPOrderHeader>();
            try
            {
                string SpName = "GetLastIPOrderByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_IP_ADMISSIONID", AdmitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IPOrderHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<IPOrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPStatementView> GetInsuranceBedDeatilsByAdmitId(long AdmitId, long HospitalID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetInsuranceBedDeatilsByAdmitId";
                var param = new DynamicParameters();
                param.Add("@AdmitID", AdmitId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetInsurancePatientBedDeatilsByAdmitId(long AdmitId, long HospitalID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetInsurancePatientBedDeatilsByAdmitId";
                var param = new DynamicParameters();
                param.Add("@AdmitID", AdmitId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetInsuranceBedDeatilsByBedDesc(string BedDesc, long AdmitId, long HospitalID,long BedId)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetInsuranceBedDeatilsByBedDesc";
                var param = new DynamicParameters();
                //param.Add("@BedDesc", BedDesc);
                param.Add("@BedId", BedId);
                param.Add("@AdmitID", AdmitId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<OrderHeader> GetCorporateOrderHeader(long OrderId, long HospitalID)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string SpName = "GetCorporateOrderHeader";
                var param = new DynamicParameters();
                param.Add("@OrderId", OrderId);
                param.Add("@HospitalID", HospitalID);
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

        public long UpdateCorporateOrderCancelDetails(long OrderID, long TestID, string CancelReason, long ModifiedBy, string ModifyDt)
        {
            long row_affected=0;

            try
            {
                string SpName = "UpdateCorporateOrderCancelDetails";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@TestID", TestID);
                param.Add("@CancelReason",CancelReason);
                param.Add("@ModifiedBy", ModifiedBy);
                param.Add("@ModifiedDt", ModifyDt);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                   object retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if(retValue != null)
                    {
                        row_affected = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return row_affected;
        }

        public long UpdateCorporateOrderTestCancelDetails(long OrderID, long TestID, string CancelReason, long ModifiedBy, string ModifyDt)
        {
            long row_affected = 0;

            try
            {
                string SpName = "UpdateCorporateOrderTestCancelDetails";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);
                param.Add("@TestID", TestID);
                param.Add("@CancelReason", CancelReason);
                param.Add("@ModifiedBy", ModifiedBy);
                param.Add("@ModifiedDt", ModifyDt);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        row_affected = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return row_affected;
        }

        public List<OrderHeader> GetCorporateOrderListDetails(string Fromdate, string Todate, string Search, long HospitalID,long ClinicID)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string SpName = "GetCorporateOrderListDetails";
                var param = new DynamicParameters();
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                param.Add("@Search", Search);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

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

        public List<OrderHeader> GetCorporateOrderList(string Fromdate, string Todate, string Search, long HospitalID,long ClinicID)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string SpName = "GetCorporateOrderList";
                var param = new DynamicParameters();
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                param.Add("@Search", Search);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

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
        public void UpdateTestRateInAll(long TestID,decimal Rate)
        {
            int row_affected = 0;
            try
            {
                string SpName = "UpdateTestRateInAll";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@Rate", Rate);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    row_affected = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        //Clinc Mapping
        public List<TestOrderBinding> GetClinicRateByTestId(long TestId, long HospitalID, long ClinicID)
        {
            List<TestOrderBinding> lstResult = new List<TestOrderBinding>();
            try
            {
                string spName = "GetClinicRateByTestId";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
                param.Add("@HospitalID", HospitalID);
                param.Add("@clinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestOrderBinding>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestOrderBinding>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public string GetPatOrderID(long OrderID)
        {
            string result = "";
            try
            {
                string SpName = "GetPatOrderID";
                var param = new DynamicParameters();
                param.Add("@OrderID", OrderID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = retValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        //FinalBill Pharmacy

        public List<IPStatementView> GetIPPharmacybyAdmitID(long AdmitID, long HospitalID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPPharmacybyAdmitID";
                var parm = new DynamicParameters();
                parm.Add("@AdmitID", AdmitID);
                parm.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetIPPharmacyDetailsbyAdmitID(long AdmitID, long HospitalID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPPharmacyDetailsbyAdmitID";
                var parm = new DynamicParameters();
                parm.Add("@AdmitID", AdmitID);
                parm.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, parm, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public bool CheckIsInsuranceByAdmitID(long AdmitID, long HospitalID)
        {
            bool isResult = false;
            try
            {
                string spName = "CheckIsInsuranceByAdmitID";
                var param = new DynamicParameters();
                param.Add("@HIS_Pat_AdmissionID", AdmitID);
                param.Add("@HospitalID", HospitalID);
            
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        isResult = Convert.ToBoolean(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }

        public List<LaborderDetails> GetTestDetailsForOutsourcedLab(long OrderID, long HospitalID)
        {
            List<LaborderDetails> list = new List<LaborderDetails>();
            try
            {
                string spName = "GetTestDetailsForOutsourcedLab";
                var param = new DynamicParameters();
                param.Add("@LIS_ORDERID", OrderID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<LaborderDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<LaborderDetails>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        public long UpdateDue_VoucherID(long HospitalID, long ClinicID)
        {
            long Result = 0;
            string spName = "UpdateDue_VoucherID";
            var param = new DynamicParameters();
            param.Add("@HospitalID", HospitalID);
            param.Add("@ClinicID", ClinicID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }    
        public List<TestView> GetOTTestDetails(string Testname, long HospitalID)
        {
            List<TestView> list = new List<TestView>();
            try
            {
                string spName = "GetOTTestDetails";
                var param = new DynamicParameters();
                param.Add("@Testname", Testname);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<TestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestView>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        public List<QueueOrderPatient> GetTodayPatientsQueue(string StartDatetime, string EndDatetime)
        {
            int Count = 0;// SS Add New
            List<QueueOrderPatient> lstResult = new List<QueueOrderPatient>();
            try
            {
                string spName = "GetTodayOrderPatientsQueue";
                var param = new DynamicParameters();
                param.Add("@StartDatetime", $"{StartDatetime} 00:00:00");
                param.Add("@EndDatetime", $"{EndDatetime} 23:59:59");
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<QueueOrderPatient>(spName, param, commandType: CommandType.StoredProcedure, commandTimeout: 300).AsList<QueueOrderPatient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;// SS Add New
        }

        public List<OrderHeader> GetOrderDetailsByVisit(string VisitID, string OrderPatID, long HospitalId, long ClinicID)
        {
            List<OrderHeader> lstResult = new List<OrderHeader>();
            try
            {
                string SpName = "GetOrderDetailsByVisit";
                var param = new DynamicParameters();
                param.Add("@OrderPatID", OrderPatID);
                param.Add("@VisitID", VisitID);
                param.Add("@HospitalID", HospitalId);
                param.Add("@ClinicID", ClinicID);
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
        public List<IPStatementView> GetIPManagementDetailsbyPatientID(string PatID, string AdmitID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPManagementDetailsbyPatientID";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        public List<IPStatementView> GetIPManagementDetailsbyOrderID(string PatID, string AdmitID,int OrderID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPManagementDetailsbyOrderID";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                param.Add("@OrderID", OrderID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        public List<IPStatementView> GetIPManagementServiceViewByPatientID(string PatID, string AdmitID)
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPManagementServiceViewByPatientID";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPStatementView> GetIPManagementServiceDetailsByPatientID(string PatID, string AdmitID, int ServiceID) 
        {
            List<IPStatementView> list = new List<IPStatementView>();
            try
            {
                string spName = "GetIPManagementServiceDetailsByPatientID";
                var param = new DynamicParameters();
                param.Add("@PatID", PatID);
                param.Add("@AdmitID", AdmitID);
                param.Add("@ServiceID", ServiceID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<IPStatementView>(spName, param, commandType: CommandType.StoredProcedure).AsList<IPStatementView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        

    }
}
