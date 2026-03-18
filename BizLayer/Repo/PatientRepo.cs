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
using System.Xml.Linq;

namespace BizLayer.Repo
{
    public class PatientRepo : IPatientRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IConfiguration _configuration;
        private readonly IErrorlog _errorlog;

        public string LIS_LABNAME;
        public string LIS_LAB_ADDRESS;
        public string LIS_LAB_ADDRESS1;
        public string LIS_LABPHONE;
        public string LIS_LABPHONE1;
        public string LIS_LABEMAIL;
        public string LIS_CITY;
        public string LIS_PINCODE;
        public string LIS_ISLABIDACTIVE;
        public string LIS_LABLOCATIONCODE;
        public string LIS_LABSLOGAN;
        public string Lis_HOSLOGOIMAGE_Path;
        public string Lis_HOSLOGOIMAGE_Byte;
        public string lis_website;
        public string LIS_CreditBillEmail;
        public string LIS_CreditBillPwd;
        public string LIS_Website;
        public PatientRepo(IDBConnection dBConnection, IConfiguration configuration, IErrorlog errorlog)
        {
            _dBConnection = dBConnection;
            _configuration = configuration;
            _errorlog = errorlog;
        }
        public List<CityMaster> GetCityList()
        {
            List<CityMaster> list = new List<CityMaster>();
            string spName = "getAllCityMaster";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                list = db.Query<CityMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<CityMaster>();
            }
            return list;
        }
        public List<CityMaster> GetCityListBySearch(string Search)
        {
            List<CityMaster> list = new List<CityMaster>();
            string spName = "GetCityBySearch";
            var parm = new DynamicParameters();
            parm.Add("@Search", Search);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                list = db.Query<CityMaster>(spName, parm, commandType: CommandType.StoredProcedure).AsList<CityMaster>();
            }
            return list;
        }
        public List<GenderMaster> GetAllGender()
        {
            List<GenderMaster> list = new List<GenderMaster>();
            string spName = "GetAllGenderMaster";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                list = db.Query<GenderMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<GenderMaster>();
            }
            return list;
        }
        public List<BloodGroupMaster> GetAllBloodGroup()
        {
            List<BloodGroupMaster> list = new List<BloodGroupMaster>();
            string spName = "GetAllBloodGroup";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                list = db.Query<BloodGroupMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<BloodGroupMaster>();
            }
            return list;
        }
        public List<MedicalCouncilMaster> GetAllMedicalCouncil()
        {
            List<MedicalCouncilMaster> list = new List<MedicalCouncilMaster>();
            string spName = "GetMedicalCouncilMaster";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                list = db.Query<MedicalCouncilMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<MedicalCouncilMaster>();
            }
            return list;
        }
        public List<DoctorMaster> GetDoctorByHospitalID(long HospitalId)
        {
            List<DoctorMaster> list = new List<DoctorMaster>();
            string spName = "getAllDoctorByHospitlID";
            var parm = new DynamicParameters();
            parm.Add("@HospitalID", HospitalId);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                list = db.Query<DoctorMaster>(spName, parm, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
            }
            return list;
        }
        public List<DepartmentMaster> GetDepartmentByHospitalID()
        {
            List<DepartmentMaster> list = new List<DepartmentMaster>();
            string spName = "getAllDeptByHospitalId";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                list = db.Query<DepartmentMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<DepartmentMaster>();
            }
            return list;
        }
        public DepartmentMaster GetDepartmentByDoctID(long DocID)
        {
            DepartmentMaster Dept = new DepartmentMaster();
            string spName = "getDepartmentByDcoId";
            var parm = new DynamicParameters();
            parm.Add("@DocSeqId", DocID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                List<DepartmentMaster> list = db.Query<DepartmentMaster>(spName, parm, commandType: CommandType.StoredProcedure).AsList<DepartmentMaster>();
                if (list.Count > 0)
                    Dept = list[0];
            }

            return Dept;
        }
        public List<StateMaster> GetAllState()
        {
            List<StateMaster> list = new List<StateMaster>();
            string spName = "getAllStateByID";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                list = db.Query<StateMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<StateMaster>();
            }
            return list;
        }
        public List<ProMaster> GetAllPro(long HospitalId)
        {
            List<ProMaster> list = new List<ProMaster>();

            try
            {
                string spName = "GetProMasterDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<ProMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<ProMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<CountryMaster> GetAllCountry()
        {
            List<CountryMaster> list = new List<CountryMaster>();
            string spName = "getAllCountryByID";
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                list = db.Query<CountryMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<CountryMaster>();
            }
            return list;
        }
        public string AutoGenreationPatientID(long Hospitalid)
        {
            string PatID = GetPrefix(Hospitalid);
            if (PatID == "" || PatID == null)
                PatID = "ABS-";
            //string spName = "getAutoGenrationID";
            string spName = "GetMaxPatientID";
            var param = new DynamicParameters();
            param.Add("@Hospitalid", Hospitalid);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    PatID += retValue.ToString();
                }
            }
            return PatID;
        }
        public int UpdateMaxPatientID(long Hospitalid)
        {
            int result = 0;
            try
            {
                string spName = "UpdateMaxPatientID";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public List<Patient> IsPatientIDExists(string PatientID, long HospitalID)
        {
            List<Patient> lstResult = new List<Patient>();
            try
            {
                string SpName = "IsPatientIDExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Patient>(SpName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResult;
        }
        public string GetPrefix(long Hospitalid)
        {
            string Prefix = "";
            try
            {
                string spName = "GetPrefix";
                var param = new DynamicParameters();
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null && retValue.ToString() != "")
                        Prefix = retValue.ToString();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Prefix;
        }
        public bool CreateNewPatient(Patient patient)
        {
            bool isResult = false;
            try
            {
                //string spName = "CreateNewPatinet";
                string spName = "CreateNewPatientDetails";
                var param = new DynamicParameters();
                param.Add("@PatientID", patient.PatientID);
                param.Add("@FirstName", patient.FirstName);
                param.Add("@SecondName", patient.SecondName);
                param.Add("@Gender", patient.Gender);
                param.Add("@BirthDate", patient.BirthDate);
                param.Add("@PhoneNumber", patient.PhoneNumber);
                param.Add("@MobileNumber", patient.MobileNumber);
                param.Add("@RelationName", patient.RelationName);
                param.Add("@RelationType", patient.RelationType);
                param.Add("@PatientAddress1", patient.PatientAddress1);
                param.Add("@PatientAddress2", patient.PatientAddress2);
                param.Add("@Email", patient.Email);
                param.Add("@City", patient.City);
                param.Add("@State", patient.State);
                param.Add("@Country", patient.Country);
                param.Add("@CreatedDatetime", patient.CreatedDatetime);
                param.Add("@ModifiedDatetime", patient.ModifiedDatetime);
                param.Add("@Photo", patient.Photo);
                param.Add("@IsActive", patient.IsActive);
                param.Add("@HospitalID", patient.HospitalID);
                param.Add("@CreatedUser", patient.CreatedUser);
                param.Add("@ModifiedUser", patient.ModifiedUser);
                param.Add("@ModifiedUser", patient.ModifiedUser);
                param.Add("@CityCode", patient.CityCode);
                param.Add("@CountryCode", patient.CountryCode);
                param.Add("@RefferdBy", patient.RefferdBy);
                param.Add("@RefferalType", patient.RefferalType);
                param.Add("@MaritalStatus", patient.MaritalStatus);
                param.Add("@Nationality", patient.Nationality);
                param.Add("@Occupation", patient.Occupation);
                param.Add("@IDcardNumber", patient.IDcardNumber);
                param.Add("@IDCardType", patient.IDCardType);
                param.Add("@Area", patient.Area);
                param.Add("@BloodGroup", patient.BloodGroup);
                param.Add("@Salutation", patient.Title);
                param.Add("@ClinicID", patient.ClinicID);
                param.Add("@AadharNo", patient.AadharNo);
                param.Add("@Passport", patient.Passport);
                param.Add("@IsPhotoPresent", patient.IsPhotoPresent);
              //  param.Add("@WhatsAppNo", patient.WhatsAppNo);
                param.Add("@EVitalRxPatientID",patient.EVitalRxPatientID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        patient.PatSeqID = Convert.ToInt64(retValue);
                        isResult = patient.PatSeqID > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int CreateNewVist(PatientRegistrationDetails details)
        {
            int retValue = 0;
            try
            {
                string spName = "CreateNewVist";
                var param = new DynamicParameters();
                param.Add("@PatSeqID", details.PatSeqID);
                param.Add("@VisitID", details.VisitID);
                param.Add("@VisitDatetime", details.VisitDatetime);
                param.Add("@VisitType", details.VisitType);
                param.Add("@AgeYear", details.AgeYear);
                param.Add("@AgeMonth", details.AgeMonth);
                param.Add("@AgeDay", details.AgeDay);
                param.Add("@DoctorID", details.DoctorID);
                param.Add("@DeptID", details.DeptID);
                param.Add("@SpecialityID", details.SpecialityID);
                param.Add("@ClinicID", details.ClinicID);
                param.Add("@Status", details.Status);
                param.Add("@CreatedDatetime", details.CreatedDatetime);
                param.Add("@ModifiedDatetime", details.ModifiedDatetime);
                param.Add("@CreatedUser", details.CreatedUser);
                param.Add("@ModifiedUser", details.ModifiedUser);
                param.Add("@IsActive", details.IsActive);
                param.Add("@HIS_VisitID", details.HIS_VisitID);
                param.Add("@HIS_DocID", details.HIS_DocID);
                param.Add("@HIS_DeptID", details.HIS_DeptID);
                param.Add("@RefferdById", details.RefferdBy);
                param.Add("@HIS_PatType", details.HIS_PatType);
                param.Add("@PatientID", details.PatientID);
                param.Add("@PatientTypeID", details.PatientTypeID);
                param.Add("@PRO", details.PRO);
                param.Add("@GroupId", details.GroupId);
                param.Add("@GroupName", details.GroupName);
                param.Add("@StaffID", details.StaffID);
                param.Add("@StaffDepartment", details.StaffDepartment);
                param.Add("@StaffDepartmentID", details.StaffDepartmentID);
                param.Add("@StaffDesignation", details.StaffDesignation);
                param.Add("@StaffDesignationID", details.StaffDesignationID);
                param.Add("@StaffAutorizedBy", details.StaffAutorizedBy);
                param.Add("@StaffPhone", details.StaffPhone);
               // param.Add("@MobileNumber", details.MobileNumber);//add new for whatsapp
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

        public async Task<IEnumerable<MyPatient>> GetAllPatientPageIndex(long HospitalID, long Doctorid, string StartDatetime)
        {
            try
            {
                string spName = "getAllPatient";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Doctorid", Doctorid);
                param.Add("@StartDatetime", StartDatetime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<MyPatient>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return null;
            }

        }
        public async Task<IEnumerable<MyPatient>> GetAllDoctorWithCheck_In(long HospitalID, long Doctorid, string StartDatetime)
        {
            try
            {
                string spName = "GetAllDoctorWithcheck_In";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Doctorid", Doctorid);
                param.Add("@StartDatetime", StartDatetime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<MyPatient>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return null;
            }
        }
        public  List<MyPatient> GetMyPatientWithCheck_In(long DocSeqID, long Hospitalid, string StartDatetime)
        {
            List<MyPatient> myPatients = new List<MyPatient>();
            try
            {
                string spName = "GetMyPatinetWithCheck_In";
                var param = new DynamicParameters();
                param.Add("@DoctorId", DocSeqID);
                param.Add("@HospitalID", Hospitalid);
                param.Add("@StartDatetime", StartDatetime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    myPatients =  db.Query<MyPatient>(spName, param, commandType: CommandType.StoredProcedure).ToList();
                    return myPatients;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return null;
            }
        }
        public async Task<IEnumerable<MyPatient>> GetMyPatient(long DocSeqID, long Hospitalid, string StartDatetime)
        {
            try
            {
                string spName = "GetMyPatinet";
                var param = new DynamicParameters();
                param.Add("@DoctorId", DocSeqID);
                param.Add("@HospitalID", Hospitalid);
                param.Add("@StartDatetime", StartDatetime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<MyPatient>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public void UpdateStatus(string CurrentDatetime)
        {
            try
            {
                string spName = "UpdateStatus";
                var param = new DynamicParameters();
                param.Add("@CurrentDatetime", CurrentDatetime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        public List<Patient> GetPatientIDList(string Search, long Hospitalid)
        {
            List<Patient> lstPatID = new List<Patient>();
            try            
            {
                    string SpName = "GetPatientIDbySearch";
                    var parm = new DynamicParameters();
                    parm.Add("@Search", Search);
                    parm.Add("@Hospitalid", Hospitalid);
                    //parm.Add("@Doctorid", Doctorid);
                    using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                    {
                        lstPatID = db.Query<Patient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<Patient>();
                    }
                    return lstPatID;
            }
            catch (Exception)
            {
                return lstPatID;
            }
        }
        public List<Patient> GetPatientNameList(string Search, long Hospitalid)
        {
            List<Patient> lstPatID = new List<Patient>();
            try
            {
                string SpName = "GetPatientNamebySearch";
                var parm = new DynamicParameters();
                parm.Add("@Search", Search);
                parm.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatID = db.Query<Patient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
                return lstPatID;
            }
            catch (Exception)
            {
                return lstPatID;
            }
        }
        public bool IsPatientExists(string PatientID, long HospitalID)
        {
            bool isResult = false;
            try
            {
                string spName = "IsPatientExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt16(retValue);
                        isResult = count > 0;
                    }
                }

                return isResult;
            }
            catch (Exception ex)
            {
                return isResult;
                throw;
            }
        }
        public bool IsRegTodayDocPatientExists(string PatientID, int DocId, string CurrentDateTime, long ClinicID)
        {
            bool isResult = false;
            try
            {
                string spName = "IsRegTodayDocPatientExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@DoctorID", DocId);
                param.Add("@StartDatetime", CurrentDateTime);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt16(retValue);
                        isResult = count > 0;
                    }
                }

                return isResult;
            }
            catch (Exception ex)
            {
                return isResult;
                throw;
            }
        }
        public bool IsTodayDocPatientExists(string PatientID, int DocId, string CurrentDateTime)
        {
            bool isResult = false;
            try
            {
                string spName = "IsTodayDocPatientExists";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@DoctorID", DocId);
                param.Add("@StartDatetime", CurrentDateTime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt16(retValue);
                        isResult = count > 0;
                    }
                }

                return isResult;
            }
            catch (Exception ex)
            {
                return isResult;
                throw;
            }
        }

        public DataTable GetPatientByID(string PatientID, long HospitalID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = "GetPatientByID";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@PatientID", PatientID);
                    command.Parameters.AddWithValue("@HospitalID", HospitalID);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public async Task<IEnumerable<MyPatient>> GetEmrAllPatient(int PageIndex, int PageSize, long Hospitalid, long Doctorid)
        {
            try
            {
                string spName = "GetEmrPatientByPageIndex";
                var param = new DynamicParameters();
                param.Add("@PageIndex", PageIndex);
                param.Add("@PageSize", PageSize);
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@Doctorid", Doctorid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<MyPatient>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<IEnumerable<MyPatient>> GetEmrAllPatientbySearch(int PageIndex, int PageSize, string Search, long Hospitalid, long Doctorid)
        {
            try
            {
                string spName = "GetEmrPatientBySearch";
                var param = new DynamicParameters();
                param.Add("@PageIndex", PageIndex);
                param.Add("@PageSize", PageSize);
                param.Add("@SearchTerm", Search);
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@Doctorid", Doctorid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<MyPatient>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
        public int PatientCount()
        {
            int Result = 0;
            try
            {
                string spName = "GetPatientCount";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, null, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = Convert.ToInt32(retValue);
                    }
                }
            }
            catch (Exception)
            {

            }
            return Result;
        }
        public bool CheckSpecialPwd(string splpwd)
        {
            bool validate = false;
            try
            {
                string spName = "CheckSpecialPwd";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, null, commandType: CommandType.StoredProcedure);
                    string Splpassword = retValue.ToString();
                    Splpassword = Encrypt_Decrypt.Decrypt(Splpassword);
                    if (splpwd == Splpassword)
                        validate = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public bool CheckUsername(string username)
        {
            bool validate = false;
            try
            {
                var param = new DynamicParameters();
                username = Encrypt_Decrypt.Encrypt(username);
                param.Add("@username", username);
                string spName = "CheckAdminusername";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public bool CheckUserid(string userid)
        {
            bool validate = false;
            try
            {
                var param = new DynamicParameters();
                userid = Encrypt_Decrypt.Encrypt(userid);
                param.Add("@userid", userid);
                string spName = "CheckAdminuserid";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public bool CheckUseremail(string useremail)
        {
            bool validate = false;
            try
            {
                var param = new DynamicParameters();
                useremail = Encrypt_Decrypt.Encrypt(useremail);
                param.Add("@useremail", useremail);
                string spName = "CheckAdminuseremail";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }

        public bool CheckUserRole(string role, long Hospitalid)
        {
            bool validate = false;
            try
            {
                var param = new DynamicParameters();
                param.Add("@role", role);
                param.Add("@Hospitalid", Hospitalid);
                string spName = "CheckUserrole";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public DataTable GetAllRoleNames()
        {
            DataTable dtResult = new DataTable();
            try
            {
                Common common = new Common(_dBConnection, _configuration, _errorlog);
                string spname = "GetAllRoles";
                dtResult = common.Getdatatabledata(spname);
            }
            catch (Exception)
            {

                throw;
            }
            return dtResult;
        }
        public DataTable GetAllHospitals()
        {
            DataTable dtResult = new DataTable();
            try
            {
                Common common = new Common(_dBConnection, _configuration, _errorlog);
                string spname = "GetAllHospitals";
                dtResult = common.Getdatatabledata(spname);
            }
            catch (Exception)
            {

                throw;
            }
            return dtResult;
        }
        public DataTable GetAllClinic(long Hospitalid)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllClinic", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@HospitalID", SqlDbType.BigInt).Value = Hospitalid;
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        dtResult.Load(dr);
                    }
                }
            }
            catch (Exception)
            {

            }
            return dtResult;
        }
        public DataTable GetAllMainmenus(long roleid)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllMainMenu", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@RoleID", SqlDbType.BigInt).Value = roleid;
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        dtResult.Load(dr);
                    }
                }

            }
            catch (Exception)
            {

                throw;
            }
            return dtResult;
        }
        public DataTable GetAllsubmenus(long Mainmenuid, long Roleid)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllSubmenubymainmenu", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@MainMenuID", SqlDbType.BigInt).Value = Mainmenuid;
                        cmd.Parameters.Add("@RoleID", SqlDbType.BigInt).Value = Roleid;
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        dtResult.Load(dr);
                    }
                }
            }
            catch (Exception)
            {

            }
            return dtResult;
        }
        public bool CheckLoginUsername(string username, long Hospitalid)
        {
            bool validate = false;
            try
            {
                var param = new DynamicParameters();
                param.Add("@Username", username);
                param.Add("@Hospitalid", Hospitalid);
                string spName = "CheckLoginUsername";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public bool CheckLoginUserID(string userid)
        {
            bool validate = false;
            try
            {
                var param = new DynamicParameters();
                param.Add("@Userid", userid);
                string spName = "CheckLoginUserid";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public DataTable GetAllDepartmentNames()
        {
            DataTable dtResult = new DataTable();
            try
            {
                Common common = new Common(_dBConnection, _configuration, _errorlog);
                string spname = "GetAllDepartments";
                dtResult = common.Getdatatabledata(spname);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public DataTable GetAllSpecialityNames()
        {
            DataTable dtResult = new DataTable();
            try
            {
                Common common = new Common(_dBConnection, _configuration, _errorlog);
                string spname = "GetAllSpeciality";
                dtResult = common.Getdatatabledata(spname);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public DataTable GetAllUserTypeNames()
        {
            DataTable dtResult = new DataTable();
            try
            {
                Common common = new Common(_dBConnection, _configuration, _errorlog);
                string spname = "GetAllUserType";
                dtResult = common.Getdatatabledata(spname);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public bool Checkemail(string useremail)
        {
            bool validate = false;
            try
            {
                var param = new DynamicParameters();
                param.Add("@useremail", useremail);
                string spName = "Checkuseremail";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public DataTable GetAllUseridNames(long roleid)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllUserid", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@RoleID", SqlDbType.BigInt).Value = roleid;
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        dtResult.Load(dr);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            return dtResult;
        }
        public bool CheckHospital(string Hosname)
        {
            bool validate = false;
            try
            {
                var param = new DynamicParameters();
                param.Add("@Hosname", Hosname);
                string spName = "CheckExistHospital";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public bool CheckClinic(string Clinicname, long Hosid)
        {
            bool validate = false;
            try
            {
                var param = new DynamicParameters();
                param.Add("@Clinicname", Clinicname);
                param.Add("@Hosid", Hosid);
                string spName = "CheckExistClinic";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public string GetHospitalname(string Userseqid)
        {
            string validate = "";
            try
            {
                var param = new DynamicParameters();
                param.Add("@Userseqid", Userseqid);
                string spName = "GetHospitalName";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = retValue.ToString();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public DataTable GetHISPatientByID(string PatientID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    string SpName = "GetPatientByID";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@PatientID", PatientID);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public List<DoctorMaster> GetAllDoctorNames(long Hospitalid)
        {
            List<DoctorMaster> list = new List<DoctorMaster>();
            try
            {
                string spName = "GetAllDoctors";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DoctorMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        public List<DoctorMaster> GetOTDoctorNames(long Hospitalid, long DoctorSeqID)
        {
            List<DoctorMaster> list = new List<DoctorMaster>();
            try
            {
                string spName = "GetOTDoctorDetails";
                var param = new DynamicParameters();
                param.Add("@HospitalID", Hospitalid);
                param.Add("@DoctorID", DoctorSeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DoctorMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }


        public DataSet GetDoctorandDept(long Doctorid)
        {
            DataSet ds = new DataSet();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetDoctorandDept", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Doctorid", SqlDbType.BigInt).Value = Doctorid;
                        con.Open();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(ds);
                        ds.Tables[0].TableName = "DoctorDepartment";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return ds;
        }
        public bool CheckUseridExist(string userid)
        {
            bool validate = false;
            try
            {
                var param = new DynamicParameters();
                userid = Encrypt_Decrypt.Encrypt(userid);
                param.Add("@userid", userid);
                string spName = "CheckUseridExist";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public List<DoctorMaster> GetHISDoctorname(long HISDocid)
        {
            List<DoctorMaster> list = new List<DoctorMaster>();
            try
            {
                string spName = "GetHISDoctorname";
                var param = new DynamicParameters();
                param.Add("@HISDocid", HISDocid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DoctorMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<DoctorMaster> GetDoctorDetails(long Doctorid)
        {
            List<DoctorMaster> list = new List<DoctorMaster>();
            try
            {
                string spName = "GetDoctorDetails";
                var param = new DynamicParameters();
                param.Add("@Doctorid", Doctorid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DoctorMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<Config> GetConfig()
        {
            List<Config> list = new List<Config>();
            try
            {
                string spName = "GetConfig";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<Config>(spName, null, commandType: CommandType.StoredProcedure).AsList<Config>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public bool UpdateConfigDetails(bool ConnectedHIS, bool ConnectedPharmacy)
        {
            bool result = false;
            try
            {
                string spName = "UpdateConfig";
                var param = new DynamicParameters();
                param.Add("@ConnectedHIS", ConnectedHIS);
                param.Add("@ConnectedPharmacy", ConnectedPharmacy);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param,
                        commandType: CommandType.StoredProcedure);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public string GetSpeciality(string Speciality)
        {
            string validate = "";
            try
            {
                var param = new DynamicParameters();
                param.Add("@Speciality", Speciality);
                string spName = "GetSpeciality";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = retValue.ToString();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public List<string> GetCountryCodelist(string Search)
        {
            List<string> lstPatID = new List<string>();
            try
            {
                string SpName = "GetCountryCodelist";
                var parm = new DynamicParameters();
                parm.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatID = db.Query<string>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<string>();
                }
                return lstPatID;
            }
            catch (Exception)
            {
                return lstPatID;
            }
        }
        public List<string> GetCityCodelist(string Search)
        {
            List<string> lstPatID = new List<string>();
            try
            {
                string SpName = "GetCityCodelist";
                var parm = new DynamicParameters();
                parm.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatID = db.Query<string>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<string>();
                }
                return lstPatID;
            }
            catch (Exception)
            {
                return lstPatID;
            }
        }
        public bool UpdatePatient(Patient patient)
        {
            bool isResult = false;
            try
            {
                //string spName = "UpdatePatient";
                string spName = "UpdatePatientDetails";
                var param = new DynamicParameters();
                param.Add("@PatientID", patient.PatientID);
                param.Add("@FirstName", patient.FirstName);
                param.Add("@SecondName", patient.SecondName);
                param.Add("@Gender", patient.Gender);
                param.Add("@BirthDate", patient.BirthDate);
                param.Add("@PhoneNumber", patient.PhoneNumber);
                param.Add("@MobileNumber", patient.MobileNumber);
                param.Add("@Email", patient.Email);
                param.Add("@RelationName", patient.RelationName);
                param.Add("@RelationType", patient.RelationType);
                param.Add("@PatientAddress1", patient.PatientAddress1);
                param.Add("@PatientAddress2", patient.PatientAddress2);
                param.Add("@City", patient.City);
                param.Add("@State", patient.State);
                param.Add("@Country", patient.Country);
                param.Add("@ModifiedDatetime", patient.ModifiedDatetime);
                param.Add("@ModifiedUser", patient.ModifiedUser);
                param.Add("@CityCode", patient.CityCode);
                param.Add("@CountryCode", patient.CountryCode);
                param.Add("@BloodGroup", patient.BloodGroup);
                param.Add("@RefferdBy", patient.RefferdBy);
                param.Add("@RefferalType", patient.RefferalType);
                param.Add("@MaritalStatus", patient.MaritalStatus);
                param.Add("@Nationality", patient.Nationality);
                param.Add("@Occupation", patient.Occupation);
                param.Add("@IDcardNumber", patient.IDcardNumber);
                param.Add("@IDCardType", patient.IDCardType);
                param.Add("@Area", patient.Area);
                param.Add("@Salutation", patient.Title);
                param.Add("@ClinicID", patient.ClinicID);
                param.Add("@AadharNo", patient.AadharNo);
                param.Add("@Passport", patient.Passport);
                param.Add("@IsPhotoPresent", patient.IsPhotoPresent);
                param.Add("@WhatsAppNo", patient.WhatsAppNo);
                param.Add("@EVitalRxPatientID", patient.EVitalRxPatientID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        patient.PatSeqID = Convert.ToInt64(retValue);
                        isResult = patient.PatSeqID > 0;
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public List<ClinicMaster> GetClinicByHospitalID(long HospitalId)
        {
            List<ClinicMaster> list = new List<ClinicMaster>();
            try
            {
                string spName = "GetClinicByHospitalID";
                var parm = new DynamicParameters();
                parm.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<ClinicMaster>(spName, parm, commandType: CommandType.StoredProcedure).AsList<ClinicMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public string GetVisitid(long PatSeqid, int Doctorid)
        {
            string validate = "";
            try
            {
                string spName = "GetVisitid";
                var param = new DynamicParameters();
                param.Add("@PatSeqID", PatSeqid);
                param.Add("@Doctorid", Doctorid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = retValue.ToString();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public int UpdateVist(PatientRegistrationDetails details)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateVisit";
                var param = new DynamicParameters();
                param.Add("@PatSeqID", details.PatSeqID);
                param.Add("@VisitID", details.VisitID);
                param.Add("@AgeYear", details.AgeYear);
                param.Add("@AgeMonth", details.AgeMonth);
                param.Add("@AgeDay", details.AgeDay);
                param.Add("@DeptID", details.DeptID);
                param.Add("@SpecialityID", details.SpecialityID);
                param.Add("@ClinicID", details.ClinicID);
                param.Add("@ModifiedDatetime", details.ModifiedDatetime);
                param.Add("@ModifiedUser", details.ModifiedUser);
                param.Add("@DoctorID", details.DoctorID);
                param.Add("@HIS_PatType", details.HIS_PatType);
                param.Add("@RefferdById", details.RefferdBy);
                param.Add("@PatientTypeID", details.PatientTypeID);
                param.Add("@PRO", details.PRO);
                param.Add("@GroupId", details.GroupId);
                param.Add("@GroupName", details.GroupName);
                param.Add("@StaffID", details.StaffID);
                param.Add("@StaffDepartment", details.StaffDepartment);
                param.Add("@StaffDesignation", details.StaffDesignation);
                param.Add("@StaffAutorizedBy", details.StaffAutorizedBy);
                param.Add("@StaffPhone", details.StaffPhone);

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
        public int UpdateCompanyDetails(PatientRegistrationDetails details)
        {
            int retValue = 0;
            try
            {
                string spName = "UpdateCompanyDetails";
                var param = new DynamicParameters();
                param.Add("@PatSeqID", details.PatSeqID);
                //param.Add("@VisitID", details.VisitID);
                //param.Add("@ClinicID", details.ClinicID);
                param.Add("@StaffID", details.StaffID);
                param.Add("@StaffDepartment", details.StaffDepartment);
                param.Add("@StaffDesignation", details.StaffDesignation);
                param.Add("@StaffAutorizedBy", details.StaffAutorizedBy);
                param.Add("@StaffPhone", details.StaffPhone);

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
        public List<Patient> GetEmptyPatientIDList(string Search, long Hospitalid)
        {
            List<Patient> lstPatID = new List<Patient>();
            try
            {
                string SpName = "GetEmptyPatientIDList";
                var parm = new DynamicParameters();
                parm.Add("@Search", Search);
                parm.Add("@Hospitalid", Hospitalid);
                //parm.Add("@Doctorid", Doctorid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatID = db.Query<Patient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
                return lstPatID;
            }
            catch (Exception)
            {
                return lstPatID;
            }
        }
        public List<MyPatient> GetAllEmrPatinetByHospoital(long Hospitalid)
        {
            List<MyPatient> lstPatients = new List<MyPatient>();
            try
            {
                string SpName = "GetAllEmrPatinetByHospoital";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<MyPatient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
                return lstPatients;
            }
            catch (Exception)
            {
                return lstPatients;
            }
        }

        public List<MyPatient> GetAllPatinetByHospoital(long Hospitalid)
        {
            List<MyPatient> lstPatients = new List<MyPatient>();
            try
            {
                string SpName = "GetAllPatinetByHospoital";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<MyPatient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
                return lstPatients;
            }
            catch (Exception)
            {
                return lstPatients;
            }
        }
        public List<MyPatient> GetAllEmrLabPatinetByHospoital(long Hospitalid)
        {
            List<MyPatient> lstPatients = new List<MyPatient>();
            try
            {
                string SpName = "GetAllLabPatinetByHospoital";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<MyPatient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
                return lstPatients;
            }
            catch (Exception)
            {
                return lstPatients;
            }
        }
        public List<MyPatient> GetAllEmrPatinetBySearch(long Hospitalid, string SearchTerm, string Fromdate, string Todate)
        {
            List<MyPatient> lstPatients = new List<MyPatient>();
            try
            {
                string SpName = "GetAllEmrPatinetBySearch";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@SearchTerm", SearchTerm);
                parm.Add("@FromDate", Fromdate);
                parm.Add("@ToDate", Todate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<MyPatient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
                return lstPatients;
            }
            catch (Exception)
            {
                return lstPatients;
            }
        }
        public List<MyPatient> GetAllIPPatinetBySearch(long Hospitalid, string SearchTerm)
        {
            List<MyPatient> lstPatients = new List<MyPatient>();
            try
            {
                string SpName = "GetAllIPPatinetBySearch";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@SearchTerm", SearchTerm);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<MyPatient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
                return lstPatients;
            }
            catch (Exception)
            {
                return lstPatients;
            }
        }

        public List<MyPatient> GetAllIPPatinetByHospitalId(long Hospitalid)
        {
            List<MyPatient> lstPatients = new List<MyPatient>();
            try
            {
                string SpName = "GetAllIPPatinetByHospitalId";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<MyPatient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
                return lstPatients;
            }
            catch (Exception)
            {
                return lstPatients;
            }
        }
        public List<MyPatient> GetAllEmrPatinetByDateSearch(long Hospitalid, string Fromdate, string Todate, string Searchterm)
        {
            List<MyPatient> lstPatients = new List<MyPatient>();
            try
            {
                string SpName = "GetAllEmrPatinetByDateSearch";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@Fromdate", Fromdate);
                parm.Add("@Todate", Todate);
                if(Searchterm==null)
                {
                    parm.Add("@SearchTerm", "");
                }
                else
                {
                    parm.Add("@SearchTerm", Searchterm);
                }
                

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<MyPatient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
                return lstPatients;
            }
            catch (Exception)
            {
                return lstPatients;
            }
        }
        public List<MyPatient> GetAllIPPatinetByDateSearch(long Hospitalid, string Fromdate, string Todate)
        {
            List<MyPatient> lstPatients = new List<MyPatient>();
            try
            {
                string SpName = "GetAllIPPatinetByDateSearch";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@Fromdate", Fromdate);
                parm.Add("@Todate", Todate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<MyPatient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
                return lstPatients;
            }
            catch (Exception)
            {
                return lstPatients;
            }
        }
        public decimal GetMalePatientCount(string Fromdate, string Todate, long Hospitalid)
        {
            decimal Male = 0;
            try
            {
                string spName = "GetMalePatientCount";
                var param = new DynamicParameters();
                param.Add("@FromDate", Fromdate);
                param.Add("@ToDate", Todate);
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Male = Convert.ToDecimal(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Male;
        }
        public decimal GetFeMalePatientCount(string Fromdate, string Todate, long Hospitalid)
        {
            decimal Female = 0;
            try
            {
                string spName = "GetFeMalePatientCount";
                var param = new DynamicParameters();
                param.Add("@FromDate", Fromdate);
                param.Add("@ToDate", Todate);
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Female = Convert.ToDecimal(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Female;
        }
        public decimal GetOtherPatientCount(string Fromdate, string Todate, long Hospitalid)
        {
            decimal others = 0;
            try
            {
                string spName = "GetOtherPatientCount";
                var param = new DynamicParameters();
                param.Add("@FromDate", Fromdate);
                param.Add("@ToDate", Todate);
                param.Add("@Hospitalid", Hospitalid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        others = Convert.ToDecimal(retValue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return others;
        }
        public List<string> GetGenderwiseDiagnosis(string Fromdate, string Todate, long Hospitalid)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "GetGenderwiseDiagnosis";
                var param = new DynamicParameters();
                param.Add("@FromDate", Fromdate);
                param.Add("@ToDate", Todate);
                param.Add("@Hospitalid", Hospitalid);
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
        public decimal DiagnosiscountbyGender(string Fromdate, string Todate, long Hospitalid, string Diagnosisname, string Gender)
        {
            decimal others = 0;
            try
            {
                string spName = "DiagnosiscountbyGender";
                var param = new DynamicParameters();
                param.Add("@FromDate", Fromdate);
                param.Add("@ToDate", Todate);
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@Diagnosisname", Diagnosisname);
                param.Add("@Gender", Gender);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        others = Convert.ToDecimal(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return others;
        }
        public List<string> TopFiveDiagnosis(string Fromdate, string Todate, long Hospitalid)
        {
            List<string> lstResult = new List<string>();
            try
            {
                string spName = "TopFiveDiagnosis";
                var param = new DynamicParameters();
                param.Add("@FromDate", Fromdate);
                param.Add("@ToDate", Todate);
                param.Add("@Hospitalid", Hospitalid);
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
        public decimal Diagnosiscount(string Fromdate, string Todate, long Hospitalid, string Diagnosisname)
        {
            decimal others = 0;
            try
            {
                string spName = "Diagnosiscount";
                var param = new DynamicParameters();
                param.Add("@FromDate", Fromdate);
                param.Add("@ToDate", Todate);
                param.Add("@Hospitalid", Hospitalid);
                param.Add("@Diagnosisname", Diagnosisname);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        others = Convert.ToDecimal(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return others;
        }
        public bool CheckIdentifier(string Identifier, long hosid)
        {
            bool validate = false;
            try
            {
                var param = new DynamicParameters();
                param.Add("@Identifier", Identifier);
                param.Add("@Hosid", hosid);
                string spName = "CheckExistIdentifier";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        validate = true;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return validate;
        }
        public List<SpecialityMaster> GetAllSpeciality()
        {
            List<SpecialityMaster> list = new List<SpecialityMaster>();
            try
            {
                string spName = "GetAllSpeciality";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<SpecialityMaster>(spName, null, commandType: CommandType.StoredProcedure).AsList<SpecialityMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public bool UpdatePatientHospital(string HospitalId, string PatientId)
        {
            bool result = false;
            try
            {
                string spName = "UpdatePatientHospital";
                DynamicParameters param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@PatientId", PatientId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        result = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }

        public bool CreateNewMobileUser(MobileUsers mobileUsers)
        {
            bool isResult = false;
            int retValue = 0;
            try
            {
                string spName = "CreateNewMobileUser";
                var param = new DynamicParameters();
                param.Add("@FirstName", mobileUsers.FirstName);
                param.Add("@LastName", mobileUsers.LastName);
                param.Add("@Gender", mobileUsers.Gender);
                param.Add("@MobileNo", mobileUsers.MobileNo);
                param.Add("@Email", mobileUsers.Email);
                param.Add("@UserType", mobileUsers.UserType);
                param.Add("@City", mobileUsers.City);
                param.Add("@ZipCode", mobileUsers.ZipCode);
                param.Add("@CreateDatetime", mobileUsers.CreateDatetime);
                param.Add("@IsActive", mobileUsers.IsActive);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);

                    isResult = retValue > 0;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;

        }

        public string GetUserTypeByID(long UserTypeSeqId)
        {
            string Result = "";
            try
            {
                string spName = "GetUserTypeByID";
                var param = new DynamicParameters();
                param.Add("@UserTypeSeqId", UserTypeSeqId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Result = retValue.ToString();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Result;
        }
        public string GetGenderByID(long GenderId)
        {
            string Result = "";
            try
            {
                string spName = "GetGenderByID";
                var param = new DynamicParameters();
                param.Add("@GenderId", GenderId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Result = retValue.ToString();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Result;
        }
        public string GetCityByID(long CityId)
        {
            string Result = "";
            try
            {
                string spName = "GetCityByID";
                var param = new DynamicParameters();
                param.Add("@CityId", CityId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                        Result = retValue.ToString();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Result;
        }

        public int CreateNewSuggestion(ContactUs model)
        {
            int retvalue = 0;
            try
            {
                string spName = "CreateNewSuggestion";
                var param = new DynamicParameters();
                param.Add("@CustomerName", model.CustomerName);
                param.Add("@CustomerEmail", model.CustomerEmail);
                param.Add("@CustomerMobileNo", model.CustomerMobileNo);
                param.Add("@Description", model.Description);
                param.Add("@IsActive", model.IsActive);
                param.Add("@CreatedDatetime", model.CreatedDatetime);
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
        public string GetDoctorNameByID(long DoctorID)
        {
            string Result = "";
            try
            {
                string spName = "GetDoctorNameByID";
                var param = new DynamicParameters();
                param.Add("@DoctorSeqID", DoctorID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = retValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public long GetDoctorMobileno(long Doctorid)
        {
            long retval = 0;
            try
            {
                string spName = "GetDoctorMobileno";
                var param = new DynamicParameters();
                param.Add("@Doctorid", Doctorid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    retval = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retval;
        }
        public async Task<IEnumerable<MyPatient>> TodayMyPatientlistbypatid(long DocSeqID, long Hospitalid, long MobileNo, string Fromdate, string Todate)
        {
            try
            {
                string spName = "TodayMyPatientlistbypatid";
                var param = new DynamicParameters();
                param.Add("@DoctorId", DocSeqID);
                param.Add("@HospitalID", Hospitalid);
                param.Add("@MobileNo", MobileNo);
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    var list = await db.QueryAsync<MyPatient>(spName, param, commandType: CommandType.StoredProcedure);
                    return list;
                }

            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public string GetHISConnected(long UserSeqID)
        {
            string Result = "";
            try
            {
                string spName = "GetHISConnected";
                var param = new DynamicParameters();
                param.Add("@UserSeqID", UserSeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        Result = retValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public List<MainMenu> GetAllMainmenusByRole(long roleid)
        {
            List<MainMenu> list = new List<MainMenu>();
            try
            {
                string spName = "GetAllMainMenu";
                var param = new DynamicParameters();
                param.Add("@RoleID", roleid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<MainMenu>(spName, param, commandType: CommandType.StoredProcedure).AsList<MainMenu>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<SubMenu> GetAllsubmenuByMainMenu(long roleid, long MainmenuID)
        {
            List<SubMenu> list = new List<SubMenu>();
            try
            {
                string spName = "GetAllSubmenubymainmenu";
                var param = new DynamicParameters();
                param.Add("@RoleID", roleid);
                param.Add("@MainMenuID", MainmenuID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<SubMenu>(spName, param, commandType: CommandType.StoredProcedure).AsList<SubMenu>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<UserRequirement> GetUserRequirement(long HospitalID)
        {
            List<UserRequirement> list = new List<UserRequirement>();
            try
            {
                string spName = "GetUserRequirement";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<UserRequirement>(spName, param, commandType: CommandType.StoredProcedure).AsList<UserRequirement>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public long GetCountyIDByHospitalID(long HospitalID)
        {
            long retval = 0;
            try
            {
                string spName = "GetCountyIDByHospitalID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    retval = Convert.ToInt64(retValue);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retval;
        }
        public List<CountryMaster> GetCountryDetails(long HospitalID, long CountryID)
        {
            List<CountryMaster> list = new List<CountryMaster>();
            try
            {
                string spName = "GetCountryDetails";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@CountryID", CountryID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<CountryMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<CountryMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<IPAdmission> GetAllAdmissionPatientBySearch(long Hospitalid, string SearchTerm, string fromdate, string todate, long ClinicID, bool IsBedCalc)
        {
            List<IPAdmission> lstPatients = new List<IPAdmission>();
            try
            {
                //string SpName = "GetAllAdmissionPatientBySearch";
                string SpName = "GetAllIPAdvancePatientBySearch";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@SearchTerm", SearchTerm);
                parm.Add("@ClinicID", ClinicID);
                parm.Add("@IsBedCalc", IsBedCalc);
                //parm.Add("@fromdate", fromdate);
                //parm.Add("@todate", todate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<IPAdmission>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                    return lstPatients;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatients;
            }
        }
        public List<IPAdmission> GetAllAdmissionPatientByHospital(long Hospitalid, string fromdate, string todate,long ClinicID,bool IsBedCalc)
        {
            List<IPAdmission> lstPatients = new List<IPAdmission>();
            try
            {
                //string SpName = "GetAllAdmissionPatientByHospital";
                string SpName = "GetAllIPAdvancePatientByHospital";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@ClinicID", ClinicID);
                parm.Add("@IsBedCalc", IsBedCalc);
                //parm.Add("@fromdate", fromdate);
                //parm.Add("@todate", todate);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<IPAdmission>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                    return lstPatients;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatients;
            }
        }
        public List<AdvanceInfo> GetAllAdvancePatinetAmt(long Hospitalid, string PatientId, int AdmitID)
        {
            List<AdvanceInfo> lstPatients = new List<AdvanceInfo>();
            try
            {
                string SpName = "GetAllAdvanceByAdmitID";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@PatientId", PatientId);
                parm.Add("@AdmitID", AdmitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<AdvanceInfo>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<AdvanceInfo>();
                    return lstPatients;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatients;
            }
        }
        // public List<IPAdmission> GetAllStatementPatientBySearch(long Hospitalid, string SearchTerm,long ClinicID)
        public List<IPAdmission> GetAllStatementPatientBySearch(long Hospitalid, string SearchTerm, long ClinicID, bool IsBedCalc)
        {
            List<IPAdmission> lstPatients = new List<IPAdmission>();
            try
            {
                string SpName = "GetAllStatementPatientBySearch";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@SearchTerm", SearchTerm);
                parm.Add("@ClinicID", ClinicID);
                parm.Add("@IsBedCalc", IsBedCalc);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<IPAdmission>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                    return lstPatients;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatients;
            }
        }
        //public List<IPAdmission> GetAllStatementPatientByHospital(long Hospitalid,long ClinicID)
        public List<IPAdmission> GetAllStatementPatientByHospital(long Hospitalid, long ClinicID, bool IsBedCalc)
        {
            List<IPAdmission> lstPatients = new List<IPAdmission>();
            try
            {
                //string SpName = "GetAllStatementPatientByHospital";
                string SpName = "GetAllStatementListByHospital";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@ClinicID", ClinicID);
                parm.Add("@IsBedCalc", IsBedCalc);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<IPAdmission>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                    return lstPatients;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatients;
            }
        }
        public List<IPAdmission> GetAllFinalBillPatientBySearch(long Hospitalid, string SearchTerm, long ClinicID)
        {
            List<IPAdmission> lstPatients = new List<IPAdmission>();
            try
            {
                string SpName = "GetAllFinalBillPatientBySearch";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@SearchTerm", SearchTerm);
                parm.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<IPAdmission>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                }
                return lstPatients;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatients;
            }
        }


        public List<IPAdmission> GetInsuranceFinalBillPatientBySearch(long Hospitalid, string SearchTerm, long ClinicID)
        {
            List<IPAdmission> lstPatients = new List<IPAdmission>();
            try
            {
                string SpName = "GetInsuranceFinalBillPatientBySearch";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@SearchTerm", SearchTerm);
                parm.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<IPAdmission>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                }
                return lstPatients;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatients;
            }
        }
        public List<IPAdmission> GetAllFinalBillPatientByHospital(long Hospitalid, long ClinicID)
        {
            List<IPAdmission> lstPatients = new List<IPAdmission>();
            try
            {
                //string SpName = "GetAllFinalBillPatientByHospital";
                string SpName = "GetAllFinalBillListByHospital";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<IPAdmission>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                    return lstPatients;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatients;
            }
        }
        public List<IPAdmission> GetInsuranceFinalBillPatientByHospital(long Hospitalid, long ClinicID)
        {
            List<IPAdmission> lstPatients = new List<IPAdmission>();
            try
            {
                //string SpName = "GetAllFinalBillPatientByHospital";
                string SpName = "GetInsuranceFinalBillListByHospital";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<IPAdmission>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                    return lstPatients;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatients;
            }
        }

        #region Analytics
        public List<GenderCountChart> GetGenderCount(long HospitalId)
        {
            List<GenderCountChart> list = new List<GenderCountChart>();
            try
            {
                string Fromdate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                string Todate = DateTime.Now.ToString("yyyy-MM-dd 23:59:59");
                string spName = "GetGenderCount";
                var param = new DynamicParameters();
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<GenderCountChart>(spName, param,
                    commandType: CommandType.StoredProcedure).AsList<GenderCountChart>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<GenderwiseCollection> GetGenderCollection(long HospitalId)
        {
            List<GenderwiseCollection> list = new List<GenderwiseCollection>();
            try
            {
                string Fromdate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                string Todate = DateTime.Now.ToString("yyyy-MM-dd 23:59:59");
                string spName = "GetGenderCollection";
                var param = new DynamicParameters();
                param.Add("@Fromdate", Fromdate);
                param.Add("@Todate", Todate);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<GenderwiseCollection>(spName, param,
                     commandType: CommandType.StoredProcedure).AsList<GenderwiseCollection>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        #endregion

        #region Habib
        public List<CityMaster> GetCityBySearch(string Search)
        {
            List<CityMaster> lst = new List<CityMaster>();
            try
            {
                string SpName = "GetCityBySearch";
                var parm = new DynamicParameters();
                parm.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<CityMaster>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<CityMaster>();
                }

                return lst;
            }
            catch (Exception)
            {
                return lst;
            }
        }
        public List<StateMaster> GetStateBySearch(string Search)
        {
            List<StateMaster> lst = new List<StateMaster>();
            try
            {
                string SpName = "GetStateBySearch";
                var parm = new DynamicParameters();
                parm.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<StateMaster>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<StateMaster>();
                }
                return lst;
            }
            catch (Exception)
            {
                return lst;
            }
        }
        public List<CountryMaster> GetCountryBySearch(string Search)
        {
            List<CountryMaster> lst = new List<CountryMaster>();
            try
            {
                string SpName = "GetCountryBySearch";
                var parm = new DynamicParameters();
                parm.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lst = db.Query<CountryMaster>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<CountryMaster>();
                }
                return lst;
            }
            catch (Exception)
            {
                return lst;
            }
        }
        public string NumberToWords(decimal total_price)
        {
            string words = "";
            try
            {
                int number = Convert.ToInt32(total_price);
                if (number == 0)
                {
                    return "Zero";
                }
                if (number < 0)
                    return "minus " + NumberToWords(Math.Abs(number));


                if ((number / 1000000) > 0)
                {
                    words += NumberToWords(number / 1000000) + " million ";
                    number %= 1000000;
                }

                if ((number / 1000) > 0)
                {
                    words += NumberToWords(number / 1000) + " Thousand ";
                    number %= 1000;
                }

                if ((number / 100) > 0)
                {
                    words += NumberToWords(number / 100) + " Hundred ";
                    number %= 100;
                }

                if (number > 0)
                {
                    if (words != "")
                        words += "and ";

                    var unitsMap = new[] { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
                    var tensMap = new[] { "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

                    if (number < 20)
                        words += unitsMap[number];
                    else
                    {
                        words += tensMap[number / 10];
                        if ((number % 10) > 0)
                            words += " " + unitsMap[number % 10];
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return words;
        }
        public DataTable GetAllCommonMenu()
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllCommonMenu", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        dtResult.Load(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }
        public List<MainMenu> GetAllCommonMenuList()
        {
            List<MainMenu> list = new List<MainMenu>();
            try
            {
                string spName = "GetAllCommonMenu";
                var param = new DynamicParameters();
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<MainMenu>(spName, null, commandType: CommandType.StoredProcedure).AsList<MainMenu>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public long UpdatePatientEmailId(long PatSeqID, string EmailId)
        {
            long result = 0;
            try
            {
                string SpName = "UpdatePatientEmailId";
                var param = new DynamicParameters();
                param.Add("@PatSeqID", PatSeqID);
                param.Add("@EmailId", EmailId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public long IsReferredByCorporate(int ReferredByID)
        {
            long result = 0;
            try
            {
                string SpName = "IsReferredByCorporate";
                var param = new DynamicParameters();
                param.Add("@ReferredByID", ReferredByID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        #endregion

        #region Habib_HIS_API
        public DataTable GetReprintPatients(string Search, int PageIndex, int PageSize)
        {
            DataTable dtResult = new DataTable();
            try
            {
                string SpName = "";

                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SpName = "GetReprintPatients";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@Search", Search);
                    command.Parameters.AddWithValue("@PageIndex", PageIndex);
                    command.Parameters.AddWithValue("@PageSize", PageSize);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("PatientRepo_GetReprintPatients" + ex.ToString());
            }

            return dtResult;
        }
        public DataTable GetFinalBillDetails(string AdmitId, string BillNo)
        {
            string SpName = "";
            DataTable dtResult = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SpName = "GetFinalBillDetails_Old";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@AdmitId", AdmitId);
                    command.Parameters.AddWithValue("@BillNo", BillNo);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("PatientRepo_GetReprintPatients" + ex.ToString());
            }

            return dtResult;
        }
        public DataTable GetIPBedDetails(string AdmitId)
        {
            string SpName = "";
            DataTable dtBed = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SpName = "GetIPBedDetails";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@AdmitId", AdmitId);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtBed.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("PatientRepo_GetIPBedDetails" + ex.ToString());
            }

            return dtBed;
        }
        public DataSet labheaderclass(string LIS_LocationID)
        {
            DataSet Dslab = new DataSet();
            DataTable Dtlabheder = new DataTable();
            StringBuilder sbquery = new StringBuilder();
            try
            {
                sbquery.Append(" select  qZDO3a5sXXU9v3F@eBf@Bcit5NijzBw5GhxjnvY_g08# as LIS_LABID,");
                sbquery.Append(" l7Dr8wVFecxHHt1MJ5@qtxzYcWuq4hy2bYf@TvbhFsM# as LIS_LABNAME, ");
                sbquery.Append(" XVsa63Y2Kh2KBbcia8nPRHczQe3QldBLz@Id7PFLEOw# as LIS_LAB_ADDRESS, ");
                sbquery.Append(" XVsa63Y2Kh2KBbcia8nPRBcFKMar8kw97dEKROd9dxd4ZIGIEzzkUm65UhBIQ0Pc as LIS_LAB_ADDRESS1, ");
                sbquery.Append(" PCErnAoq3ebBOCp3TxStgZ3a3rapX3ZLGYcPe_xylw8# as LIS_LABPHONE, ");
                sbquery.Append(" IsWciyTdKO2pavrZUE5lzEkzERzE37CwjxThyt2uPK656aDRTPG80qVdN0D8d08t as Phone2, ");
                sbquery.Append(" hS7gg3muuwxGVoE_a2IuL7ysPEDmqModr42_Rsl_oWE# as LIS_LABEMAIL, ");
                sbquery.Append(" iYyKGQegYjDDKe2hTBCClUf@tHlMD5e@HqThA6ZMy5e6xnKsIpMHx5OksZwy4svP as LIS_ISLABIDACTIVE, ");
                sbquery.Append(" IFJGkg4pJ9lNSOqJKAIiycNWvgjcew98mzyzYdoqjUwKqQP98N1JS6fx2IEQkYnB as LIS_LABLOCATIONCODE, ");

                sbquery.Append(" bD1pHAkM9eQx1Hrw43K29DgPneQvEDV4bNAcTdh8q5XM7IcW2cvTMUe2ibZcqozw as Town, ");
                sbquery.Append(" bD1pHAkM9eQx1Hrw43K29CbPLTtwoaQ8nL59Sj3pkpjYUWs01BPNV1vI6zEYsd63 as pincode, ");
                sbquery.Append(" w4JEc9lCT6GvlVV0wUueJ0Vp5IhHlj_7_M35alEcGD8#  as LIS_LABSLOGAN, ");
                sbquery.Append(" VYDaBxQf_0BvDzpB2JquwpeikHJD6YHhrDQAwxpIBFWYycw7VgGxTw_e9cX1Q09W as Lis_HOSLOGOIMAGE_Path, ");
                sbquery.Append(" [qhcg1r7WySdPSs9czT754uF5VR8m207+rVW6SPnd6Y8=] as Lis_Website,");
                sbquery.Append(" VYDaBxQf_0BvDzpB2JquwpeikHJD6YHhrDQAwxpIBFUcTK9SnrJBGzbieXhMIezS as Lis_HOSLOGOIMAGE_Byte from ");
                sbquery.Append(" LIS_LABHEADER where IFJGkg4pJ9lNSOqJKAIiycNWvgjcew98mzyzYdoqjUwKqQP98N1JS6fx2IEQkYnB = '" + LIS_LocationID + "' ");
                //Dtlabheder = objDal.ExecuteReader(sbquery.ToString());
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SqlCommand command = new SqlCommand(sbquery.ToString(), con);
                    command.CommandType = CommandType.Text;
                    SqlDataReader dr = command.ExecuteReader();
                    Dtlabheder.Load(dr);
                }

                for (int i = 0; i < Dtlabheder.Rows.Count; i++)
                {
                    LIS_LABNAME = Dtlabheder.Rows[i]["LIS_LABNAME"].ToString();
                    string LIS_LABNAME1 = Encrypt_Decrypt.Decrypt(LIS_LABNAME);
                    Dtlabheder.Rows[i]["LIS_LABNAME"] = LIS_LABNAME1;

                    LIS_LAB_ADDRESS = Dtlabheder.Rows[i]["LIS_LAB_ADDRESS"].ToString();
                    string LIS_LAB_ADDRESS111 = Encrypt_Decrypt.Decrypt(LIS_LAB_ADDRESS);
                    Dtlabheder.Rows[i]["LIS_LAB_ADDRESS"] = LIS_LAB_ADDRESS111;

                    LIS_LAB_ADDRESS1 = Dtlabheder.Rows[i]["LIS_LAB_ADDRESS1"].ToString();
                    string LIS_LAB_ADDRESS12 = Encrypt_Decrypt.Decrypt(LIS_LAB_ADDRESS1);
                    Dtlabheder.Rows[i]["LIS_LAB_ADDRESS1"] = LIS_LAB_ADDRESS12;

                    LIS_LABPHONE = Dtlabheder.Rows[i]["LIS_LABPHONE"].ToString();
                    string LIS_LABPHONE11 = Encrypt_Decrypt.Decrypt(LIS_LABPHONE);
                    Dtlabheder.Rows[i]["LIS_LABPHONE"] = LIS_LABPHONE11;

                    LIS_LABPHONE1 = Dtlabheder.Rows[i]["Phone2"].ToString();
                    string LIS_LABPHONE12 = Encrypt_Decrypt.Decrypt(LIS_LABPHONE1);
                    Dtlabheder.Rows[i]["Phone2"] = LIS_LABPHONE12;

                    LIS_LABEMAIL = Dtlabheder.Rows[i]["LIS_LABEMAIL"].ToString();
                    string LIS_LABEMAIL1 = Encrypt_Decrypt.Decrypt(LIS_LABEMAIL);
                    Dtlabheder.Rows[i]["LIS_LABEMAIL"] = LIS_LABEMAIL1;

                    LIS_CITY = Dtlabheder.Rows[i]["Town"].ToString();
                    string LIS_CITY1 = Encrypt_Decrypt.Decrypt(LIS_CITY);
                    Dtlabheder.Rows[i]["Town"] = LIS_CITY1;

                    LIS_PINCODE = Dtlabheder.Rows[i]["pincode"].ToString();
                    string LIS_PINCODE1 = Encrypt_Decrypt.Decrypt(LIS_PINCODE);
                    Dtlabheder.Rows[i]["pincode"] = LIS_PINCODE1;

                    lis_website = Dtlabheder.Rows[i]["Lis_Website"].ToString();
                    string LIS_WEBSITE1 = Encrypt_Decrypt.Decrypt(lis_website);
                    Dtlabheder.Rows[i]["Lis_Website"] = LIS_WEBSITE1;

                    Dtlabheder.AcceptChanges();
                }
                Dslab.Tables.Add(Dtlabheder);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            finally { }
            return Dslab;
        }
        public bool Print_Header_YesorNO()
        {
            DataTable dt = new DataTable();
            string SpName = "";
            bool IsPrintHeader = false;
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SpName = "IsPrint_Header";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.CommandType = CommandType.StoredProcedure;
                    object retValue = command.ExecuteScalar();
                    if (retValue != null)
                    {
                        IsPrintHeader = Convert.ToBoolean(retValue);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return IsPrintHeader;
        }
        public string GetSurgery_Date(string AdmitId)
        {
            string surgery_date = "";
            string SpName = "";
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SpName = "GetSurgeryDate";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@AdmitId", AdmitId);
                    command.CommandType = CommandType.StoredProcedure;
                    object retValue = command.ExecuteScalar();
                    if (retValue != null)
                    {
                        surgery_date = retValue.ToString();
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return surgery_date;
        }
        public DataTable GetIPFinalBillOrderDetails(string AdmitId, string BillNo, string PatientId)
        {
            string SpName = "";
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SpName = "GetIPFinalBillOrderDetails";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@AdmitId", AdmitId);
                    command.Parameters.AddWithValue("@BillNo", BillNo);
                    command.Parameters.AddWithValue("@PatientId", PatientId);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return dtResult;
        }
        public DataTable GetIPStamentHeaderByAdmitID(string PatientID, string AdmitId)
        {
            string SpName = "";
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SpName = "GetIPStamentHeaderByAdmintID";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@HIS_IP_ADMISSIONID", AdmitId);
                    command.Parameters.AddWithValue("@HIS_IP_OrderPatID", PatientID);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return dtResult;
        }
        public DataTable GetServiceWiseTestDetails(string ServiceName, string AdmitId)
        {
            string SpName = "";
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SpName = "GetServiceWiseTestDetails";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@HIS_M_ServiceName", ServiceName);
                    command.Parameters.AddWithValue("@HIS_IP_ADMISSIONID", AdmitId);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return dtResult;
        }
        public DataTable GetAdvanceByAdmitID(string AdmitId)
        {
            string SpName = "";
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SpName = "GetAdvanceByAdmitID";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@HIS_IP_PatAdmissionID", AdmitId);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return dtResult;
        }
        public DataTable GetOrderTotalByAdmitID(string AdmitId, string PatientId)
        {
            string SpName = "";
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SpName = "GetOrderTotalByAdmitID";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@AdmitID", AdmitId);
                    command.Parameters.AddWithValue("@PatientID", PatientId);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return dtResult;
        }
        public DataTable GetLastBedByAdmitId(string AdmitId)
        {
            DataTable dtResult = new DataTable();
            string SpName = "";
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("HIS")))
                {
                    con.Open();
                    SpName = "GetLastBedByAdmitId";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@AdmitId", AdmitId);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return dtResult;
        }
        #endregion

        #region Habib Patient Migration
        public List<Patient> GetAllPatients(long HospitalId)
        {
            List<Patient> lstresult = new List<Patient>();
            try
            {
                string SpName = "GetAllPatients_Migration";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<Patient>(SpName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public bool UpdatePatientIdIn_HIS_PatientRegs(long PatSeqId, string PatientId, int AgeYear, int AgeMonth, int AgeDays)
        {
            bool result = false;
            try
            {
                string SpName = "UpdatePatientIdIn_HIS_PatientRegs";
                var param = new DynamicParameters();
                param.Add("@PatientId", PatientId);
                param.Add("@PatSeqId", PatSeqId);
                param.Add("@AgeYear", AgeYear);
                param.Add("@AgeMonth", AgeMonth);
                param.Add("@AgeDays", AgeDays);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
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
        #endregion

        #region ABdullah
        public long GetGenderBySalutaionsByTitle(long HospitalId, string Title)
        {
            long retValue = 0;
            List<SalutaionMaster> list = new List<SalutaionMaster>();
            try
            {
                string spName = "GetSalutaionsDetailsByTitleId";
                var param = new DynamicParameters();
                param.Add("@Title", Title);
                param.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<SalutaionMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<SalutaionMaster>();
                    if (list.Count > 0)
                    {
                        retValue = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<SalutaionMaster> GetGenderBySalutaions(long HospitalId, long TitleId)
        {
            List<SalutaionMaster> lstResult = new List<SalutaionMaster>();

            try
            {
                string spName = "GetGenderBySalutaions";
                var param = new DynamicParameters();
                param.Add("@SeqId", TitleId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SalutaionMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<SalutaionMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public List<SalutaionMaster> GetSalutaionsDetails(long HospitalId)
        {
            List<SalutaionMaster> lstResult = new List<SalutaionMaster>();

            try
            {
                string spName = "GetSalutaionsDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<SalutaionMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<SalutaionMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<MaritalStatusMaster> GetMaritalStatuseDetails(long HospitalId)
        {
            List<MaritalStatusMaster> lstResult = new List<MaritalStatusMaster>();
            try
            {
                string spName = "GetMaritalStatusByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<MaritalStatusMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<MaritalStatusMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DoctorMaster> GetRefferedByDetails(long HospitalId)
        {
            List<DoctorMaster> lstResult = new List<DoctorMaster>();
            try
            {
                string spName = "GetRefferalMaster";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<OccupationMaster> GetOccupationDetails(long HospitalId)
        {
            List<OccupationMaster> lstResult = new List<OccupationMaster>();
            try
            {
                string spName = "GetOccupationDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<OccupationMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<OccupationMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public long GetMaritalStatusByName(string MaritalStatus, long HospitalId)
        {
            long retValue = 0;
            List<MaritalStatusMaster> list = new List<MaritalStatusMaster>();
            try
            {
                string spName = "GetMaritalStatusByName";
                var param = new DynamicParameters();
                param.Add("@MaritalName", MaritalStatus);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<MaritalStatusMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<MaritalStatusMaster>();
                    if (list.Count > 0)
                    {
                        retValue = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        public int CreateMaritalStatus(string MartialStatusName, long HospitalId)
        {
            bool IsActive = false;
            int retValue = 0;
            try
            {
                string spName = "CreateNewMaritalStatus";
                var param = new DynamicParameters();
                param.Add("@MartialStatusName", MartialStatusName);
                param.Add("@HospitalId", HospitalId);
                param.Add("@IsActive", IsActive = true);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object Value = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (Value != null)
                    {
                        retValue = Convert.ToInt16(Value);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public int CreateNewOccupation(string Occupation, long HospitalId)
        {
            bool IsActive = false;
            int retValue = 0;
            try
            {
                string spName = "CreateNewOccupationByHospitalId";
                var param = new DynamicParameters();
                param.Add("@Occupation", Occupation);
                param.Add("@HospitalId", HospitalId);
                param.Add("@IsActive", IsActive = true);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object Value = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (Value != null)
                    {
                        retValue = Convert.ToInt16(Value);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public long GetOccupationDetailsByName(string Occupation, long HospitalId)
        {
            long retValue = 0;
            List<OccupationMaster> list = new List<OccupationMaster>();
            try
            {
                string spName = "GetOccupationByName";
                var param = new DynamicParameters();
                param.Add("@Occupation", Occupation);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OccupationMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<OccupationMaster>();
                    if (list.Count > 0)
                    {
                        retValue = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;

        }
        public int CreatetitleMaster(string title, long HospitalId)
        {
            int retValue = 0;
            try
            {
                string spName = "CreateNewSalutaions";
                var param = new DynamicParameters();
                param.Add("@Title", title);
                param.Add("@HospitalId", HospitalId);
                param.Add("@IsActive", true);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object Value = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (Value != null)
                    {
                        retValue = Convert.ToInt16(Value);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<Patient> GetPatientMobileNoBySearch(long HospitalId, string Search)
        {

            List<Patient> lstResult = new List<Patient>();

            try
            {
                string spName = "GetMobileNoBySearch";
                var param = new DynamicParameters();
                //param.Add("@Search", Search);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Patient>(spName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }

        public List<Patient> GetPatientDeatilsByMobileNo(long HospitalId, string MobileNo)
        {

            List<Patient> lstResult = new List<Patient>();

            try
            {
                string spName = "GetPatientDeatilsByMobileNo";
                var param = new DynamicParameters();
                param.Add("@MobileNo", MobileNo);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<Patient>(spName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public bool IsTodayDocPatientExistsForLab(string PatientID, int DocId, string CurrentDateTime)
        {
            bool isResult = false;
            try
            {
                string spName = "IsTodayDocPatientExistsForLab";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@DoctorID", DocId);
                param.Add("@StartDatetime", CurrentDateTime);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        int count = Convert.ToInt16(retValue);
                        isResult = count > 0;
                    }
                }

                return isResult;
            }
            catch (Exception ex)
            {
                return isResult;
                throw;
            }
        }
        public int CreateOrUpdateRegistrationClinicPin(OrderScreenPin orderScreenPin)
        {
            int result = 0;
            try
            {
                string SpName = "CreateOrUpdateRegistrationClinicPin";
                var param = new DynamicParameters();
                param.Add("@ClinicId", orderScreenPin.ClinicId);
                param.Add("@UserId", orderScreenPin.UserId);
                param.Add("@CreatedDatetime", orderScreenPin.CreatedDatetime);
                param.Add("@ModifiedDatetime", orderScreenPin.ModifiedDatetime);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public int CityRegistrationPin(OrderScreenPin orderScreenPin)
        {
            int result = 0;
            try
            {
                string SpName = "CityRegistrationPin";
                var param = new DynamicParameters();
                param.Add("@CityId", orderScreenPin.CityId);
                param.Add("@OrderScreen", orderScreenPin.OrderScreen);
                param.Add("@UserId", orderScreenPin.UserId);
                param.Add("@CreatedDatetime", orderScreenPin.CreatedDatetime);
                param.Add("@ModifiedDatetime", orderScreenPin.ModifiedDatetime);
                param.Add("@Type", orderScreenPin.Type);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public List<OrderScreenPin> GetPinnedRegistrationClinic(long UserId)
        {
            List<OrderScreenPin> result = new List<OrderScreenPin>();
            try
            {
                string SpName = "GetOrderPinnedRegistrationClinic";
                var param = new DynamicParameters();
                param.Add("@UserId", UserId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Query<OrderScreenPin>(SpName, param, commandType: CommandType.StoredProcedure).AsList<OrderScreenPin>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        #endregion

        #region ABdullah

        public int CreateRefferedTypeMaster(string RefferedBy, long HospitalId)
        {
            bool IsActive = false;
            int retValue = 0;
            try
            {
                string spName = "CreateRefferedTypeByHospitalId";
                var param = new DynamicParameters();
                param.Add("@RefferedType", RefferedBy);
                param.Add("@HospitalId", HospitalId);
                param.Add("@IsActive", IsActive = true);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        retValue = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public int CreateNewNationality(string Nationality, long HospitalId)
        {
            bool IsActive = false;
            int retValue = 0;
            try
            {
                string spName = "CreateNewNationalityByHospitalId";
                var param = new DynamicParameters();
                param.Add("@NationalityName", Nationality);
                param.Add("@HospitalId", HospitalId);
                param.Add("@IsActive", IsActive = true);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        retValue = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public int CreateNewProMaster(ProMaster proMaster)
        {
            int retValue = 0;
            try
            {
                string spName = "CreateNewProMaster";
                var param = new DynamicParameters();
                param.Add("@ProName", proMaster.ProName);
                param.Add("@ProId", proMaster.ProId);
                param.Add("@MobileNo", proMaster.MobileNo);
                param.Add("@HospitalId", proMaster.HospitalId);
                param.Add("@IsActive", proMaster.IsActive);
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
        public int CreateIdCardMaster(string IdCardType, long HospitalId)
        {
            bool IsActive = false;
            int retValue = 0;
            try
            {
                string spName = "CreateNewIdCardTypeByHospitalId";
                var param = new DynamicParameters();
                param.Add("@IdCardType", IdCardType);
                param.Add("@HospitalId", HospitalId);
                param.Add("@IsActive", IsActive = true);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object result = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (result != null)
                    {
                        retValue = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<RefferalTypeMaster> GetRefferedTypeDetails(long HospitalId)
        {
            List<RefferalTypeMaster> lstResult = new List<RefferalTypeMaster>();
            try
            {
                string spName = "GetRefferelTypeDetailsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<RefferalTypeMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<RefferalTypeMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<NationalityMaster> GetNationalItyDetails(long HospitalId)
        {
            List<NationalityMaster> lstResult = new List<NationalityMaster>();
            try
            {
                string spName = "GetNationalityByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<NationalityMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<NationalityMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IdCardTypeMaster> GetIdCardTypeDetails(long HospitalId)
        {
            List<IdCardTypeMaster> lstResult = new List<IdCardTypeMaster>();
            try
            {
                string spName = "GetIdCardTypeByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<IdCardTypeMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<IdCardTypeMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<DoctorMaster> GetDoctorTypeByDoctorId(long Doctorid)
        {
            List<DoctorMaster> list = new List<DoctorMaster>();
            try
            {
                string spName = "GetDoctorTypeByDoctorId";
                var param = new DynamicParameters();
                param.Add("@DoctorId", Doctorid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<DoctorMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public long GetNationalItyByName(string Nationality, long HospitalId)
        {
            long retValue = 0;
            List<NationalityMaster> list = new List<NationalityMaster>();
            try
            {
                string spName = "GetNationalityByName";
                var param = new DynamicParameters();
                param.Add("@Nationality", Nationality);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<NationalityMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<NationalityMaster>();
                    if (list.Count > 0)
                    {
                        retValue = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;

        }
        public long GetIdCardTypeDetailsByName(string Occupation, long HospitalId)
        {
            long retValue = 0;
            List<OccupationMaster> list = new List<OccupationMaster>();
            try
            {
                string spName = "GetOccupationByName";
                var param = new DynamicParameters();
                param.Add("@Occupation", Occupation);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OccupationMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<OccupationMaster>();
                    if (list.Count > 0)
                    {
                        retValue = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;

        }
        public long GetIdCardDeatils(string IdCardType, long HospitalId)
        {
            long retValue = 0;
            List<OccupationMaster> list = new List<OccupationMaster>();
            try
            {
                string spName = "GetIdCardTypeByName";
                var param = new DynamicParameters();
                param.Add("@IdCardType", IdCardType);
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OccupationMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<OccupationMaster>();
                    if (list.Count > 0)
                    {
                        retValue = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<ReleationTypeMaster> GetReleationTypeByHospitalId(long HospitalId)
        {
            List<ReleationTypeMaster> lstResult = new List<ReleationTypeMaster>();
            try
            {
                string spName = "GetReleationTypeByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ReleationTypeMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<ReleationTypeMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        public DataTable GetPatientIPAdmissionByID(string PatientID)
        {
            DataTable dtResult = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    con.Open();
                    string SpName = "GetPatientIPAdmissionByID";
                    SqlCommand command = new SqlCommand(SpName, con);
                    command.Parameters.AddWithValue("@PatientID", PatientID);
                    command.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = command.ExecuteReader();
                    dtResult.Load(dr);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }



        //OT Booking for patient details
        public List<OTBookingDetails> GetOTSBookingDetailsByPatientID(string PatientID, int PatientType)

        {
            DataTable dtResults = new DataTable();
            List<IPAdmission> lstResult = new List<IPAdmission>();
            List<OTBookingDetails> lstResults = new List<OTBookingDetails>();


            IPAdmissionPatient patientView = new IPAdmissionPatient();
            long Result = 0;
            try
            {
                string spName = "GetOTBookingPatientAdmissionByID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@PatientType", PatientType);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResults = db.Query<OTBookingDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<OTBookingDetails>();

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResults;
        }





        
        public List<OTBookingDetails> GetOTcalendarviewsearch(long HospitalID, string Search)

        {
            DataTable dtResults = new DataTable();
            List<IPAdmission> lstResult = new List<IPAdmission>();
            List<OTBookingDetails> lstResults = new List<OTBookingDetails>();


            IPAdmissionPatient patientView = new IPAdmissionPatient();
            long Result = 0;
            try
            {
                string spName = "GetOTCalendarviewsearch";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@Search", Search);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResults = db.Query<OTBookingDetails>(spName, param, commandType: CommandType.StoredProcedure).AsList<OTBookingDetails>();

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstResults;
        }







        public List<ProMaster> CheckProExistsByHospitalId(long MobileNo, long HospitalId)
        {
            List<ProMaster> lstResult = new List<ProMaster>();
            try
            {
                string spName = "CheckProExistsByHospitalId";
                var param = new DynamicParameters();
                param.Add("@HospitalId", HospitalId);
                param.Add("@MobileNo", MobileNo);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<ProMaster>(spName, param, commandType: CommandType.StoredProcedure).AsList<ProMaster>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion

        #region Patient Duplicate Entry Correction - Habib
        public List<Patient> GetLastRegisteredPatient(long HospitalID, long ClinicID)
        {
            List<Patient> result = new List<Patient>();
            try
            {
                string SpName = "GetLastRegisteredPatient";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    result = db.Query<Patient>(SpName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        #endregion

        public long UpdateCompanyInVisitByPatientID(PatientRegistrationDetails details)
        {
            long result = 0;
            try
            {
                string SpName = "UpdateCompanyInVisitByPatientID";
                var param = new DynamicParameters();
                param.Add("@PatientID", details.PatientID);
                param.Add("@GroupId", details.GroupId);
                param.Add("@GroupName", details.GroupName);
                param.Add("@StaffID", details.StaffID);
                param.Add("@StaffDepartment", details.StaffDepartment);
                param.Add("@StaffDesignation", details.StaffDesignation);
                param.Add("@StaffAutorizedBy", details.StaffAutorizedBy);
                param.Add("@StaffPhone", details.StaffPhone);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retvalue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retvalue != null)
                        result = Convert.ToInt64(retvalue);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public long UpdateCompanyBillByVisitDate(string VisitID, long GroupId, long Hospitalid)
        {
            long retValue = 0;
            try
            {

                string spName = "UpdateCompanyBillByVisitDate";
                var param = new DynamicParameters();
                param.Add("@VisitId", VisitID);
                param.Add("@GroupId", GroupId);
                param.Add("@HospitalId", Hospitalid);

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

        public DataTable GetPrescriptionHospitalName()
        {
            DataTable dtResult = new DataTable();

            try
            {
                string spName = "GetPrescriptionPrintDetails";
                using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    using (SqlCommand cmd = new SqlCommand(spName, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        con.Open();
                        SqlDataReader dr = cmd.ExecuteReader();
                        dtResult.Load(dr);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return dtResult;
        }

        public long GetCompanyBillValueByCompanyId(long CompanyId, long HospitalID)
        {
            long retValue = 0;
            try
            {
                string spName = "GetCompanyClaimBillByCompanyId";
                var param = new DynamicParameters();
                param.Add("@CompanyId", CompanyId);
                param.Add("@HospitalId", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object Value = db.ExecuteScalar<object>(spName, param, commandType: CommandType.StoredProcedure);
                    retValue = Convert.ToInt64(Value);


                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public long CreateCompanyDepartmentMaster(long HospitalId, CompanyDepartmentMaster CompanyDepartment)
        {
            int retValue = 0;
            try
            {
                string spName = "CreateNewCompanyDepartment";
                var param = new DynamicParameters();
                param.Add("@DeptName", CompanyDepartment.DeptName);
                param.Add("@CompanyId", CompanyDepartment.CompanyID);
                param.Add("@CreatedBy", CompanyDepartment.CreatedBy);
                param.Add("@CreatedDatetime", CompanyDepartment.CreatedDatetime);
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

        //public List<IPAdmission> GetInsuranceFinalBillPatientByHospital(long FinalBill, long AdmitId, long HospitalID)
        //{
        //    try
        //    {
        //        string spName = "CreateNewCompanyDepartment";
        //        var param = new DynamicParameters();
        //        param.Add("@DeptName", CompanyDepartment.DeptName);
        //        param.Add("@CompanyId", CompanyDepartment.CompanyID);
        //        param.Add("@CreatedBy", CompanyDepartment.CreatedBy);
        //        param.Add("@CreatedDatetime", CompanyDepartment.CreatedDatetime);
        //        param.Add("@HospitalId", HospitalId);
        //        using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
        //        {
        //            retValue = db.Execute(spName, param, commandType: CommandType.StoredProcedure);

        //        }
        //    }
        //    catch(Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //}
        public List<Patient> GetPatientByCompanyId(string Search, long GroupId, long HospitalId)
        {
            List<Patient> lstresult = new List<Patient>();
            try
            {
                string SpName = "GetPatientByCompanyId";
                var param = new DynamicParameters();
                param.Add("@Search", Search);
                param.Add("@GroupId", GroupId);
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<Patient>(SpName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }

        public List<Patient> GetAllPatientsDetails(string Search, long HospitalId)
        {
            List<Patient> lstresult = new List<Patient>();
            try
            {
                string SpName = "GetAllPatientsDetails";
                var param = new DynamicParameters();
                param.Add("@Search", Search);               
                param.Add("@HospitalId", HospitalId);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<Patient>(SpName, param, commandType: CommandType.StoredProcedure).AsList<Patient>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }

        public bool UpdateNewPatient(Patient patient)
        {
            int isResult = 0;
            bool Res = true;
            try
            {
                //string spName = "CreateNewPatinet";
                string spName = "UpdateNewPatientDetails";
                var param = new DynamicParameters();
                param.Add("@PatientPhoto", patient.PatientPhoto);
                param.Add("@PatSeqID", patient.PatSeqID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    isResult = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                    Res = true;

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Res;
        }
        public bool UpdateCheckedOutStatus(int AdmitID, long HospitalID)
        {
            bool result = false;
            try
            {
                string SpName = "UpdateCheckedOutStatus";
                var param = new DynamicParameters();
                param.Add("@AdmitID", AdmitID);
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue > 0)
                        result = true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public List<PatientRegistrationDetails> GetAllVisitByPatientID(string PatientID, long HospitalID)
        {
            List<PatientRegistrationDetails> lstResult = new List<PatientRegistrationDetails>();
            try
            {
                string SpName = "GetAllVisitByPatientID";
                var param = new DynamicParameters();
                param.Add("@PatientID", PatientID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<PatientRegistrationDetails>(SpName, param, commandType: CommandType.StoredProcedure).AsList<PatientRegistrationDetails>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<IPAdmission> GetAllPreInsuranceFinalBillPatientByHospital(long Hospitalid, long ClinicID)
        {
            List<IPAdmission> lstPatients = new List<IPAdmission>();
            try
            {
                //string SpName = "GetAllFinalBillPatientByHospital";
                string SpName = "GetAllPreInsuranceFinalBillListByHospital";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<IPAdmission>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                    return lstPatients;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatients;
            }
        }
        public List<IPAdmission> GetAllPreInsuranceFinalBillPatientBySearch(long Hospitalid, string SearchTerm, long ClinicID)
        {
            List<IPAdmission> lstPatients = new List<IPAdmission>();
            try
            {
                string SpName = "GetAllPreInsuranceFinalBillPatientBySearch";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@SearchTerm", SearchTerm);
                parm.Add("@ClinicID", ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<IPAdmission>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<IPAdmission>();
                }
                return lstPatients;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return lstPatients;
            }
        }
        public long CreateNewGroupPatientDraft(GroupRegDraft groupRegDraft)
        {
            long result = 0;
            try
            {
                string SpName = "CreateNewGroupPatientDraft";
                var param = new DynamicParameters();
                param.Add("@CompanyID", groupRegDraft.CompanyID);
                param.Add("@PatSeqID", groupRegDraft.PatSeqID);
                param.Add("@PatientID", groupRegDraft.PatientID);
                param.Add("@Title", groupRegDraft.Title);
                param.Add("@PatientName", groupRegDraft.PatientName);
                param.Add("@Gender", groupRegDraft.Gender);
                param.Add("@AgeYear", groupRegDraft.AgeYear);
                param.Add("@MobileNumber", groupRegDraft.MobileNumber);
                param.Add("@StaffID", groupRegDraft.StaffID);
                param.Add("@StaffDepartment", groupRegDraft.StaffDepartment);
                param.Add("@PatientType", groupRegDraft.PatientType);
                param.Add("@CreatedUser", groupRegDraft.CreatedUser);
                param.Add("@CreatedDatetime", groupRegDraft.CreatedDatetime);
                param.Add("@ClinicID", groupRegDraft.ClinicID);
                param.Add("@HospitalID", groupRegDraft.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }

        public long CreateNewSelfPatientDraft(GroupRegDraft groupRegDraft)
        {
            long result = 0;
            try
            {
                string spName = "CreateNewSelfPatientDraft";
                var param = new DynamicParameters();
                param.Add("@CompanyID", groupRegDraft.CompanyID);
                param.Add("@PatSeqID", groupRegDraft.PatSeqID);
                param.Add("@PatientID", groupRegDraft.PatientID);
                param.Add("@Title", groupRegDraft.Title);
                param.Add("@PatientName", groupRegDraft.PatientName);
                param.Add("@Gender", groupRegDraft.Gender);
                param.Add("@AgeYear", groupRegDraft.AgeYear);
                param.Add("@MobileNumber", groupRegDraft.MobileNumber);
                param.Add("@StaffID", groupRegDraft.StaffID);
                param.Add("@StaffDepartment", groupRegDraft.StaffDepartment);
                param.Add("@PatientType", groupRegDraft.PatientType);
                param.Add("@CreatedUser", groupRegDraft.CreatedUser);
                param.Add("@CreatedDatetime", groupRegDraft.CreatedDatetime);
                param.Add("@ClinicID", groupRegDraft.ClinicID);
                param.Add("@HospitalID", groupRegDraft.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(spName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }


        public bool UpdateGroupPatientDraft(GroupRegDraft groupRegDraft)
        {
            bool result = false;
            try
            {
                string SpName = "UpdateGroupPatientDraft";
                var param = new DynamicParameters();
                param.Add("@SeqID", groupRegDraft.SeqID);
                param.Add("@ModifiedUser", groupRegDraft.ModifiedUser);
                param.Add("@ModifiedDatetime", groupRegDraft.ModifiedDatetime);
                param.Add("@ClinicID", groupRegDraft.ClinicID);
                param.Add("@HospitalID", groupRegDraft.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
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

        public bool UpdateSelfPatientDraft(GroupRegDraft groupRegDraft)
        {
            bool result = false;
            try
            {
                string SpName = "UpdateSelfPatientDraft";
                var param = new DynamicParameters();
                param.Add("@SeqID", groupRegDraft.SeqID);
                param.Add("@ModifiedUser", groupRegDraft.ModifiedUser);
                param.Add("@ModifiedDatetime", groupRegDraft.ModifiedDatetime);
                param.Add("@ClinicID", groupRegDraft.ClinicID);
                param.Add("@HospitalID", groupRegDraft.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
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


        public List<GroupRegDraft> GetDraftPatientByCompany(long GroupId, int UserId, long ClinicID, long HospitalID)
        {
            List<GroupRegDraft> lstresult = new List<GroupRegDraft>();
            try
            {
                string SpName = "GetDraftPatientByCompany";
                var param = new DynamicParameters();
                param.Add("@GroupId", GroupId);
                param.Add("@UserId", UserId);
                param.Add("@ClinicID", ClinicID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstresult = db.Query<GroupRegDraft>(SpName, param, commandType: CommandType.StoredProcedure).AsList<GroupRegDraft>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return lstresult;
        }
        public bool DeleteGroupDraftPatientByUser(int UserID, long GroupId, string ModifiedDatetime, long ClinicID, long HospitalID)
        {
            bool result = false;
            try
            {
                string SpName = "DeleteGroupDraftPatientByUser";
                var param = new DynamicParameters();
                param.Add("@UserID", UserID);
                param.Add("@GroupId", GroupId);
                param.Add("@ModifiedDatetime", ModifiedDatetime);
                param.Add("@ClinicID", ClinicID);
                param.Add("@HospitalID", HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    int retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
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
        public long CreateNewStaffDepartment(StaffDepartmentMaster staffDepartment)
        {
            long result = 0;
            try
            {
                string SpName = "CreateNewStaffDepartment";
                var param = new DynamicParameters();
                param.Add("@DepartmentName", staffDepartment.DepartmentName);
                param.Add("@CompanyID", staffDepartment.CompanyID);
                param.Add("@CreatedUser", staffDepartment.CreatedUser);
                param.Add("@CreatedDatetime", staffDepartment.CreatedDatetime);
                param.Add("@ClinicID", staffDepartment.ClinicID);
                param.Add("@HospitalID", staffDepartment.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public long CreateNewStaffDesignation(StaffDesignationMaster staffDesignation)
        {
            long result = 0;
            try
            {
                string SpName = "CreateNewStaffDesignation";
                var param = new DynamicParameters();
                param.Add("@DesignationName", staffDesignation.DesignationName);
                param.Add("@CompanyID", staffDesignation.CompanyID);
                param.Add("@CreatedUser", staffDesignation.CreatedUser);
                param.Add("@CreatedDatetime", staffDesignation.CreatedDatetime);
                param.Add("@ClinicID", staffDesignation.ClinicID);
                param.Add("@HospitalID", staffDesignation.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.Execute(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
        public bool IsStaffDepartmentExists(StaffDepartmentMaster staffDepartment, out long DepartmentID)
        {
            bool result = false;
            DepartmentID = 0;
            try
            {
                string SpName = "IsStaffDepartmentExists";
                var param = new DynamicParameters();
                param.Add("@DepartmentName", staffDepartment.DepartmentName);
                param.Add("@CompanyID", staffDepartment.CompanyID);
                param.Add("@HospitalID", staffDepartment.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        DepartmentID = Convert.ToInt64(retValue);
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
        public bool IsStaffDesignationExists(StaffDesignationMaster staffDesignation, out long DesignationID)
        {
            bool result = false;
            DesignationID = 0;
            try
            {
                string SpName = "IsStaffDesignationExists";
                var param = new DynamicParameters();
                param.Add("@DesignationName", staffDesignation.DesignationName);
                param.Add("@CompanyID", staffDesignation.CompanyID);
                param.Add("@HospitalID", staffDesignation.HospitalID);

                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        DesignationID = Convert.ToInt64(retValue);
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
        public List<MyPatient> GetMedicalExaminationPatient(long Hospitalid, DateTime FromDate, DateTime ToDate, string SearchTerm)//add framdate and todate
        {
            List<MyPatient> lstPatients = new List<MyPatient>();
            try
            {
                string SpName = "GetMedicalExaminationPatient";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                parm.Add("@SearchTerm", SearchTerm);
                parm.Add("@FromDate", FromDate);//add new
                parm.Add("@Todate", ToDate);//add new
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<MyPatient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
                return lstPatients;
            }
            catch (Exception)
            {
                return lstPatients;
            }
        }
        public List<MyPatient> GetAllEmrPatinetByFromDateSearch(long Hospitalid, DateTime FromDate, DateTime ToDate)//add framdate and todate
        {
            List<MyPatient> lstPatients = new List<MyPatient>();
            try
            {
                string SpName = "GetAllEmrPatinetByFromDateSearch";
                var parm = new DynamicParameters();
                parm.Add("@Hospitalid", Hospitalid);
                //  parm.Add("@SearchTerm", SearchTerm);
                parm.Add("@FromDate", FromDate);//add new
                parm.Add("@Todate", ToDate);//add new
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<MyPatient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
                return lstPatients;
            }
            catch (Exception)
            {
                return lstPatients;
            }
        }

        public List<MyPatient> GetMedicalExaminationWithDateFilter(long Hospitalid, string FromDate, string ToDate, string SearchTerm)//add framdate and todate
        {
            List<MyPatient> lstPatients = new List<MyPatient>();
            try
            {
                string SpName = "GetMedicalExaminationPatient";
                var parm = new DynamicParameters();
                parm.Add("@HospitalID", Hospitalid);
                parm.Add("@SearchTearm", SearchTerm);
                parm.Add("@StartDatetime", FromDate);//add new
                parm.Add("@EndDatetime", ToDate);//add new
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstPatients = db.Query<MyPatient>(SpName, parm, commandType: CommandType.StoredProcedure).AsList<MyPatient>();
                }
                return lstPatients;
            }
            catch (Exception)
            {
                return lstPatients;
            }
        }
       //Clinic ID 
        public List<ClinicConfig> GetClinicConfigByID(string ContentType,long ClinicId,long HospitalID)
        {
            List<ClinicConfig> lstClincConfig = new List<ClinicConfig>();
            string ID = "";
            string spName = "GetClinicConfigByID";
            var param = new DynamicParameters();
            param.Add("@ContentType", ContentType);
            param.Add("@ClinicID", ClinicId);
            param.Add("@HospitalID", HospitalID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                lstClincConfig = db.Query<ClinicConfig>(spName, param, commandType: CommandType.StoredProcedure).AsList<ClinicConfig>();
            }
            return lstClincConfig;
        }
        public List<ClinicConfig> GetClinicConfigTimeStamp(string ContentType, long ClinicId, long HospitalID, byte[] TimeStamp)
        {
            List<ClinicConfig> lstClincConfig = new List<ClinicConfig>();
            string ID = "";
            string spName = "GetClinicConfigTimeStamp";
            var param = new DynamicParameters();
            param.Add("@ContentType", ContentType);
            param.Add("@ClinicID", ClinicId);
            param.Add("@HospitalID", HospitalID);
            param.Add("@LastTimeStamp", TimeStamp);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                lstClincConfig = db.Query<ClinicConfig>(spName, param, commandType: CommandType.StoredProcedure).AsList<ClinicConfig>();
            }
            return lstClincConfig;
        }
        public List<ClinicConfig> GetClinicConfigByHospital(long HospitalID)
        {
            List<ClinicConfig> lstClincConfig = new List<ClinicConfig>();
            string ID = "";
            string spName = "GetClinicConfigByHospital";
            var param = new DynamicParameters();
            param.Add("@HospitalID", HospitalID);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                lstClincConfig = db.Query<ClinicConfig>(spName, param, commandType: CommandType.StoredProcedure).AsList<ClinicConfig>();
            }
            return lstClincConfig;
        }
        public long GetPatientClinicIDByVisitID(string VisitID)
        {
            long result = 0;
            try
            {
                string SpName = "GetPatientClinicIDByVisitID";
                var param = new DynamicParameters();
                param.Add("@VisitID", VisitID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = Convert.ToInt64(retValue);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }
       public bool UpdatedPatientDetails(Patient patient)
       {
           int isResult = 0;
            bool Res = true;
           try
           {
                string spName = "UpdatedPatientDetails";
                var param = new DynamicParameters();
                param.Add("@PatientID", patient.PatientID);
                param.Add("@ModifiedDatetime", patient.ModifiedDatetime);
                param.Add("@ModifiedUser", patient.ModifiedUser);
                param.Add("@ClinicID", patient.ClinicID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                  isResult = db.Execute(spName, param, commandType: CommandType.StoredProcedure);
                  Res = true;

                }
           }
           catch (Exception ex)
           {
            _errorlog.WriteErrorLog(ex.ToString());
           }
           return Res;
       }
                public string GetNameSpace(string TransactionType)
        {
            string result = "";
            try
            {
                string SpName = "GetNameSpace";
                var param = new DynamicParameters();
                param.Add("@TransactionType", TransactionType);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    object retValue = db.ExecuteScalar(SpName, param, commandType: CommandType.StoredProcedure);
                    if (retValue != null)
                    {
                        result = retValue.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return result;
        }

        public List<DoctorMaster> GetAllDoctorsOfAllHospital()
        {
            List<DoctorMaster> lstResult = new List<DoctorMaster>();
            try
            {
                string spName = "GetAllDoctorofAllHospital";
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    lstResult = db.Query<DoctorMaster>(spName, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
                }

            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }
        public List<DoctorMaster> GetIPMAllDoctorByHospitalID(long hospitalId)
        {
            List<DoctorMaster> list = new List<DoctorMaster>();
            string spName = "GetIPMAllDoctorByHospitalID";
            var param = new DynamicParameters();
            param.Add("@hospitalId", hospitalId);
            using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
            {
                list = db.Query<DoctorMaster>(spName,param, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
            }
            return list;
        }
    }
}
