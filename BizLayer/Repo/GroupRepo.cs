using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace BizLayer.Repo
{
    public class GroupRepo : IGroupRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public GroupRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }

        public List<GroupTypeMaster> GetGroupTypeMaster()
        {
            List<GroupTypeMaster> lstResult = new List<GroupTypeMaster>();
            try
            {
                string SpName = "GetGroupTypeMaster";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<GroupTypeMaster>(SpName, null, commandType: CommandType.StoredProcedure).AsList<GroupTypeMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public long CreateNewGroupMaster(GroupMaster groupMaster)
        {
            long result = 0;
            try
            {
                string SpName = "CreateNewGroupMaster";
                var param = new DynamicParameters();
                param.Add("@GroupTypeId", groupMaster.GroupTypeId);
                param.Add("@GroupName", groupMaster.GroupName);
                param.Add("@GroupAddress1", groupMaster.GroupAddress1);
                param.Add("@GroupAddress2", groupMaster.GroupAddress2);
                param.Add("@GroupArea", groupMaster.GroupArea);
                param.Add("@GroupCityId", groupMaster.GroupCityId);
                param.Add("@GroupPincode", groupMaster.GroupPincode);
                param.Add("@GroupStateId", groupMaster.GroupStateId);
                param.Add("@GroupCountryId", groupMaster.GroupCountryId);
                param.Add("@GroupEmailId", groupMaster.GroupEmailId);
                param.Add("@GroupMobileNo", groupMaster.GroupMobileNo);
                param.Add("@GroupFax", groupMaster.GroupFax);
                param.Add("@GroupPhone", groupMaster.GroupPhone);
                param.Add("@GroupPanNo", groupMaster.GroupPanNo);
                param.Add("@GroupTanNo", groupMaster.GroupTanNo);
                param.Add("@GroupGST", groupMaster.GroupGST);
                param.Add("@GroupContactPerson", groupMaster.GroupContactPerson);
                param.Add("@GroupAuthPerson", groupMaster.GroupAuthPerson);
                param.Add("@GroupAuthReference", groupMaster.GroupAuthReference);
                param.Add("@GroupAuthDate", groupMaster.GroupAuthDate);
                param.Add("@GroupAllowOP", groupMaster.GroupAllowOP);
                param.Add("@GroupAllowIP", groupMaster.GroupAllowIP);
                param.Add("@GroupAllowPharmacy", groupMaster.GroupAllowPharmacy);
                param.Add("@GroupCreditLimit", groupMaster.GroupCreditLimit);
                param.Add("@GroupReversedCreditLimit", groupMaster.GroupReversedCreditLimit);
                param.Add("@GroupEffectFrom", groupMaster.GroupEffectFrom);
                param.Add("@GroupEffectUntil", groupMaster.GroupEffectUntil);
                param.Add("@LimitExpiry", groupMaster.LimitExpiry);
                param.Add("@LimitClosed", groupMaster.LimitClosed);
                param.Add("@GroupNotes", groupMaster.GroupNotes);
                param.Add("@CreatedBy", groupMaster.CreatedBy);
                param.Add("@CreatedDatetime", groupMaster.CreatedDatetime);
                param.Add("@ClinicID", groupMaster.ClinicID);
                param.Add("@HospitalID", groupMaster.HospitalID);
                param.Add("@IsActive", groupMaster.IsActive);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retvalue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retvalue != null)
                    {
                        result = Convert.ToInt64(retvalue);
                        groupMaster.GroupId = result;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public long UpdateGroupMaster(GroupMaster groupMaster)
        {
            long result = 0;
            try
            {
                string SpName = "UpdateGroupMaster";
                var param = new DynamicParameters();
                param.Add("@GroupId", groupMaster.GroupId);
                param.Add("@GroupTypeId", groupMaster.GroupTypeId);
                param.Add("@GroupName", groupMaster.GroupName);
                param.Add("@GroupAddress1", groupMaster.GroupAddress1);
                param.Add("@GroupAddress2", groupMaster.GroupAddress2);
                param.Add("@GroupArea", groupMaster.GroupArea);
                param.Add("@GroupCityId", groupMaster.GroupCityId);
                param.Add("@GroupPincode", groupMaster.GroupPincode);
                param.Add("@GroupStateId", groupMaster.GroupStateId);
                param.Add("@GroupCountryId", groupMaster.GroupCountryId);
                param.Add("@GroupEmailId", groupMaster.GroupEmailId);
                param.Add("@GroupMobileNo", groupMaster.GroupMobileNo);
                param.Add("@GroupFax", groupMaster.GroupFax);
                param.Add("@GroupPhone", groupMaster.GroupPhone);
                param.Add("@GroupPanNo", groupMaster.GroupPanNo);
                param.Add("@GroupTanNo", groupMaster.GroupTanNo);
                param.Add("@GroupGST", groupMaster.GroupGST);
                param.Add("@GroupContactPerson", groupMaster.GroupContactPerson);
                param.Add("@GroupAuthPerson", groupMaster.GroupAuthPerson);
                param.Add("@GroupAuthReference", groupMaster.GroupAuthReference);
                param.Add("@GroupAuthDate", groupMaster.GroupAuthDate);
                param.Add("@GroupAllowOP", groupMaster.GroupAllowOP);
                param.Add("@GroupAllowIP", groupMaster.GroupAllowIP);
                param.Add("@GroupAllowPharmacy", groupMaster.GroupAllowPharmacy);
                param.Add("@GroupCreditLimit", groupMaster.GroupCreditLimit);
                param.Add("@GroupReversedCreditLimit", groupMaster.GroupReversedCreditLimit);
                param.Add("@GroupEffectFrom", groupMaster.GroupEffectFrom);
                param.Add("@GroupEffectUntil", groupMaster.GroupEffectUntil);
                param.Add("@LimitExpiry", groupMaster.LimitExpiry);
                param.Add("@LimitClosed", groupMaster.LimitClosed);
                param.Add("@GroupNotes", groupMaster.GroupNotes);
                param.Add("@ModifiedBy", groupMaster.ModifiedBy);
                param.Add("@ModifiedDatetime", groupMaster.ModifiedDatetime);
                param.Add("@ClinicID", groupMaster.ClinicID);
                param.Add("@HospitalID", groupMaster.HospitalID);
                param.Add("@IsActive", groupMaster.IsActive);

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

        
        public List<GroupMaster> GetAllGroupMasterByScreen(string Search, int GroupTypeId, long ClinicID, long HospitalID)
        {
            List<GroupMaster> lstResult = new List<GroupMaster>();
            try
            {
                string SpName = "GetAllGroupMasterByScreen";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@GroupTypeId", GroupTypeId);
                param.Add("@ClinicID", ClinicID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<GroupMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<GroupMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }

        public List<GroupMaster> GetAllGroupMasterBySearch(string Search, int GroupTypeId, long ClinicID, long HospitalID)
        {
            List<GroupMaster> lstResult = new List<GroupMaster>();
            try
            {
                string SpName = "GetAllGroupMasterBySearch";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@GroupTypeId", GroupTypeId);
                param.Add("@ClinicID", ClinicID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<GroupMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<GroupMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<GroupMaster> GetAllGroupBillByDate(string Search, string FromDate, string ToDate, string BillType,
              long ClinicID, long HospitalID, string ClinicIds)
        {
            List<GroupMaster> lstResult = new List<GroupMaster>();
            string StrQuery = "";
            string Pharmcon = "";

            try
            {
                if (BillType == "Pharmacy")
                {
                    ClinicIds = ClinicIds.Replace(" ", ",");
                    Pharmcon = _configuration.GetConnectionString("Pharmacy");
                    var csb = new SqlConnectionStringBuilder(Pharmcon);
                    string InitialCatalog = csb.InitialCatalog;

                    StrQuery = @" Select  GM.GroupId,GM.GroupName, Count(CSH.PH_CSH_BILLNO) as BillCount, SUM(ABS(CSH.PH_CSH_NETTAMOUNT - ISNULL(RSH.PH_RET_NETTAMOUNT, 0))) AS BillValue 
                    From " + InitialCatalog + ".[dbo].HIS_PH_T_CSHBILL_DOC_HDR CSH " +
                   // "left join "+InitialCatalog +".[dbo].HIS_PH_T_RETBILL_DOC_HDR RSH on CSH.PH_CSH_BILLNO=RSH.PH_CSH_BILLNO  " +
                   "LEFT JOIN (SELECT PH_CSH_BILLNO,SUM(PH_RET_NETTAMOUNT) AS PH_RET_NETTAMOUNT FROM " + InitialCatalog + ".[dbo].HIS_PH_T_RETBILL_DOC_HDR GROUP BY PH_CSH_BILLNO) RSH ON CSH.PH_CSH_BILLNO = RSH.PH_CSH_BILLNO " +
                    "inner join GroupMaster GM on GM.GroupId=CSH.PH_CSH_CompanyId  " +
                    "left join CompanyInvoiceMaster_Dtl as CID on CSH.PH_CSH_BILLNO=CID.HIS_BillNO and CID.HIS_Active=1 " +
                    "and CID.HIS_TransHrdSeqID in (Select CI.HIS_TransID from CompanyInvoiceMaster as CI where CI.HIS_ClaimType='Pharmacy') " +
                    "Where CSH.HospitalID = " + HospitalID + " and (CSH.PH_CSH_BILLDT >= '" + FromDate + "' and CSH.PH_CSH_BILLDT <= '" + ToDate + "' ) " +
                    "and CSH.IsCompanyBill=1 and CSH.PH_CSH_ISactive = 1 and PH_CSH_PATTYPE!='IP' and CSH.ClinicID in (" + ClinicIds + ") " +
                    "and (CID.HIS_TransID is null or CID.HIS_TransID = 0) and GM.IsActive = 1 and GM.GroupTypeId = 1 and CSH.PH_CSH_NETTAMOUNT <> ISNULL(RSH.PH_RET_NETTAMOUNT,0)  ";
                    if (Search != "" && Search != null)
                    {
                        StrQuery += " and(GM.GroupName Like '%" + Search + "%') ";
                    }

                    StrQuery += @"group by GM.GroupId,GM.GroupName 
                                  having Count(CSH.PH_CSH_BILLNO) > 0";

                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        lstResult = db.Query<GroupMaster>(StrQuery).AsList<GroupMaster>();
                    }
                }
                else
                {
                    string SpName = "GetAllGroupBillByDate";
                    var param = new DynamicParameters();
                    param.Add("@Search", Search);
                    param.Add("@FromDate", FromDate);
                    param.Add("@ToDate", ToDate);
                    param.Add("@BillType", BillType);
                    param.Add("@ClinicID", ClinicID);
                    param.Add("@HospitalID", HospitalID);
                    param.Add("@ClinicIds", ClinicIds);

                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        lstResult = db.Query<GroupMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<GroupMaster>();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<GroupMaster> GetGroupMasterById(long GroupId, long ClinicID, long HospitalID)
        {
            List<GroupMaster> lstResult = new List<GroupMaster>();
            try
            {
                string SpName = "GetGroupMasterById";
                var param = new DynamicParameters();
                param.Add("@GroupId", GroupId);
                param.Add("@ClinicID", ClinicID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<GroupMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<GroupMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public GroupMaster CheckGroupNameExists(long GroupId, string GroupName, string GroupGST, int GroupTypeId, string GroupTypeName, long HospitalID)
        {
            GroupMaster result = new GroupMaster();
            try
            {
                string SpName = "CheckGroupNameExists";
                var param = new DynamicParameters();
                param.Add("@GroupId", GroupId);
                param.Add("@GroupName", GroupName);
                param.Add("@GroupGST", GroupGST);
                param.Add("@GroupTypeId", GroupTypeId);
                param.Add("@GroupTypeName", GroupTypeName);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.QueryFirstOrDefault<GroupMaster>(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public bool IsGroupTestMappingExists(long TestId, long GroupId, long HospitalId, long ClinicID)
        {
            bool Result = false;
            string spName = "IsGroupTestMappingExists";
            var param = new DynamicParameters();
            param.Add("@TestId", TestId);
            param.Add("@GroupId", GroupId);
            param.Add("@HospitalId", HospitalId);
            param.Add("@ClinicID", ClinicID);

            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue) > 0;
                }
            }
            return Result;
        }
        public int CreateNewGroupTestMapping(GroupTestMapping groupTestMapping)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewGroupTestMapping";
                var param = new DynamicParameters();
                param.Add("@GroupId", groupTestMapping.GroupId);
                param.Add("@GroupTypeId", groupTestMapping.GroupTypeId);
                param.Add("@TestId", groupTestMapping.TestId);
                param.Add("@GroupOPRate", groupTestMapping.GroupOPRate);
                param.Add("@GroupIPRate", groupTestMapping.GroupIPRate);
                param.Add("@TestDisallow", groupTestMapping.TestDisallow);
                param.Add("@CreatedBy", groupTestMapping.CreatedBy);
                param.Add("@CreatedDatetime", groupTestMapping.CreatedDatetime);
                param.Add("@IsActive", groupTestMapping.IsActive);
                param.Add("@HospitalID", groupTestMapping.HospitalID);
                param.Add("@ClinicID", groupTestMapping.ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int UpdateGroupTestMappingbyID(GroupTestMapping groupTestMapping)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateGroupTestMappingbyID";
                var param = new DynamicParameters();
                param.Add("@GroupId", groupTestMapping.GroupId);
                param.Add("@GroupTypeId", groupTestMapping.GroupTypeId);
                param.Add("@TestId", groupTestMapping.TestId);
                param.Add("@GroupOPRate", groupTestMapping.GroupOPRate);
                param.Add("@GroupIPRate", groupTestMapping.GroupIPRate);
                param.Add("@TestDisallow", groupTestMapping.TestDisallow);
                param.Add("@ModifiedBy", groupTestMapping.ModifiedBy);
                param.Add("@ModifiedDatetime", groupTestMapping.ModifiedDatetime);
                param.Add("@HospitalID", groupTestMapping.HospitalID);
                param.Add("@ClinicID", groupTestMapping.ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public bool ApplyPercentageToAll(GroupTestMapping groupTestMapping)
        {
            bool result = false;
            try
            {
                string spName = "ApplyPercentageToAll";
                var param = new DynamicParameters();
                param.Add("@GroupId", groupTestMapping.GroupId);
                param.Add("@GroupTypeId", groupTestMapping.GroupTypeId);
                param.Add("@Operator", groupTestMapping.Operator);
                param.Add("@Percentage", groupTestMapping.Percentage);
                param.Add("@OPIP", groupTestMapping.OPIP);
                param.Add("@CreatedBy", groupTestMapping.CreatedBy);
                param.Add("@CreatedDatetime", groupTestMapping.CreatedDatetime);
                param.Add("@IsActive", groupTestMapping.IsActive);
                param.Add("@HospitalID", groupTestMapping.HospitalID);
                param.Add("@ClinicID", groupTestMapping.ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                        result = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public int DeleteGroupMappedService(long GroupId, long TestId, long HospitalID)
        {
            int retvalue = 0;
            try
            {
                string spName = "DeleteGroupMappedService";
                var param = new DynamicParameters();
                param.Add("@GroupId", GroupId);
                param.Add("@TestId", TestId);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public List<GroupMaster> GetMappedGroupMaster(long GroupId, int GroupTypeId, long ClinicID, long HospitalID)
        {
            List<GroupMaster> lstResult = new List<GroupMaster>();
            try
            {
                string SpName = "GetMappedGroupMaster";
                var param = new DynamicParameters();
                param.Add("@GroupId", GroupId);
                param.Add("@GroupTypeId", GroupTypeId);
                param.Add("@ClinicID", ClinicID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<GroupMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<GroupMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public bool CopyTestMapping(GroupTestMapping groupTestMapping)
        {
            bool result = false;
            try
            {
                string SpName = "CopyTestMapping";
                var param = new DynamicParameters();
                param.Add("@GroupId", groupTestMapping.GroupId);
                param.Add("@CopyGroupId", groupTestMapping.CopyGroupId);
                param.Add("@CreatedBy", groupTestMapping.CreatedBy);
                param.Add("@CreatedDatetime", groupTestMapping.CreatedDatetime);
                param.Add("@IsActive", groupTestMapping.IsActive);
                param.Add("@HospitalID", groupTestMapping.HospitalID);
                param.Add("@ClinicID", groupTestMapping.ClinicID);
                param.Add("@CopyClinicID", groupTestMapping.CopyClinicId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    result = retValue > 0;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public List<GroupMaster> GetInsuranceCompanyByHospital(long HospitalID)
        {
            List<GroupMaster> lstResult = new List<GroupMaster>();
            try
            {
                string SpName = "GetInsuranceCompanyByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<GroupMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<GroupMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<PatientRegistrationDetails> GetGroupDetailsByPatientID(string PatientID, long HospitalID)
        {
            List<PatientRegistrationDetails> lstResult = new List<PatientRegistrationDetails>();
            try
            {
                string SpName = "GetGroupDetailsByPatientID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientRegistrationDetails>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<PatientRegistrationDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<OrderHeader> GetCompanyDueBillByDate(long GroupId, string FDate, string TDate, long HospitalID, string ClinicIds)
        {
            List<OrderHeader> lstresult = new List<OrderHeader>();
            try
            {
                string SpName = "GetCompanyDueBillByDate";
                var param = new DynamicParameters();
                param.Add("@GroupId", GroupId);
                param.Add("@FromDate", FDate);
                param.Add("@ToDate", TDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicIds", ClinicIds);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<OrderHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public List<OrderHeader> GetCompanyDueBillByDateFromIP(long GroupId, string FDate, string TDate, long HospitalID, string ClinicIds)
        {
            List<OrderHeader> lstresult = new List<OrderHeader>();
            try
            {
                string SpName = "GetCompanyDueBillByDateFromIP";
                var param = new DynamicParameters();
                param.Add("@GroupId", GroupId);
                param.Add("@FromDate", FDate);
                param.Add("@ToDate", TDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicIds", ClinicIds);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<OrderHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public List<OrderHeader> GetCompanyDueBillByDateFromPharmacy(long GroupId, string FDate, string TDate, long HospitalID, string ClinicIds)
        {
            List<OrderHeader> lstresult = new List<OrderHeader>();
            string StrQuery = "";
            string con = "";
            try
            {
                ClinicIds = ClinicIds.Replace(" ", ",");
                con = _configuration.GetConnectionString("Emr");
                var csb = new SqlConnectionStringBuilder(con);
                string InitialCatalog = csb.InitialCatalog;

                StrQuery = @" Select isnull(HIS_TransID,0) as HIS_TransID,ISNULL(C.HIS_Active,0 )AS HIS_Active, CSH.PH_CSH_BILLNO as OrderID,PH_CSH_PATID as OrderPatID, 
          CONVERT(varchar, CSH.PH_CSH_BILLDT, 103) AS CreateDt , ABS(CSH.PH_CSH_NETTAMOUNT - ISNULL(SUM(RSH.PH_RET_NETTAMOUNT), 0)) AS Ord_nettotal
, 
          PH_CSH_PATNAME as FirstName, PH_CSH_ISactive, ISNULL(CSH.PH_CSH_BILLNO, '') as PatOrderID,
          case  when PH_CSH_PATNAME is null Then '' else PH_CSH_PATNAME end as FirstName, '' as SecondName,d.ClinicName 
          From HIS_PH_T_CSHBILL_DOC_HDR CSH
          inner join " + InitialCatalog + ".[dbo].ClinicMaster as d on CSH.ClinicID=d.ClinicID " +
         "left join HIS_PH_T_RETBILL_DOC_HDR as RSH on RSH.PH_CSH_BILLNO = CSH.PH_CSH_BILLNO " +
                 "left join " + InitialCatalog + ".[dbo].CompanyInvoiceMaster_Dtl as C on CSH.PH_CSH_BILLNO = C.HIS_BillNO and C.HIS_Active=1 " +
                 "and C.HIS_TransHrdSeqID in (Select CI.HIS_TransID from " + InitialCatalog + ".[dbo].CompanyInvoiceMaster as CI where CI.HIS_ClaimType='Pharmacy') " +
                 "WHERE CSH.HospitalID = " + HospitalID + " and(CSH.PH_CSH_BILLDT >= '" + FDate + "' and CSH.PH_CSH_BILLDT <= '" + TDate + "' ) " + "and CSH.ClinicID in (" + ClinicIds + ") " +
                 "and CSH.PH_CSH_CompanyId = " + GroupId + " and PH_CSH_ISactive = 1 and PH_CSH_PATTYPE!='IP' " +
                 " GROUP BY   HIS_TransID,C.HIS_Active,CSH.PH_CSH_BILLNO,PH_CSH_PATID,CSH.PH_CSH_BILLDT,CSH.PH_CSH_NETTAMOUNT,PH_CSH_PATNAME,PH_CSH_ISactive,d.ClinicName HAVING ABS(CSH.PH_CSH_NETTAMOUNT - ISNULL(SUM(RSH.PH_RET_NETTAMOUNT), 0)) > 0 Order by CSH.PH_CSH_BILLNO";

                //string SpName = "GetCompanyDueBillByDateFromPharmacy";
                //var param = new DynamicParameters();
                //param.Add("@GroupId", GroupId);
                //param.Add("@FromDate", FDate);
                //param.Add("@ToDate", TDate);
                //param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstresult = db.Query<OrderHeader>(StrQuery).AsList<OrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public List<OrderHeader> GetCorporateDueBillByDate(long GroupId, string FDate, string TDate, long HospitalID, string ClinicIds)
        {
            List<OrderHeader> lstresult = new List<OrderHeader>();
            try
            {
                string SpName = "GetCorporateDueBillByDate";
                var param = new DynamicParameters();
                param.Add("@GroupId", GroupId);
                param.Add("@FromDate", FDate);
                param.Add("@ToDate", TDate);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicIds", ClinicIds);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<OrderHeader>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderHeader>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public long CompanyInvoiceMaxNumber(long HospitalID)
        {
            long Result = 0;
            try
            {
                string spName = "CompanyInvoiceMaxNumber";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt64(retValue);
                    }
                    else
                    {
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
        public bool InsertNewCompanyInvoice(CompanyInvoiceHdrInfo companyInvoiceHdrInfo)
        {
            bool isResult = false;
            try
            {
                string spName = "InsertNewCompanyInvoice";
                var param = new DynamicParameters();
                param.Add("@HIS_TotalValue", companyInvoiceHdrInfo.HIS_TotalValue);
                param.Add("@HIS_FromDate", companyInvoiceHdrInfo.HIS_FromDate);
                param.Add("@HIS_ToDate", companyInvoiceHdrInfo.HIS_ToDate);
                param.Add("@HIS_IsSendtoClaim", companyInvoiceHdrInfo.HIS_IsSendtoClaim);
                param.Add("@HIS_SendClaimAmt", companyInvoiceHdrInfo.HIS_SendClaimAmt);
                param.Add("@HIS_IsReceiveClaim", companyInvoiceHdrInfo.HIS_IsReceiveClaim);
                param.Add("@HIS_ReceiveClaimAmt", companyInvoiceHdrInfo.HIS_ReceiveClaimAmt);
                param.Add("@HIS_ReceiveClaimDate", companyInvoiceHdrInfo.HIS_ReceiveClaimDate);
                param.Add("@HIS_CurrentPendingAmt", companyInvoiceHdrInfo.HIS_CurrentPendingAmt);
                param.Add("@HIS_ClaimPendingAmt", companyInvoiceHdrInfo.HIS_ClaimPendingAmt);
                param.Add("@HIS_ClaimDeduction", companyInvoiceHdrInfo.HIS_ClaimDeduction);
                param.Add("@HIS_ClaimWriteoff", companyInvoiceHdrInfo.HIS_ClaimWriteoff);
                param.Add("@HIS_ClaimType", companyInvoiceHdrInfo.HIS_ClaimType);
                param.Add("@HIS_ClaimComments", companyInvoiceHdrInfo.HIS_ClaimComments);
                param.Add("@HIS_Active", companyInvoiceHdrInfo.HIS_Active);
                param.Add("@HIS_CreateDt", companyInvoiceHdrInfo.HIS_CreateDt);
                param.Add("@HIS_CREATEDBY", companyInvoiceHdrInfo.HIS_CREATEDBY);
                param.Add("@HIS_ClaimTransType", companyInvoiceHdrInfo.HIS_ClaimTransType);
                param.Add("@HIS_TransReferenceNo", companyInvoiceHdrInfo.HIS_TransReferenceNo);
                param.Add("@HIS_BatchID", companyInvoiceHdrInfo.HIS_BatchID);
                param.Add("@CompanyID", companyInvoiceHdrInfo.CompanyID);
                param.Add("@HospitalID", companyInvoiceHdrInfo.HospitalID);
                param.Add("@ClinicID", companyInvoiceHdrInfo.ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        companyInvoiceHdrInfo.HIS_TransID = Convert.ToInt64(retValue);
                        isResult = companyInvoiceHdrInfo.HIS_TransID > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int InsertCompanyInvoiceDtl(CompanyInvoiceDtlInfo companyInvoiceDtl)
        {
            int Result = 0;
            try
            {
                string spName = "InsertCompanyInvoiceDtl";
                var param = new DynamicParameters();
                param.Add("@HIS_BatchID", companyInvoiceDtl.HIS_BatchID);
                param.Add("@HIS_BillNO", companyInvoiceDtl.HIS_BillNO);
                param.Add("@HIS_PatientID", companyInvoiceDtl.HIS_PatientID);
                param.Add("@HIS_BillAMT", companyInvoiceDtl.HIS_BillAMT);
                param.Add("@HIS_BillActive", companyInvoiceDtl.HIS_BillActive);
                param.Add("@HIS_Active", companyInvoiceDtl.HIS_Active);
                param.Add("@HIS_CreateDt", companyInvoiceDtl.HIS_CreateDt);
                param.Add("@HIS_CREATEDBY", companyInvoiceDtl.HIS_CREATEDBY);
                param.Add("@HIS_BILLRECEIVEAMT", companyInvoiceDtl.HIS_BILLRECEIVEAMT);
                param.Add("@HIS_PAYMENTRECEIVEAMOUNT", companyInvoiceDtl.HIS_PAYMENTRECEIVEAMOUNT);
                param.Add("@HIS_PAYMENTRECEIVEDATE", companyInvoiceDtl.HIS_PAYMENTRECEIVEDATE);
                param.Add("@HIS_WITHHELDAMOUNT", companyInvoiceDtl.HIS_WITHHELDAMOUNT);
                param.Add("@HIS_TransHrdSeqID", companyInvoiceDtl.HIS_TransHrdSeqID);
                param.Add("@BillDate", companyInvoiceDtl.BillDate);
                param.Add("@HIS_ReceiveClaimAmt", companyInvoiceDtl.HIS_ReceiveClaimAmt);
                param.Add("@HIS_CurrentPendingAmt", companyInvoiceDtl.HIS_CurrentPendingAmt);
                param.Add("@HIS_ClaimDeduction", companyInvoiceDtl.HIS_ClaimDeduction);
                param.Add("@HIS_ClaimWriteoff", companyInvoiceDtl.HIS_ClaimWriteoff);
                param.Add("@HIS_ClaimTransType", companyInvoiceDtl.HIS_ClaimTransType);
                param.Add("@HIS_TransReferenceNo", companyInvoiceDtl.HIS_TransReferenceNo);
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
        public List<CompanyInvoiceHdrInfo> GetCompanyInvoiceMasterByID(long Hospitalid, string FromDate, string ToDate, long CompanyID, string ClaimType, long ClinicID)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            try
            {
                string SpName = "GetCompanyInvoiceMasterByID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@CompanyID", CompanyID);
                param.Add("@HIS_ClaimType", ClaimType);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceHdrInfo> GetCompanyInvoiceMasterByIDForBillingClinic(long Hospitalid, string FromDate, string ToDate, long CompanyID, string ClaimType, long ClinicId)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            try
            {
                string SpName = "GetCompanyInvoiceMasterByIDForBillingClinic";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@CompanyID", CompanyID);
                param.Add("@HIS_ClaimType", ClaimType);
                param.Add("@ClinicID", ClinicId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceHdrInfo> GetCompanyInvoiceMasterByHospital(long Hospitalid, string FromDate, string ToDate, string ClaimType, long ClinicID)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            try
            {
                string SpName = "GetCompanyInvoiceMasterByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@HIS_ClaimType", ClaimType);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceHdrInfo> GetCompanyInvoiceMasterByHospitalForBillingClinic(long Hospitalid, string FromDate, string ToDate, string ClaimType, long ClinicId)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            try
            {
                string SpName = "GetCompanyInvoiceMasterByHospitalForBillingClinic";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@HIS_ClaimType", ClaimType);
                param.Add("@ClinicID", ClinicId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public string GetCompanyFromDateByID(long CompanyID, long HospitalID)
        {
            string Result = "";
            try
            {
                string spName = "GetCompanyFromDateByID";
                var param = new DynamicParameters();
                param.Add("@CompanyID", CompanyID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                       Result = retValue.ToString(); 
                    }
                    else
                    {
                        Result = "";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<CompanyInvoiceDtlInfo>GetBatchClinicId (string Batch, long HospitalID)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            string HIS_ClaimType = "";
            try
            {
                string SpName = "GetBatchClinicId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Batch", Batch);              
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo> GetCompanyInvoiceDtlByBatch(string Batch, long HospitalID)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            string StrQuery = "";
            string con = "";
            try
            {
                //string SpName = "GetCompanyInvoiceDtlByBatch";
                //var param = new DynamicParameters();
                //param.Add("@HIS_BatchID", Batch);
                //param.Add("@HospitalID", HospitalID);


                con = _configuration.GetConnectionString("Pharmacy");
                var csb = new SqlConnectionStringBuilder(con);
                string InitialCatalog = csb.InitialCatalog;

                StrQuery = @" Declare @HIS_ClaimType varchar(100)
                Select @HIS_ClaimType=HIS_ClaimType from CompanyInvoiceMaster where HIS_BatchID=" + Batch + " and HIS_Active=1 " +
                "if (@HIS_ClaimType = 'OP') " +
                "Begin " +
                    "select b.PatOrderID,a.HIS_BillNO,a.HIS_PatientID,a.HIS_BillAMT,CONVERT(varchar, b.CreateDt, 103) as HIS_CreateDt,d.ClinicName   " +
                    "from CompanyInvoiceMaster_Dtl as a " +
                    "inner join dbo.OrderHeader as b on a.HIS_BillNO = b.OrderID " +
                    "inner join CompanyInvoiceMaster c on a.HIS_BatchID=c.HIS_BatchID and c.HIS_TransID=a.HIS_TransHrdSeqID " +
                    "inner join ClinicMaster as d on d.ClinicID=b.ClinicID    " +
                    "where c.HIS_BatchID = '" + Batch + "' and b.HospitalID=" + HospitalID + " and c.HospitalID = " + HospitalID + " and c.HIS_Active=1 " +
                "End " +
                "Else If(@HIS_ClaimType = 'Pharmacy') " +
                "Begin " +
                    "select b.PH_CSH_BILLNO as PatOrderID,a.HIS_BillNO,a.HIS_PatientID,a.HIS_BillAMT,d.ClinicName, " +
                    "CONVERT(varchar,b.PH_CSH_BILLDT,103) as HIS_CreateDt " +
                    "from CompanyInvoiceMaster_Dtl as a " +
                    "inner join " + InitialCatalog + ".[dbo].HIS_PH_T_CSHBILL_DOC_HDR as b on a.HIS_BillNO = b.PH_CSH_BILLNO " +
                    "inner join CompanyInvoiceMaster c on a.HIS_BatchID=c.HIS_BatchID and c.HIS_TransID=a.HIS_TransHrdSeqID " +
                     "inner join ClinicMaster as d on d.ClinicID=b.ClinicID    " +
                    "where c.HIS_BatchID='" + Batch + "' and b.HospitalID=" + HospitalID + " and c.HospitalID=" + HospitalID + "  and c.HIS_Active=1 " +
                "End " +
                "Else If (@HIS_ClaimType = 'IP')" +
                "Begin " +
                    "select b. HIS_IP_Final_BillID as PatOrderID,a.HIS_BillNO,a.HIS_PatientID,a.HIS_BillAMT,d.ClinicName," +
                    "CONVERT(varchar, b.HIS_IP_CreateDTtm, 103) as HIS_CreateDt " +
                    "from CompanyInvoiceMaster_Dtl as a " +
                    "inner join dbo.IPFinalBillHeader as b on a.HIS_BillNO = b.HIS_IP_FinalTransID " +
                    "inner join CompanyInvoiceMaster c on a.HIS_BatchID=c.HIS_BatchID and c.HIS_TransID=a.HIS_TransHrdSeqID " +
                    "inner join ClinicMaster as d on d.ClinicID=b.ClinicID    " +
                    "where a.HIS_BatchID = '" + Batch + "' and b.HospitalID = " + HospitalID + " and c.HospitalID=" + HospitalID + " and c.HIS_Active=1 " +
                "End ";

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(StrQuery).AsList<CompanyInvoiceDtlInfo>();
                    //lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo> GetCompanyInvoiceDtlByBatchForBillingClinic(string Batch, long HospitalID, long ClinicId)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            string HIS_ClaimType = "";
            try
            {
                string SpName = "GetCompanyInvoiceDtlByBatchForBillingClinic";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Batch", Batch);
                param.Add("@HIS_ClaimType", HIS_ClaimType);
                param.Add("@ClinicID", ClinicId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo> GetPrintCompanyInvioceDetailByBatchId(string BatchId, long Hospitalid)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "GetPrintCompanyInvioceDetailByBatchId";
                var param = new DynamicParameters();
                param.Add("@BatchNo", BatchId);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo> GetPrintPharmacyCompanyInvioceDetailByBatchId(string BatchId, long Hospitalid)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "GetPrintPharmacyCompanyInvioceDetailByBatchId";
                var param = new DynamicParameters();
                param.Add("@BatchNo", BatchId);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo>GetPrintCompanyInvioceDetailByBatchIdForBillingClinic (string Batch, long HospitalID, long ClinicId)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            string HIS_ClaimType = "";
            try
            {
                string SpName = "GetPrintCompanyInvioceDetailByBatchIdForBillingClinic";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@HIS_ClaimType", HIS_ClaimType);
                param.Add("@Batch", Batch);               
                param.Add("@ClinicID", ClinicId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceHdrInfo> GetCompanyInvoiceDueByID(long Hospitalid, long CompanyID, string FromDate, string ToDate, long ClinicID)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            try
            {
                string SpName = "GetCompanyInvoiceDueByID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@CompanyID", CompanyID);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceHdrInfo> GetCompanyInvoiceDueByIDForBillingClinic(long Hospitalid, long CompanyID, string FromDate, string ToDate, long ClinicID)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            try
            {
                string SpName = "GetCompanyInvoiceDueByIDForBillingClinic";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@CompanyID", CompanyID);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo>GetCompanyclaimInvoiceDueByID(string Batch, long HospitalID)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            string HIS_ClaimType = "";
            try
            {
                string SpName = "GetCompanyclaimInvoiceDueByID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Batch", Batch);
                param.Add("@HIS_ClaimType", HIS_ClaimType);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo> GetCompanyclaimInvoiceDueByIDforBillingclinic(string Batch, long HospitalID, long ClinicId)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            string HIS_ClaimType = "";
            try
            {
                string SpName = "GetCompanyclaimInvoiceDueByIDforBillingclinic";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Batch", Batch);
                param.Add("@HIS_ClaimType", HIS_ClaimType);
                param.Add("@ClinicID", ClinicId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public long UpdateCompanyInvoiceMasterByTransID(CompanyInvoiceHdrInfo companyInvoiceHdrInfo)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateCompanyInvoiceMasterByTransID";
                var param = new DynamicParameters();
                param.Add("@HIS_ReceiveClaimAmt", companyInvoiceHdrInfo.HIS_ReceiveClaimAmt);
                param.Add("@HIS_ReceiveClaimDate", companyInvoiceHdrInfo.HIS_ReceiveClaimDate);
                param.Add("@HIS_CurrentPendingAmt", companyInvoiceHdrInfo.HIS_CurrentPendingAmt);
                param.Add("@HIS_ClaimDeduction", companyInvoiceHdrInfo.HIS_ClaimDeduction);
                param.Add("@HIS_ClaimWriteoff", companyInvoiceHdrInfo.HIS_ClaimWriteoff);
                param.Add("@HIS_MODIFYBY", companyInvoiceHdrInfo.HIS_MODIFYBY);
                param.Add("@HIS_MODIFYDATE", companyInvoiceHdrInfo.HIS_MODIFYDATE);
                param.Add("@HIS_ClaimTransType", companyInvoiceHdrInfo.HIS_ClaimTransType);
                param.Add("@HIS_TransReferenceNo", companyInvoiceHdrInfo.HIS_TransReferenceNo);
                param.Add("@HIS_TransID", companyInvoiceHdrInfo.HIS_TransID);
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
        public long UpdateCompanyClaimBillInvoiceMasterByTransID(CompanyInvoiceHdrInfo companyInvoiceHdrInfo)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateCompanyClaimBillInvoiceMasterByTransID";
                var param = new DynamicParameters();
                param.Add("@HIS_ReceiveClaimAmt", companyInvoiceHdrInfo.HIS_ReceiveClaimAmt);
                param.Add("@HIS_ReceiveClaimDate", companyInvoiceHdrInfo.HIS_ReceiveClaimDate);
                param.Add("@HIS_CurrentPendingAmt", companyInvoiceHdrInfo.HIS_CurrentPendingAmt);
                param.Add("@HIS_ClaimDeduction", companyInvoiceHdrInfo.HIS_ClaimDeduction);
                param.Add("@HIS_ClaimWriteoff", companyInvoiceHdrInfo.HIS_ClaimWriteoff);
                param.Add("@HIS_MODIFYBY", companyInvoiceHdrInfo.HIS_MODIFYBY);
                param.Add("@HIS_MODIFYDATE", companyInvoiceHdrInfo.HIS_MODIFYDATE);
                param.Add("@HIS_ClaimTransType", companyInvoiceHdrInfo.HIS_ClaimTransType);
                param.Add("@HIS_TransReferenceNo", companyInvoiceHdrInfo.HIS_TransReferenceNo);
                param.Add("@HIS_BatchID", companyInvoiceHdrInfo.HIS_BatchID);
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
        public long CreateClaimBilldtl(CompanyInvoiceDtlInfo companyInvoiceDtl)
        {
            long Result = 0;
            try
            {
                string spName = "CreateClaimBilldtl";
                var param = new DynamicParameters();
                param.Add("@HIS_ReceiveClaimAmt", companyInvoiceDtl.HIS_ReceiveClaimAmt);
                param.Add("@HIS_ReceiveClaimDate", companyInvoiceDtl.HIS_ReceiveClaimDate);
                param.Add("@HIS_CurrentPendingAmt", companyInvoiceDtl.HIS_CurrentPendingAmt);
                param.Add("@HIS_ClaimDeduction", companyInvoiceDtl.HIS_ClaimDeduction);
                param.Add("@HIS_ClaimWriteoff", companyInvoiceDtl.HIS_ClaimWriteoff);
                param.Add("@HIS_MODIFYBY", companyInvoiceDtl.HIS_MODIFYBY);
                param.Add("@HIS_MODIFYDATE", companyInvoiceDtl.HIS_MODIFYDATE);
                param.Add("@HIS_ClaimTransType", companyInvoiceDtl.HIS_ClaimTransType);
                param.Add("@HIS_TransReferenceNo", companyInvoiceDtl.HIS_TransReferenceNo);
                param.Add("@HIS_BatchID", companyInvoiceDtl.HIS_BatchID);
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
        public long updateClaimBillsettlementDtl(CompanyInvoiceDtlInfo CompanyInvoiceDtlInfo)
        {
            long Result = 0;
            try
            {
                string spName = "updateClaimBillsettlementDtl";
                var param = new DynamicParameters();
                param.Add("@HIS_ReceiveClaimAmt", CompanyInvoiceDtlInfo.HIS_ReceiveClaimAmt);
                param.Add("@HIS_ReceiveClaimDate", CompanyInvoiceDtlInfo.HIS_ReceiveClaimDate);
                param.Add("@HIS_CurrentPendingAmt", CompanyInvoiceDtlInfo.HIS_CurrentPendingAmt);
                param.Add("@HIS_ClaimDeduction", CompanyInvoiceDtlInfo.HIS_ClaimDeduction);
                param.Add("@HIS_ClaimWriteoff", CompanyInvoiceDtlInfo.HIS_ClaimWriteoff);
                param.Add("@HIS_MODIFYBY", CompanyInvoiceDtlInfo.HIS_MODIFYBY);
                param.Add("@HIS_MODIFYDATE", CompanyInvoiceDtlInfo.HIS_MODIFYDATE);
                param.Add("@HIS_ClaimTransType", CompanyInvoiceDtlInfo.HIS_ClaimTransType);
                param.Add("@HIS_TransReferenceNo", CompanyInvoiceDtlInfo.HIS_TransReferenceNo);
                param.Add("@HIS_TransID", CompanyInvoiceDtlInfo.HIS_TransID);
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
        public long UpdateClaimBillpendingAmt(string BatchID)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateClaimBillpendingAmt";
                var param = new DynamicParameters();
                param.Add("@HIS_BatchID",BatchID);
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
        public List<CompanyInvoiceDtlInfo> GetCompanyInvioceDetailByBillNo(long BillNo, long Hospitalid)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "GetCompanyInvioceDetailByBillNo";
                var param = new DynamicParameters();
                param.Add("@BillNo", BillNo);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public string GetInsuranceFromDateByID(long InsuranceID, long HospitalID)
        {
            string Result = "";
            try
            {
                string spName = "GetInsuranceFromDateByID";
                var param = new DynamicParameters();
                param.Add("@InsuranceID", InsuranceID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = retValue.ToString(); ;
                    }
                    else
                    {
                        Result = "";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<HIS_Insurance_Claim> GetInsuranceInvoiceDueByID(long Hospitalid, long InsuranceID, string FromDate, string ToDate, long ClinicID)
        {
            List<HIS_Insurance_Claim> lstResult = new List<HIS_Insurance_Claim>();
            try
            {
                string SpName = "GetInsuranceInvoiceDueByID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@InsuranceID", InsuranceID);
                param.Add("@StartDate", FromDate);
                param.Add("@EndDate", ToDate);
                param.Add("@ClinicID", ClinicID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<HIS_Insurance_Claim>(SpName, param, commandType: CommandType.StoredProcedure).AsList<HIS_Insurance_Claim>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public bool InsertNewInsuranceInvoice(HIS_Insurance_Claim hIS_Insurance_Claim)
        {
            bool isResult = false;
            try
            {
                string spName = "InsertNewInsuranceInvoice";
                var param = new DynamicParameters();
                param.Add("@HIS_INS_AdmissionID", hIS_Insurance_Claim.HIS_INS_AdmissionID);
                param.Add("@HIS_INS_ClaimBillNo", hIS_Insurance_Claim.HIS_INS_ClaimBillNo);
                param.Add("@HIS_INS_ClaimBillID", hIS_Insurance_Claim.HIS_INS_ClaimBillID);
                param.Add("@HIS_INS_ClaimBillAmt", hIS_Insurance_Claim.HIS_INS_ClaimBillAmt);
                param.Add("@HIS_INS_CompanyID", hIS_Insurance_Claim.HIS_INS_CompanyID);
                param.Add("@HIS_IsSendtoClaim", hIS_Insurance_Claim.HIS_IsSendtoClaim);
                param.Add("@HIS_SendClaimAmt", hIS_Insurance_Claim.HIS_SendClaimAmt);
                param.Add("@HIS_IsReceiveClaim", hIS_Insurance_Claim.HIS_IsReceiveClaim);
                param.Add("@HIS_ReceiveClaimAmt", hIS_Insurance_Claim.HIS_ReceiveClaimAmt);
                param.Add("@HIS_ReceiveClaimDate", hIS_Insurance_Claim.HIS_ReceiveClaimDate);
                param.Add("@HIS_CurrentPendingAmt", hIS_Insurance_Claim.HIS_CurrentPendingAmt);
                param.Add("@HIS_ClaimPendingAmt", hIS_Insurance_Claim.HIS_ClaimPendingAmt);
                param.Add("@HIS_ClaimDeduction", hIS_Insurance_Claim.HIS_ClaimDeduction);
                param.Add("@HIS_ClaimWriteoff", hIS_Insurance_Claim.HIS_ClaimWriteoff);
                param.Add("@HIS_ClaimType", hIS_Insurance_Claim.HIS_ClaimType);
                param.Add("@HIS_ClaimComments", hIS_Insurance_Claim.HIS_ClaimComments);
                param.Add("@HIS_Active", hIS_Insurance_Claim.HIS_Active);
                param.Add("@HIS_CreateDt", hIS_Insurance_Claim.HIS_CreateDt);
                param.Add("@HIS_CREATEDBY", hIS_Insurance_Claim.HIS_CREATEDBY);
                param.Add("@HIS_ClaimTransType", hIS_Insurance_Claim.HIS_ClaimTransType);
                param.Add("@HIS_TransReferenceNo", hIS_Insurance_Claim.HIS_TransReferenceNo);
                param.Add("@HospitalID", hIS_Insurance_Claim.HospitalID);
                param.Add("@ClinicID", hIS_Insurance_Claim.ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        hIS_Insurance_Claim.HIS_INS_ClaimID = Convert.ToInt64(retValue);
                        isResult = hIS_Insurance_Claim.HIS_INS_ClaimID > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int UpdateInsuranceInvoiceMasterByClaimID(HIS_Insurance_Claim insurance_Claim)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateInsuranceInvoiceMasterByClaimID";
                var param = new DynamicParameters();
                param.Add("@HIS_INS_ClaimID", insurance_Claim.HIS_INS_ClaimID);
                param.Add("@HIS_IsReceiveClaim", insurance_Claim.HIS_IsReceiveClaim);
                param.Add("@HIS_ReceiveClaimAmt", insurance_Claim.HIS_ReceiveClaimAmt);
                param.Add("@HIS_ReceiveClaimDate", insurance_Claim.HIS_ReceiveClaimDate);
                param.Add("@HIS_CurrentPendingAmt", insurance_Claim.HIS_CurrentPendingAmt);
                param.Add("@HIS_ClaimDeduction", insurance_Claim.HIS_ClaimDeduction);
                param.Add("@HIS_ClaimWriteoff", insurance_Claim.HIS_ClaimWriteoff);
                param.Add("@HIS_MODIFYBY", insurance_Claim.HIS_MODIFYBY);
                param.Add("@HIS_MODIFYDATE", insurance_Claim.HIS_MODIFYDATE);
                param.Add("@HIS_ClaimTransType", insurance_Claim.HIS_ClaimTransType);
                param.Add("@HIS_TransReferenceNo", insurance_Claim.HIS_TransReferenceNo);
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
        public int ReverseClaimByCompanyBatchNo(CompanyInvoiceHdrInfo companyInvoiceHdrInfo)
        {
            int retValue = 0;
            try
            {
                string SpName = "ReverseClaimByCompanyBatchNo";
                var param = new DynamicParameters();
                param.Add("@BatchNo", companyInvoiceHdrInfo.HIS_BatchID);
                param.Add("@HospitalID", companyInvoiceHdrInfo.HospitalID);
                param.Add("@HIS_MODIFYDATE", companyInvoiceHdrInfo.HIS_MODIFYDATE);
                param.Add("@HIS_MODIFYBY", companyInvoiceHdrInfo.HIS_MODIFYBY);
                param.Add("@HIS_IsReuse", companyInvoiceHdrInfo.HIS_IsReuse);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<CompanyInvoiceHdrInfo> GetCompanyDetailsByBatchNo(long Hospitalid, string batchNo, long ClinicID)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            try
            {
                var spName = "GetCompanyDetailsByBatchNo";
                var param = new DynamicParameters();
                param.Add("@BatchNo ", batchNo);
                param.Add("@HospitalId ", Hospitalid);
                param.Add("@clinicID ", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceHdrInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdateReuseByCompanyBatch(string BatchID, long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateReuseByCompanyBatch";
                var param = new DynamicParameters();
                param.Add("@BatchID", BatchID);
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
        public List<CompanyInvoiceHdrInfo> ForBillingView(long Hospitalid,long ClinicID)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            try
            {
                var spName = "ForBillingView";
                var param = new DynamicParameters();
                param.Add("@HospitalId ", Hospitalid);
                param.Add("@clinicID ", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceHdrInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CompanyInvoiceHdrInfo> GetAllReuseBatchByCompanyID(long CompanyID, long HospitalID)
        {
            List<CompanyInvoiceHdrInfo> lstresult = new List<CompanyInvoiceHdrInfo>();
            try
            {
                string SpName = "GetAllReuseBatchByCompanyID";
                var param = new DynamicParameters();
                param.Add("@CompanyID", CompanyID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<CompanyInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }

        public List<CompanyInvoiceDtlInfo> GetCompanyBillNoByBatchId(long TransID, string ClaimType, long Hospitalid)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "GetCompanyBillNoByBatchId";
                var param = new DynamicParameters();
                param.Add("@HIS_TransID", TransID);
                param.Add("@ClaimType", ClaimType);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo>GetCompanyClaimBillNoByBatchId(string HIS_BatchID, string ClaimType, long Hospitalid)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "GetCompanyClaimBillNoByBatchId";
                var param = new DynamicParameters();
                param.Add("@HIS_BatchID", HIS_BatchID);
                param.Add("@ClaimType", ClaimType);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }

        public long UpdateCompanyBillByTransID(long ClaimAmt, long OrderId, string PaymentType, string ClaimType, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "UpdateCompanyClaimAmountByBillNo";
                var param = new DynamicParameters();
                param.Add("@ClaimAmt", ClaimAmt);
                param.Add("@OrderId", OrderId);
                param.Add("@ClaimType", ClaimType);
                param.Add("@PaymentType", PaymentType);
                param.Add("@HospitalId", HospitalId);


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
        public List<CompanyInvoiceDtlInfo> UpdateCompanyPatientByClaimType(long TransID, string Batch)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "UpdateCompanyPatientByClaimType";
                var param = new DynamicParameters();
                param.Add("@HIS_TransID", TransID);
                param.Add("@BatchID", Batch);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo> GetClaimdetails(string Batch)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "GetClaimdetails";
                var param = new DynamicParameters();
                param.Add("@BatchID", Batch);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo> GetClaimbilldetails(string Batch,long TransID)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "GetClaimbilldetails";
                var param = new DynamicParameters();
                param.Add("@BatchID", Batch);
                param.Add("@HIS_TransID", TransID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo> GetIPClaimdetails(string Batch,long Hospitalid)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "GetIPClaimdetails";
                var param = new DynamicParameters();
                param.Add("@BatchID", Batch);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo>GetIPClaimdetailspart(string Batch, long Hospitalid, long TransID)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "GetIPClaimdetailspart";
                var param = new DynamicParameters();
                param.Add("@BatchID", Batch);
                param.Add("@HospitalID", Hospitalid);
                param.Add("@HIS_TransID", TransID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo> UpdateCompanyClaimbillPatientByClaimType(long TransID, string Batch)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "UpdateCompanyClaimbillPatientByClaimType";
                var param = new DynamicParameters();
                param.Add("@HIS_TransID", TransID);
                param.Add("@BatchID", Batch);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public long CreateCompanyTrasactionDetailsByBillno(CompanyTransactionDetails companyTransactionDetails)
        {
            long Result = 0;
            try
            {
                string spName = "CreateCompanyTransactionDetailsByBillNo";
                var param = new DynamicParameters();
                param.Add("@BillNO", companyTransactionDetails.BillNO);
                param.Add("@ReceiveClaimAmt", companyTransactionDetails.ReceiveClaimAmt);
                param.Add("@ClaimType", companyTransactionDetails.ClaimType);
                param.Add("@ClaimTransType", companyTransactionDetails.ClaimTransType);
                param.Add("@CreateDt", companyTransactionDetails.CreateDt);
                param.Add("@CREATEDBY", companyTransactionDetails.CREATEDBY);
                param.Add("@HospitalId", companyTransactionDetails.HospitalId);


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
        public int CreateclaimbillDueCollection(DueClaimInfos DueClaimInfo)
        {
            int Result = 0;
            string spName = "CreateclaimbillDueCollection";
            var param = new DynamicParameters();
            param.Add("@BillNo", DueClaimInfo.BillNo);
            param.Add("@DueAmount", DueClaimInfo.DueAmount);
            param.Add("@DueCollectedAmt", DueClaimInfo.DueCollectedAmt);
            param.Add("@CreatedDate", DueClaimInfo.CreatedDate);
            param.Add("@HospitalID", DueClaimInfo.HospitalID);
            param.Add("@CreatedUser", DueClaimInfo.CreatedUser);
            param.Add("@TotalAmount", DueClaimInfo.TotalAmount);
            param.Add("@CashReceivedAmt", DueClaimInfo.CashReceivedAmt);

            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
            {
                Result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
            }
            return Result;
        }
        public long CreateCompanyInvoiceTransactionDetails(CompanyInvoiceTransactionDetails transactionDetails)
        {
            long result = 0;
            try
            {
                string SpName = "CreateCompanyInvoiceTransactionDetails";
                var param = new DynamicParameters();
                param.Add("@InvoiceTransID", transactionDetails.InvoiceTransID);
                param.Add("@BatchID", transactionDetails.BatchID);
                param.Add("@CompanyID", transactionDetails.CompanyID);
                param.Add("@HIS_ReceiveClaimAmt", transactionDetails.HIS_ReceiveClaimAmt);
                param.Add("@HIS_ReceiveClaimDate", transactionDetails.HIS_ReceiveClaimDate);
                param.Add("@HIS_ClaimDeduction", transactionDetails.HIS_ClaimDeduction);
                param.Add("@HIS_ClaimWriteoff", transactionDetails.HIS_ClaimWriteoff);
                param.Add("@HIS_ClaimTransType", transactionDetails.HIS_ClaimTransType);
                param.Add("@HIS_TransReferenceNo", transactionDetails.HIS_TransReferenceNo);
                param.Add("@HIS_CurrentPendingAmt", transactionDetails.HIS_CurrentPendingAmt);
                param.Add("@HIS_CreatedBy", transactionDetails.HIS_CreatedBy);
                param.Add("@HIS_CreatedDate", transactionDetails.HIS_CreatedDate);
                param.Add("@HIS_Active", transactionDetails.HIS_Active);
                param.Add("@HospitalID", transactionDetails.HospitalID);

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
        public List<CompanyInvoiceHdrInfo> GetCompanyInvoiceTransactionDetails(string BatchID, long HospitalID)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            try
            {
                string SpName = "GetCompanyInvoiceTransactionDetails";
                var param = new DynamicParameters();
                param.Add("@BatchID", BatchID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceHdrInfo> GetCompanyInvoiceTransactionDetailsForBillingClinic(string Batch, long HospitalID, long ClinicId)
        {
            List<CompanyInvoiceHdrInfo> lstResult = new List<CompanyInvoiceHdrInfo>();
            string HIS_ClaimType = "";
            try
            {
                string SpName = "GetCompanyInvoiceTransactionDetailsForBillingClinic";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@HIS_ClaimType", HIS_ClaimType);
                param.Add("@Batch", Batch);
                param.Add("@ClinicID", ClinicId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceHdrInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceHdrInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public int UpdateMappingInIPOrderDtl(GroupTestMapping groupTestMapping)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateMappingInIPOrderDtl";
                var param = new DynamicParameters();
                param.Add("@TestDisallow", groupTestMapping.TestDisallow);
                param.Add("@TestId", groupTestMapping.TestId);
                param.Add("@GroupId", groupTestMapping.GroupId);
                param.Add("@GroupTypeId", groupTestMapping.GroupTypeId);
                param.Add("@ModifiedBy", groupTestMapping.ModifiedBy);
                param.Add("@ModifiedDatetime", groupTestMapping.ModifiedDatetime);
                param.Add("@HospitalID", groupTestMapping.HospitalID);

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
        public List<GroupMaster> GetEditGroupMasterByHospital(long HospitalID)
        {
            List<GroupMaster> lstResult = new List<GroupMaster>();
            try
            {
                string SpName = "GetEditGroupMasterByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<GroupMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<GroupMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }


        public long GenerateOtpforCompanyClaim(CompanyOtpInfo companyOtpInfo)
        {
            long Result = 0;
            try
            {
                string spName = "CreateNewOtpGenerationByHospitalId";
                var param = new DynamicParameters();
                param.Add("@Otp", companyOtpInfo.Otp);
                param.Add("@CompanyId", companyOtpInfo.CompanyId);
                param.Add("@CreatedBy", companyOtpInfo.CreatedBy);
                param.Add("@CreatedDateTime", companyOtpInfo.CreatedDateTime);
                param.Add("@HospitalId", companyOtpInfo.HospitalId);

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
        public long ValidateCompanyOTP(CompanyOtpInfo companyOtpInfo)
        {
            long Result = 0;
            try
            {
                string spName = "ValidateCompanyOTP";
                var param = new DynamicParameters();
                param.Add("@Otp", companyOtpInfo.Otp);
                param.Add("@CompanyId", companyOtpInfo.CompanyId);
                param.Add("@CreatedBy", companyOtpInfo.CreatedBy);
                param.Add("@CreatedDateTime", companyOtpInfo.CreatedDateTime);
                param.Add("@HospitalId", companyOtpInfo.HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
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
        public int CheckCompanyOTPExists(CompanyOtpInfo companyOtpInfo)
        {
            int Result = 0;
            try
            {
                string spName = "CheckCompanyOTPExists";
                var param = new DynamicParameters();
                param.Add("@CompanyId", companyOtpInfo.CompanyId);
                param.Add("@CreatedBy", companyOtpInfo.CreatedBy);
                param.Add("@CreatedDateTime", companyOtpInfo.CreatedDateTime);
                param.Add("@HospitalId", companyOtpInfo.HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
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
        public long UpdateReversedClaimGroupMaster(GroupMaster groupMaster)
        {
            long result = 0;
            try
            {
                string SpName = "UpdateReversedClaimGroupMaster";
                var param = new DynamicParameters();
                param.Add("@GroupReversedCreditLimit", groupMaster.GroupReversedCreditLimit);
                param.Add("@ClinicID", groupMaster.ClinicID);
                param.Add("@HospitalID", groupMaster.HospitalID);
                param.Add("@ModifiedBy", groupMaster.ModifiedBy);
                param.Add("@ModifiedDatetime", groupMaster.ModifiedDatetime);
                param.Add("@GroupId", groupMaster.GroupId);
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
        public List<StaffDepartmentMaster> GetAllCompanyDepartment(string Search, long GroupId, long ClinicID, long HospitalID)
        {
            List<StaffDepartmentMaster> lstResult = new List<StaffDepartmentMaster>();
            try
            {
                string SpName = "GetAllCompanyDepartment";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@GroupId", GroupId);
                param.Add("@ClinicID", ClinicID);
                param.Add("@HospitalID", HospitalID);

                using(IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<StaffDepartmentMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<StaffDepartmentMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<StaffDesignationMaster> GetAllCompanyDesignation(string Search, long GroupId, long ClinicID, long HospitalID)
        {
            List<StaffDesignationMaster> lstResult = new List<StaffDesignationMaster>();
            try
            {
                string SpName = "GetAllCompanyDesignation";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@GroupId", GroupId);
                param.Add("@ClinicID", ClinicID);
                param.Add("@HospitalID", HospitalID);

                using(IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<StaffDesignationMaster>(SpName, param, commandType: CommandType.StoredProcedure)
                        .AsList<StaffDesignationMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        //Clinic Mapping
        public int CreateNewClinicMapping(ClinicTestMapping clinicTestMapping)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewClinicMapping";
                var param = new DynamicParameters();
                param.Add("@TestId", clinicTestMapping.TestId);
                param.Add("@GroupOPRate", clinicTestMapping.GroupOPRate);
                param.Add("@GroupIPRate", clinicTestMapping.GroupIPRate);
                param.Add("@TestDisallow", clinicTestMapping.TestDisallow);
                param.Add("@CreatedBy", clinicTestMapping.CreatedBy);
                param.Add("@CreatedDatetime", clinicTestMapping.CreatedDatetime);
                param.Add("@ModifiedBy", clinicTestMapping.ModifiedBy);
                param.Add("@ModifiedDatetime", clinicTestMapping.ModifiedDatetime);
                param.Add("@ClinicID", clinicTestMapping.ClinicID);
                param.Add("@HospitalID", clinicTestMapping.HospitalID);
                param.Add("@IsActive", clinicTestMapping.IsActive);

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
        public bool ClinicApplyPercentageToAll(long ClinicID,decimal Percentage,string? OPIP,string? Operator)
        {
            bool result = false;
            try
            {
                string spName = "ClinicApplyPercentageToAll";
                var param = new DynamicParameters();
                param.Add("@ClinicID", ClinicID);
                param.Add("@Operator", Operator);
                param.Add("@Percentage", Percentage);
                param.Add("@OPIP", OPIP);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                        result = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        //Company IP BatchPrint
        public List<CompanyInvoiceDtlInfo> GetPrintIPCompanyInvioceDetailByBatchId(string BatchId, long Hospitalid)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "GetPrintIPCompanyInvioceDetailByBatchId";
                var param = new DynamicParameters();
                param.Add("@BatchNo", BatchId);
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<CompanyInvoiceDtlInfo>GetPrintIPCompanyInvioceDetailByBatchIdForBillingClinic (string Batch, long HospitalID, long ClinicId)
        {
            List<CompanyInvoiceDtlInfo> lstResult = new List<CompanyInvoiceDtlInfo>();
            try
            {
                string SpName = "GetPrintIPCompanyInvioceDetailByBatchIdForBillingClinic";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Batch", Batch);
                param.Add("@ClinicID", ClinicId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CompanyInvoiceDtlInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<CompanyInvoiceDtlInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        //GetGrouper and billing clinic
        public List<ClinicMaster> GetGrouperandBillingClinic(long ClinicID)
        {
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            try
            {
                string SpName = "GetGrouperandBillingClinic";
                var param = new DynamicParameters();
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ClinicMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<ClinicMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }

        public List<ClinicMaster> GetGrouperClinicType(long ClinicID)
        {
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            try
            {
                string SpName = "GetGrouperClinicType";
                var param = new DynamicParameters();
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ClinicMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<ClinicMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<ClinicMaster> GetCompanyBatchGrouperByHospitalID(long Hospitalid, long ClinicID)
        {
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            try
            {
                string SpName = "GetCompanyBatchGrouperByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ClinicMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<ClinicMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<ClinicMaster> GetGrouperByHospitalID(long Hospitalid, long ClinicID)
        {
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            try
            {
                string SpName = "GetGrouperByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ClinicMaster>(SpName, param, commandType: CommandType.StoredProcedure).AsList<ClinicMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public long GetGrouperIDByHospitalID(long Hospitalid, long ClinicID)
        {
            long grouperclinic = 0;
            try
            {
                string SpName = "GetGrouperIDByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        grouperclinic = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return grouperclinic;
        }
        public string GetCompanyDueDateByHospital(long HospitalID, long ClinicID, string ClinicIds)
        {
            string isResult = "";
            try
            {
                string spName = "GetCompanyDueDateByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@ClinicIds", ClinicIds);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        isResult = retValue.ToString();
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
