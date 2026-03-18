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
    public class PatientDashboardRepo: IPatientDashboardRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;

        public PatientDashboardRepo(IDBConnection dBConnection,IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<PatientDashboard> GetPatientByHospitalId(string HospitalID)
        {
            List<PatientDashboard> list = new List<PatientDashboard>();
            try
            {
                string SpName = "GetPatientByHospitalID";
                DynamicParameters param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return list;
        }

        //public List<PatientDashboard> GetPatientDetailsById(string PatientId)
        //{
        //    List<PatientDashboard> list = new List<PatientDashboard>();
        //    try
        //    {
        //        string SpName = "GetPatientByID";
        //        DynamicParameters param = new DynamicParameters();
        //        param.Add("@PatientId", PatientId);

        //        list = SqlMapper.Query<PatientDashboard>(_dBConnection.Connection(), SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
        //    }
        //    catch(Exception exp)
        //    {
        //        _errorlog.WriteErrorLog(exp.ToString());
        //    }

        //    return list;
        //}

        public List<PatientDashboard> GetPatientDetailsById(string PatientId)
        {
            DataTable dt = new DataTable();
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                //string SpName = "GetPatientByID";
                string SpName = "GetPatientDetailsByID";
                DynamicParameters param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
                throw exp;
            }

            return lst;
        }

        public DataTable GetPatientVitals(string PatientId)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("GetPatientVitals", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlParameter[] param = new SqlParameter[1];
                    param[0] = new SqlParameter("@PatientId", PatientId);

                    cmd.Parameters.AddRange(param);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);

                    sda.Fill(dt);

                    dt.TableName = "PatientVitals";
                }
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return dt;
        }

        public List<PatientDashboard> GetPatientDiagnosis(string PatientId)
        {
            DataTable dt = new DataTable();
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetDiagnosisByPatientId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
                //using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                //{
                //    con.Open();
                //    SqlCommand cmd = new SqlCommand("GetPatientDiagnosisVisit", con);
                //    cmd.CommandType = CommandType.StoredProcedure;

                //    SqlParameter[] param = new SqlParameter[1];
                //    param[0] = new SqlParameter("@PatientId", PatientId);

                //    cmd.Parameters.AddRange(param);
                //    SqlDataAdapter sda = new SqlDataAdapter(cmd);

                //    sda.Fill(dt);

                //    dt.TableName = "PatientDiagnosisVisit";
                //}

            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lst;
        }

        public List<PatientDashboard> GetSymptomLatestVisit(string PatientId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetLatestSymptomVisitByPatientId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lst;
        }

        public List<PatientDashboard> GetInvestigationLatestVisit(string PatientId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetLatestInvestVisitByPatientId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lst;
        }

        public List<PatientDashboard> GetTreatmentLatestVisit(string PatientId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetLatestTreatmentVisitByPatientId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lst;
        }
        
        public List<PatientDashboard> GetCoMorbitiesLatestVisit(string PatientId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetLatestCoMorbitiesVisitByPatientId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lst;
        }
        public List<PatientDashboard> GetMedicationLatestVisit(string PatientId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetLatestMedicationByPatientId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lst;
        }
        public List<PatientDashboard> GetSurgicalHxLatestVisit(string PatientId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetLatestSurgicalHxByPatientId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();

                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lst;
        }
        public List<PatientDashboard> GetGenitalHxLatestVisit(string PatientId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetLatestGenitalHxVisitById";
                DynamicParameters param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();

                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lst;
        }

        public List<PatientDashboard> GetDiagnosisByVisitId(string VisitId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            //DataTable dt = new DataTable();
            try
            {
                string SpName = "GetDiagnosisByVisitId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();

                }

            }
            catch(Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lst;
        }

        public List<PatientDashboard> GetSymptomsByVisitId(string VisitId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetPatientSymptomsByVisitid";
                DynamicParameters param = new DynamicParameters();
                param.Add("@VisitId", VisitId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lst;
        }
        
        public List<PatientDashboard> GetInvestigationByVisitId(string VisitId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetPatientInvestigationByVisitId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@VisitId", VisitId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lst;
        } 
        public List<PatientDashboard> GetTreatmentByVisitId(string VisitId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetPatientTreatmentByVisitId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@VisitId", VisitId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lst;
        }

        public List<PatientDashboard> GetCoMorbitiesByVisitId(string VisitId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetPatientCoMorbitiesByVisitId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@VisitId", VisitId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lst;
        }
        public List<PatientDashboard> GetMedicationByVisitId(string VisitId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetPatientMedicationByVisitId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@VisitId", VisitId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lst;
        }
        public List<PatientDashboard> GetSurgicalHistoryByVisitId(string VisitId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetPatientSurgicalHistoryByVisitId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lst;
        }
        public List<VitalsView> GetVitalsByVisitId(string VisitId)
        {
            List<VitalsView> lst = new List<VitalsView>();
            try
            {
                string SpName = "GetPatientVitalsByVisitId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@VisitId", VisitId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<VitalsView>(SpName, param, commandType: CommandType.StoredProcedure).AsList<VitalsView>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lst;
        }
        public List<PatientDashboard> GetGenitalHxByVisitId(string VisitId)
        {
            List<PatientDashboard> lst = new List<PatientDashboard>();
            try
            {
                string SpName = "GetGenitalHxByVisitId";
                DynamicParameters param = new DynamicParameters();
                param.Add("@VisitId", VisitId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<PatientDashboard>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientDashboard>();
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }

            return lst;
        }
    }
}
