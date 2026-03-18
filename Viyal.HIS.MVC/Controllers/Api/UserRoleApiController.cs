using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BizLayer.Utilities;
using BizLayer.Interface;
using BizLayer.Domain;
using BizLayer.Repo;
using Emr_web.Common;
using System.Text.RegularExpressions;
using Emr_web.Models;
using System.Data;
using System.Data.SqlClient;
using Syncfusion.EJ2.Base;

namespace Emr_web.Controllers.Api
{
    [Produces("application/json")]
    [Route("api/UserRoleApi")]
    public class UserRoleApiController : Controller
    {
        private IDBConnection _IDBConnection;
        private IUserRoleRepo _userRoleRepo;
        private ILoginRepo _loginRepo;
        private IErrorlog _errorlog;
        public UserRoleApiController(IDBConnection iDBConnection, IUserRoleRepo userRoleRepo, ILoginRepo loginRepo, IErrorlog errorlog)
        {
            _IDBConnection = iDBConnection;
            _userRoleRepo = userRoleRepo;
            _loginRepo = loginRepo;
            _errorlog = errorlog;
        }

        [HttpGet("GetHospitals")]
        public HospitalMaster[] GetHospitals()
        {
            List<HospitalMaster> lsthos = new List<HospitalMaster>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lsthos = _userRoleRepo.GetDefaultHospital(Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lsthos.ToArray();
        }
        [HttpGet("GetRoles")]
        public RoleMaster[] GetRoles()
        {
            List<RoleMaster> lstrole = new List<RoleMaster>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstrole = _userRoleRepo.GetDefaultRoles(Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstrole.ToArray();
        }

        [HttpGet("GetRoleswithOTName")]
        public List<RoleMaster> GetRoleswithOTName(string Rolename,long HospitalID)
        {
            List<RoleMaster> lst = new List<RoleMaster>();
            try
            {
                 HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
               // lst = _userRoleRepo.GetRoleswithOTName(Rolename);
                lst = _userRoleRepo.GetRoleswithOTName(Rolename, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lst;
        }


        
        [HttpGet("GetModifyRoleswithOTName")]
        public List<RoleMaster> GetModifyRoleswithOTName(string Rolename, long Roleseqid)
        {
            List<RoleMaster> lst = new List<RoleMaster>();
            try
            {
               long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                // lst = _userRoleRepo.GetRoleswithOTName(Rolename);
                lst = _userRoleRepo.GetModifyRoleswithOTName(Rolename, Roleseqid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lst;
        }




        #region Habib RoleFeatures
        [HttpGet("GetFeaturesByFeatureName")]
        public bool GetFeaturesByFeatureName(string FeatureGroupName, string FeatureName)
        {
            List<FeaturesInfo> lstfeature = new List<FeaturesInfo>();
            bool result = false;
            try
            {
                long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
                result = _userRoleRepo.GetFeaturesByFeatureName(RoleID, FeatureGroupName, FeatureName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        [HttpGet("GetFeaturesByFeatureGroupName")]
        public JsonResult GetFeaturesByFeatureGroupName(string FeatureGroupName)
        {
            List<FeaturesInfo> lstfeature = new List<FeaturesInfo>();
            try
            {
                long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
                lstfeature = _userRoleRepo.GetFeaturesByFeatureGroupName(RoleID, FeatureGroupName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstfeature);
        }
        [HttpPost("GetFeaturesByMenus")]
        public JsonResult GetFeaturesByMenus([FromBody] FeaturesInfo[] featuresInfos)
        {
            List<FeaturesInfo> lstfeature = new List<FeaturesInfo>();
            string Menus = "";
            long RoleID = 0;
            try
            {
                if (featuresInfos.Length > 0)
                {
                    RoleID = Convert.ToInt64(featuresInfos[0].RoleID);
                    Menus = featuresInfos[0].MenuId.ToString();
                    for (int f = 1; f < featuresInfos.Length; f++)
                    {
                        Menus += ", " + featuresInfos[f].MenuId.ToString();
                    }
                }
                lstfeature = _userRoleRepo.GetFeaturesByMenus(Menus, RoleID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstfeature);
        }
        [HttpGet("GetAllFeaturesByRoleID")]
        public JsonResult GetAllFeaturesByRoleID()
        {
            List<FeaturesInfo> lst = new List<FeaturesInfo>();
            try
            {
                long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
                lst = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lst);
        }
        [HttpGet("GetFeatures")]
        public List<FeaturesInfo> GetFeatures()
        {
            List<FeaturesInfo> lstrole = new List<FeaturesInfo>();
            try
            {
                lstrole = _userRoleRepo.GetFeaturesList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstrole;
        }
        #endregion
    }
}