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
using System.Linq;
using System.Net.Http;

namespace BizLayer.Repo
{
    public class LabsetupRepo : ILabsetupRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public LabsetupRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }

        //Ticket no 425 labreagentName drp

        public List<LabReagentMapping> GetReagentStockDetailsbyTestID(long ClinicID, long TestID, long HospitalID, long ReagentName1, long OrderID, long ReagentName2, long ReagentName3, string Batch1, string Batch2, string Batch3)
        {
            List<LabReagentMapping> lstreagent = new List<LabReagentMapping>();
            try
            {
                string spName = "GetReagentStockDetailsbyTestID";
                var param = new DynamicParameters();
                param.Add("@ClinicID", ClinicID);
                param.Add("@TestID", TestID);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ReagentName1", ReagentName1);
                param.Add("@OrderID", OrderID);
                param.Add("@ReagentName2", ReagentName2);
                param.Add("@ReagentName3", ReagentName3);
                param.Add("@Batch1", Batch1);
                param.Add("@Batch2", Batch2);
                param.Add("@Batch3", Batch3);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstreagent = db.Query<LabReagentMapping>(spName, param, commandType: CommandType.StoredProcedure).AsList<LabReagentMapping>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstreagent;


        }


        public List<SurgicalLabReagent1> GetLabReagentNameDrp(long HospitalID)
        {
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                // string spName = "GetLabReagentNameDrp";
                string spName = "GetLabReagentNameDrpDrugCode";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SurgicalLabReagent1>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalLabReagent1>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        //Ticket no 425 labreagentName drp2

        public List<SurgicalLabReagent1> GetLabReagentNameDrp2(long HospitalID)
        {
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                //string spName = "GetLabReagentNameDrp";
                string spName = "GetLabReagentNameDrpDrugCode";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SurgicalLabReagent1>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalLabReagent1>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }

        //Ticket no 425 labreagentName drp2
        public List<SurgicalLabReagent1> GetLabReagentNameDrp3(long HospitalID)
        {
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                //string spName = "GetLabReagentNameDrp";
                string spName = "GetLabReagentNameDrpDrugCode";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SurgicalLabReagent1>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalLabReagent1>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }



        //Ticket no 425 Bind labreagentName drp2


        public List<SurgicalLabReagent1> BindLabReagentNameDrp2(long SeqId, long HospitalID)
        {
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                //string spName = "GetBindLabReagentNameDrp2";
                string spName = "GetBindLabReagentNameDrpDrugCode";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SeqId", SeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SurgicalLabReagent1>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalLabReagent1>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        //Ticket no 425 Bind labreagentName drp3  
        public List<SurgicalLabReagent1> BindLabReagentNameDrp3(long SeqId, long HospitalID)
        {
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                // string spName = "GetBindLabReagentNameDrp2";
                string spName = "GetBindLabReagentNameDrpDrugCode";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SeqId", SeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SurgicalLabReagent1>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalLabReagent1>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        //Ticket no 425 uom auto pic

        public List<SurgicalLabReagent1> BindLabReagentUOMvalue(long SeqId, long HospitalID)
        {
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                // string spName = "GetLabReagentUOM";
                string spName = "GetLabReagentUOMDrugCode";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SeqId", SeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SurgicalLabReagent1>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalLabReagent1>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        //Ticket no 425 UOM 2  auto pic

        public List<SurgicalLabReagent1> BindLabReagentUOMvalue2(long SeqId, long HospitalID)
        {
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                // string spName = "GetLabReagentUOM"; 
                string spName = "GetLabReagentUOMDrugCode";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SeqId", SeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SurgicalLabReagent1>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalLabReagent1>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }



        //Ticket no 425 UOM 3 auto pic
        public List<SurgicalLabReagent1> BindLabReagentUOMvalue3(long SeqId, long HospitalID)
        {
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                //string spName = "GetLabReagentUOM";
                string spName = "GetLabReagentUOMDrugCode";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SeqId", SeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SurgicalLabReagent1>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalLabReagent1>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        public List<ServiceCategory> GetAllServiceCategory(long HospitalID)
        {
            List<ServiceCategory> lstResult = new List<ServiceCategory>();
            try
            {
                string spName = "GetAllServiceCategory";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ServiceCategory>(spName, param, commandType: CommandType.StoredProcedure).AsList<ServiceCategory>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }



        public List<OTSRoleName> GetAllRoleName(long HospitalID)
        {
            List<OTSRoleName> lstResult = new List<OTSRoleName>();
            try
            {
                string spName = "GetAllRoleName";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OTSRoleName>(spName, param, commandType: CommandType.StoredProcedure).AsList<OTSRoleName>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<OTSLogin> OTSRoleNameuserdetails(long Userseqid)

        {
            List<OTSRoleName> lstResult = new List<OTSRoleName>();
            List<Login> list = new List<Login>();
            List<OTSLogin> OTSLogins = new List<OTSLogin>();

            long Result = 0;
            try
            {
                string spName = "GetOTSRoleUserDetailsByUserSeqid";
                var param = new DynamicParameters();
                param.Add("@Userseqid", Userseqid);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {

                    OTSLogins = db.Query<OTSLogin>(spName, param, commandType: CommandType.StoredProcedure).AsList<OTSLogin>();

                    for (int i = 0; i < OTSLogins.Count(); i++)
                    {

                        OTSLogins[i].UserName = Encrypt_Decrypt.Decrypt(OTSLogins[i].UserName);

                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return OTSLogins;
        }

        public int CreateNewServiceCategory(ServiceCategory serviceCategory)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewServiceCategory";
                var param = new DynamicParameters();
                param.Add("@Category_Name", serviceCategory.Category_Name);
                param.Add("@IsActive", serviceCategory.IsActive);
                param.Add("@HospitalID", serviceCategory.HospitalID);
                param.Add("@ISCommon", serviceCategory.ISCommon);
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


        public int CreateNewOTSRoleName(OTSRoleName OTSRoleName)
        {
            int retvalue = 0;  

            try
            {
                string spName = "CreateNewOTSRoleName";
                var param = new DynamicParameters();
                param.Add("@RoleName", OTSRoleName.RoleName);
                param.Add("@IsActive", OTSRoleName.IsActive);
                param.Add("@HospitalID", OTSRoleName.HospitalID);
                param.Add("@CreatedUser", OTSRoleName.CreatedUser);
                param.Add("@ModifiedUser", OTSRoleName.ModifiedUser);
                param.Add("@CreatedDatetime", OTSRoleName.CreatedDatetime);
                param.Add("@ModifiedDatetime", OTSRoleName.ModifiedDatetime);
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



        public long IsServiceCategoryExists(string CategoryName, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsServiceCategoryExists";
                var param = new DynamicParameters();
                param.Add("@Category_Name", CategoryName);
                param.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt64(RetValue);
                    }
                }
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            
            return Result;
        }



        public long OTSRoleNameExists(string RoleName, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "OTSRoleNameExists";
                var param = new DynamicParameters();
                param.Add("@RoleName", RoleName);
                param.Add("@HospitalID", HospitalId);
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


        public List<LISLabSetupTypesInfo> GetAllLabSetupTypes(long HospitalID)
        {
            List<LISLabSetupTypesInfo> lstResult = new List<LISLabSetupTypesInfo>();
            try
            {
                string spName = "GetAllLabSetupTypes";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<LISLabSetupTypesInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<LISLabSetupTypesInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestPropertyInfo> GetAllTestPropertyByHospital(long HospitalID)
        {
            List<TestPropertyInfo> lstResult = new List<TestPropertyInfo>();
            try
            {
                string spName = "GetAllTestPropertyByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestPropertyInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestPropertyInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<LabUnitTypesInfo> GetAllLabUnitTypes(long HospitalID)
        {
            List<LabUnitTypesInfo> lstResult = new List<LabUnitTypesInfo>();
            try
            {
                string spName = "GetAllLabUnitTypes";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<LabUnitTypesInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<LabUnitTypesInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SpecimenInfo> GetAllSpecimen(long HospitalID)
        {
            List<SpecimenInfo> lstResult = new List<SpecimenInfo>();
            try
            {
                string spName = "GetAllSpecimen";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SpecimenInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<SpecimenInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TubecontainerInfo> GetAllContainer(long HospitalID)
        {
            List<TubecontainerInfo> lstResult = new List<TubecontainerInfo>();
            try
            {
                string spName = "GetAllContainer";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TubecontainerInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<TubecontainerInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<GenderMaster> GetAllGender()
        {
            List<GenderMaster> lstResult = new List<GenderMaster>();
            try
            {
                string spName = "GetAllGender";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<GenderMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<GenderMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<SampleRunCenterInfo> GetAllSampleRunCenter()
        {
            List<SampleRunCenterInfo> lstResult = new List<SampleRunCenterInfo>();
            try
            {
                string spName = "GetAllSampleRunCenter";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SampleRunCenterInfo>(spName, null, commandType: CommandType.StoredProcedure).AsList<SampleRunCenterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<MachineMaster> GetAllMachine(long HospitalID)
        {
            List<MachineMaster> lstResult = new List<MachineMaster>();
            try
            {
                string spName = "GetAllMachine";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<MachineMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<MachineMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<ProfileMaster> GetAllProfile(long HospitalID, string Search)
        {
            List<ProfileMaster> lstResult = new List<ProfileMaster>();
            try
            {
                string spName = "GetAllProfile";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ProfileMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<ProfileMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DepartmentMaster> GetAllLabDepartmentTypes(long HospitalID)
        {
            List<DepartmentMaster> lstResult = new List<DepartmentMaster>();
            try
            {
                string spName = "GetAllLabDepartmentTypes";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DepartmentMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<DepartmentMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<LISServiceUom> GetAllServiceUom(long HospitalID)
        {
            List<LISServiceUom> lstResult = new List<LISServiceUom>();
            try
            {
                string spName = "GetAllServiceUom";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<LISServiceUom>(spName, param, commandType: CommandType.StoredProcedure).AsList<LISServiceUom>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewProperty(TestPropertyInfo testPropertyInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewProperty";
                var param = new DynamicParameters();
                param.Add("@LISPropertyName", testPropertyInfo.LISPropertyName);
                param.Add("@LisPropIsActive", testPropertyInfo.LisPropIsActive);
                param.Add("@HospitalID", testPropertyInfo.HospitalID);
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
        public long IsLISTestPropertyExists(string PropertyName, long HospitalId)
        {
            long Result = 0;
            string spName = "IsLISTestPropertyExists";
            var param = new DynamicParameters();
            param.Add("@LISPropertyName", PropertyName);
            param.Add("@HospitalID", HospitalId);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public int CreateLabUnits(LabUnitTypesInfo labUnitTypesInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateLabUnits";
                var param = new DynamicParameters();
                param.Add("@LIS_UNITS", labUnitTypesInfo.LIS_UNITS);
                param.Add("@LIS_CREATEDDTM", labUnitTypesInfo.LIS_CREATEDDTM);
                param.Add("@LIS_CREATEDBY", labUnitTypesInfo.LIS_CREATEDBY);
                param.Add("@LIS_MODIFIEDDTTM", labUnitTypesInfo.LIS_MODIFIEDDTTM);
                param.Add("@LIS_MODIFIEDBY", labUnitTypesInfo.LIS_MODIFIEDBY);
                param.Add("@LIS_IsActive", labUnitTypesInfo.LIS_IsActive);
                param.Add("@LIS_HospitalID", labUnitTypesInfo.LIS_HospitalID);
                param.Add("@ISCommon", labUnitTypesInfo.ISCommon);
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
        public long IsLISTestUnitExists(string Unit, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsLISTestUnitExists";
                var param = new DynamicParameters();
                param.Add("@LIS_UNITS", Unit);
                param.Add("@HospitalID", HospitalId);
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
        public long IsLISServiceUomExists(string Unit, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsLISServiceUomExists";
                var param = new DynamicParameters();
                param.Add("@LIS_UNITS", Unit);
                param.Add("@HospitalID", HospitalId);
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
        public int CreateNewSpecimen(SpecimenInfo specimenInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewSpecimen";
                var param = new DynamicParameters();
                param.Add("@Lis_Samplename", specimenInfo.Lis_Samplename);
                param.Add("@Lis_Active", specimenInfo.Lis_Active);
                param.Add("@Lis_HospitalID", specimenInfo.Lis_HospitalID);
                param.Add("@Iscommon", specimenInfo.Iscommon);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        retvalue = Convert.ToInt32(result);
                    }
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public long IsSpecimenNameExists(string SpecimenName, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsSpecimenNameExists";
                var param = new DynamicParameters();
                param.Add("@Lis_Samplename", SpecimenName);
                param.Add("@HospitalID", HospitalId);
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
        public int CreateNewTubeContainer(TubecontainerInfo tubecontainerInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewTubeContainer";
                var param = new DynamicParameters();
                param.Add("@Lis_Tubename", tubecontainerInfo.Lis_Tubename);
                param.Add("@Lis_Active", tubecontainerInfo.Lis_Active);
                param.Add("@Lis_HospitalID", tubecontainerInfo.Lis_HospitalID);
                param.Add("@Iscommon", tubecontainerInfo.Iscommon);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        retvalue = Convert.ToInt32(result);
                    }
                }
                return retvalue;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public long IsTubeContainerExists(string TubeName, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsTubeContainerExists";
                var param = new DynamicParameters();
                param.Add("@Lis_Tubename", TubeName);
                param.Add("@HospitalID", HospitalId);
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
        public long CreateNewTestMaster(TestInfo testInfo)
        {
            long Result = 0;
            try
            {
                string spName = "CreateNewTestMaster";
                var param = new DynamicParameters();
                param.Add("@TestOrderId", testInfo.TestOrderId);
                param.Add("@TestName", testInfo.TestName);
                param.Add("@TestShortCode", testInfo.TestShortCode);
                param.Add("@TestAliasNames", testInfo.TestAliasNames);
                param.Add("@DeptType", testInfo.DeptType);
                param.Add("@Methodology", testInfo.Methodology);
                param.Add("@Sampletype", testInfo.Sampletype);
                param.Add("@ContainerType", testInfo.ContainerType);
                param.Add("@TestType", testInfo.TestType);
                param.Add("@RequiredVolume", testInfo.RequiredVolume);
                param.Add("@Format", testInfo.Format);
                param.Add("@IsParameter", testInfo.IsParameter);
                param.Add("@IsInterface", testInfo.IsInterface);
                param.Add("@IsProfile", testInfo.IsProfile);
                param.Add("@ProfileID", testInfo.ProfileID);
                param.Add("@IsPackage", testInfo.IsPackage);
                param.Add("@PackageID", testInfo.PackageID);
                param.Add("@IsCalculated", testInfo.IsCalculated);
                param.Add("@TestActive", testInfo.TestActive);
                param.Add("@CreateDT", testInfo.CreateDT);
                param.Add("@LocationsID", testInfo.LocationsID);
                param.Add("@ServiceId", testInfo.ServiceId);
                param.Add("@MSERVICESCODE", testInfo.MSERVICESCODE);
                param.Add("@HospitalID", testInfo.HospitalID);
                param.Add("@Radio_Modality", testInfo.Radio_Modality);
                param.Add("@StaticTestID", testInfo.StaticTestID);
                param.Add("@PrefixedTest", testInfo.PrefixedTest);
                param.Add("@Gender", testInfo.Gender);
                param.Add("@Hemoflag", testInfo.Hemoflag);
                param.Add("@QTY_Enable", testInfo.QTY_Enable);
                param.Add("@RATE_Enable", testInfo.RATE_Enable);
                param.Add("@Outsourcelab_id", testInfo.Outsourcelab_id);
                param.Add("@Period", testInfo.Period);
                param.Add("@Is_Micro", testInfo.Is_Micro);
                param.Add("@RefDrRate", testInfo.RefDrRate);
                param.Add("@PerformDrRate", testInfo.PerformDrRate);
                param.Add("@HospitalRate", testInfo.HospitalID);
                param.Add("@Printflag", testInfo.Printflag);
                param.Add("@INVESTIGATIONFLAG", testInfo.INVESTIGATIONFLAG);
                param.Add("@Comments", testInfo.Comments);
                param.Add("@Centerflag", testInfo.Centerflag);
                param.Add("@Processingdays", testInfo.Processingdays);
                param.Add("@HSN_CODE_NUMBER", testInfo.HSN_CODE_NUMBER);
                param.Add("@EffectiveDatetime", testInfo.EffectiveDatetime);
                param.Add("@TestProperty", testInfo.TestProperty);
                param.Add("@TestUom", testInfo.TestUom);
                param.Add("@RequiredVolumeUom", testInfo.RequiredVolumeUom);
                param.Add("@ContainerColor", testInfo.ContainerColor);
                param.Add("@SampleRunAt", testInfo.SampleRunAt);
                param.Add("@ProcedureName", testInfo.ProcedureName);
                param.Add("@TemplateID", testInfo.TemplateID);
                param.Add("@LabID", testInfo.LabID);
                param.Add("@ModifiedDatetime", testInfo.ModifiedDatetime);
                param.Add("@ModifiedBy", testInfo.ModifiedBy);
                param.Add("@IsNABL", testInfo.IsNABL);
                param.Add("@Method", testInfo.Method);
                param.Add("@IsPreDocRate", testInfo.PreDocRate);
                param.Add("@IsRefDocRate", testInfo.RefDocRate);
                param.Add("@IsDoctorOnly", testInfo.IsDoctorOnly);
                param.Add("@ServiceUom", testInfo.ServiceUom);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        testInfo.TestId = Convert.ToInt64(RetValue);
                        Result = testInfo.TestId;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int CreateNewTestParameterRate(TestRateInfo testRateInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewTestParameterRate";
                var param = new DynamicParameters();
                param.Add("@TestId", testRateInfo.TestId);
                param.Add("@TestRateCommon", testRateInfo.TestRateCommon);
                param.Add("@TestRateRefLab", testRateInfo.TestRateRefLab);
                param.Add("@TestRateRefDr", testRateInfo.TestRateRefDr);
                param.Add("@TestRateSPL", testRateInfo.TestRateSPL);
                param.Add("@RateCommonCreatDt", testRateInfo.RateCommonCreatDt);
                param.Add("@RateRefLabCreateDt", testRateInfo.RateRefLabCreateDt);
                param.Add("@RateRefDrCreateDt", testRateInfo.RateRefDrCreateDt);
                param.Add("@RateRefSPLCreateDt", testRateInfo.RateRefSPLCreateDt);
                param.Add("@Isactive", testRateInfo.Isactive);
                param.Add("@CreatedUser", testRateInfo.CreatedUser);
                param.Add("@ModUser", testRateInfo.ModUser);
                param.Add("@TestParameterActiveFrom", testRateInfo.TestParameterActiveFrom);
                param.Add("@LocationID", testRateInfo.LocationID);
                param.Add("@MSERVICESCODE", testRateInfo.MSERVICESCODE);
                param.Add("@Mainlocationid", testRateInfo.Mainlocationid);
                param.Add("@ServiceId", testRateInfo.ServiceId);
                param.Add("@HospitalID", testRateInfo.HospitalID);
                param.Add("@OPRate", testRateInfo.OPRate);
                param.Add("@IPRate", testRateInfo.IPRate);
                param.Add("@RefDoctorAmt", testRateInfo.RefDoctorAmt);
                param.Add("@PreDoctorAmt", testRateInfo.PreDoctorAmt);
                param.Add("@HospitalRate", testRateInfo.HospitalRate);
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
        public long IsServiceNameExists(string TestName, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsServiceNameExists";
                var param = new DynamicParameters();
                param.Add("@TestName", TestName);
                param.Add("@HospitalID", HospitalId);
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
        public List<string> TestNameFreeSearch(string SearchTearm, long HospitalID)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "TestNameFreeSearch";
                var param = new DynamicParameters();
                param.Add("@TestName", SearchTearm);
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
        public List<string> TestAliasNamesFreeSearch(string SearchTearm, long HospitalID, string ServiceName)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "TestAliasNamesFreeSearch";
                var param = new DynamicParameters();
                param.Add("@TestAliasNames", SearchTearm);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ServiceName", ServiceName);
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
        public List<string> TestShortCodeFreeSearch(string SearchTearm, long HospitalID, string ServiceName)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "TestShortCodeFreeSearch";
                var param = new DynamicParameters();
                param.Add("@TestShortCode", SearchTearm);
                param.Add("@HospitalID", HospitalID);
                param.Add("ServiceName", ServiceName);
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
        public int CreateNewLisTestUOM(TestUom testUom)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewLisTestUOM";
                var param = new DynamicParameters();
                param.Add("@TestUom", testUom.TestUomName);
                param.Add("@HospitalID", testUom.HospitalID);
                param.Add("@ISCommon", testUom.ISCommon);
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
        public long IsTestUomExists(string TestUom, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsTestUomExists";
                var param = new DynamicParameters();
                param.Add("@TestUom", TestUom);
                param.Add("@HospitalID", HospitalId);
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
        public List<TestUom> GetTestUomByHospital(long HospitalID)
        {
            List<TestUom> lstResult = new List<TestUom>();
            try
            {
                string spName = "GetTestUomByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestUom>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestUom>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestView> GetAllServiceMasterByHospitalID(long HospitalID, string ServiceName)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetAllServiceMasterByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Category_Name", ServiceName);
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
        public List<TestView> GetTestDeatilsByTestId(long TestId)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestDeatilsByTestId";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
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
        public int UpdateTestMaster(TestInfo testInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateTestMaster";
                var param = new DynamicParameters();
                param.Add("@TestName", testInfo.TestName);
                param.Add("@TestShortCode", testInfo.TestShortCode);
                param.Add("@TestAliasNames", testInfo.TestAliasNames);
                param.Add("@DeptType", testInfo.DeptType);
                param.Add("@Sampletype", testInfo.Sampletype);
                param.Add("@ContainerType", testInfo.ContainerType);
                param.Add("@RequiredVolume", testInfo.RequiredVolume);
                param.Add("@IsCalculated", testInfo.IsCalculated);
                param.Add("@TestActive", testInfo.TestActive);
                param.Add("@Gender", testInfo.Gender);
                param.Add("@QTY_Enable", testInfo.QTY_Enable);
                param.Add("@RATE_Enable", testInfo.RATE_Enable);
                param.Add("@Period", testInfo.Period);
                param.Add("@Processingdays", testInfo.Processingdays);
                param.Add("@EffectiveDatetime", testInfo.EffectiveDatetime);
                param.Add("@TestProperty", testInfo.TestProperty);
                param.Add("@TestUom", testInfo.TestUom);
                param.Add("@RequiredVolumeUom", testInfo.RequiredVolumeUom);
                param.Add("@ContainerColor", testInfo.ContainerColor);
                param.Add("@SampleRunAt", testInfo.SampleRunAt);
                param.Add("@TestId", testInfo.TestId);
                param.Add("@Radio_Modality", testInfo.Radio_Modality);
                param.Add("@ProcedureName", testInfo.ProcedureName);
                param.Add("@LabID", testInfo.LabID);
                param.Add("@ModifiedDatetime", testInfo.ModifiedDatetime);
                param.Add("@ModifiedBy", testInfo.ModifiedBy);
                param.Add("@IsNABL", testInfo.IsNABL);
                param.Add("@Method", testInfo.Method);
                param.Add("@IsPreDocRate", testInfo.PreDocRate);
                param.Add("@IsRefDocRate", testInfo.RefDocRate);
                param.Add("@IsDoctorOnly", testInfo.IsDoctorOnly);
                param.Add("@ServiceUom", testInfo.ServiceUom);
                param.Add("@IsInterface", testInfo.IsInterface);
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
        public int UpdateTestRate(decimal OpRate, decimal IpRate, long TestID,decimal RefAmt,decimal PreAmt,decimal  HospitalAmt)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateTestRate";
                var param = new DynamicParameters();
                param.Add("@OPRate", OpRate);
                param.Add("@IPRate", IpRate);
                param.Add("@TestId", TestID);
                param.Add("@RefDoctorAmt", RefAmt);
                param.Add("@PreDoctorAmt", PreAmt);
                param.Add("@HospitalRate", HospitalAmt);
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
        public int UpdateTestMasterByDisplayName(TestInfo testInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateTestMasterByDisplayName";
                var param = new DynamicParameters();
                param.Add("@TestAliasNames", testInfo.TestAliasNames);
                param.Add("@DeptType", testInfo.DeptType);
                param.Add("@Sampletype", testInfo.Sampletype);
                param.Add("@ContainerType", testInfo.ContainerType);
                param.Add("@RequiredVolume", testInfo.RequiredVolume);
                param.Add("@IsCalculated", testInfo.IsCalculated);
                param.Add("@Gender", testInfo.Gender);
                param.Add("@TestProperty", testInfo.TestProperty);
                param.Add("@TestUom", testInfo.TestUom);
                param.Add("@RequiredVolumeUom", testInfo.RequiredVolumeUom);
                param.Add("@ContainerColor", testInfo.ContainerColor);
                param.Add("@HospitalID", testInfo.HospitalID);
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
        public List<TestView> GetAllServiceMasterBySearch(long HospitalID, string Search, string Service)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetAllServiceMasterBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTearm", Search);
                param.Add("@Category_Name", Service);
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
        public List<TestView> GetTestDeatilsByDisplayName(string DisplayName)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestDeatilsByDisplayName";
                var param = new DynamicParameters();
                param.Add("@DisplayName", DisplayName);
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
        public List<ModalityMasterInfo> GetModalityMasterByHospitalID(long HospitalID, string ServiceName)
        {
            List<ModalityMasterInfo> lstResult = new List<ModalityMasterInfo>();
            try
            {
                string spName = "GetModalityMasterByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ServiceName", ServiceName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ModalityMasterInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ModalityMasterInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long IsModalityExists(string Modality, long HospitalId, string ServiceName)
        {
            long Result = 0;
            try
            {
                string spName = "IsModalityExists";
                var param = new DynamicParameters();
                param.Add("@Modality", Modality);
                param.Add("@HospitalID", HospitalId);
                param.Add("@ServiceName", ServiceName);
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
        public int AddNewModalityMaster(ModalityMasterInfo modalityMasterInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "AddNewModalityMaster";
                var param = new DynamicParameters();
                param.Add("@Modality", modalityMasterInfo.Modality);
                param.Add("@HospitalID", modalityMasterInfo.HospitalID);
                param.Add("@IsCommon", modalityMasterInfo.IsCommon);
                param.Add("@ServiceName", modalityMasterInfo.ServiceName);
                param.Add("@IsOtherServiceCommon", modalityMasterInfo.IsOtherServiceCommon);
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
        public List<RadiologyProcedureInfo> GetRadiologyProcByHospital(long HospitalID, string ServiceName)
        {
            List<RadiologyProcedureInfo> lstResult = new List<RadiologyProcedureInfo>();
            try
            {
                string spName = "GetRadiologyProcByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ServiceName", ServiceName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<RadiologyProcedureInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<RadiologyProcedureInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewRadiologyProc(RadiologyProcedureInfo radiologyProcedure)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewRadiologyProc";
                var param = new DynamicParameters();
                param.Add("@ProcedureName", radiologyProcedure.ProcedureName);
                param.Add("@HospitalID", radiologyProcedure.HospitalID);
                param.Add("@Iscommon", radiologyProcedure.Iscommon);
                param.Add("@ServiceName", radiologyProcedure.ServiceName);
                param.Add("IsOtherServiceCommon", radiologyProcedure.IsOtherServiceCommon);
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
        public long IsRadiologyProcExists(string ProcName, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsRadiologyProcExists";
                var param = new DynamicParameters();
                param.Add("@ProcedureName", ProcName);
                param.Add("@HospitalID", HospitalId);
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
        public List<string> ServiceFreeSearch(string SearchTearm, long HospitalID, string ServiceName)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "RadiologyTestNameFreeSearch";
                var param = new DynamicParameters();
                param.Add("@TestName", SearchTearm);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ServiceName", ServiceName);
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
        public List<DepartmentMaster> GetAllDepartmentTypes(long HospitalID)
        {
            List<DepartmentMaster> lstResult = new List<DepartmentMaster>();
            try
            {
                string spName = "GetAllDepartmentTypes";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DepartmentMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<DepartmentMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewComboMaster(ComboMasterInfo comboMasterInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewComboMaster";
                var param = new DynamicParameters();
                param.Add("@ComboName", comboMasterInfo.ComboName);
                param.Add("@IsDefault", comboMasterInfo.IsDefault);
                param.Add("@Testid", comboMasterInfo.Testid);
                param.Add("@CreatedDatetime", comboMasterInfo.CreatedDatetime);
                param.Add("@ModifiedDatetime", comboMasterInfo.ModifiedDatetime);
                param.Add("@CreatedUser", comboMasterInfo.CreatedUser);
                param.Add("@ModifiedUser", comboMasterInfo.ModifiedUser);
                param.Add("@HospitalID", comboMasterInfo.HospitalID);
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
        public int DeleteComboMaster(long Testid)
        {
            int retvalue = 0;
            try
            {
                string spName = "DeleteComboMaster";
                var param = new DynamicParameters();
                param.Add("@Testid", Testid);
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
        public List<ComboInfo> GetComboMasterByTestid(long Testid, long HospitalID)
        {
            List<ComboInfo> lstResult = new List<ComboInfo>();
            try
            {
                string spName = "GetComboMasterByTestid";
                var param = new DynamicParameters();
                param.Add("@Testid", Testid);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ComboInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<ComboInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewMethodMaster(MethodInfo methodInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewMethodMaster";
                var param = new DynamicParameters();
                param.Add("@MethodName", methodInfo.MethodName);
                param.Add("@IsCommon", methodInfo.IsCommon);
                param.Add("@HospitalID", methodInfo.HospitalID);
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
        public long IsMethodExists(string MethodName, long HospitalId)
        {
            long Result = 0;
            try
            {
                string spName = "IsMethodExists";
                var param = new DynamicParameters();
                param.Add("@MethodName", MethodName);
                param.Add("@HospitalID", HospitalId);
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
        public List<MethodInfo> GetMethodByHospital(long HospitalID)
        {
            List<MethodInfo> lstResult = new List<MethodInfo>();
            try
            {
                string spName = "GetMethodByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<MethodInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<MethodInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public string GetContainerMappingColor(int Container, long HospitalId)
        {
            string Result = "";
            try
            {
                string spName = "GetContainerMappingColor";
                var param = new DynamicParameters();
                param.Add("@ContainerType", Container);
                param.Add("@HospitalID", HospitalId);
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
        public List<PickListTypeMaster> GetPickListTypeMaster()
        {
            List<PickListTypeMaster> lstResult = new List<PickListTypeMaster>();
            try
            {
                string spName = "GetPickListTypeMaster";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PickListTypeMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<PickListTypeMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #region Abdullah
        public List<TestView> GetTestBySearch(string Search, long HospitalID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTearm", Search);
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
        public List<TestView> GetTestDetailsByTestID(long TestID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestDetailsByTID";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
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
        public int CreateNewReferenceValue(ReferenceValueMappings referenceValueMappings, long HospitalId)
        {
            int retValue = 0;
            try
            {
                string spName = "CreateNewFeaturesReferenceValues";
                var param = new DynamicParameters();
                param.Add("@LIS_TESTID", referenceValueMappings.LIS_TESTID);
                param.Add("@LIMM_ID", referenceValueMappings.LIMM_ID);
                param.Add("@LIS_GENDER", referenceValueMappings.LIS_GENDER);
                param.Add("@LIR_RESULTVALUE", referenceValueMappings.LIR_RESULTVALUE);
                param.Add("@LIR_ISACTIVE", referenceValueMappings.IsActive);
                param.Add("@Comments", referenceValueMappings.Comments);
                param.Add("@RefComments", referenceValueMappings.RefComments);
                param.Add("@LIR_CREATEDDTTM", referenceValueMappings.LIR_CREATEDDTTM);
                param.Add("@LIR_CREATEDBY", referenceValueMappings.LIR_CREATEDBY);
                param.Add("@LIR_CONDITION1", referenceValueMappings.LIR_CONDITION1);
                param.Add("@LIR_VALUE1", referenceValueMappings.LIR_VALUE1);
                param.Add("@LIR_AGEVALUE1", referenceValueMappings.LIR_AGEVALUE1);
                param.Add("@LIR_LOGIC1", referenceValueMappings.LIR_LOGIC1);
                param.Add("@LIR_CONDITION2", referenceValueMappings.LIR_CONDITION2);
                param.Add("@LIR_VALUE2", referenceValueMappings.LIR_VALUE2);
                param.Add("@LIR_AGEVALUE2", referenceValueMappings.LIR_AGEVALUE2);
                param.Add("@LIR_REFFERENCENAME", referenceValueMappings.LIR_REFFERENCENAME);
                param.Add("@LIR_LocationID", referenceValueMappings.LIR_LocationID);
                param.Add("@LIR_MINIMUM_VALUE_CONDITION", referenceValueMappings.LIR_MINIMUM_VALUE_CONDITION);
                param.Add("@LIR_MINIMUM_VALUE", referenceValueMappings.LIR_MINIMUM_VALUE);
                param.Add("@LIR_MAXIMUM_VALUE_CONDITION", referenceValueMappings.LIR_MAXIMUM_VALUE_CONDITION);
                param.Add("@LIR_MAXIMUM_VALUE", referenceValueMappings.LIR_MAXIMUM_VALUE);
                param.Add("@Abnormal_Result_Value", referenceValueMappings.Abnormal_Result_Value);
                param.Add("@Critical_Result_Value", referenceValueMappings.Critical_Result_Value);
                param.Add("@Highly_Critical_Result_Value", referenceValueMappings.Highly_Critical_Result_Value);
                param.Add("@Abnormal_Result_Value_lower", referenceValueMappings.Abnormal_Result_Value_lower);
                param.Add("@Critical_Result_Value_lower", referenceValueMappings.Critical_Result_Value_lower);
                param.Add("@Highly_Critical_Result_Value_lower", referenceValueMappings.Highly_Critical_Result_Value_lower);
                param.Add("@LowerComments", referenceValueMappings.LowerComments);
                param.Add("@IsLowerComments", referenceValueMappings.IsLowerComments);
                param.Add("@HigherComments", referenceValueMappings.HigherComments);
                param.Add("@LIR_CREATEDBY", referenceValueMappings.LIR_CREATEDBY);
                param.Add("@HospitalId", HospitalId);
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
        public List<ReferenceValueMappings> GetReferenceValueByTestID(long TestID, string Gender, long HospitalId)
        {
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                string spName = "GetReferenceValuesByTestId";
                var param = new DynamicParameters();
                param.Add("@TestId", TestID);
                param.Add("@HospitalId", HospitalId);
                //param.Add("@Gender", Gender);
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
        public List<TestView> GetPickListTestNameByHospitalId(long HospitalId, string Search)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestNameByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@Search", Search);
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
        public List<TestView> GetPickListTestNameByHospita(long Hospitalid)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestNameByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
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

        public int CreateNewPickListDetails(long Hospitalid, PickList pickList)
        {
            int retValue = 0;

            try
            {
                string spName = "CreateNewPickList";
                var param = new DynamicParameters();
                param.Add("@LIS_PICKLIST_NAME", pickList.LIS_PICKLIST_NAME);
                param.Add("@LIS_PICKLIST_TESTID", pickList.LIS_PICKLIST_TESTID);
                param.Add("@LIS_PICKLIST_CONTENT", pickList.LIS_PICKLIST_CONTENT);
                param.Add("@IsActive", pickList.IsActive);
                param.Add("@HospitalId", Hospitalid);
                param.Add("@TypeSeqID", pickList.TypeSeqID);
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
        public int CreateNewPickListTestMappings(long PickListId, PickList pickList)
        {
            int retValue = 0;

            try
            {
                string spName = "CreateNewPickListTestMapping";
                var param = new DynamicParameters();
                param.Add("@PickListId", PickListId);
                param.Add("@TestId", pickList.LIS_PICKLIST_TESTID);
                param.Add("@IsActive", pickList.IsActive);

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
        public List<PickList> GetPickListByHospitalId(long HospitalId)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                string spName = "GetPickListByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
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

        public List<PickList> GetPickListDetailsById(long HospitalId, long pickListId)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                string spName = "GetPickListDetailsById";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@pickListId", pickListId);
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
        public int UpdateNewPickListDetails(long Hospitalid, PickList pickList)
        {
            int retValue = 0;

            try
            {
                string spName = "UpdatePickList";
                var param = new DynamicParameters();
                param.Add("@LIS_PICKLIST_ID", pickList.LIS_PICKLIST_ID);
                param.Add("@LIS_PICKLIST_NAME", pickList.LIS_PICKLIST_NAME);
                param.Add("@LIS_PICKLIST_TESTID", pickList.LIS_PICKLIST_TESTID);
                param.Add("@LIS_PICKLIST_CONTENT", pickList.LIS_PICKLIST_CONTENT);
                param.Add("@TypeSeqID", pickList.TypeSeqID);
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


        public List<PickList> GetPickListNameDetails(long Hospitalid, string Search, string TestId)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                string spName = "GetPickListNameByTestid";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
                param.Add("@TestId", TestId);
                param.Add("@Search", Search);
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

        public List<PickList> GetPickListNameDetailsByTestID(long Hospitalid, long TestId)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                string spName = "GetPickListNameByTestid";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
                param.Add("@TestId", TestId);
                param.Add("@Search", "");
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
        public List<PickList> GetPickListExistsDetails(string Name, string TestId)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                string spName = "GetPickListExistsDetails";
                var param = new DynamicParameters();
                param.Add("@PickListName", Name);
                param.Add("@TestId", TestId);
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

        public List<PickList> GetPickDetailsBySearch(long Hospitalid, string Search)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                string spName = "GetPickDetailsBySearch";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@Search", Search);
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

        public List<ReferenceValueMappings> GetRefDetailsByTestId(long Hospitalid, long TestId, int MachineId)
        {
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                string spName = "GetRefNewDetailsByTestId";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@TestId", TestId);
                param.Add("@MachineId", MachineId);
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
        public List<ReferenceValueMappings> GetRefNewDetailsByWithoutMacID(long Hospitalid, long TestId)
        {
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                string spName = "GetRefNewDetailsByWithoutMacID";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@TestId", TestId);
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

        public List<ReferenceValueMappings> GetRefDetailsByRefId(long Hospitalid, long RefId)
        {
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                string spName = "GetRefDetailsByRefId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
                param.Add("@RefId", RefId);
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

        public int UpdateReferenceValue(ReferenceValueMappings referenceValueMappings, long HospitalId)
        {
            int retValue = 0;
            try
            {

                string spName = "UpdateNewFeaturesReferenceValues";
                var param = new DynamicParameters();
                param.Add("@LIS_RID", referenceValueMappings.LIS_RID);
                param.Add("@LIS_TESTID", referenceValueMappings.LIS_TESTID);
                param.Add("@LIMM_ID", referenceValueMappings.LIMM_ID);
                param.Add("@LIS_GENDER", referenceValueMappings.LIS_GENDER);
                param.Add("@LIR_RESULTVALUE", referenceValueMappings.LIR_RESULTVALUE);
                param.Add("@Comments", referenceValueMappings.Comments);
                param.Add("@RefComments", referenceValueMappings.RefComments);
                param.Add("@LIR_MODIFIEDDTTM", referenceValueMappings.LIR_CREATEDDTTM);
                param.Add("@LIR_MODIFIEDBY", referenceValueMappings.LIR_CREATEDBY);
                param.Add("@LIR_CONDITION1", referenceValueMappings.LIR_CONDITION1);
                param.Add("@LIR_VALUE1", referenceValueMappings.LIR_VALUE1);
                param.Add("@LIR_AGEVALUE1", referenceValueMappings.LIR_AGEVALUE1);
                param.Add("@LIR_LOGIC1", referenceValueMappings.LIR_LOGIC1);
                param.Add("@LIR_CONDITION2", referenceValueMappings.LIR_CONDITION2);
                param.Add("@LIR_VALUE2", referenceValueMappings.LIR_VALUE2);
                param.Add("@LIR_AGEVALUE2", referenceValueMappings.LIR_AGEVALUE2);
                param.Add("@LIR_REFFERENCENAME", referenceValueMappings.LIR_REFFERENCENAME);
                param.Add("@LIR_MINIMUM_VALUE_CONDITION", referenceValueMappings.LIR_MINIMUM_VALUE_CONDITION);
                param.Add("@LIR_MINIMUM_VALUE", referenceValueMappings.LIR_MINIMUM_VALUE);
                param.Add("@LIR_MAXIMUM_VALUE_CONDITION", referenceValueMappings.LIR_MAXIMUM_VALUE_CONDITION);
                param.Add("@LIR_MAXIMUM_VALUE", referenceValueMappings.LIR_MAXIMUM_VALUE);
                param.Add("@Abnormal_Result_Value", referenceValueMappings.Abnormal_Result_Value);
                param.Add("@Critical_Result_Value", referenceValueMappings.Critical_Result_Value);
                param.Add("@Highly_Critical_Result_Value", referenceValueMappings.Highly_Critical_Result_Value);
                param.Add("@Abnormal_Result_Value_lower", referenceValueMappings.Abnormal_Result_Value_lower);
                param.Add("@Critical_Result_Value_lower", referenceValueMappings.Critical_Result_Value_lower);
                param.Add("@Highly_Critical_Result_Value_lower", referenceValueMappings.Highly_Critical_Result_Value_lower);
                param.Add("@LowerComments", referenceValueMappings.LowerComments);
                param.Add("@HigherComments", referenceValueMappings.HigherComments);
                param.Add("@IsLowerComments", referenceValueMappings.IsLowerComments);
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

        public List<PickList> GetPickListNameDetails(long Hospitalid)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                string spName = "GetPickListName";
                var param = new DynamicParameters();
                param.Add("@HospitalId", Hospitalid);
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
        public List<ReferenceValueMappings> GetReferenceRangeByTestId(long HospitalID, long Testid, long MachineId, string Gender)
        {
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                string spName = "GetReferenceRangeByTestId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                param.Add("@TestId", Testid);
                param.Add("@MachineId", MachineId);
                param.Add("@Gender", Gender);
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
        public List<PackageMaster> GetAllPackage(long HospitalID)
        {
            List<PackageMaster> lstResult = new List<PackageMaster>();
            try
            {
                string spName = "GetAllPackage";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PackageMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<PackageMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestParameter> GetAllPackTestList(long HospitalID)
        {
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                string spName = "GetAllPackTestList";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestParameter>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestParameter>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        #endregion

        #region Habib
        public List<TestParameter> GetAllTestList(long HospitalID)
        {
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                string spName = "GetAllTestList";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestParameter>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestParameter>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestParameter> GetTestDetailsById(int ProfileId, int TestId, long HospitalId)
        {
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                string spName = "GetTestDetailsById";
                var param = new DynamicParameters();
                param.Add("@ProfileId", ProfileId);
                param.Add("@TestId", TestId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestParameter>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestParameter>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public bool SaveFormulaByTestId(CalculatedParamater calculatedParamater)
        {
            bool result = false;
            try
            {
                string spName = "SaveFormulaByTestId";
                var param = new DynamicParameters();
                param.Add("@Test_id", calculatedParamater.Test_id);
                param.Add("@Formula", calculatedParamater.Formula);
                param.Add("@ProfileID", calculatedParamater.ProfileID);
                param.Add("@CreatedUser", calculatedParamater.CreatedUser);
                param.Add("@CreatedDatetime", calculatedParamater.CreatedDatetime);
                param.Add("@HospitalId", calculatedParamater.HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public int GetProfileIdByTestId(long TestId, long HospitalId)
        {
            int result = 0;
            try
            {
                string spName = "GetProfileIdByTestId";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public bool InsertProfileTest(ProfileTest profileTest)
        {
            bool result = false;
            try
            {
                string spName = "InsertProfileTest";
                var param = new DynamicParameters();
                param.Add("@LIS_ProfileID", profileTest.LIS_ProfileID);
                param.Add("@LIS_TestID", profileTest.LIS_TestID);
                param.Add("@LIS_DISPLAYORDER", profileTest.LIS_DISPLAYORDER);
                param.Add("@LIS_CreateUser", profileTest.LIS_CreateUser);
                param.Add("@LIS_TestRatioAmtCommon", profileTest.LIS_TestRatioAmtCommon);
                param.Add("@LIS_TestRatioAmtRefDr", profileTest.LIS_TestRatioAmtRefDr);
                param.Add("@LIS_TestRatioAmtRefLab", profileTest.LIS_TestRatioAmtRefLab);
                param.Add("@LIS_TestRatioAmtSPL", profileTest.LIS_TestRatioAmtSPL);
                param.Add("@LIS_ProfileCreatDt", profileTest.LIS_ProfileCreatDt);
                param.Add("@LIS_ProfileActiveFrom", profileTest.LIS_ProfileActiveFrom);
                param.Add("@HospitalID", profileTest.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool IsProfileIdExistsInProfileTest(long ProfileID, long HospitalId)
        {
            bool result = false;
            try
            {
                string spName = "IsProfileIdExistsInProfileTest";
                var param = new DynamicParameters();
                param.Add("@ProfileID", ProfileID);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public bool DeleteProfileTestById(int ProfileID, long HospitalId)
        {
            bool result = false;
            try
            {
                string spName = "DeleteProfileTestById";
                var param = new DynamicParameters();
                param.Add("@ProfileID", ProfileID);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool UpdateProfileTest(ProfileTest profileTest)
        {
            bool result = false;
            try
            {
                string spName = "UpdateProfileTest";
                var param = new DynamicParameters();
                param.Add("@LIS_ProfileID", profileTest.LIS_ProfileID);
                param.Add("@LIS_TestID", profileTest.LIS_TestID);
                param.Add("@LIS_DISPLAYORDER", profileTest.LIS_DISPLAYORDER);
                param.Add("@LIS_ModUser", profileTest.LIS_ModUser);
                param.Add("@LIS_TestRatioAmtCommon", profileTest.LIS_TestRatioAmtCommon);
                param.Add("@LIS_TestRatioAmtRefDr", profileTest.LIS_TestRatioAmtRefDr);
                param.Add("@LIS_TestRatioAmtRefLab", profileTest.LIS_TestRatioAmtRefLab);
                param.Add("@LIS_TestRatioAmtSPL", profileTest.LIS_TestRatioAmtSPL);
                param.Add("@LIS_ProfileModifiedDt", profileTest.LIS_ProfileModifiedDt);
                param.Add("@LIS_ProfileActiveFrom", profileTest.LIS_ProfileActiveFrom);
                param.Add("@HospitalID", profileTest.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool IsCalcExistsByTestId_ProfileID(int ProfileID, int TestId, long HospitalId)
        {
            bool result = false;
            try
            {
                string spName = "IsCalcExistsByTestId_ProfileID";
                var param = new DynamicParameters();
                param.Add("@ProfileID", ProfileID);
                param.Add("@TestId", TestId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool UpdateFormulaByTestId_ProfileId(CalculatedParamater calculatedParamater)
        {
            bool result = false;
            try
            {
                string spName = "UpdateFormulaByTestId_ProfileId";
                var param = new DynamicParameters();
                param.Add("@Test_id", calculatedParamater.Test_id);
                param.Add("@Formula", calculatedParamater.Formula);
                param.Add("@ProfileID", calculatedParamater.ProfileID);
                param.Add("@ModifiedUser", calculatedParamater.ModifiedUser);
                param.Add("@ModifiedDatetime", calculatedParamater.ModifiedDatetime);
                param.Add("@HospitalId", calculatedParamater.HospitalId);
                param.Add("@IsActive", calculatedParamater.IsActive);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public List<TestParameter> GetProfileTestDetailsById(int ProfileId, long HospitalId)
        {
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                string spName = "GetProfileTestDetailsById";
                var param = new DynamicParameters();
                param.Add("@ProfileId", ProfileId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestParameter>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestParameter>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CalculatedParamater> GetCalcFormulaByTestId_ProfileId(int ProfileId, int TestId, long HospitalId)
        {
            List<CalculatedParamater> lstResult = new List<CalculatedParamater>();
            try
            {
                string spName = "GetCalcFormulaByTestId_ProfileId";
                var param = new DynamicParameters();
                param.Add("@ProfileId", ProfileId);
                param.Add("@TestId", TestId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CalculatedParamater>(spName, param, commandType: CommandType.StoredProcedure).AsList<CalculatedParamater>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CalculatedParamater> GetFormulaByProfileId(int ProfileId, long HospitalId)
        {
            List<CalculatedParamater> lstResult = new List<CalculatedParamater>();
            try
            {
                string spName = "GetFormulaByProfileId";
                var param = new DynamicParameters();
                param.Add("@ProfileId", ProfileId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CalculatedParamater>(spName, param, commandType: CommandType.StoredProcedure).AsList<CalculatedParamater>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<ProfileMaster> GetProfileListByHospitalId(long HospitalID, string Search)
        {
            List<ProfileMaster> lstResult = new List<ProfileMaster>();
            try
            {
                string spName = "GetProfileListByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ProfileMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<ProfileMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion

        #region Test Order Mapping
        public List<DepartmentMaster> GetAllLabDepartment(long HospitalID)
        {
            List<DepartmentMaster> lstResult = new List<DepartmentMaster>();
            try
            {
                string spName = "GetAllLabDepartment";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DepartmentMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<DepartmentMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        //Ticket no 425 labreagent mapping

        public List<LabReagentMapping> GetAllLabReagentWarehouse(long HospitalID)
        {
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                string spName = "GetAllLabReagentWarehouse";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                //param.Add("@ClinicID", ClinicID);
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



        //Ticket no 425 labreagent mapping

        public List<LabReagentMapping> GetAllTestLabReagentMapping(long WarehouseID, long HospitalID, long ClinicID)
        {
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                // string spName = "GetAllTestLabReagentMapping";

                string spName = "GetLabReagentmappingByDrugCode";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@WarehouseID", WarehouseID);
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

        //Ticket no 425 labreagent mapping
        public List<LabReagentMapping> GetAllLabReagentByWarehouse(long WarehouseID, long HospitalID, long ClinicID)
        {
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                string spName = "GetAllLabReagentByWarehouse";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@WarehouseID", WarehouseID);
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



        //Ticket no 425 Labreagentmapping edit btn loading page

        public List<LabReagentMapping> GetLabReagentmappingBySeqId(long TestId, long ClinicID)//,long DrugCode)
        {
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                string spName = "GetLabReagentmappingBySeqId";
                // string spName = "GetLabReagentmappingBySeqIdDrugcode";
                var param = new DynamicParameters();
                param.Add("@SeqId", TestId);
                param.Add("@ClinicID", ClinicID);
                //param.Add("@DrugCode", DrugCode);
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

        public List<LabReagentMapping> GetBindLabReagentClinicNameandStorename(long ClinicID) // add suren for bind the clinic and warehouse in reagent mapping screen.
        {
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                string spName = "GetBindLabReagentClinicNameandStorename";
                var param = new DynamicParameters();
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


        public int GetLabReagentClinicByStorename(long IsReagentWarehouseid, long ClinicID)
        {
            int retvalue = 0;
            try
            {
                string spName = "GetLabReagentClinicByStorename";
                var param = new DynamicParameters();
                param.Add("@ClinicID", ClinicID);
                param.Add("@IsReagentWarehouseid", IsReagentWarehouseid);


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


        public int GetSaveLabReagentMapping(LabReagentMapping LabReagentMapping, string CreatedDatetime, long HospitalID, long ClinicID)
        {
            int retvalue = 0;
            try
            {
                //string spName = "CreateLabreagent1";
                // string spName = "GetSaveLabReagentMapping";
                string spName = "GetSaveLabReagentMappingDrugCode";
                var param = new DynamicParameters();
                param.Add("@ReagentName1", LabReagentMapping.ReagentName1);
                param.Add("@ReagentName2", LabReagentMapping.ReagentName2);
                param.Add("@ReagentName3", LabReagentMapping.ReagentName3);

                param.Add("@qty1", LabReagentMapping.qty1);
                param.Add("@qty2", LabReagentMapping.qty2);
                param.Add("@qty3", LabReagentMapping.qty3);

                param.Add("@UOM1", LabReagentMapping.UOM1);
                param.Add("@UOM2", LabReagentMapping.UOM2);
                param.Add("@UOM3", LabReagentMapping.UOM3);

                param.Add("@CreatedDatetime", CreatedDatetime);
                //param.Add("@IsActive", true);
                param.Add("@IsActive", LabReagentMapping.IsActive = true);
                param.Add("@hospitalId", HospitalID);
                param.Add("@ClinicId", ClinicID);
                param.Add("@HIS_PH_STORENAME", LabReagentMapping.HIS_PH_STORENAME);
                param.Add("@HIS_PH_STOREMASTER", LabReagentMapping.HIS_PH_STOREMASTER);
                param.Add("@TestId", LabReagentMapping.TestId);
                //param.Add("@PH_ITEM_DrugCode", LabReagentMapping.PH_ITEM_DrugCode);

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


        //Ticket no 425 Labreagent mapping update btn

        public int GetUpdateLabReagentMapping(LabReagentMapping LabReagentMapping, string modifiedDatetime, long ClinicID)//, long HospitalID)
        {
            int retvalue = 0;
            try
            {

                string spName = "GetUpdateLabReagentMapping";
                var param = new DynamicParameters();
                //param.Add("@SeqId", LabReagentMapping.SeqId);
                param.Add("@ReagentName1", LabReagentMapping.ReagentName1);
                param.Add("@ReagentName2", LabReagentMapping.ReagentName2);
                param.Add("@ReagentName3", LabReagentMapping.ReagentName3);

                param.Add("@qty1", LabReagentMapping.qty1);
                param.Add("@qty2", LabReagentMapping.qty2);
                param.Add("@qty3", LabReagentMapping.qty3);

                param.Add("@UOM1", LabReagentMapping.UOM1);
                param.Add("@UOM2", LabReagentMapping.UOM2);
                param.Add("@UOM3", LabReagentMapping.UOM3);
                param.Add("@ModifiedDatetime ", modifiedDatetime);

                param.Add("@HIS_PH_STORENAME", LabReagentMapping.HIS_PH_STORENAME);
                param.Add("@HIS_PH_STOREMASTER", LabReagentMapping.HIS_PH_STOREMASTER);
                param.Add("@TestId", LabReagentMapping.TestId);
                param.Add("@ClinicID", ClinicID);

                //retvalue = SqlMapper.Execute(_IdBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);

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


        //Ticket no delte btn 

        //Ticket no 425 delete labreagent

        public int DeleteLabReagentmappingBySeqId(int TestId)
        {
            int i = 0;
            try
            {
                string spName = "DeleteLabReagentmappingBySeqId";
                var param = new DynamicParameters();
                // param.Add("@SeqId", SeqId);
                param.Add("@TestId", TestId);


                //  i = SqlMapper.Execute(_configuration.Connection(), spName, param, commandType: CommandType.StoredProcedure);

                //using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                //{
                //    lstResult = db.Query<LabReagentMapping>(spName, param, commandType: CommandType.StoredProcedure).AsList<LabReagentMapping>();
                //}


                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    i = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
                return i;

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return i;
        }




        //Ticket no 425 toggle button  enable

        public int CreateNewStatus(LabReagentMapping LabReagentMapping, long ClinicID)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewStatus";
                var param = new DynamicParameters();
                param.Add("@TestId", LabReagentMapping.TestId);

                //param.Add("@ReagentName1", LabReagentMapping.ReagentName1);
                //param.Add("@ReagentName2", LabReagentMapping.ReagentName2);
                //param.Add("@ReagentName3", LabReagentMapping.ReagentName3);


                // param.Add("@GroupOPRate", LabReagentMapping.GroupOPRate);
                //  param.Add("@GroupIPRate", LabReagentMapping.GroupIPRate);
                param.Add("@IsStatus", LabReagentMapping.IsStatus);
                // param.Add("@CreatedBy", LabReagentMapping.CreatedBy);
                // param.Add("@CreatedDatetime", LabReagentMapping.CreatedDatetime);
                //  param.Add("@ModifiedBy", LabReagentMapping.ModifiedBy);
                //  param.Add("@ModifiedDatetime", LabReagentMapping.ModifiedDatetime);
                //param.Add("@ClinicID", LabReagentMapping.ClinicID);
                param.Add("@ClinicID", ClinicID);
                param.Add("@HospitalID", LabReagentMapping.HospitalID);
                param.Add("@IsActive", LabReagentMapping.IsActive);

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

        //Ticket no 425 labreagent bind reagent name

        public List<SurgicalLabReagent1> BindLabReagentNameDrp(long SeqId, long HospitalID)
        {
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                // string spName = "GetBindLabReagentNameDrp2";
                string spName = "GetBindLabReagentNameDrpDrugCode";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SeqId", SeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SurgicalLabReagent1>(spName, param, commandType: CommandType.StoredProcedure).AsList<SurgicalLabReagent1>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        //Ticket no 425 labreagent mapping search bar

        public List<LabReagentMapping> GetReagentmappingBySearch(long HospitalID, string Search/*, long ClinicID*/)
        {
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                string spName = "GetReagentmappingBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTerm", Search);
               // param.Add("@ClinicID", ClinicID);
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



        public List<TestView> GetTestOrderlist(long DepartmentID, long HospitalID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetAllTestOrders";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@DepartmentID", DepartmentID);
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
        public List<TestView> GetTestOrderlistByDepartment(long DepartmentID, long HospitalID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetAllTestOrdersByDepartment";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@DepartmentID", DepartmentID);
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
        public int UpdateTestOrderMapping(int TestID, int TestOrder)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateTestOrderMapping";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@TestOrder", TestOrder);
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
        public List<TestView> GetTestOrderlistDtl(int TestID, int TestOrder, long HospitalID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestOrderlistDtl";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@TestID", TestID);
                param.Add("@TestOrder", TestOrder);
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
        public List<TestView> GetAllTestOrderBySearch(long HospitalID, string Search)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetAllTestOrderBySearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@SearchTerm", Search);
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
        public List<TestView> GetAllTestOrderByHospital(long HospitalID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetAllTestOrderByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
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
        #endregion

        #region Common Investigation
        public List<CommonHISTest> GetAllCommonHISInvestigation()
        {
            List<CommonHISTest> lstResult = new List<CommonHISTest>();
            try
            {
                string spName = "GetAllCommonHISTest";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CommonHISTest>(spName, null,
                    commandType: CommandType.StoredProcedure).AsList<CommonHISTest>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long CreateNewTestParameter(CommonHISTest order)
        {
            long isResult = 0;
            try
            {
                string spName = "CreateNewCommonTestParameter";
                var param = new DynamicParameters();
                param.Add("@TestName", order.TestName);
                param.Add("@TestShortCode", order.TestShortCode);
                param.Add("@TestAliasNames", order.TestAliasNames);
                param.Add("@DeptType", order.DeptType);
                param.Add("@Sampletype", order.Sampletype);
                param.Add("@ContainerType", order.ContainerType);
                param.Add("@TestType", order.TestType);
                param.Add("@Format", order.Format);
                param.Add("@IsParameter", order.IsParameter);
                param.Add("@IsInterface", order.IsInterface);
                param.Add("@IsProfile", order.IsProfile);
                param.Add("@ProfileID", order.ProfileID);
                param.Add("@IsPackage", order.IsPackage);
                param.Add("@PackageID", order.PackageID);
                param.Add("@TestActive", order.TestActive);
                param.Add("@CreateDT", order.CreateDT);
                param.Add("@ServiceId", order.ServiceId);
                param.Add("@HospitalID", order.HospitalID);
                param.Add("@QTY_Enable", order.QTY_Enable);
                param.Add("@RATE_Enable", order.RATE_Enable);
                param.Add("@Printflag", order.Printflag);
                param.Add("@TestProperty", order.TestProperty);
                param.Add("@TestUom", order.TestUom);
                param.Add("@ContainerColor", order.ContainerColor);
                param.Add("@CreatedBy", order.CreatedBy);
                param.Add("@Gender", order.Gender);
                param.Add("@IsCalculated", order.IsCalculated);
                param.Add("@Is_Micro", order.Is_Micro);
                param.Add("@Method", order.Method);
                param.Add("@EffectiveDatetime", order.EffectiveDatetime);
                param.Add("@LabID", order.LabID);
                param.Add("@SampleRunAt", order.SampleRunAt);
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
        public int CreateNewTestParameterRate(CommonHISTest patHabitDetails)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewCommonTestParameterRate";
                var param = new DynamicParameters();
                param.Add("@TestId", patHabitDetails.TestId);
                param.Add("@TestRateCommon", patHabitDetails.TestRateCommon);
                param.Add("@Isactive", patHabitDetails.Isactive);
                param.Add("@CreatedUser", patHabitDetails.CreatedUser);
                param.Add("@ServiceId", patHabitDetails.ServiceId);
                param.Add("@HospitalID", patHabitDetails.HospitalID);
                param.Add("@RateCommonCreatDt", patHabitDetails.RateCommonCreatDt);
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
        public int GetTestIdByTestName(string TestName, long HospitalId)
        {
            int result = 0;
            try
            {
                string spName = "GetTestIdByTestName";
                var param = new DynamicParameters();
                param.Add("@TestName", TestName);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }

        public List<CommonHISTest> GetAllCommonHISInvestigationByTestID(long TestID, long HospitalID)
        {
            List<CommonHISTest> lstResult = new List<CommonHISTest>();
            try
            {
                string spName = "GetAllCommonHISInvestigationByTestID";
                var param = new DynamicParameters();
                param.Add("@TestID", TestID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CommonHISTest>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<CommonHISTest>();
                }
               
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int UpdateProfileIdInTestID(long TestID, long HospitalID, int ProfileID)
        {
            int Result = 0;
            try
            {
                string spName = "UpdateProfileIdInTestID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@TestID", TestID);
                param.Add("@ProfileID", ProfileID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (RetValue != null)
                    {
                        Result = Convert.ToInt32(RetValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        #region Habib
        public int GetTestIdByDisplayName(string DisplayName, long HospitalId)
        {
            int result = 0;
            try
            {
                string spName = "GetTestIdByDisplayName";
                var param = new DynamicParameters();
                param.Add("@DisplayName", DisplayName);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public List<ReferenceValueMappings> GetRefDetailsOnlyByTestId(long TestId)
        {
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                string spName = "GetRefDetailsOnlyByTestId";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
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
        public int IsMachineNameExistsByHospitalId(string MachineName, long HospitalId)
        {
            int result = 0;
            try
            {
                string spName = "IsMachineNameExistsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@MachineName", MachineName);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public int InsertNewMachineName(MachineMaster machineMaster)
        {
            int isResult = 0;
            try
            {
                string spName = "CreateNewMachineIdByHospitalId";
                var param = new DynamicParameters();
                param.Add("@LIS_MMID", machineMaster.LIS_MMID);
                param.Add("@LIS_MachineName", machineMaster.LIS_MachineName);
                param.Add("@LIMM_COMMUNICATIONTYPE", machineMaster.LIMM_COMMUNICATIONTYPE);
                param.Add("@LIS_Depttypeid", machineMaster.LIS_Depttypeid);
                param.Add("@LIS_Ismactive", machineMaster.LIS_Ismactive);
                param.Add("@IsActive", machineMaster.IsActive);
                param.Add("@HospitalID", machineMaster.HospitalID);
                param.Add("@LIMM_CREATEDDTTM", machineMaster.LIMM_CREATEDDTTM);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = Convert.ToInt32(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public List<SpecimenInfo> GetSpecimenDetailsById(int SpecimenId)
        {
            List<SpecimenInfo> lstResult = new List<SpecimenInfo>();
            try
            {
                string SpName = "GetSpecimenDetailsById";
                var param = new DynamicParameters();
                param.Add("@SpecimenId", SpecimenId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SpecimenInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<SpecimenInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<TubecontainerInfo> GetContainerDetailsById(int ContainerId)
        {
            List<TubecontainerInfo> lstResult = new List<TubecontainerInfo>();
            try
            {
                string SpName = "GetContainerDetailsById";
                var param = new DynamicParameters();
                param.Add("@ContainerId", ContainerId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TubecontainerInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<TubecontainerInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        #endregion
        public int CreateNewDraftCommonTest(DraftCommonTestInfo draftCommonTestInfo)
        {
            int Result = 0;
            try
            {
                string spName = "CreateNewDraftCommonTest";
                var param = new DynamicParameters();
                param.Add("@TestId", draftCommonTestInfo.TestId);
                param.Add("@Investigation", draftCommonTestInfo.Investigation);
                param.Add("@AcceptableName", draftCommonTestInfo.AcceptableName);
                param.Add("@DisplayName", draftCommonTestInfo.DisplayName);
                param.Add("@Rate", draftCommonTestInfo.Rate);
                param.Add("@IPRate", draftCommonTestInfo.IPRate);
                param.Add("@HospitalID", draftCommonTestInfo.HospitalID);
                param.Add("@ClinicID", draftCommonTestInfo.ClinicID);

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
        public long IsDraftCommonTestExists(long Testid, long HospitalId)
        {
            long Result = 0;
            string spName = "IsDraftCommonTestExists";
            var param = new DynamicParameters();
            param.Add("@TestId", Testid);
            param.Add("@HospitalID", HospitalId);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object RetValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                if (RetValue != null)
                {
                    Result = Convert.ToInt64(RetValue);
                }
            }
            return Result;
        }
        public List<DraftCommonTestInfo> GetCommonDraftTestByHospitalID(long HospitalID)
        {
            List<DraftCommonTestInfo> lstResult = new List<DraftCommonTestInfo>();
            try
            {
                string spName = "GetCommonDraftTestByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DraftCommonTestInfo>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DraftCommonTestInfo>();
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CommonHISTest> GetDraftCommonTestByHospital(long HospitalID)
        {
            List<CommonHISTest> lstResult = new List<CommonHISTest>();
            try
            {
                string spName = "GetDraftCommonTestByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CommonHISTest>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<CommonHISTest>();
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CommonHISTest> GetDraftCommonTestByHospitalSearch(string SearchTearm)
        {
            List<CommonHISTest> lstResult = new List<CommonHISTest>();
            try
            {
                string spName = "GetDraftCommonTestByHospitalSearch";
                var param = new DynamicParameters();
                param.Add("@SearchTearm", SearchTearm);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CommonHISTest>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<CommonHISTest>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int DeleteDrftCommonTestByHospital(long HospitalID)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteDrftCommonTestByHospital";
                var param = new DynamicParameters();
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
        #endregion

        #region Package
        public List<ServicePackage> GetPackageListByHospitalId(long HospitalID, string Search)
        {
            List<ServicePackage> lstResult = new List<ServicePackage>();
            try
            {
                string spName = "GetPackageListByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ServicePackage>(spName, param, commandType: CommandType.StoredProcedure).AsList<ServicePackage>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestParameter> GetPackageTestDetailsById(int PackageId, long HospitalId)
        {
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                string spName = "GetPackageTestDetailsById";
                var param = new DynamicParameters();
                param.Add("@PackageId", PackageId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestParameter>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestParameter>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<TestParameter> GetPackTestDetailsById(int PackageId, int TestId, long HospitalId)
        {
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                string spName = "GetPackTestDetailsById";
                var param = new DynamicParameters();
                param.Add("@PackageId", PackageId);
                param.Add("@TestId", TestId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestParameter>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestParameter>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public long GetOPRate(long PackageId, long HospitalID)
        {
            long Result = 0;
            try
            {
                string SpName = "GetOPRate";
                var param = new DynamicParameters();
                param.Add("@PackageId", PackageId);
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
        public bool IsPackageIdExistsInPackageTest(long PackageId, long HospitalId)
        {
            bool result = false;
            try
            {
                string spName = "IsPackageIdExistsInPackageTest";
                var param = new DynamicParameters();
                param.Add("@PackageId", PackageId);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool DeletePackageTestById(int PackageID, long HospitalId)
        {
            bool result = false;
            try
            {
                string spName = "DeletePackageTestById";
                var param = new DynamicParameters();
                param.Add("@PackageID", PackageID);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool InsertPackageTest(PackageTest packageTest)
        {
            bool result = false;
            try
            {
                string spName = "InsertPackageTest";
                var param = new DynamicParameters();
                param.Add("@LIS_PackageID", packageTest.LIS_PackageID);
                param.Add("@LIS_TestID", packageTest.LIS_TestID);
                param.Add("@LIS_DISPLAYORDER", packageTest.LIS_DISPLAYORDER);
                param.Add("@LIS_CreateUser", packageTest.LIS_CreateUser);
                param.Add("@LIS_TestRatioAmtCommon", packageTest.LIS_TestRatioAmtCommon);
                param.Add("@LIS_TestRatioAmtRefDr", packageTest.LIS_TestRatioAmtRefDr);
                param.Add("@LIS_TestRatioAmtRefLab", packageTest.LIS_TestRatioAmtRefLab);
                param.Add("@LIS_TestRatioAmtSPL", packageTest.LIS_TestRatioAmtSPL);
                param.Add("@LIS_PackageCreatDt", packageTest.LIS_PackageCreatDt);
                param.Add("@LIS_ProfileActiveFrom", packageTest.LIS_ProfileActiveFrom);
                param.Add("@HospitalID", packageTest.HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool UpdatePackageAmt(int PackageID, long HospitalId, decimal PackageAmt, string DiscountType, decimal DiscountAmt,
            decimal AdjustedAmt, decimal PackageTotAmt,decimal OPPackageAmt,string OPDisType,decimal OPDisAmt,decimal OPAdjAmt)
        {
            bool result = false;
            try
            {
                string spName = "UpdatePackageAmt";
                var param = new DynamicParameters();
                param.Add("@PackageID", PackageID);
                param.Add("@HospitalId", HospitalId);
                param.Add("@PackageAmt", PackageAmt);
                param.Add("@DiscountType", DiscountType);
                param.Add("@DiscountAmt", DiscountAmt);
                param.Add("@AdjustedAmt", AdjustedAmt);
                param.Add("@PackageTotAmt", PackageTotAmt);
                param.Add("@OPPackageTotalAmt", OPPackageAmt);
                param.Add("@OPPackageDiscountType", OPDisType);
                param.Add("@OPPackageDiscountAmt", OPDisAmt);
                param.Add("@OPPackageAdjustedAmt", OPAdjAmt);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                    {
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public List<ServicePackage> GetPackageAmountByHospitalId(long HospitalID, long PackageId)
        {
            List<ServicePackage> lstResult = new List<ServicePackage>();
            try
            {
                string spName = "GetPackageAmountByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@PackageId", PackageId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ServicePackage>(spName, param, commandType: CommandType.StoredProcedure).AsList<ServicePackage>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
        #region TestMapping
        public List<TestView> GetServicesByHospitalID(long HospitalID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetServicesByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);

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
        public List<CorporateMasterDropdown> GetCorporateMasterByHospital(long HospitalID)
        {
            List<CorporateMasterDropdown> lstResult = new List<CorporateMasterDropdown>();
            try
            {
                string spName = "GetCorporateMasterByHospital";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateMasterDropdown>(spName, param, commandType: CommandType.StoredProcedure).AsList<CorporateMasterDropdown>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CorporateMasterDropdown> GetCorporateMasterSearchByHospital(string Search, long HospitalID)
        {
            List<CorporateMasterDropdown> lstResult = new List<CorporateMasterDropdown>();
            try
            {
                string spName = "GetCorporateMasterSearchByHospital";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<CorporateMasterDropdown>(spName, param, commandType: CommandType.StoredProcedure).AsList<CorporateMasterDropdown>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public int CreateNewCorporateTestMap(CorporateTestMapInfo corporateTestMapInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewCorporateTestMap";
                var param = new DynamicParameters();
                param.Add("@CorporateId", corporateTestMapInfo.CorporateId);
                param.Add("@TestId", corporateTestMapInfo.TestId);
                param.Add("@CorporateAliasName", corporateTestMapInfo.CorporateAliasName);
                param.Add("@CorporateTestRate", corporateTestMapInfo.CorporateTestRate);
                param.Add("@CreatedBy", corporateTestMapInfo.CreatedBy);
                param.Add("@CreatedDatetime", corporateTestMapInfo.CreatedDatetime);
                param.Add("@ModifiedBy", corporateTestMapInfo.ModifiedBy);
                param.Add("@ModifiedDatetime", corporateTestMapInfo.ModifiedDatetime);
                param.Add("@IsActive", corporateTestMapInfo.IsActive);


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
        public long IsCorporateTestExists(long TestId, long CorporateId)
        {
            long Result = 0;
            try
            {
                string spName = "IsCorporateTestExists";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
                param.Add("@CorporateId", CorporateId);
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
        public int UpdateCorporateTestMapbyTestID(CorporateTestMapInfo corporateTestMapInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateCorporateTestMapbyTestID";
                var param = new DynamicParameters();
                param.Add("@CorporateId", corporateTestMapInfo.CorporateId);
                param.Add("@TestId", corporateTestMapInfo.TestId);
                param.Add("@CorporateTestRate", corporateTestMapInfo.CorporateTestRate);
                param.Add("@ModifiedBy", corporateTestMapInfo.ModifiedBy);
                param.Add("@ModifiedDatetime", corporateTestMapInfo.ModifiedDatetime);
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
        public List<TestView> GetTestMappingByCompamyID(long HospitalID, long CompanyID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestMappingByCompamyID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@CorporateId", CompanyID);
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
        public int DeleteCorporateService(long CorporateId, long TestId)
        {
            int retvalue = 0;
            try
            {
                string spName = "DeleteCorporateService";
                var param = new DynamicParameters();
                param.Add("@CorporateId", CorporateId);
                param.Add("@TestId", TestId);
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
        #endregion
        #region Group Test Mapping
        public List<TestView> GetTestMappingByGroupId(long GroupId, long HospitalID, long ClinicID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestMappingByGroupId";
                var param = new DynamicParameters();
                param.Add("@GroupId", GroupId);
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);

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
        #endregion

        public int CreateServiceUom(LISServiceUom lisServiceUom)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateServiceUom";
                var param = new DynamicParameters();
                param.Add("@LIS_UNITS", lisServiceUom.LIS_UNITS);
                param.Add("@LIS_CREATEDDTM", lisServiceUom.LIS_CREATEDDTM);
                param.Add("@LIS_CREATEDBY", lisServiceUom.LIS_CREATEDBY);
                param.Add("@LIS_IsActive", lisServiceUom.LIS_IsActive);
                param.Add("@LIS_HospitalID", lisServiceUom.LIS_HospitalID);
                param.Add("@ISCommon", lisServiceUom.ISCommon);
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
        public int UpdateServiceUom(LISServiceUom lisServiceUom)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateServiceUom";
                var param = new DynamicParameters();
                param.Add("@LIS_UID", lisServiceUom.LIS_UID);
                param.Add("@LIS_UNITS", lisServiceUom.LIS_UNITS);
                param.Add("@LIS_MODIFIEDDTTM", lisServiceUom.LIS_MODIFIEDDTTM);
                param.Add("@LIS_MODIFIEDBY", lisServiceUom.LIS_MODIFIEDBY);
                param.Add("@LIS_IsActive", lisServiceUom.LIS_IsActive);
                param.Add("@LIS_HospitalID", lisServiceUom.LIS_HospitalID);
                param.Add("@ISCommon", lisServiceUom.ISCommon);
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
        public List<TestView> RateServiceFreeSearch(string FreeSearch,long HospitalID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "ServiceFreeSearch";
                var param = new DynamicParameters();
                param.Add("@TestName", FreeSearch);
                param.Add("@HospitalID", HospitalID);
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
        public List<TestView> GetAllServiceRateByHospitalID(long HospitalID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetAllServiceRateByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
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
        public int UpdateOPRateSetupByTestId(RateSetupInfo rateSetupInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateOPRateSetupByTestId";
                var param = new DynamicParameters();
                param.Add("@TestId", rateSetupInfo.TestId);
                param.Add("@OPRate", rateSetupInfo.Rate);
                param.Add("@RefDoctorAmt", rateSetupInfo.RefRate);
                param.Add("@PreDoctorAmt", rateSetupInfo.PrefomingRate);
                param.Add("@HospitalRate", rateSetupInfo.HospitalRate);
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
        public int UpdateIPRateSetupByTestId(RateSetupInfo rateSetupInfo)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateIPRateSetupByTestId";
                var param = new DynamicParameters();
                param.Add("@TestId", rateSetupInfo.TestId);
                param.Add("@IPRate", rateSetupInfo.Rate);
                param.Add("@RefDoctorAmt", rateSetupInfo.RefRate);
                param.Add("@PreDoctorAmt", rateSetupInfo.PrefomingRate);
                param.Add("@HospitalRate", rateSetupInfo.HospitalRate);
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
        public int UpdateIsDoctorOnlyByTestId(int TestId)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateIsDoctorOnlyByTestId";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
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
        public int UpdateRefDoctorByTestId(int TestId)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateRefDoctorByTestId";
                var param = new DynamicParameters();
                param.Add("@TestId", TestId);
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
        public List<TestView> GetAllServiceRateByTestId(long HospitalID,int TestID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetAllServiceRateByTestId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@TestId", TestID);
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
        public List<TestParameter> GetAllTestListByDeparment(long HospitalID,string Department,string TestSearch)
        {
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                string spName = "GetAllTestListByDeparment";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Deparment", Department);
                param.Add("@TestSearch", TestSearch);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestParameter>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestParameter>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        //Clinic TestMapping
        public List<TestView> GetTestMappingByClinicID(long HospitalID,long ClincID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                string spName = "GetTestMappingByClinicID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@clinicID", ClincID);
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
        public int CopyAllTestByClinicID(long HospitalID, long ClincID,int UserseqId)
        {
            int retvalue = 0;
            try
            {
                string spName = "CopyAllTestByClinicID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@clinicID", ClincID);
                param.Add("@CreatedBy", UserseqId);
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
        public int CopyAllTestFromClinic(long HospitalID, long ClincID, long FromClincID, int UserseqId)
        {
            int retvalue = 0;
            try
            {
                string spName = "CopyAllTestFromClinic";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@clinicID", ClincID);
                param.Add("@FromCclinicID", FromClincID);
                param.Add("@CreatedBy", UserseqId);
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
        public List<TestParameter> GetAllTestListByDeparmentType(int ProfileId, long HospitalID)
        {
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                string spName = "GetAllTestListByDeparmentType";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalID);
                param.Add("@ProfileId", ProfileId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<TestParameter>(spName, param, commandType: CommandType.StoredProcedure).AsList<TestParameter>();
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
