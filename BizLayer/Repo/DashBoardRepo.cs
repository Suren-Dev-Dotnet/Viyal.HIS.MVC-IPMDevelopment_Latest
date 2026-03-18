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
    public class DashBoardRepo : IDashBoardRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IHISDBconnection _hISDBconnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;

        public DashBoardRepo(IDBConnection dBConnection, IHISDBconnection hISDBconnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _hISDBconnection = hISDBconnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }

        public List<DashBoardInfo> GetTotalRevenueByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetTotalOPRevenueByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetTotalIPRevenueByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetTotalIPRevenueByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }

        public List<DashBoardInfo> GetTotalOPRevenueDetailsByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetTotalOPRevenueDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetTotalIPRevenueDetailsByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetTotalIPRevenueDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetIPTotalOrderByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetIPTotalOrderList";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }

        public List<DashBoardInfo> GetIPTotalOrderBedValueByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetIPTotalOrderBedValueByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetOPIPPatientCountByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetOPIPPatientCountByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetOPPatientsTodayVisitTypeByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetOPPatientsTodayVisitTypeByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetOPPatientsYearVisitTypeByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetOPPatientsYearVisitTypeByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetOPPatientsPDayVisitTypeByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetOPPatientsPDayVisitTypeByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        
        public List<DashBoardInfo> GetIPAdmissionCountBYHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetIPAdmissionCountBYHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }

        public List<DashBoardInfo> GetIPDischargeCountBYHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetIPDischargeCountBYHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }

        public List<DashBoardInfo> GetIPTotalBedCountBYHospitalID(long HospitalID,long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetIPBedCountBYHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<DashBoardInfo> GetIPBedCountBYHospitalID(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetIPTotalBedCountBYHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<DashBoardInfo> GetTotalRecivableAmountByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetTotalRecivableAmountByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetOPRecivableAmountDetailsByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetOPRecivableAmountDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetIPRecivableAmountDetailsByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetIPRecivableAmountDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetCompanyRecivableAmountDetailsByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetCompanyRecivableAmountDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public List<DashBoardInfo> GetIPYearTotalOrderList(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetIPYearTotalOrderList";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetIPYearTotalAdvanceByHospitalId(long HospitalID, long ClinicID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetIPYearTotalAdvance";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetOPPatientsWeekVisitTypeByHospitalId(long HospitalID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetOPPatientsWeekVisitTypeByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }

        public List<DashBoardInfo> GetTotalActiveBedsByHospitalId(long HospitalID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetTotalActiveBedsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }

        public List<DashBoardInfo> GetTotalOccupiedBedsByHospitalID(long HospitalID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetTotalOccupiedBedsByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        //public List<DashBoardInfo> GetPatientFlowDateList(long HospitalID)
        //{
        //    List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
        //    try
        //    {
        //        string SpName = "GetTotalActiveBedsByHospitalId";
        //        var param = new DynamicParameters();
        //        param.Add("@HospitalID", HospitalID);
        //        using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
        //        {
        //            lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }

        //    return lstResult;

        //}

        public List<DashBoardInfo> GetPharmacyRevenueByHospitalId(long HospitalID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetPharmacyRevenueByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetPurchaseValueByHospitalId(long HospitalID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetPurchaseValueByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;

        }
        public List<DashBoardInfo> GetStockValueByHospitalId(long HospitalID)
        {
            List<DashBoardInfo> lstResult = new List<DashBoardInfo>();
            try
            {
                string SpName = "GetStockValueByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Pharmacy")))
                {
                    lstResult = db.Query<DashBoardInfo>(SpName, param, commandType: CommandType.StoredProcedure).AsList<DashBoardInfo>();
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
