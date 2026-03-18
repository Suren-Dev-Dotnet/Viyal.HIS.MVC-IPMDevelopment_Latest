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
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public DepartmentRepo(IDBConnection dBConnection, IErrorlog errorlog,IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public async Task<IEnumerable<DepartmentMaster>> GetAllDepartment()
        {
            try
            {
                string spName = "GetAllDepartments";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<DepartmentMaster>(spName, null,commandType: CommandType.StoredProcedure);

                    return list;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return null;
        }
        public int CreateNewDepartment(DepartmentMaster departmentMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewDepartment";
                var param = new DynamicParameters();
                param.Add("@DepartmentName", departmentMaster.DepartmentName);
                param.Add("@CreatedDatetime", departmentMaster.CreatedDate);
                param.Add("@ModifiedDatetime", departmentMaster.ModifyDate);
                param.Add("@CreatedUser", departmentMaster.CreatedUser);
                param.Add("@ModifiedUser", departmentMaster.ModifiedUser);
                param.Add("@IsActive", departmentMaster.Isactive);
                param.Add("@HospitaID", departmentMaster.HospitalID);
                param.Add("@IsHospital", departmentMaster.IsHospital);
                param.Add("@IsLab", departmentMaster.IsLab);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        retvalue = Convert.ToInt32(retValue);
                    }
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }
        public int UpdateDepartment(DepartmentMaster departmentMaster)
        {
            int retvalue = 0;
            try
            {
                string spName = "UpdateDepartment";
                var param = new DynamicParameters();
                param.Add("@DeptSeqID", departmentMaster.DeptSeqID);
                param.Add("@DepartmentName", departmentMaster.DepartmentName);
                param.Add("@ModifiedDatetime", departmentMaster.ModifyDate);
                param.Add("@ModifiedUser", departmentMaster.ModifiedUser);
                param.Add("@IsActive", departmentMaster.Isactive);
                param.Add("@IsHospital", departmentMaster.IsHospital);
                param.Add("@IsLab", departmentMaster.IsLab);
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
        public List<DepartmentMaster> GetDepartmentByName(string DeptName)
        {
            List<DepartmentMaster> lstResult = new List<DepartmentMaster>();
            try
            {
                string spName = "GetDepartmentByName";
                var param = new DynamicParameters();
                param.Add("@DeptName", DeptName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DepartmentMaster>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<DepartmentMaster>();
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
