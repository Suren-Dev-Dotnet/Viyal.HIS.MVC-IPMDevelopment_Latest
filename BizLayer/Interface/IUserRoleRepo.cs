using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using BizLayer.Domain;
namespace BizLayer.Interface
{
    public interface IUserRoleRepo
    {
        DataSet GetAllMenu();
        int CreateNewRole(RoleMasterDetail roleMasterDetail);
        bool InsertMenuGroup(MenuGroupDetail menuGroupDetail);
        DataSet GetAllMenuGroup(long Roleid);
        bool UpdateRole(RoleMasterDetail roleMasterDetail);
        int CheckExistMenugroup(MenuGroupDetail menuGroupDetail);
        bool UpdateMenuGroup(MenuGroupDetail menuGroupDetail);
        List<HospitalMaster> GetDefaultHospital(long Hospitalid);
        List<RoleMaster> GetDefaultRoles(long Hospitalid);


        //List<RoleMaster> GetRoleswithOTName(string Rolename, long Roleseqid);//add OTRolename chage
        List<RoleMaster> GetRoleswithOTName(string Rolename, long HospitalID);

        List<RoleMaster> GetModifyRoleswithOTName(string Rolename, long Roleseqid);
        List<RoleMaster> GetRoleConfig(long Roleid);
        #region Habib RoleFeatures
        List<FeaturesInfo> GetFeaturesList();
        bool GetFeaturesByFeatureName(long RoleID, string FeatureGroupName, string FeatureName);
        List<FeaturesInfo> GetFeaturesByFeatureGroupName(long RoleID, string FeatureGroupName);
        List<FeaturesInfo> GetAllFeaturesByRoleID(long RoleID);
        bool InsertRoleFeartureMapping(RoleFeaturesMapping roleFeaturesMapping);
        bool DeleteRoleFeartureMapping(long RoleID);
        DataSet GetAllMenuByHospitalId(long HospitalId);
        List<FeaturesInfo> GetFeaturesByMenus(string MenuList, long RoleId);
        List<Login> GetPrimaryUserDetailsByHospitalId(long HospitalId);
        DataSet GetMenuByPrimaryUserRoleId(long RoleId);
        #endregion
    }
}
