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
    public class SubMenuRepo:ISubMenuRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;

        public SubMenuRepo(IDBConnection dBConnection, IErrorlog errorlog,IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<MainMenuDetail> GetMainmenuList()
        {
            List<MainMenuDetail> list = new List<MainMenuDetail>();
            try
            {
                string spName = "GetAllMainMenus";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<MainMenuDetail>(spName, null,commandType: CommandType.StoredProcedure).AsList<MainMenuDetail>();
                }
               
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public int GetMaxSeqid(long Mainmenuid)
        {
            int seqid = 0;
            try
            {
                string spName = "GetSubmenuSeqid";
                var param = new DynamicParameters();
                param.Add("@M_Menu_id", Mainmenuid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retvalue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retvalue != null)
                        seqid = Convert.ToInt32(retvalue);
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return seqid;
        }
        public int CreateNewSubMenu(SubMenuDetail subMenuDetail)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewSubMenu";
                var param = new DynamicParameters();
                param.Add("@S_MenuName", subMenuDetail.S_MenuName);
                param.Add("@S_MainMenu_id", subMenuDetail.S_MainMenu_id);
                param.Add("@S_Access", subMenuDetail.S_Access);
                param.Add("@S_Add", subMenuDetail.S_Add);
                param.Add("@S_Modify", subMenuDetail.S_Modify);
                param.Add("@S_Delete", subMenuDetail.S_Delete);
                param.Add("@S_View", subMenuDetail.S_View);
                param.Add("@S_Seq", subMenuDetail.S_Seq);
                param.Add("@S_Menu_Link", subMenuDetail.S_Menu_Link);
                param.Add("@S_Class", subMenuDetail.S_Class);
                param.Add("@S_ModifiedDatetime", subMenuDetail.S_ModifiedDatetime);
                param.Add("@S_CreatedUser", subMenuDetail.S_CreatedUser);
                param.Add("@S_ModifiedUser", subMenuDetail.S_ModifiedUser);
                param.Add("@S_IsActive", subMenuDetail.S_IsActive);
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
        public int UpdateSubMenu(SubMenuDetail subMenuDetail)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateSubMenu";
                var param = new DynamicParameters();
                param.Add("@S_Menu_id", subMenuDetail.S_Menu_id);
                param.Add("@S_MenuName", subMenuDetail.S_MenuName);
                param.Add("@S_MainMenu_id", subMenuDetail.S_MainMenu_id);
                param.Add("@S_Access", subMenuDetail.S_Access);
                param.Add("@S_Add", subMenuDetail.S_Add);
                param.Add("@S_Modify", subMenuDetail.S_Modify);
                param.Add("@S_Delete", subMenuDetail.S_Delete);
                param.Add("@S_View", subMenuDetail.S_View);
                param.Add("@S_Seq", subMenuDetail.S_Seq);
                param.Add("@S_Menu_Link", subMenuDetail.S_Menu_Link);
                param.Add("@S_Class", subMenuDetail.S_Class);
                param.Add("@S_ModifiedDatetime", subMenuDetail.S_ModifiedDatetime);
                param.Add("@S_CreatedUser", subMenuDetail.S_CreatedUser);
                param.Add("@S_ModifiedUser", subMenuDetail.S_ModifiedUser);
                param.Add("@S_IsActive", subMenuDetail.S_IsActive);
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
        public async Task<IEnumerable<SubMenuDetail>> GetAllSubMenu()
        {
            try
            {
                string spName = "GetAllSubMenu";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<SubMenuDetail>(spName, null,commandType: CommandType.StoredProcedure);
                    return list;
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public int GetPatientScreenSubmenuid()
        {
            int seqid = 0;
            try
            {
                string spName = "GetMyPatientSubmenuid";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retvalue = db.ExecuteScalar(spName, null, commandType: CommandType.StoredProcedure);
                    if (retvalue != null)
                        seqid = Convert.ToInt32(retvalue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return seqid;
        }
    }
}
