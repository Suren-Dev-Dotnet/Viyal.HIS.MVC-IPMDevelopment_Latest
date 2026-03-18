using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Emr_web.Common;
using Emr_web.Models;
using Microsoft.AspNetCore.Mvc;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using System.Data;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Viyal.HIS.Resource;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;





////whatsapp entity frame work using code
using Microsoft.EntityFrameworkCore;
using Viyal.HIS.DataAccess.Context.DataSource;
using Viyal.HIS.DataAccess.Context.Entities.WhatsApp;
using Viyal.HIS.DataAccess.Context.SQL;
using Viyal.HIS.Core.Constants;
using Viyal.HIS.Resource;
using Microsoft.AspNetCore.Http;
using System.Security;
using System.Data;
using Syncfusion.DocIO.DLS;
using static Dapper.SqlMapper;
using static Viyal.HIS.Core.Constants.Constants.WhatsApp;
using BizLayer.Repo;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Asn1.IsisMtt.X509;

namespace Emr_web.Controllers.Api
{

    [Produces("application/json")]
    [Route("api/IPAdmissionApi")]
    public class IPAdmissionApiController : Controller
    {
        private IPatientRepo _patientRepo;
        private IErrorlog _errorlog;
        private IHospitalRepo _hospitalRepo;
        private IEmrRepo _emrRepo;
        private IBedMasterRepo _bedMasterRepo;
        private IIPAdmissionRepo _iPAdmissionRepo;
        private IPatientAppointmentRepo _patientAppointmentRepo;
        private IMobileUserRepo _mobileUserRepo;
        private IConfiguration _configuration;
        private IDoctorRepo _doctorRepo;
        private IGroupRepo _groupRepo;
        private IOrderRepo _orderRepo;
        private IUserRoleRepo _userRoleRepo;
        private readonly IDrugFreeSearchRepo _drugFreeSearchRepo;
        private readonly IEmrSqlDataSource _context;//whatsapp
        private readonly IFinalBillRepo _finalBillRepo;



        public IPAdmissionApiController(IPatientRepo patientRepo, IErrorlog errorlog, IDrugFreeSearchRepo drugFreeSearchRepo,
            IHospitalRepo hospitalRepo, IEmrRepo emrRepo, IBedMasterRepo bedMasterRepo, IIPAdmissionRepo iPAdmissionRepo,
            IPatientAppointmentRepo patientAppointmentRepo, IMobileUserRepo mobileUserRepo, IConfiguration configuration,
            IDoctorRepo doctorRepo, IGroupRepo groupRepo, IOrderRepo orderRepo, IEmrSqlDataSource context, IUserRoleRepo userRoleRepo, IFinalBillRepo finalBillRepo)
        {
            _patientRepo = patientRepo;
            _errorlog = errorlog;
            _hospitalRepo = hospitalRepo;
            _emrRepo = emrRepo;
            _bedMasterRepo = bedMasterRepo;
            _iPAdmissionRepo = iPAdmissionRepo;
            _patientAppointmentRepo = patientAppointmentRepo;
            _mobileUserRepo = mobileUserRepo;
            _configuration = configuration;
            _doctorRepo = doctorRepo;
            _groupRepo = groupRepo;
            _orderRepo = orderRepo;
            _drugFreeSearchRepo = drugFreeSearchRepo;
            _context = context;
            _userRoleRepo = userRoleRepo;
            _finalBillRepo = finalBillRepo;
        }
        [HttpGet("GetBedMasterDetailsByGender")]
        public List<BedMasterInfo> GetBedMasterDetailsByGender(string Gender)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                lstResult = _bedMasterRepo.GetBedMasterDetailsByGender(Gender, HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpPost("CreateIPMNewIpAdmissionByHospitalId")]
        public JsonResult CreateIPMNewIpAdmissionByHospitalId([FromBody] IPAdmission iPAdmission)
        {
            int retValue = 0;
            long patSeqID = 0;
            int DoctorId = 0;
            DataTable dtResult = new DataTable();
            PatientView model = new PatientView();
            List<Patient> PatResult = new List<Patient>();
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<AdmissionInfo> Result = new List<AdmissionInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = iPAdmission.ClinicID;
            long HospitalID = iPAdmission.HospitalID;
            int UserID = iPAdmission.CreatedUser;
            string AdmissionID = iPAdmission.AdmissionID;
            try
            {
                string Timezoneid = iPAdmission.TimeZone;
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                DateTime dtFrom = DateTime.Now;
                string IPDateTime = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                int IPAdmissionId = _iPAdmissionRepo.GetIPAdmissionIdByHospitalId(HospitalID);
                int AdmissionId = IPAdmissionId + 1;
                iPAdmission.HIS_Pat_AdmissionID = AdmissionId;
                iPAdmission.HIS_AdmitDtTime = IPDateTime;
                iPAdmission.CreatedDateTime = IPDateTime;
                iPAdmission.HIS_IS_DISCHARGE = false;
                iPAdmission.HospitalID = HospitalID;
                iPAdmission.ClinicID = ClinicID;
                long BedId = iPAdmission.HIS_AdmitBedID;           
                List<AdmissionInfo> existingAdmissions = _finalBillRepo.GetAdmissionInfoByAdmissionID(AdmissionID, HospitalID);
                if (existingAdmissions != null && existingAdmissions.Any(a => a.HIS_PatientID == iPAdmission.HIS_PatientID))
                {
                    return Json(new
                    {
                        retValue = 0,
                        PatientID = iPAdmission.HIS_PatientID,
                        Message = "This patient is already admitted with the same Admission ID."
                    });
                }
                if (!string.IsNullOrWhiteSpace(iPAdmission.His_InsuranceExpirydate))
                {
                    iPAdmission.His_InsuranceExpirydate = CommonSetting.getDataformat(iPAdmission.His_InsuranceExpirydate, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                }
                else
                {
                    iPAdmission.His_InsuranceExpirydate = string.Empty;
                }
                if (!string.IsNullOrWhiteSpace(iPAdmission.His_InsuranceAuthorisationDate))
                {
                    iPAdmission.His_InsuranceAuthorisationDate = CommonSetting.getDataformat(iPAdmission.His_InsuranceAuthorisationDate, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                }
                else
                {
                    iPAdmission.His_InsuranceAuthorisationDate = string.Empty;
                }
                retValue = _iPAdmissionRepo.CreateNewIpAdmissionByHospitalId(iPAdmission);
                if (retValue > 0)
                {
                    int UValue = _iPAdmissionRepo.UpdateAdmitIdByHospitalId(AdmissionId, HospitalID);
                    string BedStatus = "ADMITTED";
                    lstResult = _iPAdmissionRepo.GetBedStatusIdByBedStatus(BedStatus);
                    int bedStatusId = lstResult[0].HIS_BEDSTATUSID;
                    int Value = _iPAdmissionRepo.UpdateBedStatusByBedId(bedStatusId, BedId, HospitalID);
                    string HIS_IP_BED_INDATE = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("yyyy-MM-dd");
                    string HIS_IP_BED_INTIME = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("HH:mm:ss");
                    iPAdmission.HIS_IP_BED_INDATE = HIS_IP_BED_INDATE;
                    iPAdmission.HIS_IP_BED_INTIME = HIS_IP_BED_INTIME;
                    iPAdmission.HIS_IP_BED_PRIMARY = true;
                    iPAdmission.HIS_IP_IS_BEDMOVEMENT_Active = true;
                    iPAdmission.CreatedUser = UserID;
                    int Values = _iPAdmissionRepo.CreateNewIPBedMovement(iPAdmission);


                    dtResult = _patientRepo.GetPatientByID(iPAdmission.HIS_PatientID, HospitalID);
                    if (dtResult.Rows.Count > 0)
                    {
                        for (int count = 0; count < dtResult.Rows.Count; count++)
                        {
                            model.PatSeqID = Convert.ToInt64(dtResult.Rows[count]["PatSeqID"]);
                            model.PatientID = Convert.ToString(dtResult.Rows[count]["PatientID"]);
                            model.FirstName = Convert.ToString(dtResult.Rows[count]["FirstName"]);
                            model.SecondName = Convert.ToString(dtResult.Rows[count]["SecondName"]);
                            model.Gender = Convert.ToString(dtResult.Rows[count]["Gender"]);
                            model.BirthDate = Convert.ToString(dtResult.Rows[count]["BirthDate"]);
                            model.PhoneNumber = Convert.ToString(dtResult.Rows[count]["PhoneNumber"]);
                            model.MobileNumber = Convert.ToInt64(dtResult.Rows[count]["MobileNumber"]);
                            model.Email = Convert.ToString(dtResult.Rows[count]["Email"]);
                            model.RelationName = Convert.ToString(dtResult.Rows[count]["RelationName"]);
                            model.RelationType = Convert.ToString(dtResult.Rows[count]["RelationType"]);
                            model.PatientAddress1 = Convert.ToString(dtResult.Rows[count]["PatientAddress1"]);
                            model.PatientAddress2 = Convert.ToString(dtResult.Rows[count]["PatientAddress2"]);
                            model.City = Convert.ToInt32(dtResult.Rows[count]["City"]);
                            model.CityName = Convert.ToString(dtResult.Rows[count]["CityName"]);
                            model.State = Convert.ToInt32(dtResult.Rows[count]["State"]);
                            model.Country = Convert.ToInt32(dtResult.Rows[count]["Country"]);
                            model.DeptID = Convert.ToInt32(dtResult.Rows[count]["DeptID"]);
                            model.DoctorID = Convert.ToInt32(dtResult.Rows[count]["DoctorID"]);
                            model.ClinicID = Convert.ToInt64(dtResult.Rows[count]["ClinicID"]);
                            model.CityCode = dtResult.Rows[count]["CityCode"].ToString();
                            model.CountryCode = dtResult.Rows[count]["CountryCode"].ToString();
                            model.SpecialityID = Convert.ToInt64(dtResult.Rows[count]["SpecialityID"].ToString());
                            model.RefferdBy = Convert.ToInt32(dtResult.Rows[count]["RefferdBy"]);
                            model.MaritalStatus = Convert.ToInt32(dtResult.Rows[count]["MaritalStatus"]);
                            model.Nationality = Convert.ToInt32(dtResult.Rows[count]["Nationality"]);
                            model.IDcardNumber = Convert.ToString(dtResult.Rows[count]["IDcardNumber"]);
                            model.IDCardType = Convert.ToInt32(dtResult.Rows[count]["IDCardType"]);
                            model.Occupation = Convert.ToInt32(dtResult.Rows[count]["Occupation"]);
                            model.Area = Convert.ToString(dtResult.Rows[count]["Area"]);
                            model.RefferalType = Convert.ToInt32(dtResult.Rows[count]["RefferalType"]);
                            model.Title = Convert.ToInt32(dtResult.Rows[count]["Title"]);
                            model.AadharNo = Convert.ToString(dtResult.Rows[count]["AadharNo"]);
                            model.Passport = Convert.ToString(dtResult.Rows[count]["Passport"]);
                            if (!string.IsNullOrWhiteSpace(dtResult.Rows[count]["BloodGroup"].ToString()))
                                model.BloodGroup = Convert.ToInt32(dtResult.Rows[count]["BloodGroup"].ToString());
                            model.AgeYear = Convert.ToInt32(dtResult.Rows[count]["AgeYear"]);
                            model.AgeMonth = Convert.ToInt32(dtResult.Rows[count]["AgeMonth"]);
                            model.AgeDay = Convert.ToInt32(dtResult.Rows[count]["AgeDay"]);
                            model.PatientTypeID = Convert.ToInt32(dtResult.Rows[count]["PatientTypeID"]);

                            if (iPAdmission.HIS_CompanyID > 0)
                                model.PatientTypeID = 2;
                            model.GroupId = iPAdmission.HIS_CompanyID;
                            model.GroupName = iPAdmission.GroupName;
                            model.StaffID = iPAdmission.StaffID;
                            model.StaffDepartment = iPAdmission.StaffDepartment;
                            model.StaffDesignation = iPAdmission.StaffDesignation;
                            model.StaffAutorizedBy = iPAdmission.StaffAutorizedBy;
                            model.StaffPhone = iPAdmission.StaffPhone;
                        }
                        long PatSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);
                        PatResult = _iPAdmissionRepo.GetPatientVisitDate(PatSeqID);
                        PatientRegistrationDetails details = new PatientRegistrationDetails();
                        if (PatResult.Count() > 0)
                        {
                            details.PatSeqID = PatSeqID;
                            details.DoctorID = Convert.ToInt32(dtResult.Rows[0]["DoctorID"]);
                            details.VisitID = _patientRepo.GetVisitid(details.PatSeqID, details.DoctorID);
                            if (model.AgeYear != null)
                                details.AgeYear = (int)model.AgeYear;
                            if (model.AgeMonth != null)
                                details.AgeMonth = (int)model.AgeMonth;
                            if (model.AgeDay != null)
                                details.AgeDay = (int)model.AgeDay;
                            if (model.DeptID != null)
                                details.DeptID = (int)model.DeptID;
                            if (model.SpecialityID != 0)
                                details.SpecialityID = model.SpecialityID;
                            details.ClinicID = model.ClinicID;
                            details.RefferdBy = model.RefferdBy;
                            details.DoctorID = (int)model.DoctorID;
                            details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                            details.ModifiedUser = UserID.ToString();
                            details.IsActive = true;
                            details.HIS_PatType = 1;
                            details.PatientTypeID = model.PatientTypeID;
                            details.GroupId = model.GroupId;
                            details.GroupName = model.GroupName;
                            details.StaffID = model.StaffID;
                            details.StaffDepartment = model.StaffDepartment;
                            details.StaffDesignation = model.StaffDesignation;
                            details.StaffAutorizedBy = model.StaffAutorizedBy;
                            details.StaffPhone = model.StaffPhone;
                            int result = _patientRepo.UpdateVist(details);
                        }
                        else
                        {
                            patSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);
                            details.PatSeqID = patSeqID;
                            details.VisitID = Common.CommonSetting.generateStudyID();
                            details.VisitDatetime = IPDateTime;
                            if (model.AgeYear != null)
                                details.AgeYear = (int)model.AgeYear;
                            if (model.AgeMonth != null)
                                details.AgeMonth = (int)model.AgeMonth;
                            if (model.AgeDay != null)
                                details.AgeDay = (int)model.AgeDay;
                            if (model.DoctorID != null)
                                details.DoctorID = (int)model.DoctorID;
                            details.PatientID = model.PatientID;
                            details.DeptID = 0;
                            details.SpecialityID = 0;
                            details.RefferdBy = model.RefferdBy;
                            details.ClinicID = model.ClinicID;
                            details.Status = "Checked-In";
                            details.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                            details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                            details.CreatedUser = UserID.ToString();
                            details.ModifiedUser = UserID.ToString();
                            details.HIS_VisitID = model.HIS_VisitID;
                            details.HIS_DocID = 0;
                            details.HIS_DeptID = 0;
                            details.IsActive = true;
                            details.HIS_PatType = 1;
                            details.PatientTypeID = model.PatientTypeID;
                            details.GroupId = model.GroupId;
                            details.GroupName = model.GroupName;
                            details.StaffID = model.StaffID;
                            details.StaffDepartment = model.StaffDepartment;
                            details.StaffDesignation = model.StaffDesignation;
                            details.StaffAutorizedBy = model.StaffAutorizedBy;
                            details.StaffPhone = model.StaffPhone;

                            int result = _patientRepo.CreateNewVist(details);
                            PatientAppointment appointment = new PatientAppointment
                            {
                                DoctorID = 0,
                                HospitalID = Convert.ToInt64(model.HospitalID),
                                PatientSeqID = patSeqID,
                                SlotId = 0,
                                ConsultationType = "Directconsultation",
                                Status = 2,
                                CallDuration = "",
                                IsAppointmentEnd = false,
                                CreatedDate = timezoneUtility.Gettimezone(Timezoneid),
                                ModifiedDate = timezoneUtility.Gettimezone(Timezoneid),
                                CreateUserID = UserID.ToString(),
                                ModifiedUser = UserID.ToString(),
                                VisitID = details.VisitID
                            };
                            int rowaffceted = _patientAppointmentRepo.CreateNewAppinntment(appointment);
                            string EventName = "Patient Visit Created and UHID-" + model.PatientID;
                            CreateEventManagemnt(EventName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new
            {
                retValue = retValue,
                PatientID = model.PatientID,
                Message = retValue > 0 ? "Patient admitted successfully." : null
            });

        }


        [HttpPost("CreateNewIpAdmissionByHospitalId")]
        public JsonResult CreateNewIpAdmissionByHospitalId([FromBody] IPAdmission iPAdmission)
        {
            int retValue = 0;
            long patSeqID = 0;
            int DoctorId = 0;
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
            DataTable dtResult = new DataTable();
            PatientView model = new PatientView();
            List<Patient> PatResult = new List<Patient>();
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);             
                List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("IPAdmission", ClinicID, HospitalID);
                string NameSpace = _patientRepo.GetNameSpace("IPAdmission");
                if(lstConfig.Count > 0)
                {
                    byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                    lstConfig = _patientRepo.GetClinicConfigTimeStamp("IPAdmission", ClinicID, HospitalID, LastTimeStamp);
                    if (lstConfig.Count > 0)
                    {
                        long MaxCount = lstConfig[0].MaxCount + 1;
                        iPAdmission.AdmissionID = lstConfig[0].Prefix + NameSpace + MaxCount;
                    }
                    else
                    {
                        lstConfig = _patientRepo.GetClinicConfigByID("IPAdmission", ClinicID, HospitalID);
                        long MaxCount = lstConfig[0].MaxCount + 1;
                        iPAdmission.AdmissionID = lstConfig[0].Prefix + NameSpace + MaxCount;
                    }
                    DateTime dtFrom = DateTime.Now;
                    string IPDateTime = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");

                    int IPAdmissionId = _iPAdmissionRepo.GetIPAdmissionIdByHospitalId(HospitalID);
                    int AdmissionId = IPAdmissionId + 1;

                    iPAdmission.HIS_Pat_AdmissionID = AdmissionId;
                    iPAdmission.HIS_AdmitDtTime = IPDateTime;
                    iPAdmission.CreatedDateTime = IPDateTime;
                    iPAdmission.HIS_IS_DISCHARGE = false;
                    iPAdmission.HospitalID = HospitalID;
                    iPAdmission.ClinicID = ClinicID;
                    long BedId = iPAdmission.HIS_AdmitBedID;
                    if (!string.IsNullOrWhiteSpace(iPAdmission.His_InsuranceExpirydate))
                    {
                        iPAdmission.His_InsuranceExpirydate = CommonSetting.getDataformat(iPAdmission.His_InsuranceExpirydate, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        iPAdmission.His_InsuranceExpirydate = string.Empty;
                    }
                    if (!string.IsNullOrWhiteSpace(iPAdmission.His_InsuranceAuthorisationDate))
                    {
                        iPAdmission.His_InsuranceAuthorisationDate = CommonSetting.getDataformat(iPAdmission.His_InsuranceAuthorisationDate, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        iPAdmission.His_InsuranceAuthorisationDate = string.Empty;
                    }
                    retValue = _iPAdmissionRepo.CreateNewIpAdmissionByHospitalId(iPAdmission);
                    if (retValue > 0)
                    {
                        int UValue = _iPAdmissionRepo.UpdateAdmitIdByHospitalId(AdmissionId, HospitalID);
                        string BedStatus = "ADMITTED";
                        lstResult = _iPAdmissionRepo.GetBedStatusIdByBedStatus(BedStatus);
                        int bedStatusId = lstResult[0].HIS_BEDSTATUSID;
                        int Value = _iPAdmissionRepo.UpdateBedStatusByBedId(bedStatusId, BedId, HospitalID);
                        string HIS_IP_BED_INDATE = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("yyyy-MM-dd");
                        string HIS_IP_BED_INTIME = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("HH:mm:ss");
                        iPAdmission.HIS_IP_BED_INDATE = HIS_IP_BED_INDATE;
                        iPAdmission.HIS_IP_BED_INTIME = HIS_IP_BED_INTIME;
                        iPAdmission.HIS_IP_BED_PRIMARY = true;
                        iPAdmission.HIS_IP_IS_BEDMOVEMENT_Active = true;
                        iPAdmission.CreatedUser = UserID;
                        int Values = _iPAdmissionRepo.CreateNewIPBedMovement(iPAdmission);


                        dtResult = _patientRepo.GetPatientByID(iPAdmission.HIS_PatientID, HospitalID);
                        if (dtResult.Rows.Count > 0)
                        {
                            for (int count = 0; count < dtResult.Rows.Count; count++)
                            {
                                model.PatSeqID = Convert.ToInt64(dtResult.Rows[count]["PatSeqID"]);
                                model.PatientID = Convert.ToString(dtResult.Rows[count]["PatientID"]);
                                model.FirstName = Convert.ToString(dtResult.Rows[count]["FirstName"]);
                                model.SecondName = Convert.ToString(dtResult.Rows[count]["SecondName"]);
                                model.Gender = Convert.ToString(dtResult.Rows[count]["Gender"]);
                                model.BirthDate = Convert.ToString(dtResult.Rows[count]["BirthDate"]);
                                model.PhoneNumber = Convert.ToString(dtResult.Rows[count]["PhoneNumber"]);
                                model.MobileNumber = Convert.ToInt64(dtResult.Rows[count]["MobileNumber"]);
                                model.Email = Convert.ToString(dtResult.Rows[count]["Email"]);
                                model.RelationName = Convert.ToString(dtResult.Rows[count]["RelationName"]);
                                model.RelationType = Convert.ToString(dtResult.Rows[count]["RelationType"]);
                                model.PatientAddress1 = Convert.ToString(dtResult.Rows[count]["PatientAddress1"]);
                                model.PatientAddress2 = Convert.ToString(dtResult.Rows[count]["PatientAddress2"]);
                                model.City = Convert.ToInt32(dtResult.Rows[count]["City"]);
                                model.CityName = Convert.ToString(dtResult.Rows[count]["CityName"]);
                                model.State = Convert.ToInt32(dtResult.Rows[count]["State"]);
                                model.Country = Convert.ToInt32(dtResult.Rows[count]["Country"]);
                                model.DeptID = Convert.ToInt32(dtResult.Rows[count]["DeptID"]);
                                model.DoctorID = Convert.ToInt32(dtResult.Rows[count]["DoctorID"]);
                                model.ClinicID = Convert.ToInt64(dtResult.Rows[count]["ClinicID"]);
                                model.CityCode = dtResult.Rows[count]["CityCode"].ToString();
                                model.CountryCode = dtResult.Rows[count]["CountryCode"].ToString();
                                model.SpecialityID = Convert.ToInt64(dtResult.Rows[count]["SpecialityID"].ToString());
                                model.RefferdBy = Convert.ToInt32(dtResult.Rows[count]["RefferdBy"]);
                                model.MaritalStatus = Convert.ToInt32(dtResult.Rows[count]["MaritalStatus"]);
                                model.Nationality = Convert.ToInt32(dtResult.Rows[count]["Nationality"]);
                                model.IDcardNumber = Convert.ToString(dtResult.Rows[count]["IDcardNumber"]);
                                model.IDCardType = Convert.ToInt32(dtResult.Rows[count]["IDCardType"]);
                                model.Occupation = Convert.ToInt32(dtResult.Rows[count]["Occupation"]);
                                model.Area = Convert.ToString(dtResult.Rows[count]["Area"]);
                                model.RefferalType = Convert.ToInt32(dtResult.Rows[count]["RefferalType"]);
                                model.Title = Convert.ToInt32(dtResult.Rows[count]["Title"]);
                                model.AadharNo = Convert.ToString(dtResult.Rows[count]["AadharNo"]);
                                model.Passport = Convert.ToString(dtResult.Rows[count]["Passport"]);
                                if (!string.IsNullOrWhiteSpace(dtResult.Rows[count]["BloodGroup"].ToString()))
                                    model.BloodGroup = Convert.ToInt32(dtResult.Rows[count]["BloodGroup"].ToString());
                                model.AgeYear = Convert.ToInt32(dtResult.Rows[count]["AgeYear"]);
                                model.AgeMonth = Convert.ToInt32(dtResult.Rows[count]["AgeMonth"]);
                                model.AgeDay = Convert.ToInt32(dtResult.Rows[count]["AgeDay"]);
                                model.PatientTypeID = Convert.ToInt32(dtResult.Rows[count]["PatientTypeID"]);

                                //model.GroupId = Convert.ToInt64(dtResult.Rows[count]["GroupId"].ToString());
                                //model.GroupName = Convert.ToString(dtResult.Rows[count]["GroupName"].ToString());
                                //model.StaffID = Convert.ToString(dtResult.Rows[count]["StaffID"].ToString());
                                //model.StaffDepartment = Convert.ToString(dtResult.Rows[count]["StaffDepartment"].ToString());
                                //model.StaffDesignation = Convert.ToString(dtResult.Rows[count]["StaffDesignation"].ToString());
                                //model.StaffAutorizedBy = Convert.ToString(dtResult.Rows[count]["StaffAutorizedBy"].ToString());
                                //model.StaffPhone = Convert.ToString(dtResult.Rows[count]["StaffPhone"].ToString());

                                //Company Details Taken from IPAdmit screen - Habib 07/07/2022
                                if (iPAdmission.HIS_CompanyID > 0)
                                    model.PatientTypeID = 2;
                                model.GroupId = iPAdmission.HIS_CompanyID;
                                model.GroupName = iPAdmission.GroupName;
                                model.StaffID = iPAdmission.StaffID;
                                model.StaffDepartment = iPAdmission.StaffDepartment;
                                model.StaffDesignation = iPAdmission.StaffDesignation;
                                model.StaffAutorizedBy = iPAdmission.StaffAutorizedBy;
                                model.StaffPhone = iPAdmission.StaffPhone;
                            }
                            long PatSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);
                            PatResult = _iPAdmissionRepo.GetPatientVisitDate(PatSeqID);
                            PatientRegistrationDetails details = new PatientRegistrationDetails();
                            if (PatResult.Count() > 0)
                            {
                                if (dtResult.Rows.Count > 0)
                                    details.PatSeqID = PatSeqID;                                
                                details.DoctorID = Convert.ToInt32(dtResult.Rows[0]["DoctorID"]); ;
                                details.VisitID = _patientRepo.GetVisitid(details.PatSeqID, details.DoctorID);
                                if (model.AgeYear != null)
                                    details.AgeYear = (int)model.AgeYear;
                                if (model.AgeMonth != null)
                                    details.AgeMonth = (int)model.AgeMonth;
                                if (model.AgeDay != null)
                                    details.AgeDay = (int)model.AgeDay;
                                if (model.DeptID != null)
                                    details.DeptID = (int)model.DeptID;
                                if (model.SpecialityID != 0)
                                    details.SpecialityID = model.SpecialityID;
                                details.ClinicID = model.ClinicID;
                                details.RefferdBy = model.RefferdBy;
                                details.DoctorID = (int)model.DoctorID;
                                details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                details.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                                details.IsActive = true;
                                details.HIS_PatType = 1;
                                details.PatientTypeID = model.PatientTypeID;
                                details.GroupId = model.GroupId;
                                details.GroupName = model.GroupName;
                                details.StaffID = model.StaffID;
                                details.StaffDepartment = model.StaffDepartment;
                                details.StaffDesignation = model.StaffDesignation;
                                details.StaffAutorizedBy = model.StaffAutorizedBy;
                                details.StaffPhone = model.StaffPhone;
                                int result = _patientRepo.UpdateVist(details);
                            }
                            else
                            {

                                //DataTable dtResults = _patientRepo.GetPatientByID(model.PatientID);
                                if (dtResult.Rows.Count > 0)
                                    patSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);
                               details.PatSeqID = patSeqID;
                                details.VisitID = Common.CommonSetting.generateStudyID();
                                details.VisitDatetime = IPDateTime;
                                //details.VisitDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                if (model.AgeYear != null)
                                    details.AgeYear = (int)model.AgeYear;
                                if (model.AgeMonth != null)
                                    details.AgeMonth = (int)model.AgeMonth;
                                if (model.AgeDay != null)
                                    details.AgeDay = (int)model.AgeDay;
                                if (model.DoctorID != null)
                                    details.DoctorID = (int)model.DoctorID;
                                details.PatientID = model.PatientID;
                                details.DeptID = 0;
                                details.SpecialityID = 0;
                                details.RefferdBy = model.RefferdBy;
                                details.ClinicID = model.ClinicID;
                                details.Status = "Checked-In";
                                details.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                details.CreatedUser = HttpContext.Session.GetString("Userseqid");
                                details.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                                details.HIS_VisitID = model.HIS_VisitID;
                                details.HIS_DocID = 0;
                                details.HIS_DeptID = 0;
                                details.IsActive = true;
                                details.HIS_PatType = 1;
                                details.PatientTypeID = model.PatientTypeID;
                                details.GroupId = model.GroupId;
                                details.GroupName = model.GroupName;
                                details.StaffID = model.StaffID;
                                details.StaffDepartment = model.StaffDepartment;
                                details.StaffDesignation = model.StaffDesignation;
                                details.StaffAutorizedBy = model.StaffAutorizedBy;
                                details.StaffPhone = model.StaffPhone;

                                int result = _patientRepo.CreateNewVist(details);
                                //string DoctorName = _patientRepo.GetDoctorNameByID((long)model.DoctorID);
                                PatientAppointment appointment = new PatientAppointment
                                {
                                    DoctorID = 0,
                                    HospitalID = Convert.ToInt64(model.HospitalID),
                                    PatientSeqID = patSeqID,
                                    SlotId = 0,
                                    ConsultationType = "Directconsultation",
                                    Status = 2,
                                    CallDuration = "",
                                    IsAppointmentEnd = false,
                                    CreatedDate = timezoneUtility.Gettimezone(Timezoneid),
                                    ModifiedDate = timezoneUtility.Gettimezone(Timezoneid),
                                    CreateUserID = HttpContext.Session.GetString("Userseqid"),
                                    ModifiedUser = HttpContext.Session.GetString("Userseqid"),
                                    VisitID = details.VisitID
                                };
                                int rowaffceted = _patientAppointmentRepo.CreateNewAppinntment(appointment);
                                string EventName = "Patient Visit Created and UHID-" + model.PatientID;
                                CreateEventManagemnt(EventName);
                            }

                              //string PatientID= iPAdmission.HIS_PatientID;
                            //GetIPAdmissionWhatsapp(PatientID, AdmissionId);
                            //GetIPAdmissionWhatsapp(PatientID);
                        }
                    }
                }
                 //GetIPAdmissionWhatsapp(PatientID);
                //GetIPAdmissionWhatsapp();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new
            {
                retValue = retValue,
                HospitalId = HospitalID,
                ClinicId = ClinicID


            });  

        }

        private async Task<WhatsAppParameterEntity> Create(WhatsAppParameterEntity parameter)
        {
            await _context.WhatsAppParameter.AddAsync(parameter);
            await _context.SaveChangesAsync();
            return parameter;
        }



        [HttpGet]
        public async Task<IActionResult> Get(int? templateId, long key)
        {
            var entity = await _context.WhatsAppParameter.Where(p => p.TemplateKeyId == templateId && p.ForeignKey == key)
            .FirstOrDefaultAsync() ?? await Create(new WhatsAppParameterEntity
            {
                TemplateKeyId = templateId,
                ForeignKey = key,

            });

            return new JsonResult(new { Id = entity.RowGuid, Path = "/StaticView" });
        }






        [HttpGet("GetIPAdmissionWhatsapp")]
            public async Task<IActionResult> GetIPAdmissionWhatsapp(string PatientID, long AdmissionId)

            {
            var WhatsappDesc = "";
            DataTable dtResult = new DataTable();            
            List<IPAdmission> lstResult = new List<IPAdmission>();
            IPAdmissionPatient patientView = new IPAdmissionPatient();
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();

            string MobileNumber = "";
            string Ccode = "";
            String FirstName = "";
            string FeatureName = "";
             AdmissionId = AdmissionId;
            var siteName = _configuration.GetValue<string>("WhatsApp:WhatsAppport");


            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));

            lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);

            bool isWhatsappFeaturePresent = lstfeatures.Any(f => f.FeatureName == "IP Admission Whatsapp");

            if (isWhatsappFeaturePresent)
            {

                try
                {
                    long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                    long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                    dtResult = _patientRepo.GetPatientIPAdmissionByID(PatientID);

                    patientView.FirstName = (string.IsNullOrWhiteSpace(Convert.ToString(dtResult.Rows[0]["Title"]))
                         ? string.Empty
                         : Convert.ToString(dtResult.Rows[0]["Title"]) + ".")
                         + Convert.ToString(dtResult.Rows[0]["FirstName"])
                         + (string.IsNullOrWhiteSpace(Convert.ToString(dtResult.Rows[0]["SecondName"]))
                            ? string.Empty
                            : " " + Convert.ToString(dtResult.Rows[0]["SecondName"]));


                    string PatientName = patientView.FirstName;
                    MobileNumber = dtResult.Rows[0]["MobileNumber"].ToString();
                    Ccode = dtResult.Rows[0]["CountryCode"].ToString();
                    lstResult = _iPAdmissionRepo.GetPrintAdmissionDetailsByAdmissionId(AdmissionId, HospitalID);
                    AdmissionId = lstResult[0].HIS_Pat_AdmissionID;
                    var results = lstResult.First();

                    int? TemplateId = (await _context.WhatsAppTemplateHeader.FirstOrDefaultAsync(p => p.Key == Constants.WhatsApp.Templates.IPAdmission))?.Id;

                    var entity = await _context.WhatsAppParameter.Where(p => p.TemplateKeyId == TemplateId && p.ForeignKey == AdmissionId
                                                                          && p.HospitalId == HospitalID && p.ClinicId == ClinicID)
                            .FirstOrDefaultAsync() ?? await Create(new WhatsAppParameterEntity
                            {
                                TemplateKeyId = TemplateId,
                                ForeignKey = AdmissionId,
                                HospitalId= HospitalID,
                                ClinicId = ClinicID,
                            });

                    //var IPAdmission = await _context.IPPatAdmissionMain.Where(p => results.HIS_Pat_AdmissionID == AdmissionId).FirstOrDefaultAsync();
                    // var template = await _context.WhatsAppTemplate.FirstOrDefaultAsync(p => p.TemplateKeyId == TemplateId && p.HospitalId == (IPAdmission!.HospitalId ?? 0) && p.ClinicId == (IPAdmission.ClinicId ?? 0));



                    var template = await _context.WhatsAppTemplate.Where(p => p.TemplateKey.Key == Constants.WhatsApp.Templates.IPAdmission && p.HospitalId == HospitalID && p.ClinicId == ClinicID).FirstOrDefaultAsync();
                    var fmtString = template == null ? BusinessResource.template_IPAdmission : (template.FormatString ?? string.Empty);


                    //var url = $"https://localhost:7029/static?templateId={TemplateId}&id={entity.RowGuid} | http://test.knockdok.viyaltech.com/static?templateId={TemplateId}&id={entity.RowGuid}";
                    //var urlPrint = $"https://localhost:7029/static?templateId={TemplateId}&id={entity.RowGuid} ";

                    var urlPrint = $"{siteName}/static?templateId={TemplateId}&id={entity.RowGuid}";

                    if (template != null)
                    {
                        WhatsappDesc = string.Format(fmtString, PatientName, PatientID, "", urlPrint);
                    }
                    else
                    {
                        WhatsappDesc = string.Empty;
                    }

                }
                catch (Exception ex)
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                }
            }
            return new JsonResult(new
            {
                Ccode = Ccode,
                MobileNumber = MobileNumber,
                Message = WhatsappDesc
            });
        }


        [HttpPost("UpdateIpAdmissionByHospitalId")]
        public int UpdateIpAdmissionByHospitalId([FromBody] IPAdmission iPAdmission)
        {
            int retValue = 0;
            int CompanyValue = 0;
            long patSeqID = 0;
            int DoctorId = 0;
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
            DataTable dtResult = new DataTable();
            PatientView model = new PatientView();
            List<Patient> PatResult = new List<Patient>();
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            List<PatCompanyInfo> lstIPResult = new List<PatCompanyInfo>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);

                DateTime dtFrom = DateTime.Now;
                string IPDateTime = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                long BedId = iPAdmission.HIS_AdmitBedID;
                iPAdmission.HIS_AdmitDtTime = IPDateTime;
                if (!string.IsNullOrWhiteSpace(iPAdmission.His_InsuranceExpirydate))
                {
                    iPAdmission.His_InsuranceExpirydate = CommonSetting.getDataformat(iPAdmission.His_InsuranceExpirydate, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                }
                else
                {
                    iPAdmission.His_InsuranceExpirydate = string.Empty;
                }
                if (!string.IsNullOrWhiteSpace(iPAdmission.His_InsuranceAuthorisationDate))
                {
                    iPAdmission.His_InsuranceAuthorisationDate = CommonSetting.getDataformat(iPAdmission.His_InsuranceAuthorisationDate, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                }
                else
                {
                    iPAdmission.His_InsuranceAuthorisationDate = string.Empty;
                }
                retValue = _iPAdmissionRepo.UpdateIpAdmissionByHospitalId(iPAdmission);
                dtResult = _patientRepo.GetPatientByID(iPAdmission.HIS_PatientID, HospitalID);
                if (dtResult.Rows.Count > 0)
                {
                    if (iPAdmission.HIS_CompanyID > 0)
                    {

                        IPOrderDtl iPOrderDtl = new IPOrderDtl();
                        iPOrderDtl.CompanyID = iPAdmission.HIS_CompanyID;
                        iPOrderDtl.IsCompany = true;
                        iPOrderDtl.HIS_IP_PatAdmissionID = iPAdmission.HIS_Pat_AdmissionID;
                        model.PatientTypeID = 2;
                        model.GroupId = iPAdmission.HIS_CompanyID;
                        model.GroupName = iPAdmission.GroupName;
                        model.StaffID = iPAdmission.StaffID;
                        model.StaffDepartment = iPAdmission.StaffDepartment;
                        model.StaffDesignation = iPAdmission.StaffDesignation;
                        model.StaffAutorizedBy = iPAdmission.StaffAutorizedBy;
                        model.StaffPhone = iPAdmission.StaffPhone;
                        //int result = _patientRepo.UpdateVist(details);
                        CompanyValue = _orderRepo.ConvertToCompanyIPOrderByAdmitID(iPOrderDtl, HospitalID);
                    }
                    long PatSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);

                    //PatResult = _iPAdmissionRepo.GetPatientVisitDate(PatSeqID);
                    lstIPResult = _iPAdmissionRepo.GetIPCompanyPatByPatientID(HospitalID, iPAdmission.HIS_PatientID, ClinicID);
                    PatientRegistrationDetails details = new PatientRegistrationDetails();
                    if (lstIPResult.Count() > 0)
                    {
                        if (dtResult.Rows.Count > 0)
                            details.PatSeqID = PatSeqID;
                        details.DoctorID = Convert.ToInt32(dtResult.Rows[0]["DoctorID"]); ;
                        details.VisitID = _patientRepo.GetVisitid(details.PatSeqID, details.DoctorID);
                        //if (model.AgeYear != null)
                        //    details.AgeYear = (int)model.AgeYear;
                        //if (model.AgeMonth != null)
                        //    details.AgeMonth = (int)model.AgeMonth;
                        //if (model.AgeDay != null)
                        //    details.AgeDay = (int)model.AgeDay;
                        //if (model.DeptID != null)
                        //    details.DeptID = (int)model.DeptID;
                        //if (model.SpecialityID != 0)
                        //    details.SpecialityID = model.SpecialityID;
                        //details.ClinicID = model.ClinicID;
                        //details.RefferdBy = model.RefferdBy;
                        //details.DoctorID = (int)model.DoctorID;
                        //details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                        //details.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                        //details.IsActive = true;
                        //details.HIS_PatType = 1;
                        //details.PatientTypeID = model.PatientTypeID;
                        //details.GroupId = model.GroupId;
                        //details.GroupName = model.GroupName;
                        details.StaffID = model.StaffID;
                        details.StaffDepartment = model.StaffDepartment;
                        details.StaffDesignation = model.StaffDesignation;
                        details.StaffAutorizedBy = model.StaffAutorizedBy;
                        details.StaffPhone = model.StaffPhone;
                        int result = _patientRepo.UpdateCompanyDetails(details);
                    }
                }
                if (retValue > 0)
                {
                    string BedStatus = "ADMITTED";
                    lstResult = _iPAdmissionRepo.GetBedStatusIdByBedStatus(BedStatus);
                    int bedStatusId = lstResult[0].HIS_BEDSTATUSID;
                    int Value = _iPAdmissionRepo.UpdateBedStatusByBedId(bedStatusId, BedId, HospitalID);
                    string HIS_IP_BED_INDATE = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("yyyy-MM-dd");
                    string HIS_IP_BED_INTIME = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("HH:mm:ss");
                    iPAdmission.HIS_IP_BED_INDATE = HIS_IP_BED_INDATE;
                    iPAdmission.CreatedDateTime = IPDateTime;
                    iPAdmission.HIS_IP_BED_INTIME = HIS_IP_BED_INTIME;
                    iPAdmission.HIS_IP_BED_PRIMARY = true;
                    iPAdmission.HIS_IP_IS_BEDMOVEMENT_Active = true;
                    iPAdmission.CreatedUser = UserID;
                    iPAdmission.HospitalID = HospitalID;
                    int Values = _iPAdmissionRepo.UpdateIPBedMovement(iPAdmission);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        private void CreateEventManagemnt(string EventName)
        {
            try
            {
                EventManagemntInfo eventManagemntInfo = new EventManagemntInfo();
                eventManagemntInfo.EventName = EventName;
                eventManagemntInfo.UserID = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                eventManagemntInfo.HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                _emrRepo.NewEventCreateion(eventManagemntInfo);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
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
        [HttpGet("GetReasonForAdmissionByHospitalId")]
        public List<IPAdmission> GetReasonForAdmissionByHospitalId(string Search)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPAdmission> lstResult = new List<IPAdmission>();
            try
            {
                if (Search == null)
                {
                    Search = "";
                }
                lstResult = _iPAdmissionRepo.GetReasonForAdmissionByHospitalId(Search, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        [HttpGet("CheckAdmissionDate")]
        public string CheckAdmissionDate(string AdmissionDateTime)
        {
            string IPDateTime = "";
            try
            {
                DateTime dtFrom = DateTime.Now;
                IPDateTime = CommonSetting.getDataformat(AdmissionDateTime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return IPDateTime;
        }

        [HttpGet("ChekPatientAdmitornot")]
        public List<IPAdmission> ChekPatientAdmitornot(string PatientId)
        {
            List<IPAdmission> lstResult = new List<IPAdmission>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _iPAdmissionRepo.ChekPatientAdmitornot(PatientId, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetPrintAdmissionDetailsByAdmissionId")]
        public JsonResult GetPrintAdmissionDetailsByAdmissionId(long AdmissionId)
        {
            List<IPAdmission> lstResult = new List<IPAdmission>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            DataTable dtResult = new DataTable();
            IPAdmissionPatient patientView = new IPAdmissionPatient();
            List<Patient> PatResult = new List<Patient>();
            List<HolderReleationInfo> holderReleationInfos = new List<HolderReleationInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstHospital = _hospitalRepo.GetClinicByClinicID(ClinicID);
                lstResult = _iPAdmissionRepo.GetPrintAdmissionDetailsByAdmissionId(AdmissionId, HospitalID);
                long SeqID = Convert.ToInt64(lstResult[0].His_InsuranceRelationshipName);
                holderReleationInfos = _iPAdmissionRepo.GetInsuranceHolderRelationship(SeqID);
                string PatientId = lstResult[0].HIS_PatientID;
                dtResult = _patientRepo.GetPatientIPAdmissionByID(PatientId);
                if (dtResult.Rows.Count > 0)
                {
                    for (int count = 0; count < dtResult.Rows.Count; count++)
                    {
                        patientView.PatSeqID = Convert.ToInt64(dtResult.Rows[count]["PatSeqID"]);
                        patientView.PatientID = Convert.ToString(dtResult.Rows[count]["PatientID"]);
                        patientView.FirstName = Convert.ToString(dtResult.Rows[count]["Title"]) + " " + Convert.ToString(dtResult.Rows[count]["FirstName"]) + " " + Convert.ToString(dtResult.Rows[count]["SecondName"]);
                        patientView.Gender = Convert.ToString(dtResult.Rows[count]["Gender"]);
                        patientView.BirthDate = Convert.ToString(dtResult.Rows[count]["BirthDate"]);
                        patientView.PhoneNumber = Convert.ToString(dtResult.Rows[count]["PhoneNumber"]);
                        patientView.MobileNumber = Convert.ToInt64(dtResult.Rows[count]["MobileNumber"]);
                        patientView.Email = Convert.ToString(dtResult.Rows[count]["Email"]);
                        patientView.RelationName = Convert.ToString(dtResult.Rows[count]["RelationType"]) + " " + Convert.ToString(dtResult.Rows[count]["RelationName"]);
                        patientView.PatientAddress1 = Convert.ToString(dtResult.Rows[count]["PatientAddress1"]) + " " + Convert.ToString(dtResult.Rows[count]["PatientAddress2"]);
                        patientView.City = Convert.ToString(dtResult.Rows[count]["City"]);
                        patientView.CityName = Convert.ToString(dtResult.Rows[count]["CityName"]);
                        patientView.State = Convert.ToString(dtResult.Rows[count]["State"]);
                        patientView.Country = Convert.ToString(dtResult.Rows[count]["Country"]);
                        patientView.DeptID = Convert.ToString(dtResult.Rows[count]["DeptID"]);
                        patientView.DoctorID = Convert.ToString(dtResult.Rows[count]["DoctorID"]);
                        patientView.ClinicID = Convert.ToString(dtResult.Rows[count]["ClinicName"]);
                        patientView.CityCode = dtResult.Rows[count]["CityCode"].ToString();
                        patientView.CountryCode = dtResult.Rows[count]["CountryCode"].ToString();
                        patientView.SpecialityID = Convert.ToString(dtResult.Rows[count]["SpecialityID"].ToString());
                        patientView.RefferdBy = Convert.ToString(dtResult.Rows[count]["RefferdBy"]);
                        patientView.MaritalStatus = Convert.ToString(dtResult.Rows[count]["MaritalStatus"]);
                        patientView.Nationality = Convert.ToString(dtResult.Rows[count]["Nationality"]);
                        patientView.IDcardNumber = Convert.ToString(dtResult.Rows[count]["IDcardNumber"]);
                        patientView.IDCardType = Convert.ToString(dtResult.Rows[count]["IDCardType"]);
                        patientView.Occupation = Convert.ToString(dtResult.Rows[count]["Occupation"]);
                        patientView.Area = Convert.ToString(dtResult.Rows[count]["Area"]);
                        patientView.RefferalType = Convert.ToString(dtResult.Rows[count]["RefferalType"]);
                        patientView.AadharNo = Convert.ToString(dtResult.Rows[count]["AadharNo"]);
                        patientView.Passport = Convert.ToString(dtResult.Rows[count]["Passport"]);
                        patientView.BloodGroup = Convert.ToString(dtResult.Rows[count]["BloodGroup"].ToString());

                        if (!string.IsNullOrWhiteSpace(patientView.BirthDate))
                        {
                            DateTime ageDate = DateTime.Now;
                            DateTime dob = getDataformat(patientView.BirthDate, ageDate);
                            Age age = new Age();
                            age = CommonSetting.GetAge(dob, DateTime.Today);
                            patientView.AgeYear = age.years;
                            patientView.AgeMonth = age.months;
                            patientView.AgeDay = age.days;
                        }
                        else
                        {
                            patientView.AgeYear = Convert.ToInt32(dtResult.Rows[count]["AgeYear"]);
                            patientView.AgeMonth = Convert.ToInt32(dtResult.Rows[count]["AgeMonth"]);
                            patientView.AgeDay = Convert.ToInt32(dtResult.Rows[count]["AgeDay"]);
                        }

                        //Habib 08/06/2022
                        patientView.GroupId = Convert.ToInt64(dtResult.Rows[count]["GroupId"].ToString());
                        patientView.GroupName = Convert.ToString(dtResult.Rows[count]["GroupName"].ToString());
                        patientView.StaffID = Convert.ToString(dtResult.Rows[count]["StaffID"].ToString());
                        patientView.StaffDepartment = Convert.ToString(dtResult.Rows[count]["StaffDepartment"].ToString());
                        patientView.StaffDesignation = Convert.ToString(dtResult.Rows[count]["StaffDesignation"].ToString());
                        patientView.StaffAutorizedBy = Convert.ToString(dtResult.Rows[count]["StaffAutorizedBy"].ToString());
                        patientView.StaffPhone = Convert.ToString(dtResult.Rows[count]["StaffPhone"].ToString());
                    }

                    long PatSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Hospital = lstHospital, AdmitDetails = lstResult, PatientDetails = patientView, HolderRelationship = holderReleationInfos });
        }





        //OTBooking patient details

        [HttpGet("GetOTSBookingDetailsByPatientID")]
        public JsonResult GetOTSBookingDetailsByPatientID(string PatientID, int PatientType)
        {
            List<IPAdmission> lstResult = new List<IPAdmission>();
            List<OTBookingDetails> lstResults = new List<OTBookingDetails>();

            DataTable dtResult = new DataTable();
            IPAdmissionPatient patientView = new IPAdmissionPatient();


            try
            {
                lstResults = _patientRepo.GetOTSBookingDetailsByPatientID(PatientID, PatientType); 

            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResults);
        }




       

        [HttpGet("GetOTcalendarviewsearch")] 
        public JsonResult GetOTcalendarviewsearch(long HospitalID, string Search)
        {
            List<IPAdmission> lstResult = new List<IPAdmission>();
            List<OTBookingDetails> lstResults = new List<OTBookingDetails>();

            DataTable dtResult = new DataTable();
            IPAdmissionPatient patientView = new IPAdmissionPatient();


            try
            {
                lstResults = _patientRepo.GetOTcalendarviewsearch(HospitalID, Search);

            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResults);
        }






        [HttpGet("GetDoctorByHospitalID")]
        public JsonResult GetDoctorByHospitalID(string Search)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorMaster> list = new List<DoctorMaster>();
            try
            {
                list = _doctorRepo.GetDoctorBySearch(Search, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(list);
        }
        [HttpGet("GetAdmittedFemalePatientIDbySearch")]
        public List<Patient> GetAdmittedFemalePatientIDbySearch(string Search)
        {
            List<Patient> lstResult = new List<Patient>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                //string EnteredName = GetEnteredData();
                if (Search == null)
                    Search = "";
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long Doctorid = Convert.ToInt64(HttpContext.Session.GetString("Doctorid"));
                lstResult = _iPAdmissionRepo.GetAdmittedFemalePatientIDbySearch(Search, Hospitalid, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        //[HttpGet("GetAllEmrFemalePatientBySearch")]
        //public JsonResult GetAllEmrFemalePatientBySearch(string SearchTerm)
        //{
        //    long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //    List<MyPatient> lstPatient = null;
        //    if (SearchTerm == null)
        //        SearchTerm = "";

        //    lstPatient = _patientRepo.GetAllEmrFemalePatientBySearch(HospitalID, SearchTerm);
        //    return Json(lstPatient);
        //}

        private string GetEnteredData()
        {
            string Data = "";
            try
            {
                var query = Request.Query;
                string filter = query["$filter"];
                Match matchString = Regex.Match(filter, @"'(.*)',tolower");
                string[] seperators = { "(", ")", ",", "'", "'" };
                string[] split = matchString.Value.Split(seperators, StringSplitOptions.RemoveEmptyEntries);
                string QueryString = split[0];
                Data = QueryString;
            }
            catch (Exception ex)
            {

            }
            return Data;
        }
        [HttpPost("CreateNewBabyIPAdmissionByHospitalId")]
        public int CreateNewBabyIPAdmissionByHospitalId([FromBody] IPAdmission iPAdmission)
        {
            int retValue = 0;
            long patSeqID = 0;
            int DoctorId = 0;
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
            DataTable dtResult = new DataTable();
            PatientView model = new PatientView();
            List<Patient> PatResult = new List<Patient>();
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                if (iPAdmission != null)
                {
                    string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                    if (Timezoneid == "" || Timezoneid == null)
                        Timezoneid = "India Standard Time";
                    string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);

                    dtResult = _patientRepo.GetPatientByID(iPAdmission.HIS_MOTHERID, HospitalID);
                    if (dtResult.Rows.Count > 0)
                    {
                        if (iPAdmission.lstBabyPatient.Count > 0)
                        {
                            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                            long ClinicID = logins[0].ClinicID;
                            List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("PatientID", ClinicID, HospitalID);
                            string NameSpace = _patientRepo.GetNameSpace("PatientID");
                            if(lstConfig.Count > 0)
                            {
                                for (int b = 0; b < iPAdmission.lstBabyPatient.Count; b++)
                                {
                                    Patient patient = new Patient();
                                    byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                                    lstConfig = _patientRepo.GetClinicConfigTimeStamp("PatientID", ClinicID, HospitalID, LastTimeStamp);

                                    if (lstConfig.Count > 0)
                                    {
                                        long MaxCount = lstConfig[0].MaxCount + 1;
                                        patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
                                    }
                                    else
                                    {
                                        lstConfig = _patientRepo.GetClinicConfigByID("PatientID", ClinicID, HospitalID);
                                        long MaxCount = lstConfig[0].MaxCount + 1;
                                        patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
                                    }
                                    patient.FirstName = iPAdmission.lstBabyPatient[b].PATIENT_NAME;
                                    patient.SecondName = "";
                                    patient.Gender = iPAdmission.lstBabyPatient[b].Gender;
                                    string DOB = iPAdmission.BirthDate;
                                    if (!string.IsNullOrWhiteSpace(iPAdmission.BirthDate))
                                    {
                                        DateTime ageDate = DateTime.Now;
                                        DateTime dob1 = getDataformat(iPAdmission.BirthDate, ageDate);
                                        patient.BirthDate = dob1;
                                    }
                                    patient.PhoneNumber = Convert.ToString(dtResult.Rows[0]["PhoneNumber"]);
                                    patient.MobileNumber = Convert.ToInt64(dtResult.Rows[0]["MobileNumber"]);
                                    patient.Email = Convert.ToString(dtResult.Rows[0]["Email"]);
                                    patient.RelationType = Convert.ToString(dtResult.Rows[0]["RelationType"]);
                                    patient.RelationName = Convert.ToString(dtResult.Rows[0]["RelationName"]);
                                    patient.PatientAddress1 = Convert.ToString(dtResult.Rows[0]["PatientAddress1"]);
                                    patient.PatientAddress2 = Convert.ToString(dtResult.Rows[0]["PatientAddress2"]);
                                    patient.City = Convert.ToInt32(dtResult.Rows[0]["City"]);
                                    patient.State = Convert.ToInt32(dtResult.Rows[0]["State"]);
                                    patient.Country = Convert.ToInt32(dtResult.Rows[0]["Country"]);
                                    patient.CityCode = dtResult.Rows[0]["CityCode"].ToString();
                                    patient.CountryCode = dtResult.Rows[0]["CountryCode"].ToString();
                                    patient.RefferdBy = Convert.ToInt32(dtResult.Rows[0]["RefferdBy"]);
                                    patient.RefferalType = Convert.ToInt32(dtResult.Rows[0]["RefferalType"]);
                                    patient.MaritalStatus = null;
                                    patient.Nationality = Convert.ToInt32(dtResult.Rows[0]["Nationality"]);
                                    patient.Occupation = Convert.ToInt32(dtResult.Rows[0]["Occupation"]);
                                    patient.IDcardNumber = Convert.ToString(dtResult.Rows[0]["IDcardNumber"]);
                                    patient.IDCardType = Convert.ToInt32(dtResult.Rows[0]["IDCardType"]);
                                    if (!string.IsNullOrWhiteSpace(dtResult.Rows[0]["BloodGroup"].ToString()))
                                        patient.BloodGroup = Convert.ToInt32(dtResult.Rows[0]["BloodGroup"].ToString());
                                    patient.Area = Convert.ToString(dtResult.Rows[0]["Area"]);
                                    patient.Title = null;
                                    patient.ClinicID = Convert.ToInt64(dtResult.Rows[0]["ClinicID"]);
                                    patient.AadharNo = null;
                                    patient.Passport = null;
                                    patient.IsPhotoPresent = false;
                                    patient.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                    patient.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                    patient.CreatedUser = HttpContext.Session.GetString("Userseqid");
                                    patient.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                                    patient.HospitalID = HttpContext.Session.GetString("Hospitalid");
                                    patient.IsActive = true;

                                    List<Patient> IsPatientIDExists = _patientRepo.IsPatientIDExists(patient.PatientID, HospitalID);
                                    if (IsPatientIDExists.Count > 0)
                                    {
                                        lstConfig = _patientRepo.GetClinicConfigByID("PatientID", ClinicID, HospitalID);
                                        long MaxCount = lstConfig[0].MaxCount + 1;
                                        patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
                                    }

                                    bool isSuccess = _patientRepo.CreateNewPatient(patient);

                                    if (isSuccess)
                                    {
                                        _patientRepo.UpdateMaxPatientID(HospitalID);
                                        iPAdmission.HIS_PatientID = patient.PatientID;
                                        DateTime dtFrom = DateTime.Now;
                                        string IPDateTime = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                                        int IPAdmissionId = _iPAdmissionRepo.GetIPAdmissionIdByHospitalId(HospitalID);
                                        int AdmissionId = IPAdmissionId + 1;
                                        iPAdmission.HIS_Pat_AdmissionID = AdmissionId;
                                        iPAdmission.HIS_BabyWeight = iPAdmission.lstBabyPatient[b].HIS_BabyWeight;
                                        iPAdmission.HIS_DELIVERY_TYPE = iPAdmission.lstBabyPatient[b].HIS_DELIVERY_TYPE;
                                        iPAdmission.HIS_DELIVERY_TIME = iPAdmission.lstBabyPatient[b].HIS_DELIVERY_TIME;
                                        iPAdmission.HIS_AdmitDtTime = IPDateTime;
                                        iPAdmission.CreatedDateTime = IPDateTime;
                                        iPAdmission.HIS_IS_DISCHARGE = false;
                                        iPAdmission.HospitalID = HospitalID;
                                        long BedId = iPAdmission.HIS_AdmitBedID;
                                        LastTimeStamp = lstConfig[0].LastTimeStamp;
                                        lstConfig = _patientRepo.GetClinicConfigTimeStamp("IPAdmission", ClinicID, HospitalID, LastTimeStamp);
                                        string CodeNameSpace = _patientRepo.GetNameSpace("IPAdmission");  
                                        if (lstConfig.Count > 0)
                                        {
                                            long MaxCount = lstConfig[0].MaxCount + 1;
                                            iPAdmission.AdmissionID = lstConfig[0].Prefix + CodeNameSpace + MaxCount; 
                                        }
                                        else
                                        {
                                            lstConfig = _patientRepo.GetClinicConfigByID("IPAdmission", ClinicID, HospitalID);
                                            long MaxCount = lstConfig[0].MaxCount + 1;
                                            iPAdmission.AdmissionID = lstConfig[0].Prefix + CodeNameSpace + MaxCount;
                                        }
                                        iPAdmission.ClinicID = ClinicID;
                                        retValue = _iPAdmissionRepo.CreateNewIpAdmissionByHospitalId(iPAdmission);

                                        if (retValue > 0)
                                        {
                                            int UValue = _iPAdmissionRepo.UpdateAdmitIdByHospitalId(AdmissionId, HospitalID);
                                            string BedStatus = "ADMITTED";
                                            lstResult = _iPAdmissionRepo.GetBedStatusIdByBedStatus(BedStatus);
                                            int bedStatusId = lstResult[0].HIS_BEDSTATUSID;
                                            int Value = _iPAdmissionRepo.UpdateBedStatusByBedId(bedStatusId, BedId, HospitalID);
                                            string HIS_IP_BED_INDATE = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("yyyy-MM-dd");
                                            string HIS_IP_BED_INTIME = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("HH:mm:ss");
                                            iPAdmission.HIS_IP_BED_INDATE = HIS_IP_BED_INDATE;
                                            iPAdmission.HIS_IP_BED_INTIME = HIS_IP_BED_INTIME;
                                            iPAdmission.HIS_IP_BED_PRIMARY = true;
                                            iPAdmission.HIS_IP_IS_BEDMOVEMENT_Active = true;
                                            iPAdmission.CreatedUser = UserID;
                                            //int Values = _iPAdmissionRepo.CreateNewIPBedMovement(iPAdmission);

                                            dtResult = _patientRepo.GetPatientByID(iPAdmission.HIS_MOTHERID, HospitalID);
                                            model.PatSeqID = patient.PatSeqID;
                                            model.PatientID = patient.PatientID;
                                            model.FirstName = patient.FirstName;
                                            model.SecondName = patient.SecondName;
                                            model.Gender = patient.Gender;
                                            model.BirthDate = patient.BirthDate.ToString();
                                            model.PhoneNumber = patient.PhoneNumber;
                                            model.MobileNumber = patient.MobileNumber;
                                            model.Email = patient.Email;
                                            model.RelationName = patient.RelationName;
                                            model.RelationType = patient.RelationType;
                                            model.PatientAddress1 = patient.PatientAddress1;
                                            model.PatientAddress2 = patient.PatientAddress2;
                                            model.City = Convert.ToInt32(dtResult.Rows[0]["City"]);
                                            model.CityName = Convert.ToString(dtResult.Rows[0]["CityName"]);
                                            model.State = Convert.ToInt32(dtResult.Rows[0]["State"]);
                                            model.Country = Convert.ToInt32(dtResult.Rows[0]["Country"]);
                                            model.DeptID = null;
                                            model.DoctorID = iPAdmission.HIS_Admit_DrID;
                                            model.ClinicID = Convert.ToInt64(dtResult.Rows[0]["ClinicID"]);
                                            model.CityCode = dtResult.Rows[0]["CityCode"].ToString();
                                            model.CountryCode = dtResult.Rows[0]["CountryCode"].ToString();
                                            model.SpecialityID = Convert.ToInt64(dtResult.Rows[0]["SpecialityID"].ToString());
                                            model.RefferdBy = Convert.ToInt32(dtResult.Rows[0]["RefferdBy"]);
                                            model.MaritalStatus = null;
                                            model.Nationality = Convert.ToInt32(dtResult.Rows[0]["Nationality"]);
                                            model.IDcardNumber = null;
                                            model.IDCardType = null;
                                            model.Occupation = null;
                                            model.Area = Convert.ToString(dtResult.Rows[0]["Area"]);
                                            model.RefferalType = Convert.ToInt32(dtResult.Rows[0]["RefferalType"]);
                                            model.Title = null;
                                            model.AadharNo = null;
                                            model.Passport = null;
                                            model.BloodGroup = 0;
                                            model.AgeYear = 0;
                                            model.AgeMonth = 0;
                                            model.AgeDay = iPAdmission.AgeDay;
                                            model.PatientTypeID = Convert.ToInt32(dtResult.Rows[0]["PatientTypeID"]);
                                            long PatSeqID = patient.PatSeqID;

                                            PatResult = _iPAdmissionRepo.GetPatientVisitDate(PatSeqID);
                                            PatientRegistrationDetails details = new PatientRegistrationDetails();
                                            if (PatResult.Count() > 0)
                                            {
                                                if (dtResult.Rows.Count > 0)
                                                    details.PatSeqID = PatSeqID;
                                                details.DoctorID = Convert.ToInt32(dtResult.Rows[0]["DoctorID"]); ;
                                                details.VisitID = _patientRepo.GetVisitid(details.PatSeqID, details.DoctorID);
                                                if (model.AgeYear != null)
                                                    details.AgeYear = (int)model.AgeYear;
                                                if (model.AgeMonth != null)
                                                    details.AgeMonth = (int)model.AgeMonth;
                                                if (model.AgeDay != null)
                                                    details.AgeDay = (int)model.AgeDay;
                                                if (model.DeptID != null)
                                                    details.DeptID = (int)model.DeptID;
                                                if (model.SpecialityID != 0)
                                                    details.SpecialityID = model.SpecialityID;
                                                details.ClinicID = model.ClinicID;
                                                details.RefferdBy = model.RefferdBy;
                                                details.DoctorID = (int)model.DoctorID;
                                                details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                                details.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                                                details.IsActive = true;
                                                details.HIS_PatType = 1;
                                                details.PatientTypeID = model.PatientTypeID;
                                                int result = _patientRepo.UpdateVist(details);
                                            }
                                            else
                                            {

                                                //if (dtResult.Rows.Count > 0)
                                                //    patSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);

                                                details.PatSeqID = PatSeqID;
                                                details.VisitID = Common.CommonSetting.generateStudyID();
                                                details.VisitDatetime = IPDateTime;
                                                if (model.AgeYear != null)
                                                    details.AgeYear = (int)model.AgeYear;
                                                if (model.AgeMonth != null)
                                                    details.AgeMonth = (int)model.AgeMonth;
                                                if (model.AgeDay != null)
                                                    details.AgeDay = (int)model.AgeDay;
                                                if (model.DoctorID != null)
                                                    details.DoctorID = (int)model.DoctorID;
                                                details.PatientID = model.PatientID;
                                                details.DeptID = 0;
                                                details.SpecialityID = 0;
                                                details.RefferdBy = model.RefferdBy;
                                                details.ClinicID = model.ClinicID;
                                                details.Status = "Checked-In";
                                                details.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                                details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                                details.CreatedUser = HttpContext.Session.GetString("Userseqid");
                                                details.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                                                details.HIS_VisitID = model.HIS_VisitID;
                                                details.HIS_DocID = 0;
                                                details.HIS_DeptID = 0;
                                                details.IsActive = true;
                                                details.HIS_PatType = 1;
                                                details.PatientTypeID = model.PatientTypeID;
                                                int result = _patientRepo.CreateNewVist(details);
                                                //string DoctorName = _patientRepo.GetDoctorNameByID((long)model.DoctorID);
                                                PatientAppointment appointment = new PatientAppointment
                                                {
                                                    DoctorID = 0,
                                                    HospitalID = Convert.ToInt64(model.HospitalID),
                                                    PatientSeqID = patSeqID,
                                                    SlotId = 0,
                                                    ConsultationType = "Directconsultation",
                                                    Status = 2,
                                                    CallDuration = "",
                                                    IsAppointmentEnd = false,
                                                    CreatedDate = timezoneUtility.Gettimezone(Timezoneid),
                                                    ModifiedDate = timezoneUtility.Gettimezone(Timezoneid),
                                                    CreateUserID = HttpContext.Session.GetString("Userseqid"),
                                                    ModifiedUser = HttpContext.Session.GetString("Userseqid"),
                                                    VisitID = details.VisitID
                                                };
                                                int rowaffceted = _patientAppointmentRepo.CreateNewAppinntment(appointment);
                                                string EventName = "Patient Visit Created and UHID-" + model.PatientID;
                                                CreateEventManagemnt(EventName);
                                            }
                                        }
                                    }

                                }
                            }                          
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        [HttpGet("GetInsuranceCompanyByHospital")]
        public List<GroupMaster> GetInsuranceCompanyByHospital()
        {
            List<GroupMaster> lstResult = new List<GroupMaster>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _groupRepo.GetInsuranceCompanyByHospital(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetHolderReleation")]
        public List<HolderReleationInfo> GetHolderReleation()
        {
            List<HolderReleationInfo> lstResult = new List<HolderReleationInfo>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _iPAdmissionRepo.GetHolderReleation();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetNonCompanyPatient")]
        public JsonResult GetNonCompanyPatient(string SearchTerm, long ClinicID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

            int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            ClinicID = logins[0].ClinicID;// add userseqid ticket no 225


            List<IPAdmission> lstPatient = null;
            try
            {
                if (SearchTerm == null)
                    SearchTerm = "";

                lstPatient = _iPAdmissionRepo.GetNonCompanyIPPatient(SearchTerm, HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }

        [HttpGet("CheckBedOccupiedOrNot")]
        public List<IPAdmission> CheckBedOccupiedOrNot(string AdmitDate, string AdmitTime, long bedId)
        {
            List<IPAdmission> lstResult = new List<IPAdmission>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _iPAdmissionRepo.CheckBedOccupiedOrNot(AdmitDate, AdmitTime, bedId, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpPost("ConvertToCompanyPatient")]
        public JsonResult ConvertToCompanyPatient([FromBody] PatientRegistrationDetails patientRegistrationDetails)
        {
            bool IsConverted = false;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (patientRegistrationDetails.AdmissionID > 0)
                {
                    long DtlSeqID = _patientRepo.UpdateCompanyInVisitByPatientID(patientRegistrationDetails);
                    if (DtlSeqID > 0)
                    {
                        IPAdmission iPAdmission = new IPAdmission
                        {
                            HIS_Pat_AdmissionID = patientRegistrationDetails.AdmissionID,
                            HIS_CompanyID = patientRegistrationDetails.GroupId,
                            HIS_IsCompany = true,
                            HospitalID = HospitalID
                        };

                        int result = _iPAdmissionRepo.ConvertIPAdmissionToCompany(iPAdmission);
                        if (result > 0)
                        {
                            IsConverted = true;
                            IPOrderDtl iPOrderDtl = new IPOrderDtl();
                            iPOrderDtl.CompanyID = patientRegistrationDetails.GroupId;
                            iPOrderDtl.IsCompany = true;
                            iPOrderDtl.HIS_IP_PatAdmissionID = patientRegistrationDetails.AdmissionID;

                            _orderRepo.ConvertToCompanyIPOrderByAdmitID(iPOrderDtl, HospitalID);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(IsConverted);
        }
        [HttpPost("UpdateInsurancePatientByHospitalId")]
        public JsonResult UpdateInsurancePatientByHospitalId([FromBody] IPAdmission iPAdmission)
        {
            bool IsConverted = false;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (iPAdmission.HIS_Pat_AdmissionID > 0)
                {
                    DateTime dtFrom = DateTime.Now;
                    string IPDateTime = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");

                    if (!string.IsNullOrWhiteSpace(iPAdmission.His_InsuranceExpirydate))
                    {
                        iPAdmission.His_InsuranceExpirydate = CommonSetting.getDataformat(iPAdmission.His_InsuranceExpirydate, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        iPAdmission.His_InsuranceExpirydate = string.Empty;
                    }
                    if (!string.IsNullOrWhiteSpace(iPAdmission.His_InsuranceAuthorisationDate))
                    {
                        iPAdmission.His_InsuranceAuthorisationDate = CommonSetting.getDataformat(iPAdmission.His_InsuranceAuthorisationDate, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                    }
                    else
                    {
                        iPAdmission.His_InsuranceAuthorisationDate = string.Empty;
                    }
                    int result = _iPAdmissionRepo.UpdateToInsuranceByAdmissionId(iPAdmission);
                    if (result > 0)
                    {
                        IsConverted = true;
                        IPOrderDtl iPOrderDtl = new IPOrderDtl();
                        iPOrderDtl.IsInsurance = true;
                        iPOrderDtl.InsuranceID = iPAdmission.HIS_InsuranceCompanyID;
                        iPOrderDtl.HIS_IP_PatAdmissionID = iPAdmission.HIS_Pat_AdmissionID;
                        _orderRepo.ConvertToInsuranceIPOrderByAdmitID(iPOrderDtl, HospitalID);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(IsConverted);
        }
        [HttpGet("GetCompanyPatinetByHospital")]
        public List<PatCompanyInfo> GetCompanyPatinetByHospital(string Search, long ClinicID)
        {
            List<PatCompanyInfo> lstResult = new List<PatCompanyInfo>();
            try
            { 
                if (Search == null)
                {
                    Search = "";
                }
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
                ClinicID = logins[0].ClinicID;// add userseqid ticket no 225

                lstResult = _iPAdmissionRepo.GetCompanyPatinetByHospital(HospitalID, Search, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetCompanyPatByPatientID")]
        public List<PatCompanyInfo> GetCompanyPatByPatientID(string PatientID)
        {
            List<PatCompanyInfo> lstResult = new List<PatCompanyInfo>();
            List<PatCompanyInfo> lstIPResult = new List<PatCompanyInfo>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));

                
                lstIPResult = _iPAdmissionRepo.GetIPCompanyPatByPatientID(HospitalID, PatientID, ClinicID);

                if (lstIPResult == null || lstIPResult.Count == 0)
                {
                    lstResult = _iPAdmissionRepo.GetCompanyPatByPatientID(HospitalID, PatientID, ClinicID);
                }
                else
                {
                    lstResult.AddRange(lstIPResult);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpPost("ChangeCompany")]
        public JsonResult ChangeCompany([FromBody] PatCompanyInfo patCompanyInfo)
        {
            string Result = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int VisitCount = _iPAdmissionRepo.UpdateCompanyChangesByVisit(patCompanyInfo);
                if (VisitCount > 0)
                {
                    Result = "Save Success";
                    int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                    int OrderCount = _iPAdmissionRepo.ChangeCompanyOrderByVisit(patCompanyInfo.VisitID, patCompanyInfo.GroupId, UserID);
                    if (patCompanyInfo.PatType.Equals("IP"))
                    {
                        int AdmitCount = _iPAdmissionRepo.ChangeCompanyByAdmitID(patCompanyInfo.AdmitID, true, patCompanyInfo.GroupId, HospitalID);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpPost("DirectPatient")]
        public JsonResult DirectPatient([FromBody] PatCompanyInfo patCompanyInfo)
        {
            string Result = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int VisitCount = _iPAdmissionRepo.UpdateCompanyChangesByVisit(patCompanyInfo);
                if (VisitCount > 0)
                {
                    Result = "Save Success";
                    int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                    int OrderCount = _iPAdmissionRepo.ChangeCompanyOrderByVisit(patCompanyInfo.VisitID, 0, UserID);
                    if (patCompanyInfo.PatType.Equals("IP"))
                    {
                        int AdmitCount = _iPAdmissionRepo.ChangeCompanyByAdmitID(patCompanyInfo.AdmitID, false, 0, HospitalID);
                        if (AdmitCount > 0)
                        {
                            List<CompanyIPorder> lstCompanyIPorder = _iPAdmissionRepo.GetCompanyIPorderByAdmitID(patCompanyInfo.AdmitID, HospitalID);
                            if (lstCompanyIPorder.Count > 0)
                            {
                                for (int count = 0; count < lstCompanyIPorder.Count; count++)
                                {
                                    int TestID = lstCompanyIPorder[count].HIS_IP_ORDER_TestID;
                                    decimal IPRate = lstCompanyIPorder[count].IPRate;
                                    int Qty = lstCompanyIPorder[count].HIS_IP_OrdQty;
                                    decimal RowTotal = Qty * IPRate;
                                    CompanyIPorder companyIPorder = new CompanyIPorder()
                                    {
                                        HIS_IP_ORDER_TestID = TestID,
                                        HIS_IP_OrdPrice = IPRate,
                                        HIS_IP_Ord_RowTotal = RowTotal,
                                        AdmitID = patCompanyInfo.AdmitID,
                                        HIS_IP_ORDERID = lstCompanyIPorder[count].HIS_IP_ORDERID,
                                        PH_Bill_no = lstCompanyIPorder[count].PH_Bill_no,
                                    };
                                    int IPOrderUpdate = _iPAdmissionRepo.UpdateCompanyIPorderDtlByAdmitID(companyIPorder, HospitalID);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(Result);
        }

        [HttpGet("GetPatientDeatilsByPatientID")]
        public JsonResult GetPatientDeatilsByPatientID(string PatientID)//, string PatType)
        {
            //List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            List<PatientInfo> lstResult = new List<PatientInfo>();
            long HospitalID = 0;
            try
            {
                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstResult = _drugFreeSearchRepo.GetIPPatientDetailsByPatID(PatientID, HospitalID,ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetIPSurgeonView")]
        public JsonResult GetIPSurgeonView(string FromDate, string ToDate, int HospitalID,string Search,string PatType, int PageIndex, int PageSize)
        {
            List<IPSurgeonview> lstResult = new();
            try
            {
                
                lstResult = _iPAdmissionRepo.GetIPSurgeonView( FromDate,  ToDate, HospitalID, Search, PatType,  PageIndex,  PageSize);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }


        [HttpGet("GetOPPatientDetails")]
        public JsonResult GetOPPatientDetails(string? startDate, string? endDate, long hospitalId, string FilterField, string FilterOperator, string FilterValue, string Search, string patientType, int pageNumber, int pageSize,
    string? sortColumn, string? sortOrder)
        {
            List<IPMOPPatient> lstResult = new();
            try
            {

                lstResult = _iPAdmissionRepo.GetOPPatientDetails(startDate, endDate, hospitalId,  FilterField,  FilterOperator,  FilterValue, Search, patientType, pageNumber, pageSize,
     sortColumn, sortOrder);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }




        [HttpGet("GetPatientTypeDetailsByPatientID")]
        public JsonResult GetPatientTypeDetailsByPatientID(string UHID)
        {
            List<IPSurgeonview> lstResult = new();
            try
            {

                lstResult = _iPAdmissionRepo.GetPatientTypeDetailsByPatientID(UHID);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }


        [HttpPost("CreateIPMNewBabyIPAdmissionByHospitalId")]
        public JsonResult CreateIPMNewBabyIPAdmissionByHospitalId([FromBody] IPAdmission iPAdmission)
        {
            int retValue = 0;
            long patSeqID = 0;
            int DoctorId = 0;
            DataTable dtResult = new DataTable();
            PatientView model = new PatientView();
            List<Patient> PatResult = new List<Patient>();
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<string> babyPatientIDs = new List<string>();
            long ClinicID = iPAdmission.ClinicID;
            long HospitalID = iPAdmission.HospitalID;
            int UserID = iPAdmission.CreatedUser;
          
            try
            {
                if (iPAdmission != null)
                {
                    string Timezoneid = iPAdmission.TimeZone;
                    if (Timezoneid == "" || Timezoneid == null)
                        Timezoneid = "India Standard Time";
                    string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);

                    dtResult = _patientRepo.GetPatientByID(iPAdmission.HIS_MOTHERID, HospitalID);
                    if (dtResult.Rows.Count > 0)
                    {
                        if (iPAdmission.lstBabyPatient.Count > 0)
                        {
                            List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("PatientID", ClinicID, HospitalID);
                            string NameSpace = _patientRepo.GetNameSpace("PatientID");
                            if (lstConfig.Count > 0)
                            {
                                for (int b = 0; b < iPAdmission.lstBabyPatient.Count; b++)
                                {
                                    Patient patient = new Patient();
                                    byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                                    lstConfig = _patientRepo.GetClinicConfigTimeStamp("PatientID", ClinicID, HospitalID, LastTimeStamp);

                                    if (lstConfig.Count > 0)
                                    {
                                        long MaxCount = lstConfig[0].MaxCount + 1;
                                        patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
                                    }
                                    else
                                    {
                                        lstConfig = _patientRepo.GetClinicConfigByID("PatientID", ClinicID, HospitalID);
                                        long MaxCount = lstConfig[0].MaxCount + 1;
                                        patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
                                    }
                                    patient.FirstName = iPAdmission.lstBabyPatient[b].PATIENT_NAME;
                                    patient.SecondName = "";
                                    patient.Gender = iPAdmission.lstBabyPatient[b].Gender;
                                    string DOB = iPAdmission.BirthDate;
                                    if (!string.IsNullOrWhiteSpace(iPAdmission.BirthDate))
                                    {
                                        DateTime ageDate = DateTime.Now;
                                        DateTime dob1 = getDataformat(iPAdmission.BirthDate, ageDate);
                                        patient.BirthDate = dob1;
                                    }
                                    patient.PhoneNumber = Convert.ToString(dtResult.Rows[0]["PhoneNumber"]);
                                    patient.MobileNumber = Convert.ToInt64(dtResult.Rows[0]["MobileNumber"]);
                                    patient.Email = Convert.ToString(dtResult.Rows[0]["Email"]);
                                    patient.RelationType = Convert.ToString(dtResult.Rows[0]["RelationType"]);
                                    patient.RelationName = Convert.ToString(dtResult.Rows[0]["RelationName"]);
                                    patient.PatientAddress1 = Convert.ToString(dtResult.Rows[0]["PatientAddress1"]);
                                    patient.PatientAddress2 = Convert.ToString(dtResult.Rows[0]["PatientAddress2"]);
                                    patient.City = Convert.ToInt32(dtResult.Rows[0]["City"]);
                                    patient.State = Convert.ToInt32(dtResult.Rows[0]["State"]);
                                    patient.Country = Convert.ToInt32(dtResult.Rows[0]["Country"]);
                                    patient.CityCode = dtResult.Rows[0]["CityCode"].ToString();
                                    patient.CountryCode = dtResult.Rows[0]["CountryCode"].ToString();
                                    patient.RefferdBy = Convert.ToInt32(dtResult.Rows[0]["RefferdBy"]);
                                    patient.RefferalType = Convert.ToInt32(dtResult.Rows[0]["RefferalType"]);
                                    patient.MaritalStatus = null;
                                    patient.Nationality = Convert.ToInt32(dtResult.Rows[0]["Nationality"]);
                                    patient.Occupation = Convert.ToInt32(dtResult.Rows[0]["Occupation"]);
                                    patient.IDcardNumber = Convert.ToString(dtResult.Rows[0]["IDcardNumber"]);
                                    patient.IDCardType = Convert.ToInt32(dtResult.Rows[0]["IDCardType"]);
                                    if (!string.IsNullOrWhiteSpace(dtResult.Rows[0]["BloodGroup"].ToString()))
                                        patient.BloodGroup = Convert.ToInt32(dtResult.Rows[0]["BloodGroup"].ToString());
                                    patient.Area = Convert.ToString(dtResult.Rows[0]["Area"]);
                                    patient.Title = null;
                                    patient.ClinicID = Convert.ToInt64(dtResult.Rows[0]["ClinicID"]);
                                    patient.AadharNo = null;
                                    patient.Passport = null;
                                    patient.IsPhotoPresent = false;
                                    patient.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                    patient.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                    patient.CreatedUser = UserID.ToString();
                                    patient.ModifiedUser = UserID.ToString();
                                    patient.HospitalID = HospitalID.ToString();
                                    patient.IsActive = true;

                                    List<Patient> IsPatientIDExists = _patientRepo.IsPatientIDExists(patient.PatientID, HospitalID);
                                    if (IsPatientIDExists.Count > 0)
                                    {
                                        lstConfig = _patientRepo.GetClinicConfigByID("PatientID", ClinicID, HospitalID);
                                        long MaxCount = lstConfig[0].MaxCount + 1;
                                        patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
                                    }

                                    bool isSuccess = _patientRepo.CreateNewPatient(patient);

                                    if (isSuccess)
                                    {
                                        babyPatientIDs.Add(patient.PatientID);
                                        _patientRepo.UpdateMaxPatientID(HospitalID);
                                        iPAdmission.HIS_PatientID = patient.PatientID;
                                        DateTime dtFrom = DateTime.Now;
                                        string IPDateTime = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                                        int IPAdmissionId = _iPAdmissionRepo.GetIPAdmissionIdByHospitalId(HospitalID);
                                      
                                        int AdmissionId = IPAdmissionId + 1;
                                        iPAdmission.HIS_Pat_AdmissionID = AdmissionId;

                                        iPAdmission.HIS_BabyWeight = iPAdmission.lstBabyPatient[b].HIS_BabyWeight;
                                        iPAdmission.HIS_DELIVERY_TYPE = iPAdmission.lstBabyPatient[b].HIS_DELIVERY_TYPE;
                                        iPAdmission.HIS_DELIVERY_TIME = iPAdmission.lstBabyPatient[b].HIS_DELIVERY_TIME;
                                        iPAdmission.HIS_AdmitDtTime = IPDateTime;
                                        iPAdmission.CreatedDateTime = IPDateTime;
                                        iPAdmission.HIS_IS_DISCHARGE = false;
                                        iPAdmission.HospitalID = HospitalID;
                                        long BedId = iPAdmission.HIS_AdmitBedID;
                                        //LastTimeStamp = lstConfig[0].LastTimeStamp;
                                        //lstConfig = _patientRepo.GetClinicConfigTimeStamp("IPAdmission", ClinicID, HospitalID, LastTimeStamp);
                                        //string CodeNameSpace = _patientRepo.GetNameSpace("IPAdmission");
                                        //if (lstConfig.Count > 0)
                                        //{
                                        //    long MaxCount = lstConfig[0].MaxCount + 1;
                                        //    iPAdmission.AdmissionID = lstConfig[0].Prefix + CodeNameSpace + MaxCount;
                                        //}
                                        //else
                                        //{
                                        //    lstConfig = _patientRepo.GetClinicConfigByID("IPAdmission", ClinicID, HospitalID);
                                        //    long MaxCount = lstConfig[0].MaxCount + 1;
                                        //    iPAdmission.AdmissionID = lstConfig[0].Prefix + CodeNameSpace + MaxCount;
                                        //}
                                        iPAdmission.AdmissionID = iPAdmission.lstBabyPatient[b].AdmissionID;
                                        iPAdmission.ClinicID = ClinicID;
                                        retValue = _iPAdmissionRepo.CreateNewIpAdmissionByHospitalId(iPAdmission);

                                        if (retValue > 0)
                                        {
                                            int UValue = _iPAdmissionRepo.UpdateAdmitIdByHospitalId(AdmissionId, HospitalID);
                                            string BedStatus = "ADMITTED";
                                            lstResult = _iPAdmissionRepo.GetBedStatusIdByBedStatus(BedStatus);
                                            int bedStatusId = lstResult[0].HIS_BEDSTATUSID;
                                            int Value = _iPAdmissionRepo.UpdateBedStatusByBedId(bedStatusId, BedId, HospitalID);
                                            string HIS_IP_BED_INDATE = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("yyyy-MM-dd");
                                            string HIS_IP_BED_INTIME = CommonSetting.getDataformat(iPAdmission.HIS_AdmitDtTime, dtFrom).ToString("HH:mm:ss");
                                            iPAdmission.HIS_IP_BED_INDATE = HIS_IP_BED_INDATE;
                                            iPAdmission.HIS_IP_BED_INTIME = HIS_IP_BED_INTIME;
                                            iPAdmission.HIS_IP_BED_PRIMARY = true;
                                            iPAdmission.HIS_IP_IS_BEDMOVEMENT_Active = true;
                                            iPAdmission.CreatedUser = UserID;
                                            //int Values = _iPAdmissionRepo.CreateNewIPBedMovement(iPAdmission);

                                            dtResult = _patientRepo.GetPatientByID(iPAdmission.HIS_MOTHERID, HospitalID);
                                            model.PatSeqID = patient.PatSeqID;
                                            model.PatientID = patient.PatientID;
                                            model.FirstName = patient.FirstName;
                                            model.SecondName = patient.SecondName;
                                            model.Gender = patient.Gender;
                                            model.BirthDate = patient.BirthDate.ToString();
                                            model.PhoneNumber = patient.PhoneNumber;
                                            model.MobileNumber = patient.MobileNumber;
                                            model.Email = patient.Email;
                                            model.RelationName = patient.RelationName;
                                            model.RelationType = patient.RelationType;
                                            model.PatientAddress1 = patient.PatientAddress1;
                                            model.PatientAddress2 = patient.PatientAddress2;
                                            model.City = Convert.ToInt32(dtResult.Rows[0]["City"]);
                                            model.CityName = Convert.ToString(dtResult.Rows[0]["CityName"]);
                                            model.State = Convert.ToInt32(dtResult.Rows[0]["State"]);
                                            model.Country = Convert.ToInt32(dtResult.Rows[0]["Country"]);
                                            model.DeptID = null;
                                            model.DoctorID = iPAdmission.HIS_Admit_DrID;
                                            model.ClinicID = Convert.ToInt64(dtResult.Rows[0]["ClinicID"]);
                                            model.CityCode = dtResult.Rows[0]["CityCode"].ToString();
                                            model.CountryCode = dtResult.Rows[0]["CountryCode"].ToString();
                                            model.SpecialityID = Convert.ToInt64(dtResult.Rows[0]["SpecialityID"].ToString());
                                            model.RefferdBy = Convert.ToInt32(dtResult.Rows[0]["RefferdBy"]);
                                            model.MaritalStatus = null;
                                            model.Nationality = Convert.ToInt32(dtResult.Rows[0]["Nationality"]);
                                            model.IDcardNumber = null;
                                            model.IDCardType = null;
                                            model.Occupation = null;
                                            model.Area = Convert.ToString(dtResult.Rows[0]["Area"]);
                                            model.RefferalType = Convert.ToInt32(dtResult.Rows[0]["RefferalType"]);
                                            model.Title = null;
                                            model.AadharNo = null;
                                            model.Passport = null;
                                            model.BloodGroup = 0;
                                            model.AgeYear = 0;
                                            model.AgeMonth = 0;
                                            model.AgeDay = iPAdmission.AgeDay;
                                            model.PatientTypeID = Convert.ToInt32(dtResult.Rows[0]["PatientTypeID"]);
                                            long PatSeqID = patient.PatSeqID;

                                            PatResult = _iPAdmissionRepo.GetPatientVisitDate(PatSeqID);
                                            PatientRegistrationDetails details = new PatientRegistrationDetails();
                                            if (PatResult.Count() > 0)
                                            {
                                                if (dtResult.Rows.Count > 0)
                                                    details.PatSeqID = PatSeqID;
                                                details.DoctorID = Convert.ToInt32(dtResult.Rows[0]["DoctorID"]); ;
                                                details.VisitID = _patientRepo.GetVisitid(details.PatSeqID, details.DoctorID);
                                                if (model.AgeYear != null)
                                                    details.AgeYear = (int)model.AgeYear;
                                                if (model.AgeMonth != null)
                                                    details.AgeMonth = (int)model.AgeMonth;
                                                if (model.AgeDay != null)
                                                    details.AgeDay = (int)model.AgeDay;
                                                if (model.DeptID != null)
                                                    details.DeptID = (int)model.DeptID;
                                                if (model.SpecialityID != 0)
                                                    details.SpecialityID = model.SpecialityID;
                                                details.ClinicID = model.ClinicID;
                                                details.RefferdBy = model.RefferdBy;
                                                details.DoctorID = (int)model.DoctorID;
                                                details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                                details.ModifiedUser = UserID.ToString();
                                                details.IsActive = true;
                                                details.HIS_PatType = 1;
                                                details.PatientTypeID = model.PatientTypeID;
                                                int result = _patientRepo.UpdateVist(details);
                                            }
                                            else
                                            {

                                                //if (dtResult.Rows.Count > 0)
                                                //    patSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);

                                                details.PatSeqID = PatSeqID;
                                                details.VisitID = Common.CommonSetting.generateStudyID();
                                                details.VisitDatetime = IPDateTime;
                                                if (model.AgeYear != null)
                                                    details.AgeYear = (int)model.AgeYear;
                                                if (model.AgeMonth != null)
                                                    details.AgeMonth = (int)model.AgeMonth;
                                                if (model.AgeDay != null)
                                                    details.AgeDay = (int)model.AgeDay;
                                                if (model.DoctorID != null)
                                                    details.DoctorID = (int)model.DoctorID;
                                                details.PatientID = model.PatientID;
                                                details.DeptID = 0;
                                                details.SpecialityID = 0;
                                                details.RefferdBy = model.RefferdBy;
                                                details.ClinicID = model.ClinicID;
                                                details.Status = "Checked-In";
                                                details.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                                details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                                                details.CreatedUser = UserID.ToString();
                                                details.ModifiedUser = UserID.ToString();
                                                details.HIS_VisitID = model.HIS_VisitID;
                                                details.HIS_DocID = 0;
                                                details.HIS_DeptID = 0;
                                                details.IsActive = true;
                                                details.HIS_PatType = 1;
                                                details.PatientTypeID = model.PatientTypeID;
                                                int result = _patientRepo.CreateNewVist(details);
                                                //string DoctorName = _patientRepo.GetDoctorNameByID((long)model.DoctorID);
                                                PatientAppointment appointment = new PatientAppointment
                                                {
                                                    DoctorID = 0,
                                                    HospitalID = Convert.ToInt64(model.HospitalID),
                                                    PatientSeqID = patSeqID,
                                                    SlotId = 0,
                                                    ConsultationType = "Directconsultation",
                                                    Status = 2,
                                                    CallDuration = "",
                                                    IsAppointmentEnd = false,
                                                    CreatedDate = timezoneUtility.Gettimezone(Timezoneid),
                                                    ModifiedDate = timezoneUtility.Gettimezone(Timezoneid),
                                                    CreateUserID = UserID.ToString(),
                                                    ModifiedUser = UserID.ToString(),
                                                    VisitID = details.VisitID
                                                };
                                                int rowaffceted = _patientAppointmentRepo.CreateNewAppinntment(appointment);
                                                string EventName = "Patient Visit Created and UHID-" + model.PatientID;
                                                CreateEventManagemnt(EventName);
                                            }
                                        }
                                    }

                                }
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new
            {
                PatientID = babyPatientIDs,
                Message = retValue > 0 ? "Patient admitted successfully." : null
            });
        }

    }
}
