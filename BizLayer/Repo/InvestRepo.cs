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
    public class InvestRepo : IInvestRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public InvestRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<InvestigationMaster> GetAllInvestigation(string IsConnectedHIS, long Hospitalid)
        {
            List<InvestigationMaster> lstResult = new List<InvestigationMaster>();
            try
            {
                string spName = "";
                if (IsConnectedHIS == "0")
                {
                    spName = "GetInvestigationBySerarch";
                    var param = new DynamicParameters();
                    param.Add("@Hospitalid", Hospitalid);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        lstResult = db.Query<InvestigationMaster>(spName, param,
                            commandType: CommandType.StoredProcedure).AsList<InvestigationMaster>();
                    }

                }
                else
                {
                    spName = "GetHISInvestigationBySearch";
                    var param = new DynamicParameters();
                    param.Add("@Hospitalid", Hospitalid);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        lstResult = db.Query<InvestigationMaster>(spName, param,
                            commandType: CommandType.StoredProcedure).AsList<InvestigationMaster>();
                    }

                }
                //else
                //{
                //    spName = "GetHISInvestigationBySerarch";
                //    lstResult = SqlMapper.Query<InvestigationMaster>(_iHISDBconnection.Connection(), spName, null,
                //    commandType: CommandType.StoredProcedure).AsList<InvestigationMaster>();
                //}
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DepartmentMaster> GetAllDepartment(string IsConnectedHIS)
        {
            List<DepartmentMaster> lstResult = new List<DepartmentMaster>();
            try
            {
                string spName = "";
                //if (IsConnectedHIS == "0")
                //{
                spName = "GetDepartmentBySerarch";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DepartmentMaster>(spName, null,
                        commandType: CommandType.StoredProcedure).AsList<DepartmentMaster>();
                }

                //}
                //else
                //{
                //    spName = "GetDepartmentBySerarch";
                //    lstResult = SqlMapper.Query<DepartmentMaster>(_iHISDBconnection.Connection(), spName, null,
                //    commandType: CommandType.StoredProcedure).AsList<DepartmentMaster>();
                //}
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DoctorMaster> GetAllDoctors(string IsConnectedHIS)
        {
            List<DoctorMaster> lstResult = new List<DoctorMaster>();
            try
            {
                string spName = "";
                if (IsConnectedHIS == "0")
                {
                    spName = "GetDoctorBySerarch";
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        lstResult = db.Query<DoctorMaster>(spName, null,
                     commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
                    }

                }
                else
                {
                    spName = "GetDoctorBySerarch";
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                    {
                        lstResult = db.Query<DoctorMaster>(spName, null,
                            commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool CreateNewInvestigation(InvestigationMaster investigationMaster, string IsConnectedHIS)
        {
            bool isResult = false;
            try
            {
                string spName = "";
                if (IsConnectedHIS == "0")
                {
                    string invest = investigationMaster.Investigation_Name.Trim();
                    spName = "CreateNewInvestigation";
                    var param = new DynamicParameters();
                    param.Add("@Investigation_Name", invest);
                    param.Add("@Investigation_Rate", investigationMaster.Investigation_Rate);
                    param.Add("@CreatedDatetime", investigationMaster.CreatedDatetime);
                    param.Add("@CreatedUser", investigationMaster.CreatedUser);
                    param.Add("@ModifiedDatetime", investigationMaster.ModifiedDatetime);
                    param.Add("@ModifiedUser", investigationMaster.ModifiedUser);
                    param.Add("@HospitalID", investigationMaster.HospitalID);
                    param.Add("@IsActive", true);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                        if (retValue != null)
                        {
                            investigationMaster.Investigation_Seqid = Convert.ToInt64(retValue);
                            isResult = investigationMaster.Investigation_Seqid > 0;
                            CreateNewCommonInvestigation(investigationMaster);
                        }
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool CreateNewCommonInvestigation(InvestigationMaster investigationMaster)
        {
            bool isResult = false;
            try
            {
                string invest = investigationMaster.Investigation_Name.Trim();
                string sp = "CheckCommonInvestigation";
                var parameter = new DynamicParameters();
                parameter.Add("@Investigation_Name", invest);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue1 = db.ExecuteScalar(sp, parameter, commandType: CommandType.StoredProcedure);
                    if (retValue1 == null || Convert.ToInt32(retValue1) == 0)
                    {
                        string spName = "CreateNewCommonInvestigation";
                        var param = new DynamicParameters();
                        param.Add("@Investigation_Name", invest);
                        param.Add("@Investigation_Rate", investigationMaster.Investigation_Rate);
                        param.Add("@CreatedDatetime", investigationMaster.CreatedDatetime);
                        param.Add("@CreatedUser", investigationMaster.CreatedUser);
                        param.Add("@ModifiedDatetime", investigationMaster.ModifiedDatetime);
                        param.Add("@ModifiedUser", investigationMaster.ModifiedUser);
                        param.Add("@HospitalID", investigationMaster.HospitalID);
                        param.Add("@IsActive", true);

                        object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public string GetRates(long Investid, string IsConnectedHIS)
        {
            string Rate = "0.00";
            try
            {
                if (IsConnectedHIS == "0")
                {
                    string spName = "GetTestRates";
                    var param = new DynamicParameters();
                    param.Add("@Investigation_Seqid", Investid);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        object retValue = db.ExecuteScalar<object>(spName, param,
                        commandType: CommandType.StoredProcedure);
                        if (retValue != null)
                            Rate = retValue.ToString();
                    }

                }
                else
                {
                    string spName = "GetHISTestRates";
                    var param = new DynamicParameters();
                    param.Add("@Investigation_Seqid", Investid);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        object retValue = db.ExecuteScalar<object>(spName, param,
                        commandType: CommandType.StoredProcedure);
                        if (retValue != null)
                            Rate = retValue.ToString();
                    }

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Rate;
        }
        public List<string> GetDocDepartmentSearch(string Search, string IsConnectedHIS)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "GetDocDepartmentSearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                if (IsConnectedHIS == "0")
                {
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        lstResult = db.Query<string>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<string>();
                    }
                }
                else
                {
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                    {
                        lstResult = db.Query<string>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<string>();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<string> GetRefDocSearch(string Search, string IsConnectedHIS)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "GetRefDocSearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                if (IsConnectedHIS == "0")
                {
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        lstResult = db.Query<string>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<string>();
                    }
                }
                else
                {
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                    {
                        lstResult = db.Query<string>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<string>();
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int IsPicNameExists(string PicName, long Hospitalid)
        {
            int Result = 0;
            try
            {
                string spName = "IsInvestPickHedaerExits";
                var param = new DynamicParameters();
                param.Add("@PickListName", PicName);
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt16(retValue);
                        Result = count;
                    }
                    return Result;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return Result;
            }
        }
        public bool IsInvestigationExists(long InvPickId, long InvestigationId)
        {
            bool isResult = false;
            try
            {
                string spName = "IsInvestigationExists";
                var param = new DynamicParameters();
                param.Add("@InvestigationId", InvestigationId);
                param.Add("@InvPicId", InvPickId);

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
        public int CreateNewPickListDetails(InvestPickHeader deatails)
        {
            string spName = "CreateNewInvestPickListDetails";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@PickHeaderSeqid", deatails.PicklistSeqid);
                param.Add("@InvestigationSeqid", deatails.InvestigationSeqid);
                param.Add("@CreatedUser", deatails.CreatedUser);
                param.Add("@CreatedDatetime", deatails.CreatedDatetime);
                param.Add("@ModifiedDatetime", deatails.ModifiedDatetime);
                param.Add("@ModifiedUser", deatails.ModifiedUser);
                param.Add("@IsActive", true);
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
        public bool CreateNewPickListHeader(InvestPickHeader header)
        {
            bool isResult = false;
            try
            {
                string spName = "CreateNewInvestPickListHeader";
                var param = new DynamicParameters();
                param.Add("@PicklistName", header.PicklistName);
                param.Add("@CreatedDatetime", header.CreatedDatetime);
                param.Add("@CreatedUser", header.CreatedUser);
                param.Add("@ModifiedDatetime", header.ModifiedDatetime);
                param.Add("@ModifiedUser", header.ModifiedUser);
                param.Add("@HospitalID", header.HospitalID);
                param.Add("@IsActive", true);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        header.PicklistSeqid = Convert.ToInt64(retValue);
                        isResult = header.PicklistSeqid > 0;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public List<InvestigationMaster> GetAllInvestigationByDefault(string DefaultValue, long Hospitalid)
        {
            List<InvestigationMaster> lstResult = new List<InvestigationMaster>();
            try
            {
                string spName = "getDeafultInvestPickList";
                var param = new DynamicParameters();
                param.Add("@DefaultValue", DefaultValue);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<InvestigationMaster>(
                     spName, param, commandType: CommandType.StoredProcedure).AsList<InvestigationMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvestigationMaster> GetHISInvestigationByDefault(string DefaultValue, long HospitalID)
        {
            List<InvestigationMaster> lstResult = new List<InvestigationMaster>();
            try
            {
                string spName = "GetHISInvestigationByDefault";
                var param = new DynamicParameters();
                param.Add("@DefaultValue", DefaultValue);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<InvestigationMaster>(
                      spName, param, commandType: CommandType.StoredProcedure).AsList<InvestigationMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvestigationMaster> GetAllHISInvestigationByDefault(string DefaultValue)
        {
            List<InvestigationMaster> lstResultinv = new List<InvestigationMaster>();
            try
            {
                List<int> investidlst = GetInvestids(DefaultValue);
                for (int i = 0; i < investidlst.Count; i++)
                {
                    List<InvestigationMaster> lstResult = new List<InvestigationMaster>();
                    InvestigationMaster investigationMaster = new InvestigationMaster();
                    int Investigationid = investidlst[i];
                    string spName = "getDeafultInvestPickList";
                    var param = new DynamicParameters();
                    param.Add("@DefaultValue", Investigationid);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                    {
                        lstResult = db.Query<InvestigationMaster>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<InvestigationMaster>();
                    }
                    if (lstResult.Count > 0)
                    {
                        investigationMaster.Investigation_Seqid = lstResult[0].Investigation_Seqid;
                        investigationMaster.Investigation_Name = lstResult[0].Investigation_Name;
                        lstResultinv.Add(investigationMaster);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResultinv;
        }
        public List<int> GetInvestids(string DefaultValue)
        {
            List<int> Investidlst = new List<int>();
            try
            {
                string spName = "GetInvestIDList";
                var param = new DynamicParameters();
                param.Add("@DefaultValue", DefaultValue);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Investidlst = db.Query<int>(
                    spName, param, commandType: CommandType.StoredProcedure).AsList<int>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Investidlst;
        }
        public int GetDepartmentid(int doctorid)
        {
            int Result = 0;
            try
            {
                string spName = "GetDeptIDByDocID";
                var param = new DynamicParameters();
                param.Add("@Doctorid", doctorid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt32(retValue);
                        Result = count;
                    }
                    return Result;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return Result;
            }
        }
        public int CreateNewLetter(Letter details)
        {
            string spName = "CreateNewLetter";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@PatientId", details.PatientId);
                param.Add("@VisitId", details.VisitId);
                param.Add("@LetterBody", details.LetterBody);
                param.Add("@CreatedUser", details.CreatedUser);
                param.Add("@CreatedDatetime", details.CreatedDatetime);
                param.Add("@ModifiedDatetime", details.ModifiedDatetime);
                param.Add("@ModifiedUser", details.ModifiedUser);
                param.Add("@IsActive", true);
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
        public int CreateNewVisit(PatientRegistration details)
        {
            string spName = "CreateNewReferralInvest";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@PatSeqID", details.PatSeqID);
                param.Add("@VisitId", details.VisitID);
                param.Add("@AgeYear", details.AgeYear);
                param.Add("@AgeMonth", details.AgeMonth);
                param.Add("@AgeDay", details.AgeDay);
                param.Add("@DoctorID", details.DoctorID);
                param.Add("@DeptID", details.DeptID);
                param.Add("@Status", details.Status);
                param.Add("@CreatedUser", details.CreatedUser);
                param.Add("@CreatedDatetime", details.CreatedDatetime);
                param.Add("@ModifiedDatetime", details.ModifiedDatetime);
                param.Add("@ModifiedUser", details.ModifiedUser);
                param.Add("@IsActive", true);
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
        public long GetPatSeqid(string Patientid, long HospitalID)
        {
            long Result = 0;
            try
            {
                string spName = "GetPatSeqid";
                var param = new DynamicParameters();
                param.Add("@Patientid", Patientid);
                param.Add("@HospitalID", HospitalID);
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
        public long IsPatInvVisitIDExists(string VisitId)
        {
            long Result = 0;
            try
            {
                string spName = "IsPatInvVisitIDExists";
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
        public int UpdatePatInvHeader(PatientInvestHeader InvHeader, string IsHISPatient, string HISVisitid, int HISDocid, int HISDeptid,
            string HISPatid, bool HISOrderInsert, out string OrderStatus)
        {
            int Result = 0;
            OrderStatus = "";
            try
            {
                string spName = "UpdatePatInvHeader";
                var param = new DynamicParameters();
                param.Add("@VisitId", InvHeader.Visitid);
                param.Add("@InvestigationNotes", InvHeader.InvestigationNotes);
                param.Add("@Departmentid", InvHeader.Departmentid);
                param.Add("@DepartmentRefNotes", InvHeader.DepartmentRefNotes);
                param.Add("@Doctorid", InvHeader.Doctorid);
                param.Add("@DoctorRefNotes", InvHeader.DoctorRefNotes);
                param.Add("@ModifiedDatetime", InvHeader.ModifiedDatetime);
                param.Add("@ModifiedUser", InvHeader.ModifiedUser);
                param.Add("@IsVerified", InvHeader.IsVerified);
                param.Add("@GrandTotal", InvHeader.GrandTotal);
                param.Add("@NetTotal", InvHeader.NetTotal);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                if (InvHeader.IsVerified == true)
                {
                    if (IsHISPatient == "1")
                    {
                        if (HISOrderInsert == true)
                        {
                            HISOrder hISOrder = new HISOrder();
                            int HISOrderid = GetHISOrderid(InvHeader.Visitid);
                            DataTable dtorderExist = GetOrderDtls(HISOrderid);
                            if (dtorderExist.Rows.Count > 0 && HISOrderid != 0)
                            {
                                Result = 0;
                                decimal OrderAmt = Convert.ToDecimal(dtorderExist.Rows[0]["Lis_ord_Grandtotal"]);
                                decimal Discount = Convert.ToDecimal(dtorderExist.Rows[0]["Lis_ord_Granddiscount"]);
                                decimal Nettotal = Convert.ToDecimal(dtorderExist.Rows[0]["Lis_ord_nettotal"]);
                                OrderAmt = OrderAmt + InvHeader.TotalVisitAmt;
                                Discount = Discount - InvHeader.GrandDiscount;
                                Nettotal = OrderAmt - Discount;
                                hISOrder.LIS_OrderID = HISOrderid;
                                hISOrder.Lis_ord_Grandtotal = OrderAmt;
                                hISOrder.Lis_ord_Granddiscount = Discount;
                                hISOrder.Lis_ord_nettotal = Nettotal;
                                hISOrder.LIS_CASHRECIEVEDAMT = 0;
                                spName = "UpdateOrder";
                                param = new DynamicParameters();
                                param.Add("@LIS_OrderID", hISOrder.LIS_OrderID);
                                param.Add("@Lis_ord_Grandtotal", hISOrder.Lis_ord_Grandtotal);
                                param.Add("@Lis_ord_Granddiscount", hISOrder.Lis_ord_Granddiscount);
                                param.Add("@Lis_ord_nettotal", hISOrder.Lis_ord_nettotal);
                                param.Add("@LIS_CASHRECIEVEDAMT", hISOrder.LIS_CASHRECIEVEDAMT);
                                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                                {
                                    object retHISUpdate = db.ExecuteScalar<object>(
                                    spName, param, commandType: CommandType.StoredProcedure);
                                    OrderStatus = "Update";
                                }

                            }
                            else
                            {
                                Result = 1;
                                hISOrder.LIS_OrderPatID = HISPatid;
                                hISOrder.LIS_VisitID = InvHeader.Visitid;
                                if (InvHeader.PatientType.Equals("IP")) // tc no 325
                                    hISOrder.LIS_OrderType = 1;
                                else
                                    hISOrder.LIS_OrderType = 0;
                                hISOrder.LIS_OrderDocCode = InvHeader.Doctorid.ToString();
                                hISOrder.LIS_isOrderActive = false;
                                hISOrder.LIS_CreateDt = InvHeader.CreatedDatetime;
                                hISOrder.LIS_USERCODE = Convert.ToInt32(InvHeader.CreatedUser);
                                hISOrder.Lis_ord_Grandtotal = InvHeader.GrandTotal;
                                hISOrder.Lis_ord_Granddiscount = InvHeader.GrandDiscount;
                                hISOrder.Lis_ord_nettotal = InvHeader.GrandTotal;
                                hISOrder.LIS_Finyear = "2019-2020";
                                hISOrder.LIS_CASHRECIEVEDAMT = 0;
                                hISOrder.LIS_PENDINGTOPAY = 0;
                                hISOrder.LIS_Currentpendingamount = 0;
                                hISOrder.LIS_IsSentforAuthorise = 2;
                                hISOrder.LIS_AuthoriseUserCode = 1;

                                spName = "CreateNewOrder";
                                param = new DynamicParameters();
                                param.Add("@LIS_OrderPatID", hISOrder.LIS_OrderPatID);
                                param.Add("@LIS_VisitID", hISOrder.LIS_VisitID);
                                param.Add("@LIS_OrderType", hISOrder.LIS_OrderType);
                                param.Add("@LIS_OrderDocCode", hISOrder.LIS_OrderDocCode);
                                param.Add("@LIS_isOrderActive", hISOrder.LIS_isOrderActive);
                                param.Add("@LIS_CreateDt", hISOrder.LIS_CreateDt);
                                param.Add("@LIS_USERCODE", hISOrder.LIS_USERCODE);
                                param.Add("@Lis_ord_Grandtotal", hISOrder.Lis_ord_Grandtotal);
                                param.Add("@Lis_ord_Granddiscount", hISOrder.Lis_ord_Granddiscount);
                                param.Add("@Lis_ord_nettotal", hISOrder.Lis_ord_nettotal);
                                param.Add("@LIS_Finyear", hISOrder.LIS_Finyear);
                                param.Add("@LIS_CASHRECIEVEDAMT", hISOrder.LIS_CASHRECIEVEDAMT);
                                param.Add("@LIS_PENDINGTOPAY", hISOrder.LIS_PENDINGTOPAY);
                                param.Add("@LIS_Currentpendingamount", hISOrder.LIS_Currentpendingamount);
                                param.Add("@LIS_IsSentforAuthorise", hISOrder.LIS_IsSentforAuthorise);
                                param.Add("@LIS_AuthoriseUserCode", hISOrder.LIS_AuthoriseUserCode);
                                param.Add("@HospitalID", InvHeader.HospitalID);
                                param.Add("@PatOrderID", InvHeader.PatOrderID);

                                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                                {
                                    object retValueHIS = db.ExecuteScalar<object>(
                                    spName, param, commandType: CommandType.StoredProcedure);

                                    if (retValueHIS != null)
                                    {
                                        OrderStatus = "Create";
                                        spName = "CreateNewOrderPayments";
                                        param = new DynamicParameters();
                                        param.Add("@LIS_CASHRECIEVEDAMT", hISOrder.LIS_CASHRECIEVEDAMT);
                                        param.Add("@LIS_OrderID", Convert.ToInt64(retValueHIS));

                                        object retValueHISs = db.ExecuteScalar<object>(
                                            spName, param, commandType: CommandType.StoredProcedure);

                                        spName = "UpdatePatRegistrationDtl";
                                        param = new DynamicParameters();
                                        param.Add("@LIS_VisitID", hISOrder.LIS_VisitID);
                                        param.Add("@LIS_OrderID", Convert.ToInt64(retValueHIS));
                                        int Results = db.Execute(spName, param, commandType: CommandType.StoredProcedure);

                                        //spName = "UpdateInvestigationOrderid";

                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public bool UpdateConfigDetails(int orderid, int invoiceid)
        {
            bool issuccess = false;
            try
            {
                string spName = "UpdatConfigDtl";
                var param = new DynamicParameters();
                param.Add("@Orderid", orderid);
                param.Add("@Invoiceid", invoiceid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    int Config = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (Config != 0)
                        issuccess = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return issuccess;
        }
        public bool CreateNewPatInvHeader(PatientInvestHeader InvHeader, string IsHISPatient, string HISVisitid, int HISDocid, int HISDeptid,
            string HISPatid, bool HISOrderInsert, out string OrderStatus)
        {
            bool isResult = false;
            OrderStatus = "";
            try
            {
                string spName = "CreateNewPatInvHeader";
                var param = new DynamicParameters();
                param.Add("@Patientid", InvHeader.Patientid);
                param.Add("@VisitId", InvHeader.Visitid);
                param.Add("@GrandTotal", InvHeader.GrandTotal);
                param.Add("@GrandDiscount", InvHeader.GrandDiscount);
                param.Add("@NetTotal", InvHeader.NetTotal);
                param.Add("@HospitalID", InvHeader.HospitalID);
                param.Add("@ClinicID", InvHeader.ClinicID);
                param.Add("@InvestigationNotes", InvHeader.InvestigationNotes);
                param.Add("@Departmentid", InvHeader.Departmentid);
                param.Add("@DepartmentRefNotes", InvHeader.DepartmentRefNotes);
                param.Add("@Doctorid", InvHeader.Doctorid);
                param.Add("@DoctorRefNotes", InvHeader.DoctorRefNotes);
                param.Add("@CreatedDatetime", InvHeader.CreatedDatetime);
                param.Add("@CreatedUser", InvHeader.CreatedUser);
                param.Add("@ModifiedDatetime", InvHeader.ModifiedDatetime);
                param.Add("@ModifiedUser", InvHeader.ModifiedUser);
                param.Add("@IsActive", true);
                param.Add("@IsVerified", InvHeader.IsVerified);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param,
                     commandType: CommandType.StoredProcedure);

                    if (retValue != null)
                    {
                        InvHeader.Seqid = Convert.ToInt64(retValue);
                        isResult = InvHeader.Seqid > 0;
                    }
                }

                if (InvHeader.IsVerified == true)
                {
                    if (IsHISPatient == "1")
                    {
                        if (HISOrderInsert == true)
                        {
                            // DataTable dt = GetHISConfigDetails();
                            DataTable dt = new DataTable();
                            if (dt.Rows.Count > 0)
                            {
                                HISOrder hISOrder = new HISOrder();
                                int Orderid = Convert.ToInt32(dt.Rows[0]["orderid"]);
                                int Invoiceid = Convert.ToInt32(dt.Rows[0]["Invoiceid"]);
                                int HISOrderid = GetHISOrderid(InvHeader.Visitid);
                                DataTable dtorderExist = GetOrderDtls(HISOrderid);
                                if (dtorderExist.Rows.Count > 0 && HISOrderid != 0)
                                {
                                    decimal OrderAmt = Convert.ToDecimal(dtorderExist.Rows[0]["Lis_ord_Grandtotal"]);
                                    decimal Discount = Convert.ToDecimal(dtorderExist.Rows[0]["Lis_ord_Granddiscount"]);
                                    decimal Nettotal = Convert.ToDecimal(dtorderExist.Rows[0]["Lis_ord_nettotal"]);
                                    OrderAmt = OrderAmt + InvHeader.GrandTotal;
                                    Discount = Discount - InvHeader.GrandDiscount;
                                    Nettotal = OrderAmt - Discount;
                                    hISOrder.LIS_OrderID = HISOrderid;
                                    hISOrder.Lis_ord_Grandtotal = OrderAmt;
                                    hISOrder.Lis_ord_Granddiscount = Discount;
                                    hISOrder.Lis_ord_nettotal = Nettotal;
                                    hISOrder.LIS_CASHRECIEVEDAMT = 0;
                                    spName = "UpdateOrder";
                                    param = new DynamicParameters();
                                    param.Add("@LIS_OrderID", hISOrder.LIS_OrderID);
                                    param.Add("@Lis_ord_Grandtotal", hISOrder.Lis_ord_Grandtotal);
                                    param.Add("@Lis_ord_Granddiscount", hISOrder.Lis_ord_Granddiscount);
                                    param.Add("@Lis_ord_nettotal", hISOrder.Lis_ord_nettotal);
                                    param.Add("@LIS_CASHRECIEVEDAMT", hISOrder.LIS_CASHRECIEVEDAMT);
                                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                                    {
                                        object retHISUpdate = db.ExecuteScalar<object>(
                                            spName, param, commandType: CommandType.StoredProcedure);
                                        OrderStatus = "Update";
                                    }

                                }
                            }
                            else
                            {
                                HISOrder hISOrder = new HISOrder();
                                hISOrder.LIS_OrderPatID = HISPatid;
                                hISOrder.LIS_VisitID = InvHeader.Visitid;
                               if(InvHeader.PatientType.Equals("IP"))
                                   hISOrder.LIS_OrderType = 1;
                               else
                                    hISOrder.LIS_OrderType = 0;
                                hISOrder.LIS_OrderDocCode = InvHeader.Doctorid.ToString();
                                hISOrder.LIS_isOrderActive = false;
                                hISOrder.LIS_CreateDt = InvHeader.CreatedDatetime;
                                hISOrder.LIS_USERCODE = Convert.ToInt32(InvHeader.CreatedUser);
                                hISOrder.Lis_ord_Grandtotal = InvHeader.GrandTotal;
                                hISOrder.Lis_ord_Granddiscount = InvHeader.GrandDiscount;
                                hISOrder.Lis_ord_nettotal = InvHeader.GrandTotal;
                                hISOrder.LIS_Finyear = "2019-2020";
                                hISOrder.LIS_CASHRECIEVEDAMT = 0;
                                hISOrder.LIS_PENDINGTOPAY = 0;
                                hISOrder.LIS_Currentpendingamount = 0;
                                hISOrder.LIS_IsSentforAuthorise = 2;
                                hISOrder.LIS_AuthoriseUserCode = 1;

                                spName = "CreateNewOrder";
                                param = new DynamicParameters();
                                param.Add("@LIS_OrderPatID", hISOrder.LIS_OrderPatID);
                                param.Add("@LIS_VisitID", InvHeader.Visitid);
                                param.Add("@LIS_OrderType", hISOrder.LIS_OrderType);
                                param.Add("@LIS_OrderDocCode", hISOrder.LIS_OrderDocCode);
                                param.Add("@LIS_isOrderActive", hISOrder.LIS_isOrderActive);
                                param.Add("@LIS_CreateDt", hISOrder.LIS_CreateDt);
                                param.Add("@LIS_USERCODE", hISOrder.LIS_USERCODE);
                                param.Add("@Lis_ord_Grandtotal", hISOrder.Lis_ord_Grandtotal);
                                param.Add("@Lis_ord_Granddiscount", hISOrder.Lis_ord_Granddiscount);
                                param.Add("@Lis_ord_nettotal", hISOrder.Lis_ord_nettotal);
                                param.Add("@LIS_Finyear", hISOrder.LIS_Finyear);
                                param.Add("@LIS_CASHRECIEVEDAMT", hISOrder.LIS_CASHRECIEVEDAMT);
                                param.Add("@LIS_PENDINGTOPAY", hISOrder.LIS_PENDINGTOPAY);
                                param.Add("@LIS_Currentpendingamount", hISOrder.LIS_Currentpendingamount);
                                param.Add("@LIS_IsSentforAuthorise", hISOrder.LIS_IsSentforAuthorise);
                                param.Add("@LIS_AuthoriseUserCode", hISOrder.LIS_AuthoriseUserCode);
                                param.Add("@HospitalID", InvHeader.HospitalID);
                                param.Add("@PatOrderID", InvHeader.PatOrderID);


                                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                                {
                                    object retValueHIS = db.ExecuteScalar<object>(
                                        spName, param, commandType: CommandType.StoredProcedure);


                                    if (retValueHIS != null)
                                    {
                                        OrderStatus = "Create";
                                        spName = "CreateNewOrderPayments";
                                        param = new DynamicParameters();
                                        param.Add("@LIS_CASHRECIEVEDAMT", 0);
                                        param.Add("@LIS_OrderID", Convert.ToInt64(retValueHIS));

                                        object retValueHISs = db.ExecuteScalar<object>(
                                            spName, param, commandType: CommandType.StoredProcedure);

                                        spName = "UpdatePatRegistrationDtl";
                                        param = new DynamicParameters();
                                        param.Add("@LIS_VisitID", InvHeader.Visitid);
                                        param.Add("@LIS_OrderID", Convert.ToInt64(retValueHIS));
                                        int Result = db.Execute(spName,
                                            param, commandType: CommandType.StoredProcedure);

                                        spName = "UpdateInvestigationOrderid";
                                        param = new DynamicParameters();
                                        param.Add("@LIS_OrderID", Convert.ToInt64(retValueHIS));
                                        param.Add("@LIS_VisitID", InvHeader.Visitid);
                                        int ordResult = db.Execute(spName,
                                            param, commandType: CommandType.StoredProcedure);
                                    }
                                }
                            }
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
        public DataTable GetHISConfigDetails()
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    string SpName = "GetConfigDetails";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dtResult);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public DataTable GetOrderDtls(int Orderid)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = "GetOrderDtls";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@Orderid", Orderid);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception)
            {

                throw;
            }
            return dtResult;
        }
        public DataTable GetPackageDtl(long Packageid)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = "GetPackageDtls";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@Packageid", Packageid);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception)
            {

                throw;
            }
            return dtResult;
        }
        public int DeletePatInvDtl(long SeqID)
        {
            int Result = 0;
            try
            {
                string spName = "DeletePatInvDtl";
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
        public int CreateNewPatInvDtl(PatientInvestDetails details, string IsHISPatient, string HISVisitid, int HISDocid, int HISDeptid, string HISPatid, int Orderlistid, bool IsVerified)
        {
            int Result = 0;
            try
            {
                long ItemexistId = 0;
                int Orderid = 0;
                string spName = "";
                var param = new DynamicParameters();
                if (IsVerified == true)
                {
                    if (IsHISPatient == "1")
                    {
                        bool TestActiveCheck = IsInvestigationActive(details.InvestigationSeqid);
                        if (TestActiveCheck == true)
                        {
                            int HISOrderid = GetHISOrderid(details.Visitid);
                            if (details.HIS_PackageActive == true)
                            {
                                HISOrderDtl hISOrderDtl = new HISOrderDtl();
                                int Invoiceid = 0;
                                DataTable dtorderExist = GetOrderDtls(HISOrderid);
                                if (dtorderExist.Rows.Count > 0)
                                {
                                    Orderid = Convert.ToInt32(dtorderExist.Rows[0]["LIS_OrderID"]);
                                }
                                else
                                {
                                    Orderid = HISOrderid;
                                }
                                DataTable dtpackagedtl = GetPackageDtl(details.InvestigationSeqid);
                                if (dtpackagedtl.Rows.Count > 0)
                                {
                                    for (int i = 0; i < dtpackagedtl.Rows.Count; i++)
                                    {
                                        int PackageTestid = Convert.ToInt32(dtpackagedtl.Rows[i]["HIS_PACKAGETESTID"]);
                                        decimal PackOrderAmt = Convert.ToDecimal(dtpackagedtl.Rows[i]["HIS_PACKAGETESTTOTALAMT"]);
                                        hISOrderDtl.LIS_OrderId = Orderid;
                                        hISOrderDtl.LIS_TestID = PackageTestid;
                                        hISOrderDtl.Lis_Deptid = GetDeptid(hISOrderDtl.LIS_TestID);
                                        hISOrderDtl.LIS_isOrderListActive = false;
                                        hISOrderDtl.LIS_InvoiceNo = Invoiceid;
                                        hISOrderDtl.LIS_ordercreateDt = details.CreatedDatetime;
                                        hISOrderDtl.LIS_UserCode = Convert.ToInt64(details.CreatedUser);
                                        hISOrderDtl.LIS_LastModifyUsercode = 1;
                                        hISOrderDtl.LIS_ISStat = false;
                                        hISOrderDtl.Lis_Ordqty = 1;
                                        hISOrderDtl.Lis_ordprice = PackOrderAmt;
                                        hISOrderDtl.Lis_orddiscount = 0;
                                        hISOrderDtl.Lis_ordtotal = PackOrderAmt;

                                        spName = "CreateNewOrderDtl";
                                        param = new DynamicParameters();
                                        param.Add("@LIS_OrderId", hISOrderDtl.LIS_OrderId);
                                        param.Add("@LIS_TestID", hISOrderDtl.LIS_TestID);
                                        param.Add("@Lis_Deptid", hISOrderDtl.Lis_Deptid);
                                        param.Add("@LIS_isOrderListActive", hISOrderDtl.LIS_isOrderListActive);
                                        param.Add("@LIS_ordercreateDt", hISOrderDtl.LIS_ordercreateDt);
                                        param.Add("@LIS_UserCode", hISOrderDtl.LIS_UserCode);
                                        param.Add("@LIS_ISStat", hISOrderDtl.LIS_ISStat);
                                        param.Add("@Lis_Ordqty", hISOrderDtl.Lis_Ordqty);
                                        param.Add("@Lis_ordprice", hISOrderDtl.Lis_ordprice);
                                        param.Add("@Lis_orddiscount", hISOrderDtl.Lis_orddiscount);
                                        param.Add("@Lis_ordtotal", hISOrderDtl.Lis_ordtotal);
                                        param.Add("@HospitalID", details.HospitalID);

                                        using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                                        {
                                            Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);

                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (IsHISPatient == "1")
                                {
                                    HISOrderDtl hISOrderDtl = new HISOrderDtl();
                                    int Invoiceid = 0;
                                    DataTable dtorderExist = GetOrderDtls(HISOrderid);
                                    if (dtorderExist.Rows.Count > 0)
                                    {
                                        Orderid = Convert.ToInt32(dtorderExist.Rows[0]["LIS_OrderID"]);
                                    }
                                    else
                                    {
                                        Orderid = HISOrderid;
                                    }

                                    hISOrderDtl.LIS_OrderId = Orderid;
                                    hISOrderDtl.LIS_TestID = details.InvestigationSeqid;
                                    hISOrderDtl.Lis_Deptid = GetDeptid(hISOrderDtl.LIS_TestID);
                                    hISOrderDtl.LIS_isOrderListActive = false;
                                    hISOrderDtl.LIS_InvoiceNo = Invoiceid;
                                    hISOrderDtl.LIS_ordercreateDt = details.CreatedDatetime;
                                    hISOrderDtl.LIS_UserCode = Convert.ToInt64(details.CreatedUser);
                                    hISOrderDtl.LIS_LastModifyUsercode = 1;
                                    hISOrderDtl.LIS_ISStat = false;
                                    hISOrderDtl.Lis_Ordqty = 1;
                                    hISOrderDtl.Lis_ordprice = details.InvestigationTotal;
                                    hISOrderDtl.Lis_orddiscount = 0;
                                    hISOrderDtl.Lis_ordtotal = details.InvestigationTotal;

                                    spName = "CreateNewOrderDtl";
                                    param = new DynamicParameters();
                                    param.Add("@LIS_OrderId", hISOrderDtl.LIS_OrderId);
                                    param.Add("@LIS_TestID", hISOrderDtl.LIS_TestID);
                                    param.Add("@Lis_Deptid", hISOrderDtl.Lis_Deptid);
                                    param.Add("@LIS_isOrderListActive", hISOrderDtl.LIS_isOrderListActive);
                                    param.Add("@LIS_ordercreateDt", hISOrderDtl.LIS_ordercreateDt);
                                    param.Add("@LIS_UserCode", hISOrderDtl.LIS_UserCode);
                                    param.Add("@LIS_ISStat", hISOrderDtl.LIS_ISStat);
                                    param.Add("@Lis_Ordqty", hISOrderDtl.Lis_Ordqty);
                                    param.Add("@Lis_ordprice", hISOrderDtl.Lis_ordprice);
                                    param.Add("@Lis_orddiscount", hISOrderDtl.Lis_orddiscount);
                                    param.Add("@Lis_ordtotal", hISOrderDtl.Lis_ordtotal);
                                    param.Add("@HospitalID", details.HospitalID);

                                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                                    {
                                        Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                                    }
                                }
                            }
                            //spName = "UpdatePatInvDtl";
                            //param = new DynamicParameters();
                            //param.Add("@PatInvestHeaderSeqid", details.PatInvestHeaderSeqid);
                            //param.Add("@InvestigationSeqid", details.InvestigationSeqid);
                            //param.Add("@HISOrderid", HISOrderid);
                            //int ResultEmrOrder = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                        }
                    }
                }
                if (IsVerified == true)
                    ItemexistId = IsPatInvOrderExists(details.PatInvestHeaderSeqid, details.InvestigationSeqid);
                if (ItemexistId == 0)
                {
                    spName = "CreateNewPatInvDtl";
                    param = new DynamicParameters();
                    param.Add("@PatInvestHeaderSeqid", details.PatInvestHeaderSeqid);
                    param.Add("@InvestigationSeqid", details.InvestigationSeqid);
                    param.Add("@InvestigationName", details.InvestigationName);
                    param.Add("@InvestigationTotal", details.InvestigationTotal);
                    param.Add("@InvestigationDiscount", details.InvestigationDiscount);
                    param.Add("@InvestigationNetAmt", details.InvestigationNetAmt);
                    param.Add("@IsActive", details.IsActive);
                    param.Add("@IsVerified", details.IsVerified);
                    param.Add("@HISOrderid", Orderid);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        int ResultEmr = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int GetDeptid(long Testid)
        {
            int Deptid = 0;
            try
            {
                string spName = "GetDeptid";
                var param = new DynamicParameters();
                param.Add("@Testid", Testid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param,
                    commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt32(retValue);
                        Deptid = count;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Deptid;
        }
        public int GetHISOrderid(string Visitid)
        {
            int HISOrderid = 0;
            try
            {
                string spName = "GetHISOrderidByVisitID";
                var param = new DynamicParameters();
                param.Add("@Visitid", Visitid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param,
                     commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt32(retValue);
                        HISOrderid = count;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return HISOrderid;
        }
        public List<OldInvestigationView> GetInvestigationViewByID(long SeqID, string IsHISPatient)
        {
            List<OldInvestigationView> lstResult = new List<OldInvestigationView>();
            try
            {
                string spName = "GetLatestPatInvestByID";
                var param = new DynamicParameters();
                param.Add("@InvHeaderid", SeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OldInvestigationView>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<OldInvestigationView>();
                }

                if (IsHISPatient == "0")
                {
                    if (lstResult.Count > 0)
                    {
                        for (int i = 0; i < lstResult.Count; i++)
                        {
                            long InvestigationId = lstResult[i].InvestigationSeqid;
                            int HISOrderid = lstResult[i].HIS_Orderid;
                            spName = "GetTestResult";
                            param = new DynamicParameters();
                            param.Add("@InvestigationId", InvestigationId);
                            param.Add("@HISOrderid", HISOrderid);
                            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                            {
                                object retValue = db.ExecuteScalar<object>(
                                spName, param, commandType: CommandType.StoredProcedure);
                                if (retValue != null)
                                    lstResult[i].LIS_RESULT = retValue.ToString();
                            }


                            spName = "GetProfileid";
                            param = new DynamicParameters();
                            param.Add("@InvestigationId", InvestigationId);
                            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                            {
                                object retProfileid = db.ExecuteScalar<object>(
                                spName, param, commandType: CommandType.StoredProcedure);
                                if (retProfileid != null)
                                    lstResult[i].LIS_Profileid = Convert.ToInt32(retProfileid);
                            }


                            spName = "GetPackageid";
                            param = new DynamicParameters();
                            param.Add("@InvestigationId", InvestigationId);
                            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                            {
                                object retpackageid = db.ExecuteScalar<object>(
                                 spName, param, commandType: CommandType.StoredProcedure);
                                if (retpackageid != null)
                                    lstResult[i].LIS_Packageid = Convert.ToInt32(retpackageid);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long GetInvHeaderSeqid(long Patseqid)
        {
            long Result = 0;
            try
            {
                string spName = "GetInvHeaderSeqid";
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
        public decimal GetTotalOrderAmt(string Visitid)
        {
            decimal Result = 0;
            try
            {
                string spName = "GetTotalOrderAmt";
                var param = new DynamicParameters();
                param.Add("@Visitid", Visitid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(
                        spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        decimal count = Convert.ToDecimal(retValue);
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
        public List<PatientInvestHeader> GetInvestigationByPatid(long PatSeqid)
        {
            List<PatientInvestHeader> lstResult = new List<PatientInvestHeader>();
            try
            {
                string spName = "GetInvestHeaderByPatid";
                var param = new DynamicParameters();
                param.Add("@PatSeqid", PatSeqid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientInvestHeader>(
                        spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInvestHeader>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInvestDetails> GetInvestDetailsByPatid(long PatSeqid, string IsHISPatient)
        {
            List<PatientInvestDetails> lstResult = new List<PatientInvestDetails>();
            try
            {
                string spName = "GetInvestDetailsByPatid";
                var param = new DynamicParameters();
                param.Add("@PatSeqid", PatSeqid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientInvestDetails>(
                    spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInvestDetails>();
                }

                if (IsHISPatient == "1")
                {
                    if (lstResult.Count > 0)
                    {
                        for (int i = 0; i < lstResult.Count; i++)
                        {
                            long InvestigationId = lstResult[i].InvestigationSeqid;
                            int HISOrderid = lstResult[i].HIS_Orderid;
                            spName = "GetTestResult";
                            param = new DynamicParameters();
                            param.Add("@InvestigationId", InvestigationId);
                            param.Add("@HISOrderid", HISOrderid);
                            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                            {
                                object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                                if (retValue != null)
                                    lstResult[i].LIS_RESULT = retValue.ToString();
                            }


                            spName = "GetProfileid";
                            param = new DynamicParameters();
                            param.Add("@InvestigationId", InvestigationId);
                            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                            {
                                object retProfileid = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                                if (retProfileid != null)
                                    lstResult[i].LIS_Profileid = Convert.ToInt32(retProfileid);
                            }


                            spName = "GetPackageid";
                            param = new DynamicParameters();
                            param.Add("@InvestigationId", InvestigationId);
                            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                            {
                                object retpackageid = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                                if (retpackageid != null)
                                    lstResult[i].LIS_Packageid = Convert.ToInt32(retpackageid);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInvestHeader> GetInvestigationByVisitid(string Visitid)
        {
            List<PatientInvestHeader> lstResult = new List<PatientInvestHeader>();
            try
            {
                string spName = "GetInvestHeaderByVisitid";
                var param = new DynamicParameters();
                param.Add("@Visitid", Visitid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientInvestHeader>(
                    spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInvestHeader>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInvestDetails> GetInvestDetailsByVisitid(string Visitid, string IsHISPatient)
        {
            List<PatientInvestDetails> lstResult = new List<PatientInvestDetails>();
            try
            {
                string spName = "GetInvestDetailsByVisitid";
                var param = new DynamicParameters();
                param.Add("@Visitid", Visitid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientInvestDetails>(
                    spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInvestDetails>();
                }

                if (IsHISPatient == "1")
                {
                    if (lstResult.Count > 0)
                    {
                        for (int i = 0; i < lstResult.Count; i++)
                        {
                            long InvestigationId = lstResult[i].InvestigationSeqid;
                            int HISOrderid = lstResult[i].HIS_Orderid;
                            spName = "GetTestResult";
                            param = new DynamicParameters();
                            param.Add("@InvestigationId", InvestigationId);
                            param.Add("@HISOrderid", HISOrderid);
                            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                            {
                                object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                                if (retValue != null)
                                    lstResult[i].LIS_RESULT = retValue.ToString();
                            }


                            spName = "GetProfileid";
                            param = new DynamicParameters();
                            param.Add("@InvestigationId", InvestigationId);
                            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                            {
                                object retProfileid = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                                if (retProfileid != null)
                                    lstResult[i].LIS_Profileid = Convert.ToInt32(retProfileid);
                            }


                            spName = "GetPackageid";
                            param = new DynamicParameters();
                            param.Add("@InvestigationId", InvestigationId);
                            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                            {
                                object retpackageid = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                                if (retpackageid != null)
                                    lstResult[i].LIS_Packageid = Convert.ToInt32(retpackageid);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInvestDetails> GetProfileDetailsPrint(int Profileid, int Orderid)
        {
            List<PatientInvestDetails> lstResult = new List<PatientInvestDetails>();
            try
            {
                string spName = "GetProfileTestes";
                var param = new DynamicParameters();
                param.Add("@Profileid", Profileid);
                param.Add("@Orderid", Orderid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<PatientInvestDetails>(spName, param,
                                 commandType: CommandType.StoredProcedure).AsList<PatientInvestDetails>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInvestDetails> GetPackageDetailsPrint(int Packageid, int Orderid)
        {
            List<PatientInvestDetails> lstResult = new List<PatientInvestDetails>();
            try
            {
                string spName = "GetPackageTestes";
                var param = new DynamicParameters();
                param.Add("@Packageid", Packageid);
                param.Add("@Orderid", Orderid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    lstResult = db.Query<PatientInvestDetails>(spName, param,
                                commandType: CommandType.StoredProcedure).AsList<PatientInvestDetails>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool CreateNewDepartment(DepartmentMaster departmentMaster)
        {
            bool isResult = false;
            try
            {
                string spName = "";
                spName = "CreateNewCrossDepartment";
                var param = new DynamicParameters();
                param.Add("@DepartmentName", departmentMaster.DepartmentName);
                param.Add("@CreatedDatetime", departmentMaster.CreatedDate);
                param.Add("@CreatedUser", departmentMaster.CreatedUser);
                param.Add("@ModifiedDatetime", departmentMaster.ModifyDate);
                param.Add("@ModifiedUser", departmentMaster.ModifiedUser);
                param.Add("@Isactive", departmentMaster.Isactive);
                param.Add("@IsCrossReferral", departmentMaster.IsCrossReferral);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param,
                    commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        departmentMaster.DeptSeqID = Convert.ToInt64(retValue);
                        isResult = departmentMaster.DeptSeqID > 0;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public decimal GetPackageHeaderAmt(long Packageid)
        {
            decimal Result = 0;
            try
            {
                string spName = "GetPackageHeaderAmt";
                var param = new DynamicParameters();
                param.Add("@Packageid", Packageid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToDecimal(retValue);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int IsHISPicNameExists(string PicName, long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "IsHISPicNameExists";
                var param = new DynamicParameters();
                param.Add("@PickListName", PicName);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(
                    spName, param, commandType: CommandType.StoredProcedure);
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
                _errorlog.WriteErrorLog(ex.ToString());
                return Result;
            }
        }
        public bool IsHISInvestigationExists(long InvPickId, long InvestigationId)
        {
            bool isResult = false;
            try
            {
                string spName = "IsHISInvestigationExists";
                var param = new DynamicParameters();
                param.Add("@InvestigationId", InvestigationId);
                param.Add("@InvPicId", InvPickId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param,
                    commandType: CommandType.StoredProcedure);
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
        public int CreateNewHISPickListDetails(HISPackageHeader deatails)
        {
            string spName = "CreateNewHISInvestPickListDetails";
            int retValue = 0;
            try
            {
                var param = new DynamicParameters();
                param.Add("@HIS_PackageID", deatails.HIS_PackageID);
                param.Add("@HIS_PACKAGETESTID", deatails.HIS_TestID);
                param.Add("@HIS_PACKAGETESTQTY", 1);
                param.Add("@HIS_PACKAGETESTAMT", deatails.HIS_TestAmt);
                param.Add("@HIS_PACKAGETESTTOTALAMT", deatails.HIS_TestAmt);
                param.Add("@HIS_IS_PACKAGEACTIVE", true);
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
        public long CreateNewHISPickListHeader(HISPackageHeader header, long HospitalID)
        {
            long isResult = 0;
            try
            {
                string spName = "CreateNewHISInvestPickListHeader";
                var param = new DynamicParameters();
                param.Add("@HIS_PACKAGENAME", header.HIS_PACKAGENAME);
                param.Add("@HIS_PACKAGEALIASNAME", header.HIS_PACKAGEALIASNAME);
                param.Add("@HIS_PACKAGEACTIVE", true);
                param.Add("@HIS_PACKAGETYPE", header.HIS_PACKAGETYPE);
                param.Add("@HIS_PACKAGETOTALAMT", header.HIS_PACKAGETOTALAMT);
                param.Add("@HIS_PACKAGEDISC_AMOUNT", header.HIS_PACKAGEDISC_AMOUNT);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(
                    spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        header.HIS_PackageID = Convert.ToInt64(retValue);
                        isResult = header.HIS_PackageID;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public List<int> GetOrderids(long Patseqid)
        {
            List<int> lstResult = new List<int>();
            try
            {
                string spName = "GetOrderids";
                var param = new DynamicParameters();
                param.Add("@Patseqid", Patseqid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<int>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<int>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<HISProfile> GetProfilelist(int Orderid, int Profileid, int Packageid, long Investid)
        {
            List<HISProfile> lstResult = new List<HISProfile>();
            try
            {
                string spName = "";
                if (Profileid != 0)
                {
                    spName = "GetProfileSubTestresults";
                    var param = new DynamicParameters();
                    param.Add("@Orderid", Orderid);
                    param.Add("@Profileid", Profileid);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                    {
                        lstResult = db.Query<HISProfile>(spName, param, commandType: CommandType.StoredProcedure).AsList<HISProfile>();
                    }

                }
                else if (Packageid != 0)
                {
                    spName = "GetPackageSubTestresults";
                    var param = new DynamicParameters();
                    param.Add("@Orderid", Orderid);
                    param.Add("@Packageid", Packageid);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("HIS")))
                    {
                        lstResult = db.Query<HISProfile>(spName, param, commandType: CommandType.StoredProcedure).AsList<HISProfile>();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<InvestigationMaster> GetInvestigationByName(string InvestName)
        {
            List<InvestigationMaster> lstResult = new List<InvestigationMaster>();
            try
            {
                string spName = "GetInvestigationByName";
                var param = new DynamicParameters();
                param.Add("@InvestName", InvestName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<InvestigationMaster>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<InvestigationMaster>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public DataSet GetOldInvestigation(long PatSeqid, string Visitid)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetOldInvestigation", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Patientid", SqlDbType.BigInt).Value = PatSeqid;
                        cmd.Parameters.Add("@Visitid", SqlDbType.VarChar).Value = Visitid;
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        ds.Tables[0].TableName = "LastInvestDetails";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return ds;
        }
        public List<PatientInvestView> GetLastPatientInvestHeader(string PatientId)
        {
            List<PatientInvestView> lstResult = new List<PatientInvestView>();
            try
            {
                string spName = "GetLastPatientInvestHeader";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientInvestView>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInvestView>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<PatientInvestDetails> GetPatInvestDetailsByID(long HeaderSeqId)
        {
            List<PatientInvestDetails> lstResult = new List<PatientInvestDetails>();
            try
            {
                string spName = "GetPatInvestDetailsByID";
                var param = new DynamicParameters();
                param.Add("@PatInvestHdtID", HeaderSeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientInvestDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<PatientInvestDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int IsAlreadyInvestExists(long PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyInvestExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param,
                    commandType: CommandType.StoredProcedure);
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
        public int IsAlreadyNotVerifyInvest(long PatientID, string VisitID)
        {
            int Result = 0;
            try
            {
                string spName = "IsAlreadyNotVerifyInvest";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@VisitID", VisitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param,
                    commandType: CommandType.StoredProcedure);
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
        public long IsPatInvOrderExists(long Invheaderid, long Invdetailid)
        {
            long Result = 0;
            try
            {
                string spName = "IsPatInvOrderExists";
                var param = new DynamicParameters();
                param.Add("@Invheaderid", Invheaderid);
                param.Add("@Invdetailid", Invdetailid);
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
        public bool IsInvestigationActive(long InvestigationId)
        {
            bool isResult = false;
            try
            {
                string spName = "IsInvestigationActive";
                var param = new DynamicParameters();
                param.Add("@InvestigationId", InvestigationId);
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
    }
}
