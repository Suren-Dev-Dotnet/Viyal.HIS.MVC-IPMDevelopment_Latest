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
    public class CalenderRepo : ICalenderRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;
        public CalenderRepo(IDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<AppointmentHistory> GetAppointHistoryByDoctorID(long DoctorID, long HospitalID)
        {
            List<AppointmentHistory> lstResult = new List<AppointmentHistory>();
            try
            {
                string spName = "AppointmentByDoctors";
                var param = new DynamicParameters();
                param.Add("@DoctorId", DoctorID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<AppointmentHistory>(spName, param,
                        commandType: CommandType.StoredProcedure).AsList<AppointmentHistory>();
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
