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
    public class MainMenuRepo:IMainMenuRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public MainMenuRepo(IDBConnection dBConnection,IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public int GetMaxSeqid()
        {
            int seqid = 0;
            try
            {
                string spName = "GetMainmenuSeqid";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retvalue = db.ExecuteScalar(spName, null, commandType: CommandType.StoredProcedure);
                    if (retvalue != null)
                        seqid = Convert.ToInt32(retvalue);
                }
                
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return seqid;
        }
        public int CreateNewMenu(MainMenuDetail mainMenuDetail)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewMainMenu";
                var param = new DynamicParameters();
                param.Add("@M_Menuname", mainMenuDetail.M_Menuname);
                param.Add("@M_Seq", mainMenuDetail.M_Seq);
                param.Add("@M_Class", mainMenuDetail.M_Class);
                param.Add("@M_Icon", mainMenuDetail.M_Icon);
                param.Add("@M_Href", mainMenuDetail.M_Href);
                param.Add("@M_ModifiedDatetime", mainMenuDetail.M_ModifiedDatetime);
                param.Add("@M_CreatedUser", mainMenuDetail.M_CreatedUser);
                param.Add("@M_ModifiedUser", mainMenuDetail.M_ModifiedUser);
                param.Add("@M_IsActive", mainMenuDetail.M_IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retvalue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch(Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int UpdateMenu(MainMenuDetail mainMenuDetail)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateMainMenu";
                var param = new DynamicParameters();
                param.Add("@M_Menu_id", mainMenuDetail.M_Menu_id);
                param.Add("@M_Menuname", mainMenuDetail.M_Menuname);
                param.Add("@M_Seq", mainMenuDetail.M_Seq);
                param.Add("@M_Class", mainMenuDetail.M_Class);
                param.Add("@M_Icon", mainMenuDetail.M_Icon);
                param.Add("@M_Href", mainMenuDetail.M_Href);
                param.Add("@M_ModifiedDatetime", mainMenuDetail.M_ModifiedDatetime);
                param.Add("@M_CreatedUser", mainMenuDetail.M_CreatedUser);
                param.Add("@M_ModifiedUser", mainMenuDetail.M_ModifiedUser);
                param.Add("@M_IsActive", mainMenuDetail.M_IsActive);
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
        public async Task<IEnumerable<MainMenuDetail>> GetAllMainMenu()
        {
            try
            {
                string spName = "GetAllMainMenus";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<MainMenuDetail>(spName, null,commandType: CommandType.StoredProcedure);
                    return list;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
    }
}
