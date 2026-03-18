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
using Microsoft.Extensions.Configuration;

namespace BizLayer.Repo
{
    public class UserRoleRepo : IUserRoleRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public UserRoleRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public DataSet GetAllMenu()
        {
            DataSet ds = new DataSet();
            try
            {
                Common common = new Common(_dBConnection, _configuration, _errorlog);
                string spname = "GetAllMenus";
                ds = common.GetDataset(spname);
                ds.Tables[0].TableName = "AllMenus";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return ds;
        }
        public int CreateNewRole(RoleMasterDetail roleMasterDetail)
        {
            int isResult = 0;
            try
            {
                string spName = "CreateNewRole";
                var param = new DynamicParameters();
                param.Add("@Rolename", roleMasterDetail.Rolename);
                param.Add("@HospitalID", roleMasterDetail.HospitalID);
                param.Add("@ClinicID", roleMasterDetail.ClinicID);
                param.Add("@AllowedDiscount",roleMasterDetail.AllowedDiscount);
                param.Add("@IsDiscountallowed", roleMasterDetail.IsDiscountallowed);
                param.Add("@CreatedByRoleId", roleMasterDetail.CreatedByRoleId);
                param.Add("@IsAdminRole", roleMasterDetail.IsAdminRole);
                param.Add("@AdminRoleId", roleMasterDetail.AdminRoleId);
                param.Add("@MyPatientData", roleMasterDetail.MyPatientData);
                param.Add("@AllPatientData", roleMasterDetail.AllPatientData);
                param.Add("@AllDoctorData", roleMasterDetail.AllDoctorData);
                param.Add("@DocumentUpload", roleMasterDetail.DocumentUpload);
                param.Add("@CreatedDatetime", roleMasterDetail.CreatedDatetime);
                param.Add("@ModifiedDatetime", roleMasterDetail.ModifiedDatetime);
                param.Add("@CreatedUser", roleMasterDetail.CreatedUser);
                param.Add("@ModifiedUser", roleMasterDetail.ModifiedUser);
                param.Add("@IsActive", roleMasterDetail.IsActive);
                if (roleMasterDetail.ClinicID != 0)
                    spName = "InsertRolewithclinic";
                else
                    spName = "InsertRole";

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
        public bool InsertMenuGroup(MenuGroupDetail menuGroupDetail)
        {
            bool isResult = false;
            try
            {
                string spName = "InsertMenuGroup";
                var param = new DynamicParameters();
                param.Add("@G_Roleid", menuGroupDetail.G_Roleid);
                param.Add("@G_MainMenuid", menuGroupDetail.G_MainMenuid);
                param.Add("@G_SubMenuid", menuGroupDetail.G_SubMenuid);
                param.Add("@G_IsMainMenu", menuGroupDetail.G_IsMainMenu);
                param.Add("@G_Access", menuGroupDetail.G_Access);
                param.Add("@G_Add", menuGroupDetail.G_Add);
                param.Add("@G_Edit", menuGroupDetail.G_Edit);
                param.Add("@G_Delete", menuGroupDetail.G_Delete);
                param.Add("@G_View", menuGroupDetail.G_View);
                param.Add("@G_Verify", menuGroupDetail.G_Verify);
                param.Add("@G_ModifiedDatetime", menuGroupDetail.G_ModifiedDatetime);
                param.Add("@G_CreatedUser", menuGroupDetail.G_CreatedUser);
                param.Add("@G_ModifiedUser", menuGroupDetail.G_ModifiedUser);
                param.Add("@G_IsActive", menuGroupDetail.G_IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public DataSet GetAllMenuGroup(long Roleid)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllMenuGroups", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Roleid", SqlDbType.BigInt).Value = Roleid;
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        ds.Tables[0].TableName = "AllMenugroups";
                    }
                }
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllRoleFeatures", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Roleid", SqlDbType.BigInt).Value = Roleid;
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        ds.Tables[1].TableName = "RoleFeatureMapping";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return ds;
        }
        public bool UpdateRole(RoleMasterDetail roleMasterDetail)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateRole";
                var param = new DynamicParameters();
                param.Add("@Roleseqid", roleMasterDetail.Roleseqid);
                //param.Add("@HospitalID", roleMasterDetail.HospitalID);
                //param.Add("@ClinicID", roleMasterDetail.ClinicID);
                param.Add("@AllowedDiscount", roleMasterDetail.AllowedDiscount);
                param.Add("@IsDiscountallowed", roleMasterDetail.IsDiscountallowed);
                param.Add("@CreatedByRoleId", roleMasterDetail.CreatedByRoleId);
                param.Add("@IsAdminRole", roleMasterDetail.IsAdminRole);
                param.Add("@AdminRoleId", roleMasterDetail.AdminRoleId);
                param.Add("@MyPatientData", roleMasterDetail.MyPatientData);
                param.Add("@AllPatientData", roleMasterDetail.AllPatientData);
                param.Add("@AllDoctorData", roleMasterDetail.AllDoctorData);
                param.Add("@DocumentUpload", roleMasterDetail.DocumentUpload);
                param.Add("@ModifiedDatetime", roleMasterDetail.ModifiedDatetime);
                param.Add("@CreatedUser", roleMasterDetail.CreatedUser);
                param.Add("@ModifiedUser", roleMasterDetail.ModifiedUser);
                param.Add("@IsActive", roleMasterDetail.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int CheckExistMenugroup(MenuGroupDetail menuGroupDetail)
        {
            int isResult = 0;
            try
            {
                string spName = "CheckExistMenugroup";
                var param = new DynamicParameters();
                param.Add("@G_Roleid", menuGroupDetail.G_Roleid);
                param.Add("@G_MainMenuid", menuGroupDetail.G_MainMenuid);
                param.Add("@G_SubMenuid", menuGroupDetail.G_SubMenuid);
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
        public bool UpdateMenuGroup(MenuGroupDetail menuGroupDetail)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateMenuGroup";
                var param = new DynamicParameters();
                param.Add("@G_Roleid", menuGroupDetail.G_Roleid);
                param.Add("@G_MainMenuid", menuGroupDetail.G_MainMenuid);
                param.Add("@G_SubMenuid", menuGroupDetail.G_SubMenuid);
                param.Add("@G_IsMainMenu", menuGroupDetail.G_IsMainMenu);
                param.Add("@G_Access", menuGroupDetail.G_Access);
                param.Add("@G_Add", menuGroupDetail.G_Add);
                param.Add("@G_Edit", menuGroupDetail.G_Edit);
                param.Add("@G_Delete", menuGroupDetail.G_Delete);
                param.Add("@G_View", menuGroupDetail.G_View);
                param.Add("@G_Verify", menuGroupDetail.G_Verify);
                param.Add("@G_ModifiedDatetime", menuGroupDetail.G_ModifiedDatetime);
                param.Add("@G_CreatedUser", menuGroupDetail.G_CreatedUser);
                param.Add("@G_ModifiedUser", menuGroupDetail.G_ModifiedUser);
                param.Add("@G_IsActive", menuGroupDetail.G_IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public List<HospitalMaster> GetDefaultHospital(long Hospitalid)
        {
            List<HospitalMaster> list = new List<HospitalMaster>();
            try
            {
                string spName = "GetDefaultHospital";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<HospitalMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<HospitalMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<RoleMaster> GetDefaultRoles(long Hospitalid)
        {
            List<RoleMaster> list = new List<RoleMaster>();
            try
            {
                string spName = "GetDefaultRoles";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<RoleMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<RoleMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        
        public List<RoleMaster> GetRoleswithOTName(string Rolename, long HospitalID)
        {
            List<RoleMaster> list = new List<RoleMaster>();
            try
            {
                string spName = "GetDefaultRoleswithOTName"; 
                var param = new DynamicParameters();
                param.Add("@Rolename", Rolename);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<RoleMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<RoleMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }


     
        public List<RoleMaster> GetModifyRoleswithOTName(string Rolename, long Roleseqid)
        {
            List<RoleMaster> list = new List<RoleMaster>();
            try
            {
                string spName = "GetDefaultModifyRoleswithOTName";
                var param = new DynamicParameters();
                param.Add("@Rolename", Rolename);
                param.Add("@RoleId", Roleseqid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<RoleMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<RoleMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }



        public List<RoleMaster> GetRoleConfig(long Roleid)
        {
            List<RoleMaster> list = new List<RoleMaster>();
            try
            {
                string spName = "GetRoleConfig";
                var param = new DynamicParameters();
                param.Add("@Roleid", Roleid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<RoleMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<RoleMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        #region Habib RoleFeatures
        public List<FeaturesInfo> GetFeaturesList()
        {
            List<FeaturesInfo> list = new List<FeaturesInfo>();
            try
            {
                string spName = "GetFeaturesList";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<FeaturesInfo>(spName, null, commandType: CommandType.StoredProcedure).AsList<FeaturesInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public bool GetFeaturesByFeatureName(long RoleID, string FeatureGroupName, string FeatureName)
        {
            bool isAvailable = false;
            try
            {
                string spName = "GetFeatureDetails";
                var param = new DynamicParameters();
                param.Add("@RoleID", RoleID);
                param.Add("@FeatureGroupName", FeatureGroupName);
                param.Add("@FeatureName", FeatureName);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                        isAvailable = true;
                }
               
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isAvailable;
        }
        public List<FeaturesInfo> GetFeaturesByFeatureGroupName(long RoleID, string FeatureGroupName)
        {
            //bool isAvailable = false;
            List<FeaturesInfo> list = new List<FeaturesInfo>();
            try
            {
                string spName = "GetFeaturesByGroupName";
                var param = new DynamicParameters();
                param.Add("@RoleID", RoleID);
                param.Add("@FeatureGroupName", FeatureGroupName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<FeaturesInfo>(spName, param, commandType: CommandType.StoredProcedure).AsList<FeaturesInfo>();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<FeaturesInfo> GetAllFeaturesByRoleID(long RoleID)
        {
            List<FeaturesInfo> lstResult = new List<FeaturesInfo>();
            try
            {
                string SpName = "GetAllFeaturesByID";
                var param = new DynamicParameters();
                param.Add("@RoleID", RoleID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<FeaturesInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<FeaturesInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public bool InsertRoleFeartureMapping(RoleFeaturesMapping roleFeaturesMapping)
        {
            bool isResult = false;
            try
            {
                string spName = "InsertRoleFeartureMapping";
                var param = new DynamicParameters();
                param.Add("@FeatureId", roleFeaturesMapping.FeatureId);
                param.Add("@RoleId", roleFeaturesMapping.RoleId);
                param.Add("@IsActive", roleFeaturesMapping.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public bool DeleteRoleFeartureMapping(long RoleID)
        {
            bool isResult = false;
            try
            {
                string spName = "DeleteRoleFeartureMapping";
                var param = new DynamicParameters();
                param.Add("@RoleID", RoleID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        isResult = true;
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public DataSet GetAllMenuByHospitalId(long HospitalId)
        {
            //DataSet ds = new DataSet();
            DataSet dsResult = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = "GetAllMenuByHospitalId";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@HospitalId", SqlDbType.BigInt).Value = HospitalId;
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dsResult);
                    dsResult.Tables[0].TableName = "AllMenus";
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dsResult;
        }
        public List<FeaturesInfo> GetFeaturesByMenus(string MenuList, long RoleId)
        {
            List<FeaturesInfo> lstResult = new List<FeaturesInfo>();
            try
            {
                string SpName = "GetFeaturesByMenus";
                var param = new DynamicParameters();
                param.Add("@Roleid", RoleId);
                param.Add("@MenuList", MenuList);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<FeaturesInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<FeaturesInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<Login> GetPrimaryUserDetailsByHospitalId(long HospitalId)
        {
            List<Login> lstResult = new List<Login>();
            try
            {
                string SpName = "GetPrimaryUserDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Login>(SpName, param, commandType: CommandType.StoredProcedure).AsList<Login>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public DataSet GetMenuByPrimaryUserRoleId(long RoleId)
        {
            DataSet dsResult = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = "GetMenuByPrimaryUserRoleId";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.Add("@RoleId", SqlDbType.BigInt).Value = RoleId;
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    da.Fill(dsResult);
                    dsResult.Tables[0].TableName = "AllMenus";
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dsResult;
        }
        #endregion
    }
}
