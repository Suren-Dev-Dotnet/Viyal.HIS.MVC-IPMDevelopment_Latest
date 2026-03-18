using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Dapper;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;

namespace BizLayer.Repo
{
    public class ControlPanelRepo : IControlPanelRepo
    {
        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IConfiguration _configuration;
        public ControlPanelRepo(IDBConnection dBConnection, IErrorlog errorlog, IConfiguration configuration)
        {
            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public List<DoctorControlPanel> GetControlPanelDoctors()
        {
            List<DoctorControlPanel> list = new List<DoctorControlPanel>();
            try
            {
                string spName = "GetControlPanelDoctors";
                list = SqlMapper.Query<DoctorControlPanel>(_dBConnection.Connection(), spName, null,
                    commandType: CommandType.StoredProcedure).AsList<DoctorControlPanel>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<DoctorControlPanel> GetControlPanelDoctorsSearch(string search, string statussearch, string datefrom, string dateto)
        {
            List<DoctorControlPanel> list = new List<DoctorControlPanel>();
            try
            {
                if (statussearch == "Verified")
                    statussearch = "1";
                else if (statussearch == "Profile Submitted")
                    statussearch = "0";
                else
                    statussearch = "";

                string StrQuery = @"select ROW_NUMBER() OVER (order by D.DoctorSeqID ) as SNO,D.DoctorSeqID, D.DoctorName as Doctorname,
                                    case when D.RegistrationNumber is null then '' else D.RegistrationNumber end as Registrationno,
                                    case when D.IsConfirmRegistration=0 then 'Profile Submitted'
                                    when D.IsConfirmRegistration=1 then 'Verified' end as Status,'' as VerifiedBy,
                                    D.MobileNumber as Mobile,case when D.EmailId is null then '' else D.EmailId end as Email,
                                    COUNT(PA.DoctorID) as TotalConsultation,
                                    case when SUM(PA.ConsultationFees) is null then 0 else SUM(PA.ConsultationFees) end  as TotalCollection,
                                    case when C.CityName is null then '' else C.CityName end as City,
                                    case when CO.CountryName is null then '' else CO.CountryName end as Country,
                                    case when D.DoctorDegree is null then '' else D.DoctorDegree end as DoctorDegree,
                                    case when M.CouncilName is null then '' else M.CouncilName end as RegistrationCouncil,
                                    case when D.PassedOutYear is null then '' else D.PassedOutYear end as PassedOutYear,
                                    case when G.Gender is null then '' else G.Gender end as Gender,
                                    D.ConsultingFees  as ConsultingFees,
                                    D.NetConsultFees  as NetConsultFees,
                                    D.GatewayCharges as GatewayCharges,
                                    case when D.PostGraduationDegree is null then '' else D.PostGraduationDegree end as PostGraduationDegree,
                                    case when D.SuperSpecialityDegree is null then '' else D.SuperSpecialityDegree end as SuperSpecialityDegree, 
                                    case when D.BankName is null then '' else D.BankName end as BankName,
                                    case when D.BankAccountNumber is null then '' else D.BankAccountNumber end as BankAccountNumber,
                                    case when D.IFSC_Code IS null then '' else D.IFSC_Code end as IFSC_Code,
                                    case when D.SpecialityExperience IS NULL then '' else D.SpecialityExperience end as SpecialityExperience,
                                    case when D.OverallExperience IS null  then '' else D.OverallExperience end as OverallExperience,
                                    D.AlternativeNumber as Alternative_Number,
                                    case when D.Resume IS null then '' else D.Resume end as Resume,
                                    case when D.DoctorAddress1 is null then '' else D.DoctorAddress1 end as DoctorAddress1,
                                    case when D.DoctorAddress2 IS null then '' else D.DoctorAddress2 end as DoctorAddress2,
                                    case when D.Area IS null then '' else D.Area end as Area,
                                    case when D.Pincode is null then '' else D.Pincode end as Pincode,
                                    case when D.ApprovedBy is null then '' else D.ApprovedBy end as ApprovedBy,
                                    case when H.HospitalName IS null then '' else H.HospitalName end as HospitalName,
                                    case when S.Speciality_Name is null then '' else S.Speciality_Name end as Speciality_Name
                                    from dbo.DoctorMaster D
                                    LEFT JOIN dbo.CityMaster C ON C.CitySeqID=D.City
                                    LEFT JOIN dbo.CountryMaster CO ON CO.CountrySeqId=D.Country
                                    INNER JOIN dbo.HospitalMaster H ON H.HospitalID=D.HospitalID
                                    LEFT JOIN dbo.SpecialityMaster S ON S.SpecialityID=D.SpecialityID
                                    LEFT JOIN dbo.GenderMaster G ON G.SeqId=D.Gender
                                    LEFT JOIN dbo.MedicalCouncil M ON M.CouncilID=D.RegistrationCouncil
                                    LEFT JOIN PatientAppointment PA ON PA.DoctorID=D.DoctorSeqID
                                    where D.Isactive=1 ";
                if (search != "" && search != null)
                {
                    StrQuery += @" and (D.DoctorName LIKE '%" + search + @"%' OR D.MobileNo LIKE '%" + search + @"%' 
                                OR D.EmailId LIKE '%" + search + @"%' OR C.CityName LIKE '%" + search + @"%'
                                OR CO.CountryName LIKE '%" + search + @"%') ";
                }
                if (statussearch != "" && statussearch != null)
                {
                    StrQuery += @" and (D.IsConfirmRegistration LIKE '%" + statussearch + @"%' )";
                }
                if (datefrom != "" && dateto != "" && datefrom != null && dateto != null)
                {
                    datefrom = getDataformat(datefrom, DateTime.Now).ToString("yyyy-MM-dd 00:00:00");
                    dateto = getDataformat(dateto, DateTime.Now).ToString("yyyy-MM-dd 23:59:59");
                    StrQuery += @" and D.CreatedDatetime>='" + datefrom + "' and D.CreatedDatetime<='" + dateto + "'";
                }
                StrQuery += @" group by D.DoctorSeqID, D.DoctorName,D.RegistrationNumber,D.IsConfirmRegistration,D.MobileNumber,D.EmailId,
                            C.CityName,CO.CountryName,D.DoctorDegree,M.CouncilName,D.PassedOutYear,G.Gender,D.ConsultingFees,
                            D.NetConsultFees,D.GatewayCharges,D.PostGraduationDegree,D.SuperSpecialityDegree,D.BankName,
                            D.BankAccountNumber,D.IFSC_Code,D.SpecialityExperience,D.OverallExperience,D.AlternativeNumber,
                            D.Resume,D.DoctorAddress1,D.DoctorAddress2,D.Area,D.Pincode,H.HospitalName,S.Speciality_Name,D.ApprovedBy";

                using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = connection.Query<DoctorControlPanel>(StrQuery).AsList<DoctorControlPanel>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public static DateTime getDataformat(string DateValue, DateTime date)
        {
            string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            try
            {
                if (DateValue != null || DateValue != "")
                {
                    IFormatProvider cultureDDMMYYYY = new CultureInfo("fr-Fr", true);
                    IFormatProvider cultureMMDDYYYY = new CultureInfo("en-US", true);
                    DateTime currentDate = DateTime.Now;
                    IFormatProvider culture = cultureDDMMYYYY;
                    DateTime.TryParse(DateValue, culture, DateTimeStyles.NoCurrentDateDefault, out date);
                }
            }
            catch (Exception ex)
            {

            }
            return date;
        }
        public bool ApproveDoctor(long DoctorSeqID, string ApprovedBy)
        {
            bool result = false;
            try
            {
                string spName = "ApproveDoctor";
                DynamicParameters param = new DynamicParameters();
                param.Add("@DoctorSeqID", DoctorSeqID);
                param.Add("@ApprovedBy", ApprovedBy);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                result = true;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public List<DoctorMaster> GetDoctorDetails(long Doctorid)
        {
            List<DoctorMaster> list = new List<DoctorMaster>();
            try
            {
                string spName = "GetDoctorDetails";
                var param = new DynamicParameters();
                param.Add("@Doctorid", Doctorid);
                list = SqlMapper.Query<DoctorMaster>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<DoctorMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<EmailMaster> GetEmailByTitle(string Title)
        {
            List<EmailMaster> list = new List<EmailMaster>();
            try
            {
                string spName = "GetEmailByTitle";
                var param = new DynamicParameters();
                param.Add("@Title", Title);
                list = SqlMapper.Query<EmailMaster>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<EmailMaster>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public bool UpdateProfileRejection(long DoctorID, string Reason, string RejectedBy, string CreatedDatetime)
        {
            bool isResult = false;
            try
            {
                string spName = "UpdateProfileRejection";
                var param = new DynamicParameters();
                param.Add("@DoctorID", DoctorID);
                param.Add("@Reason", Reason);
                param.Add("@RejectedBy", RejectedBy);
                param.Add("@CreatedDatetime", CreatedDatetime);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                {
                    DoctorID = Convert.ToInt64(retValue);
                    isResult = DoctorID > 0;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public List<DoctorPayment> GetDoctorPaymentDetails()
        {
            List<DoctorPayment> list = new List<DoctorPayment>();
            try
            {
                string spName = "GetDoctorPaymentDetails";
                list = SqlMapper.Query<DoctorPayment>(_dBConnection.Connection(), spName, null,
                    commandType: CommandType.StoredProcedure).AsList<DoctorPayment>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public double GetDoctorPendingAmount(long DoctorSeqID)
        {
            double result = 0;
            try
            {
                string spName = "GetDoctorPendingAmount";
                DynamicParameters param = new DynamicParameters();
                param.Add("@DoctorSeqID", DoctorSeqID);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                    result = Convert.ToDouble(retValue);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool UpdateDoctorPaymentDetails(long DoctorSeqID, double PendingAmt, double TotalPaid, double LastPaymentAmt, string LastPayDate)
        {
            bool result = false;
            try
            {
                string spName = "UpdateDoctorPaymentDetails";
                DynamicParameters param = new DynamicParameters();
                param.Add("@DoctorSeqID", DoctorSeqID);
                param.Add("@PendingAmt", PendingAmt);
                param.Add("@TotalPaid", TotalPaid);
                param.Add("@LastPaymentAmt", LastPaymentAmt);
                param.Add("@LastPayDate", LastPayDate);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                    result = true;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public bool InsertPaymentHistory(PaymentHistory paymentHistory)
        {
            bool result = false;
            try
            {
                string spName = "CreateNewPaymentHistory";
                DynamicParameters param = new DynamicParameters();
                param.Add("@DoctorSeqID", paymentHistory.DoctorSeqID);
                param.Add("@PaidAmount", paymentHistory.PaidAmount);
                param.Add("@CreatedDatetime", paymentHistory.CreatedDatetime);
                param.Add("@CreatedUser", paymentHistory.CreatedUser);
                param.Add("@IsActive", paymentHistory.IsActive);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                    result = true;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        public List<DoctorPayment> GetDoctorPaymentDetailsByDocID(long DoctorSeqID)
        {
            List<DoctorPayment> list = new List<DoctorPayment>();
            try
            {
                string spName = "GetDoctorPaymentDetailsByDocID";
                DynamicParameters param = new DynamicParameters();
                param.Add("@DoctorSeqID", DoctorSeqID);
                list = SqlMapper.Query<DoctorPayment>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure).AsList<DoctorPayment>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<LicenceActivation> GetAllPendingLicence()
        {
            List<LicenceActivation> list = new List<LicenceActivation>();
            try
            {
                string spName = "GetAllPendingLicence";
                list = SqlMapper.Query<LicenceActivation>(_dBConnection.Connection(), spName, null,
                    commandType: CommandType.StoredProcedure).AsList<LicenceActivation>();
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
                list = SqlMapper.Query<UserRequirement>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<UserRequirement>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }
        public List<UserRequirement> GetUserRequirementByLicenceID(long HospitalID, long LicenceID)
        {
            List<UserRequirement> list = new List<UserRequirement>();
            try
            {
                string spName = "GetUserRequirementByLicenceID";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                param.Add("@LicenceID", LicenceID);
                list = SqlMapper.Query<UserRequirement>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<UserRequirement>();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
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
        public long UpdateLicenceFromControlPanel(LicenceView licenceView)
        {
            long retval = 0;
            try
            {
                string spName = "UpdateLicencefromControlPanel";
                var param = new DynamicParameters();
                param.Add("@LicenceSeqid", licenceView.LicenceSeqid);
                param.Add("@HospitalID", licenceView.HospitalID);
                param.Add("@ClinicsCount", licenceView.ClinicsCount);
                param.Add("@UsersCount", licenceView.UsersCount);
                param.Add("@IsActive", true);
                param.Add("@IsLicenceActivated", licenceView.IsLicenceActivated);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param,
                    commandType: CommandType.StoredProcedure);
                retval = Convert.ToInt64(retValue);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retval;
        }
        public int DeleteUserRequirement(long LicenceID)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteUserRequirement";
                var param = new DynamicParameters();
                param.Add("@LicenceID", LicenceID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public bool InsertUserReqLicenceMapping(UserReqLicenceMapping userReqLicenceMapping)
        {
            bool isResult = false;
            try
            {
                string spName = "InsertUserReqLicenceMapping";
                var param = new DynamicParameters();
                param.Add("@UserRequirementID", userReqLicenceMapping.UserRequirementID);
                param.Add("@LicenceID", userReqLicenceMapping.LicenceID);
                param.Add("@IsActive", userReqLicenceMapping.IsActive);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                    isResult = true;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int CreateNewRole(RoleMasterDetail roleMasterDetail)
        {
            int isResult = 0;
            try
            {
                string spName = "";
                var param = new DynamicParameters();
                param.Add("@Rolename", roleMasterDetail.Rolename);
                param.Add("@HospitalID", roleMasterDetail.HospitalID);
                param.Add("@ClinicID", roleMasterDetail.ClinicID);
                param.Add("@AllowedDiscount", roleMasterDetail.AllowedDiscount);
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
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                    isResult = Convert.ToInt32(retValue);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public int InsertNewLogin(Login login)
        {
            int isResult = 0;
            try
            {
                string spName = "CreateNewUser";
                var param = new DynamicParameters();
                param.Add("@UserName", Encrypt_Decrypt.Encrypt(login.UserName));
                param.Add("@Userid", Encrypt_Decrypt.Encrypt(login.Userid));
                param.Add("@Password", Encrypt_Decrypt.Encrypt(login.Password));
                param.Add("@RoleID", login.RoleID);
                param.Add("@DoctorID", login.DoctorID);
                param.Add("@DepartmentID", login.DepartmentID);
                param.Add("@SpecialityID", login.SpecialityID);
                param.Add("@UserType", login.UserType);
                param.Add("@HospitalID", login.HospitalID);
                param.Add("@ClinicID", login.ClinicID);
                if (login.ForgotPwdEmail != null && login.ForgotPwdEmail != "")
                    param.Add("@ForgotPwdEmail", Encrypt_Decrypt.Encrypt(login.ForgotPwdEmail));
                param.Add("@ActivationKey", login.ActivationKey);
                param.Add("@ModifiedDatetime", login.ModifiedDatetime);
                param.Add("@CreatedUser", login.CreatedUser);
                param.Add("@ModifiedUser", login.ModifiedUser);
                param.Add("@IsActive", login.IsActive);
                param.Add("@IsPrimaryUser", login.IsPrimaryUser);
                param.Add("@LicenceID", login.LicenceID);
                param.Add("@IsTrailUser", login.IsTrailUser);
                param.Add("@TrailCreateDate", login.TrailCreateDate);
                param.Add("@TrailDays", login.TrailDays);
                param.Add("@QuestionID", login.QuestionID);
                param.Add("@QuestionAnswer", login.QuestionAnswer);
                param.Add("@Uname", login.Userid);
                param.Add("@MobileNumber", login.MobileNumber);
                param.Add("@OTSRoleID", login.OTSRoleID);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                    isResult = Convert.ToInt32(retValue);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }

        public int InsertNewMachineName(MachineMaster machineMaster)
        {
            int isResult = 0;
            try
            {
                string spName = "CreateNewMachineIdByHospitalId";
                var param = new DynamicParameters();
                param.Add("@LIS_MMID", machineMaster.LIS_MMID);
                param.Add("@LIS_MachineName", machineMaster.LIS_MachineName);
                param.Add("@LIMM_COMMUNICATIONTYPE", machineMaster.LIMM_COMMUNICATIONTYPE);
                param.Add("@LIS_Depttypeid", machineMaster.LIS_Depttypeid);
                param.Add("@LIS_Ismactive", machineMaster.LIS_Ismactive);
                param.Add("@IsActive", machineMaster.IsActive);
                param.Add("@HospitalID", machineMaster.HospitalID);
                param.Add("@LIMM_CREATEDDTTM", machineMaster.CreatedDttime);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                    isResult = Convert.ToInt32(retValue);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
        }
        public string GetTerms()
        {
            string Terms = "";
            try
            {
                string SpName = "GetTerms";
                Terms = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), SpName, null, commandType: CommandType.StoredProcedure).ToString();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Terms;
        }
        public string GetPrivacyPolicy()
        {
            string Terms = "";
            try
            {
                string SpName = "GetPrivacyPolicy";
                Terms = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), SpName, null, commandType: CommandType.StoredProcedure).ToString();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Terms;
        }
        public bool InsertNewTerms(TermsConditions termsConditions)
        {
            bool isResult = false;
            try
            {
                string spName = "CreateNewTerms";
                var param = new DynamicParameters();
                param.Add("@Userid", termsConditions.Userid);
                param.Add("@TermsandConditions", termsConditions.TermsandConditions);
                param.Add("@PrivacyPolicy", termsConditions.PrivacyPolicy); ;
                param.Add("@IsActive", termsConditions.IsActive);
                param.Add("@CreatedDttime", termsConditions.CreatedDttime);
                param.Add("@ModifiedDttime", termsConditions.ModifiedDttime);
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName,
                    param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                    isResult = true;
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
                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                    isResult = true;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isResult;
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

                object retValue = SqlMapper.ExecuteScalar<object>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
                if (retValue != null)
                    isResult = true;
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
        public int DeleteMenugroup(long RoleID)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteMenugroup";
                var param = new DynamicParameters();
                param.Add("@RoleID", RoleID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        public int DeleteRoleFeature(long RoleID)
        {
            int Result = 0;
            try
            {
                string spName = "DeleteRoleFeature";
                var param = new DynamicParameters();
                param.Add("@RoleID", RoleID);
                Result = SqlMapper.Execute(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }


        
            public List<OTUserRolefeature> GetUserRoleFeaturelistbyroleid(long UserSeqid)

        {
            List<OTUserRolefeature> list = new List<OTUserRolefeature>();
            try
            {
                string spName = "GetOTSUserFeatureRoleDetails";
                var param = new DynamicParameters();                
                param.Add("@UserSeqid", UserSeqid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OTUserRolefeature>(spName, param, commandType: CommandType.StoredProcedure).AsList<OTUserRolefeature>();
                    
                    for (int i = 0; i < list.Count(); i++)
                    {

                        list[i].UserName = Encrypt_Decrypt.Decrypt(list[i].UserName);

                    }


                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

       
        public List<OTUserRolefeature> GetOTSUserOTInchargeonly(long? HospitalID)
        {
            List<OTUserRolefeature> list = new List<OTUserRolefeature>();
            try
            {
                string spName = "GetOTSUserOTInchargeonly";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                list = SqlMapper.Query<OTUserRolefeature>(_dBConnection.Connection(), spName, param, commandType: CommandType.StoredProcedure).AsList<OTUserRolefeature>();

                for (int i = 0; i < list.Count(); i++)
                {

                    list[i].UserName = Encrypt_Decrypt.Decrypt(list[i].UserName);

                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }




        public List<OTSfeaturelist> GetOTSFeaturelistDetails(string FeatureGroupName)

        {
            List<OTSfeaturelist> list = new List<OTSfeaturelist>();
            try
            {
                string spName = "GetOTSFeaturelistDetails";
                var param = new DynamicParameters();
                param.Add("@FeatureGroupName", FeatureGroupName);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OTSfeaturelist>(spName, param, commandType: CommandType.StoredProcedure).AsList<OTSfeaturelist>();

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }


        public List<OTSRolelist> GetOTSRolelists(long? HospitalID)

        {
            List<OTSRolelist> list = new List<OTSRolelist>();
            try
            {
                string spName = "GetOTSRolelist";
                var param = new DynamicParameters();
                param.Add("@HospitalID", HospitalID);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OTSRolelist>(spName, param, commandType: CommandType.StoredProcedure).AsList<OTSRolelist>();
 
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        public List<OTUserRolefeature> GetIPMUserRoleFeaturelistbyroleid(long UserSeqid)

        {
            List<OTUserRolefeature> list = new List<OTUserRolefeature>();
            try
            {
                string spName = "GetIPMUserFeatureRoleDetails";
                var param = new DynamicParameters();
                param.Add("@UserSeqid", UserSeqid);
                using (IDbConnection db = new SqlConnection(_configuration.GetConnectionString("Emr")))
                {
                    list = db.Query<OTUserRolefeature>(spName, param, commandType: CommandType.StoredProcedure).AsList<OTUserRolefeature>();

                    for (int i = 0; i < list.Count(); i++)
                    {

                        list[i].UserName = Encrypt_Decrypt.Decrypt(list[i].UserName);

                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }     
    }
}
