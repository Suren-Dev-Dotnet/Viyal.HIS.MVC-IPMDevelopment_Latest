using BizLayer.Domain;
using BizLayer.Domain.EVitalRx.Request;
using BizLayer.Domain.EVitalRx.Response;
using BizLayer.Interface;
using BizLayer.Repo;
using BizLayer.Utilities;
using Dapper;
using Emr_web.Common;
using Emr_web.Models;
using Microsoft.AspNetCore.Mvc;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using Syncfusion.EJ2.Base;
using Syncfusion.EJ2.Navigations;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using Windows.ApplicationModel.Payments;



using Microsoft.EntityFrameworkCore;
using Viyal.HIS.DataAccess.Context.DataSource;
using Viyal.HIS.DataAccess.Context.Entities.WhatsApp;
using Viyal.HIS.DataAccess.Context.SQL;
using Viyal.HIS.Core.Constants;
using Viyal.HIS.Resource;
using Viyal.HIS.MVC.Models;
using Org.BouncyCastle.Asn1.Ocsp;



// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Viyal.HIS.MVC.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ASRPatientController : ControllerBase
    {



        private readonly IHttpContextAccessor accessor;
        private IPatientRepo _patientRepo;
        private IHISPatientRepo _HISPatientRepo;
        private IErrorlog _errorlog;
        private IHospitalRepo _hospitalRepo;
        private ICountryRepo _countryRepo;
        private IStateRepo _stateRepo;
        private ICityRepo _cityRepo;
        private IEmrRepo _emrRepo;
        private IMobileUserRepo _mobileUserRepo;
        private IPatientAppointmentRepo _patientAppointmentRepo;
        private IDrugMastersRepo _drugMasterRepo;
        private IDoctorRepo _doctorRepo;
        private IConfiguration _configuration;
        private ICorporateMasterRepo _corporateMasterRepo;
        private readonly IOrderRepo _orderRepo;
        private readonly ILabsetupRepo _labsetupRepo;
        private readonly IBedMasterRepo _bedMasterRepo;
        private readonly IFinalBillRepo _finalBillRepo;
        private ICashBillRepo _cashBillRepo;
        private readonly IEVitalRxRepo _eVitalRxRepo;
        private readonly IEmrSqlDataSource _context;
        private IUserRoleRepo _userRoleRepo;
        public IFormFileCollection PatientPhoto { get; set; }

        public ASRPatientController(IHttpContextAccessor httpContextAccessor, IDBConnection iDBConnection, IPatientRepo patientRepo,
       IHISPatientRepo HISPatientRepo, IErrorlog errorlog, IHospitalRepo hospitalRepo, ICountryRepo countryRepo,
       IStateRepo stateRepo, ICityRepo cityRepo, IEmrRepo emrRepo, IMobileUserRepo mobileUserRepo,
       IPatientAppointmentRepo patientAppointmentRepo, IDrugMastersRepo drugMastersRepo, IDoctorRepo doctorRepo,
       IConfiguration configuration, ICorporateMasterRepo corporateMasterRepo, IOrderRepo orderRepo, ILabsetupRepo labsetupRepo,
       IBedMasterRepo bedMasterRepo, IFinalBillRepo finalBillRepo, ICashBillRepo cashBillRepo, IEVitalRxRepo eVitalRxRepo, IUserRoleRepo userRoleRepo, IEmrSqlDataSource context)
        {
            _patientRepo = patientRepo;
            _HISPatientRepo = HISPatientRepo;
            _errorlog = errorlog;
            _hospitalRepo = hospitalRepo;
            _countryRepo = countryRepo;
            _stateRepo = stateRepo;
            _cityRepo = cityRepo;
            _emrRepo = emrRepo;
            _orderRepo = orderRepo;
            _patientAppointmentRepo = patientAppointmentRepo;
            _mobileUserRepo = mobileUserRepo;
            _drugMasterRepo = drugMastersRepo;
            _doctorRepo = doctorRepo;
            _labsetupRepo = labsetupRepo;
            _bedMasterRepo = bedMasterRepo;
            _finalBillRepo = finalBillRepo;
            _configuration = configuration;
            _corporateMasterRepo = corporateMasterRepo;
            accessor = httpContextAccessor;
            _cashBillRepo = cashBillRepo;
            _eVitalRxRepo = eVitalRxRepo;
            _context = context;
            _userRoleRepo = userRoleRepo;
        }

        // GET: api/<ASRPatientController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<ASRPatientController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }




        [HttpPost("ASRInsertNewPatient")]
        // public async Task<IActionResult> ASRInsertNewPatient([FromBody] PatientView model)
        // public string GetNewOPASRBillOrder([FromBody] List<ASRPatientView> model)
        public async Task<IActionResult> ASRInsertNewPatient([FromBody] ASRPatientView model)

        {
            string UserSeqId = model.CreatedUser;
            long HospitalID = model.HospitalID;
            long ClinicID = model.ClinicID;
            string VisitID = model.VisitID;
           //tring StaffID = model.StaffID;


            //  long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            //string Timezoneid = HttpContext.Session.GetString("TimezoneID");
            //TimezoneUtility timezoneUtility = new TimezoneUtility();

            TimezoneUtility timezoneUtility = new TimezoneUtility();
            string Timezoneid = HttpContext.Session.GetString("TimezoneID");
            if (string.IsNullOrEmpty(Timezoneid))
                Timezoneid = "India Standard Time";


            try
            {
                Patient patient = new Patient();

                // Set PatientID
                if (string.IsNullOrWhiteSpace(model.PatientID))
                {
                    patient.PatientID = _patientRepo.AutoGenreationPatientID(HospitalID);
                    model.PatientID = patient.PatientID;
                }
                else
                {
                    patient.PatientID = model.PatientID;
                }

                // Basic info
                patient.FirstName = model.FirstName;
                patient.SecondName = model.SecondName;
                patient.Gender = model.Gender;
                patient.PhoneNumber = model.PhoneNumber;
                patient.MobileNumber = model.MobileNumber ?? 0;
                patient.Email = model.Email;
                patient.RelationType = model.RelationType;
                patient.RelationName = model.RelationName;
                patient.PatientAddress1 = model.PatientAddress1;
                patient.PatientAddress2 = model.PatientAddress2;
                patient.City = model.City ?? 0;
                patient.State = model.State ?? 0;
                patient.Country = model.Country ?? 0;
                patient.CityCode = model.CityCode;
                patient.CountryCode = model.CountryCode;
                patient.RefferdBy = model.RefferdBy;
                patient.RefferalType = model.RefferalType;
                patient.MaritalStatus = model.MaritalStatus;
                patient.Nationality = model.Nationality;
                patient.Occupation = model.Occupation;
                patient.IDcardNumber = model.IDcardNumber;
                patient.IDCardType = model.IDCardType;
                //patient.BloodGroup = model.BloodGroup;

                patient.BloodGroup = model.BloodGroup.HasValue ? model.BloodGroup.Value : 0;



                patient.Area = model.Area;
                patient.Title = model.Title;
                patient.ClinicID = model.ClinicID;
                patient.AadharNo = model.AadharNo;
                patient.Passport = model.Passport;
               // patient.IsPhotoPresent = model.IsPhotoPresent;

                patient.IsPhotoPresent = model.IsPhotoPresent ?? false;


                patient.WhatsAppNo = model.WhatsAppNo ?? 0;
                patient.HospitalID = HospitalID.ToString();// HttpContext.Session.GetString("Hospitalid");
                patient.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                patient.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                patient.CreatedUser = UserSeqId;//HttpContext.Session.GetString("Userseqid");
                patient.ModifiedUser = UserSeqId;// HttpContext.Session.GetString("Userseqid");
                patient.IsActive = true;

                // BirthDate logic
                if (!string.IsNullOrWhiteSpace(model.BirthDate))
                {
                    DateTime ageDate = DateTime.Now;
                    DateTime dob1 = getDataformat(model.BirthDate, ageDate);
                    patient.BirthDate = dob1;
                }

                // Check duplicate PatientID
                var existingPatients = _patientRepo.IsPatientIDExists(patient.PatientID, HospitalID);
                if (existingPatients.Count > 0)
                {
                    patient.PatientID = _patientRepo.AutoGenreationPatientID(HospitalID);
                    model.PatientID = patient.PatientID;
                }

                // Clinic config
                var lstConfig = _patientRepo.GetClinicConfigByID("PatientID", model.ClinicID, HospitalID);
                string NameSpace = _patientRepo.GetNameSpace("PatientID");

                //if (lstConfig.Count > 0)
                //{
                //    byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                //    lstConfig = _patientRepo.GetClinicConfigTimeStamp("PatientID", model.ClinicID, HospitalID, LastTimeStamp);

                //    long MaxCount = (lstConfig.Count > 0 ? lstConfig[0].MaxCount : lstConfig[0].MaxCount) + 1;
                //    patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
                //    model.PatientID = patient.PatientID;
                //}

                // Handle photo
                if (model.IsPhotoPresent ?? false)
                {
                    var photoBytes = HttpContext.Session.GetObjectFromJson<byte[]>("PatientPhotoByte");
                    if (photoBytes != null && photoBytes.Length > 0)
                    {
                        string uploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
                        var filePath = Path.Combine(uploadPath, patient.PatSeqID + "Photo.png");

                        if (System.IO.File.Exists(filePath))
                            System.IO.File.Delete(filePath);

                        System.IO.File.WriteAllBytes(filePath, photoBytes);

                        byte[] imageArray = System.IO.File.ReadAllBytes(filePath);
                        if (imageArray.Length > 0)
                        {
                            string base64Image = Convert.ToBase64String(imageArray);
                            patient.PatientPhoto = base64Image;
                        }
                    }
                }

                // EVitalRx integration
                var patientData = new PatientRequest
                {
                    First_name = patient.FirstName,
                    Last_name = patient.SecondName,
                    Gender = patient.Gender,
                    Mobile = patient.MobileNumber.ToString(),
                    Birthdate = patient.BirthDate,
                    Blood_group = patient.BloodGroup.ToString(),
                    Hospital_id = long.Parse(patient.HospitalID),
                    Clinic_id = patient.ClinicID
                };

                if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(patient.ClinicID))
                {
                    var patientDtls = await _eVitalRxRepo.GetPatient(patientData);

                    if (patientDtls != null && patientDtls.Data != null)
                    {
                        patient.EVitalRxPatientID = patientDtls.Data.FirstOrDefault()?.Patient_id;
                    }
                    else
                    {
                        var newPatientResp = await _eVitalRxRepo.AddPatient(patientData);
                        if (newPatientResp != null && newPatientResp.Data != null)
                        {
                            patient.EVitalRxPatientID = newPatientResp.Data.Patient_id;
                        }
                    }
                }

                // Insert patient
                bool isSuccess = _patientRepo.CreateNewPatient(patient);

                if (isSuccess)
                {
                    _patientRepo.UpdateMaxPatientID(HospitalID);

                    PatientRegistrationDetails details = new PatientRegistrationDetails
                    {
                        PatSeqID = patient.PatSeqID,
                        //VisitID = model.VisitID,// Common.CommonSetting.generateStudyID(),
                        VisitID = model.VisitID ?? "",                     

                        VisitDatetime = timezoneUtility.Gettimezone(Timezoneid),
                        VisitType = model.VisitType,
                        AgeYear = model.AgeYear ?? 0,
                        AgeMonth = model.AgeMonth ?? 0,
                        AgeDay = model.AgeDay ?? 0,
                        DoctorID = model.DoctorID ?? 0,
                        DeptID = model.DeptID ?? 0,
                        //SpecialityID = model.SpecialityID,
                        SpecialityID = model.SpecialityID.HasValue ? model.SpecialityID.Value : 0,


                        ClinicID = model.ClinicID,
                        Status = "Checked-In",
                        CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                        ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                        CreatedUser = patient.CreatedUser,
                        ModifiedUser = patient.ModifiedUser,
                        HIS_VisitID = model.HIS_VisitID,
                      //  HIS_DocID = model.HIS_DocID,

                        HIS_DocID = model.HIS_DocID.HasValue ? model.HIS_DocID.Value : 0,

                        HIS_DeptID = model.HIS_DeptID.HasValue ? model.HIS_DeptID.Value : 0,

                        //HIS_DeptID = model.HIS_DeptID,
                        RefferdBy = model.RefferdBy,
                        IsActive = true,
                        HIS_PatType = 0,
                        PatientTypeID = model.PatientTypeID,
                        //PRO = model.Pro,

                        PRO = model.Pro.HasValue ? model.Pro.Value : 0,
                        //GroupId = model.GroupId,
                        GroupId = model.GroupId.HasValue ? model.GroupId.Value : 0,


                        GroupName = model.GroupName,
                        //StaffID = model.StaffID,
                        StaffID = model.StaffID ?? "",
                       

                        StaffDepartment = model.StaffDepartment ?? "",
                       // StaffDepartmentID = model.StaffDepartmentID,
                        StaffDepartmentID = model.StaffDepartmentID.HasValue ? model.StaffDepartmentID.Value : 0,
                        StaffDesignation = model.StaffDesignation,
                       // StaffDesignationID = model.StaffDesignationID,
                        StaffDesignationID = model.StaffDesignationID.HasValue ? model.StaffDesignationID.Value : 0,
                        StaffAutorizedBy = model.StaffAutorizedBy,
                        StaffPhone = model.StaffPhone
                    };

                    _patientRepo.CreateNewVist(details);

                    string eventName = $"Patient Registration Success and UHID-{patient.PatientID}";

                    // Mobile user check
                    if (_mobileUserRepo.IsUserAlreadyExist(patient.MobileNumber))
                    {
                        MobileUserInfo userInfo = new MobileUserInfo
                        {
                            FirstName = $"{model.FirstName} {model.SecondName}",
                            Email = model.Email,
                            MobileNo = patient.MobileNumber,
                            IsActive = true,
                            UserType = "Patient",
                            City = model.CityName,
                            ZipCode = ""
                        };
                        _mobileUserRepo.CreateNewMobileUser(userInfo);
                    }

                    // Appointment
                    var mobileUser = _mobileUserRepo.GetMobileUserInfoByMobile(patient.MobileNumber);
                    string doctorName = model.DoctorID != null ? _patientRepo.GetDoctorNameByID((long)model.DoctorID) : "";

                    PatientAppointment appointment = new PatientAppointment
                    {
                        DoctorID = model.DoctorID ?? 0,
                        HospitalID = Convert.ToInt64(model.HospitalID),
                        PatientSeqID = mobileUser.UserSeqId,
                        SlotId = 0,
                        ConsultationType = "Directconsultation",
                        Status = 2,
                        CallDuration = "",
                        IsAppointmentEnd = false,
                        CreatedDate = timezoneUtility.Gettimezone(Timezoneid),
                        ModifiedDate = timezoneUtility.Gettimezone(Timezoneid),
                        CreateUserID = doctorName,
                        ModifiedUser = doctorName,
                        VisitID = details.VisitID
                    };

                    _patientAppointmentRepo.CreateNewAppinntment(appointment);

                    ASRCreateEventManagemnt(eventName);
                }

                return Ok(new { Message = "Patient inserted successfully", PatientID = patient.PatientID });
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return StatusCode(500, "An error occurred while inserting patient.");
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

        // POST api/<ASRPatientController>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}



        //[HttpPost]

        //[HttpPost("ASRPatientRegistration")]
        //public IActionResult ASRPatientRegistration([Bind] PatientView model)
        //{

        //    string PrintKSheet = "";
        //    string VisitType = "";
        //    long HospitalID = 0;
        //    long ClinicID = 0;
        //    string featuresName = "";
        //    try
        //    {
        //        HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
        //        List<HospitalMaster> lst = new List<HospitalMaster>();
        //        Patient patient = new Patient();
        //        //var files = HttpContext.Request.Form.Files;
        //        //PatientPhoto = files[0];
        //        if (model.PatientID == "" || model.PatientID == null)
        //        {
        //            VisitType = "New";
        //            model.VisitType = VisitType;
        //        }
        //        else
        //        {
        //            VisitType = "Follow";
        //            model.VisitType = VisitType;
        //        }

        //        //SavePatientPhotoInFolder();

        //        TimezoneUtility timezoneUtility = new TimezoneUtility();
        //        string Timezoneid = HttpContext.Session.GetString("TimezoneID");
        //        if (Timezoneid == "" || Timezoneid == null)
        //            Timezoneid = "India Standard Time";
        //        string CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //        string ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //        if (model.Country == null || model.Country == 0)
        //        {
        //            string Countryname = model.CountryName;
        //            string Countrycode = model.CountryCode;
        //            string Userid = HttpContext.Session.GetString("Userseqid");
        //            int CountrySeqId = _countryRepo.InsertnewCountry(Countryname, Countrycode, Userid, CreatedDatetime, ModifiedDatetime);
        //            model.Country = CountrySeqId;
        //        }
        //        if (model.State == null || model.State == 0)
        //        {
        //            string Statename = model.StateName;
        //            int CountryID = Convert.ToInt32(model.Country);
        //            string Userid = HttpContext.Session.GetString("Userseqid");
        //            int StateSeqId = _stateRepo.InsertnewState(Statename, CountryID, Userid, CreatedDatetime, ModifiedDatetime);
        //            model.State = StateSeqId;
        //        }
        //        if (model.City == null || model.City == 0)
        //        {
        //            string Cityname = model.CityName;
        //            int CountryID = Convert.ToInt32(model.Country);
        //            int StateID = Convert.ToInt32(model.State);
        //            string Userid = HttpContext.Session.GetString("Userseqid");
        //            int CitySeqId = _cityRepo.InsertnewCity(Cityname, CountryID, StateID, Userid, CreatedDatetime, ModifiedDatetime);
        //            model.City = Convert.ToInt32(CitySeqId);
        //        }
        //        if (model.GroupId > 0 && !string.IsNullOrEmpty(model.StaffDepartment) && !string.IsNullOrWhiteSpace(model.StaffDepartment))
        //        {
        //            model.StaffDepartment = model.StaffDepartment.ToUpper();
        //            model.StaffDepartmentID = 0;
        //            StaffDepartmentMaster staffDepartment = new StaffDepartmentMaster()
        //            {
        //                DepartmentName = model.StaffDepartment,
        //                CompanyID = model.GroupId,
        //                CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
        //                CreatedDatetime = CreatedDatetime,
        //                ClinicID = ClinicID,
        //                HospitalID = HospitalID
        //            };
        //            if (!_patientRepo.IsStaffDepartmentExists(staffDepartment, out long DepartmentID))
        //            {
        //                model.StaffDepartmentID = _patientRepo.CreateNewStaffDepartment(staffDepartment);
        //            }
        //            else if (DepartmentID > 0)
        //            {
        //                model.StaffDepartmentID = DepartmentID;
        //            }
        //        }
        //        if (model.GroupId > 0 && !string.IsNullOrEmpty(model.StaffDesignation) && !string.IsNullOrWhiteSpace(model.StaffDesignation))
        //        {
        //            model.StaffDesignation = model.StaffDesignation.ToUpper();
        //            model.StaffDesignationID = 0;
        //            StaffDesignationMaster staffDesignation = new StaffDesignationMaster()
        //            {
        //                DesignationName = model.StaffDesignation,
        //                CompanyID = model.GroupId,
        //                CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
        //                CreatedDatetime = CreatedDatetime,
        //                ClinicID = ClinicID,
        //                HospitalID = HospitalID
        //            };

        //            if (!_patientRepo.IsStaffDesignationExists(staffDesignation, out long DesignationID))
        //            {
        //                model.StaffDesignationID = _patientRepo.CreateNewStaffDesignation(staffDesignation);
        //            }
        //            else if (DesignationID > 0)
        //            {
        //                model.StaffDesignationID = DesignationID;
        //            }
        //        }
        //        //if (model.PatientTypeID == null)
        //        //{
        //        //    model.PatientTypeID = 1;
        //        //}
        //        if (model.RefferdBy != 0 && model.RefferdBy != null)
        //        {
        //            long ReferredID = _patientRepo.IsReferredByCorporate((int)model.RefferdBy);
        //            if (ReferredID > 0)
        //            {
        //                model.PatientTypeID = 2;
        //            }
        //            else
        //            {
        //                model.PatientTypeID = 1;
        //            }
        //        }
        //        else if (model.GroupId > 0)
        //        {
        //            model.PatientTypeID = 2;
        //        }
        //        else
        //        {
        //            model.PatientTypeID = 1;
        //        }

        //        if (!string.IsNullOrWhiteSpace(model.PatientID))
        //        {
        //            if (_patientRepo.IsPatientExists(model.PatientID, HospitalID))
        //            {
        //                if (!_patientRepo.IsRegTodayDocPatientExists(model.PatientID, (int)model.DoctorID, CreatedDatetime, ClinicID))
        //                    ASRInsertNewVisit(model);
        //            }
        //            else
        //            {
        //                ASRInsertNewPatient(model);
        //                TempData["Register"] = "Patient Create Success full";
        //            }
        //        }
        //        else
        //        {
        //            ASRInsertNewPatient(model);
        //            TempData["Register"] = "Patient Create Success full";
        //        }
        //        if (model.IsPrescription == true)
        //        {
        //            lst = _hospitalRepo.GetHospitalDetails(HospitalID);
        //            bool IsPrescription = lst[0].IsPrescription;
        //            ASRGetKShettPrint(model.PatientID, VisitType, IsPrescription);
        //        }
        //        else
        //        {
        //            accessor.HttpContext.Session.SetString("KSheetPrint", "");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }

        //    if (model.ToOrderScreen)
        //    {
        //        accessor.HttpContext.Session.SetString("PatientID", model.PatientID);
        //        accessor.HttpContext.Session.SetString("ToOrderScreen", "True");
        //    }
        //    else
        //    {
        //        accessor.HttpContext.Session.SetString("PatientID", "");
        //        accessor.HttpContext.Session.SetString("ToOrderScreen", "False");
        //    }

        //    List<PatientView> lstPatview = new List<PatientView>();
        //    List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();
        //    long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));

        //    lstPatview.Add(model);
        //    HttpContext.Session.SetObjectAsJsonLsit("PatientViewData", lstPatview.ToArray());
        //    lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);

        //    bool isWhatsappFeaturePresent = lstfeatures.Any(f => f.FeatureName == "Registration Whatsapp");

        //    if (isWhatsappFeaturePresent)
        //    {
        //        return RedirectToAction("WhatsappSend", "Patient");
        //    }
        //    else
        //    {
        //        return RedirectToAction("PatientRegistrationNew", "Patient");
        //    }


        //}




        //[HttpPost("ASRInsertNewPatient")]
        //public async Task<IActionResult> ASRInsertNewPatient([FromBody] PatientView model)
        ////private async void ASRInsertNewPatient(PatientView model)
        //{
        //    long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //    try
        //    {
        //        Patient patient = new Patient();
        //        PatientRequest PatientData = new PatientRequest();
        //        //PatientFamilyMemberRequest patientFamilyMemberRequest = new PatientFamilyMemberRequest();
        //        TimezoneUtility timezoneUtility = new TimezoneUtility();
        //        string Timezoneid = HttpContext.Session.GetString("TimezoneID");

        //        if (string.IsNullOrWhiteSpace(model.PatientID))
        //        {
        //            patient.PatientID = _patientRepo.AutoGenreationPatientID(HospitalID);
        //            model.PatientID = patient.PatientID;
        //        }
        //        else
        //            patient.PatientID = model.PatientID;
        //        patient.FirstName = model.FirstName;
        //        patient.SecondName = model.SecondName;
        //        patient.Gender = model.Gender;
        //        string DOB = model.BirthDate;
        //        if (!string.IsNullOrWhiteSpace(model.BirthDate))
        //        {
        //            DateTime ageDate = DateTime.Now;
        //            DateTime dob1 = getDataformat(model.BirthDate, ageDate);
        //            patient.BirthDate = dob1;
        //        }
        //        patient.PhoneNumber = model.PhoneNumber;
        //        if (model.MobileNumber != null)
        //            patient.MobileNumber = (long)model.MobileNumber;
        //        patient.Email = model.Email;
        //        patient.RelationType = model.RelationType;
        //        patient.RelationName = model.RelationName;
        //        patient.PatientAddress1 = model.PatientAddress1;
        //        patient.PatientAddress2 = model.PatientAddress2;
        //        if (model.City != null)
        //            patient.City = (int)model.City;
        //        if (model.State != null)
        //            patient.State = (int)model.State;
        //        if (model.Country != null)
        //            patient.Country = (int)model.Country;
        //        patient.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //        patient.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //        patient.CreatedUser = HttpContext.Session.GetString("Userseqid");
        //        patient.ModifiedUser = HttpContext.Session.GetString("Userseqid");
        //        patient.HospitalID = HttpContext.Session.GetString("Hospitalid");
        //        patient.IsActive = true;
        //        patient.CityCode = model.CityCode;
        //        patient.CountryCode = model.CountryCode;
        //        patient.RefferdBy = model.RefferdBy;
        //        patient.RefferalType = model.RefferalType;
        //        patient.MaritalStatus = model.MaritalStatus;
        //        patient.Nationality = model.Nationality;
        //        patient.Occupation = model.Occupation;
        //        patient.IDcardNumber = model.IDcardNumber;
        //        patient.IDCardType = model.IDCardType;
        //        patient.BloodGroup = model.BloodGroup;
        //        patient.Area = model.Area;
        //        patient.Title = model.Title;
        //        patient.ClinicID = model.ClinicID;
        //        patient.AadharNo = model.AadharNo;
        //        patient.Passport = model.Passport;
        //        patient.IsPhotoPresent = model.IsPhotoPresent;
        //        if (model.WhatsAppNo != null)
        //            patient.WhatsAppNo = (long)model.WhatsAppNo;

        //        List<Patient> IsPatientIDExists = _patientRepo.IsPatientIDExists(patient.PatientID, HospitalID);
        //        if (IsPatientIDExists.Count > 0)
        //        {
        //            patient.PatientID = _patientRepo.AutoGenreationPatientID(HospitalID);
        //            model.PatientID = patient.PatientID;
        //        }
        //        List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("PatientID", model.ClinicID, HospitalID);
        //        string NameSpace = _patientRepo.GetNameSpace("PatientID");
        //        if (lstConfig.Count > 0)
        //        {
        //            byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
        //            lstConfig = _patientRepo.GetClinicConfigTimeStamp("PatientID", model.ClinicID, HospitalID, LastTimeStamp);

        //            if (lstConfig.Count > 0)
        //            {
        //                long MaxCount = lstConfig[0].MaxCount + 1;
        //                patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
        //                model.PatientID = patient.PatientID;
        //            }
        //            else
        //            {
        //                lstConfig = _patientRepo.GetClinicConfigByID("PatientID", model.ClinicID, HospitalID);
        //                long MaxCount = lstConfig[0].MaxCount + 1;
        //                patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
        //                model.PatientID = patient.PatientID;
        //            }
        //            // bool isSuccess = _patientRepo.CreateNewPatient(patient);
        //            if (model.IsPhotoPresent)
        //            {
        //                var PatientPhotoByte = HttpContext.Session.GetObjectFromJson<byte[]>("PatientPhotoByte");
        //                if (PatientPhotoByte != null && PatientPhotoByte.Length > 0)
        //                {
        //                    string UploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
        //                    var filePath = Path.Combine(UploadPath, patient.PatSeqID + "Photo.png");
        //                    if (System.IO.File.Exists(filePath))
        //                    {
        //                        System.IO.File.Delete(filePath);
        //                        System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
        //                    }
        //                    else
        //                    {
        //                        System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
        //                    }
        //                    byte[] imageArray = System.IO.File.ReadAllBytes(filePath);
        //                    if (imageArray.Length > 0)
        //                    {
        //                        string base64ImageRepresentation = Convert.ToBase64String(imageArray);
        //                        patient.PatientPhoto = base64ImageRepresentation;
        //                    }
        //                }
        //                bool Success = _patientRepo.UpdateNewPatient(patient);
        //            }
        //            PatientData.First_name = patient.FirstName;
        //            PatientData.Last_name = patient.SecondName;
        //            PatientData.Gender = patient.Gender;
        //            PatientData.Mobile = patient.MobileNumber.ToString();
        //            PatientData.Birthdate = patient.BirthDate;
        //            PatientData.Blood_group = patient.BloodGroup.ToString();
        //            PatientData.Hospital_id = long.Parse(patient.HospitalID);
        //            PatientData.Clinic_id = patient.ClinicID;
        //            List<Patient> retValue = new List<Patient>();
        //            string mobNum = "";
        //            if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(patient.ClinicID))
        //            {
        //                EVitalRxResponse<List<PatientResponse>>? patientDtls = await _eVitalRxRepo.GetPatient(PatientData);



        //                //retValue = GetPatientDeatilsByMobileNo(PatientData.Mobile);

        //                //if (retValue.Count > 0)
        //                if (patientDtls != null && patientDtls.Data != null)
        //                {
        //                    //if (retValue[0].EVitalRxPatientID != null)
        //                    if (patientDtls.Data != null)
        //                    {
        //                        //mobNum = retValue[0].MobileNumber.ToString();
        //                        PatientData.First_name = patient.FirstName;
        //                        PatientData.Last_name = patient.SecondName;
        //                        PatientData.Mobile = patient.MobileNumber.ToString();
        //                        PatientData.Dob = patient.DOB;

        //                        PatientData.Relation = "Brother";
        //                        EVitalRxResponse<PatientResponse>? patientFamilyDetail = await _eVitalRxRepo.AddPatientFamilyMember(PatientData, mobNum);
        //                        if (patientFamilyDetail != null && patientFamilyDetail.Data != null)
        //                            patient.EVitalRxPatientID = patientFamilyDetail.Data.patient_family_member_id;
        //                    }
        //                    else
        //                    {
        //                        EVitalRxResponse<PatientResponse>? patientDetail = await _eVitalRxRepo.AddPatient(PatientData);
        //                        if (patientDetail != null && patientDetail.Data != null)
        //                        {
        //                            patient.EVitalRxPatientID = patientDetail.Data.Patient_id;
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    EVitalRxResponse<PatientResponse>? patientDetail = await _eVitalRxRepo.AddPatient(PatientData);
        //                    if (patientDetail != null && patientDetail.Data != null)
        //                    {
        //                        patient.EVitalRxPatientID = patientDetail.Data.Patient_id;
        //                    }
        //                }

        //            }
        //            bool isSuccess = _patientRepo.CreateNewPatient(patient);

        //            if (model.IsPhotoPresent)
        //            {
        //                var PatientPhotoByte = HttpContext.Session.GetObjectFromJson<byte[]>("PatientPhotoByte");
        //                if (PatientPhotoByte != null && PatientPhotoByte.Length > 0)
        //                {
        //                    string UploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
        //                    var filePath = Path.Combine(UploadPath, patient.PatSeqID + "Photo.png");
        //                    if (System.IO.File.Exists(filePath))
        //                    {
        //                        System.IO.File.Delete(filePath);
        //                        System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
        //                    }
        //                    else
        //                    {
        //                        System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
        //                    }
        //                    byte[] imageArray = System.IO.File.ReadAllBytes(filePath);
        //                    if (imageArray.Length > 0)
        //                    {
        //                        string base64ImageRepresentation = Convert.ToBase64String(imageArray);
        //                        patient.PatientPhoto = base64ImageRepresentation;
        //                    }
        //                }
        //                bool Success = _patientRepo.UpdateNewPatient(patient);
        //            }

        //            if (isSuccess)
        //            {
        //                _patientRepo.UpdateMaxPatientID(HospitalID);
        //                PatientRegistrationDetails details = new PatientRegistrationDetails();
        //                details.PatSeqID = patient.PatSeqID;
        //                details.VisitID = Common.CommonSetting.generateStudyID();
        //                details.VisitDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //                details.VisitType = model.VisitType;
        //                if (model.AgeYear != null)
        //                    details.AgeYear = (int)model.AgeYear;
        //                if (model.AgeMonth != null)
        //                    details.AgeMonth = (int)model.AgeMonth;
        //                if (model.AgeDay != null)
        //                    details.AgeDay = (int)model.AgeDay;
        //                if (model.DoctorID != null)
        //                    details.DoctorID = (int)model.DoctorID;
        //                if (model.DeptID != null)
        //                    details.DeptID = (int)model.DeptID;
        //                if (model.SpecialityID != 0)
        //                    details.SpecialityID = model.SpecialityID;
        //                details.ClinicID = model.ClinicID;
        //                details.Status = "Checked-In";
        //                details.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //                details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //                details.CreatedUser = patient.CreatedUser;
        //                details.ModifiedUser = patient.ModifiedUser;
        //                details.HIS_VisitID = model.HIS_VisitID;
        //                details.HIS_DocID = model.HIS_DocID;
        //                details.HIS_DeptID = model.HIS_DeptID;
        //                details.RefferdBy = model.RefferdBy;
        //                details.IsActive = true;
        //                details.HIS_PatType = 0;
        //                details.PatientTypeID = model.PatientTypeID;
        //                details.PRO = model.Pro;
        //                details.GroupId = model.GroupId;
        //                details.GroupName = model.GroupName;
        //                details.StaffID = model.StaffID;
        //                details.StaffDepartment = model.StaffDepartment;
        //                details.StaffDepartmentID = model.StaffDepartmentID;
        //                details.StaffDesignation = model.StaffDesignation;
        //                details.StaffDesignationID = model.StaffDesignationID;
        //                details.StaffAutorizedBy = model.StaffAutorizedBy;
        //                details.StaffPhone = model.StaffPhone;

        //                int result = _patientRepo.CreateNewVist(details);
        //                string EventName = "Patient Registration Success and UHID-" + patient.PatientID;
        //                long Mob = Convert.ToInt64(model.MobileNumber);
        //                bool isUserExists = _mobileUserRepo.IsUserAlreadyExist(Convert.ToInt64(model.MobileNumber));
        //                if (isUserExists)
        //                {
        //                    MobileUserInfo mobileUserInfo = new MobileUserInfo()
        //                    {
        //                        FirstName = model.FirstName + " " + model.SecondName,
        //                        Email = model.Email,
        //                        MobileNo = (long)model.MobileNumber,
        //                        IsActive = true,
        //                        UserType = "Patient",
        //                        City = model.CityName,
        //                        ZipCode = ""
        //                    };
        //                    int rowaffected = _mobileUserRepo.CreateNewMobileUser(mobileUserInfo);
        //                }
        //                string DoctorName = "";
        //                if (model.DoctorID != null)
        //                {
        //                    DoctorName = _patientRepo.GetDoctorNameByID((long)model.DoctorID);
        //                }
        //                MobileUserInfo mobileUser = _mobileUserRepo.GetMobileUserInfoByMobile((long)model.MobileNumber);
        //                PatientAppointment appointment = new PatientAppointment
        //                {
        //                    DoctorID = (long)model.DoctorID,
        //                    HospitalID = Convert.ToInt64(model.HospitalID),
        //                    PatientSeqID = mobileUser.UserSeqId,
        //                    SlotId = 0,
        //                    ConsultationType = "Directconsultation",
        //                    Status = 2,
        //                    CallDuration = "",
        //                    IsAppointmentEnd = false,
        //                    CreatedDate = timezoneUtility.Gettimezone(Timezoneid),
        //                    ModifiedDate = timezoneUtility.Gettimezone(Timezoneid),
        //                    CreateUserID = DoctorName,
        //                    ModifiedUser = DoctorName,
        //                    VisitID = details.VisitID
        //                };
        //                int rowaffceted = _patientAppointmentRepo.CreateNewAppinntment(appointment);

        //                //SavePatientPhotoInFolder();

        //                //if (model.IsPhotoPresent)
        //                //{
        //                //    var PatientPhotoByte = HttpContext.Session.GetObjectFromJson<byte[]>("PatientPhotoByte");
        //                //    if (PatientPhotoByte != null && PatientPhotoByte.Length > 0)
        //                //    {
        //                //        string UploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
        //                //        var filePath = Path.Combine(UploadPath, patient.PatSeqID + "Photo.png");
        //                //        if (System.IO.File.Exists(filePath))
        //                //        {
        //                //            System.IO.File.Delete(filePath);
        //                //            System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
        //                //        }
        //                //        else
        //                //        {
        //                //            System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
        //                //        }
        //                //    }
        //                //}

        //                ASRCreateEventManagemnt(EventName);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //}


        //        [HttpPost("ASRInsertNewVisit")]
        //        private void ASRInsertNewVisit(PatientView model)
        //        {
        //            bool isSuccess = false;
        //            try
        //            {
        //                Patient patient = new Patient();
        //                TimezoneUtility timezoneUtility = new TimezoneUtility();
        //                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
        //                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
        //                DataTable dtResult = _patientRepo.GetPatientByID(model.PatientID, HospitalID);
        //                long patSeqID = 0;
        //                string PatientID = model.PatientID;
        //                if (dtResult.Rows.Count > 0)
        //                    patSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);
        //                // Patient patient = new Patient();

        //                PatientRegistrationDetails details = new PatientRegistrationDetails();
        //                details.PatSeqID = patSeqID;
        //                details.VisitID = Common.CommonSetting.generateStudyID();
        //                details.VisitDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //                details.VisitType = model.VisitType;
        //                if (model.AgeYear != null)
        //                    details.AgeYear = (int)model.AgeYear;
        //                if (model.AgeMonth != null)
        //                    details.AgeMonth = (int)model.AgeMonth;
        //                if (model.AgeDay != null)
        //                    details.AgeDay = (int)model.AgeDay;
        //                if (model.DoctorID != null)
        //                    details.DoctorID = (int)model.DoctorID;
        //                if (model.DeptID != null)
        //                    details.DeptID = (int)model.DeptID;
        //                if (model.SpecialityID != 0)
        //                    details.SpecialityID = model.SpecialityID;
        //                details.PatientID = model.PatientID;
        //                details.ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
        //                details.Status = "Checked-In";
        //                details.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //                details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //                details.CreatedUser = HttpContext.Session.GetString("Userseqid");
        //                details.ModifiedUser = HttpContext.Session.GetString("Userseqid");
        //                details.HIS_VisitID = model.HIS_VisitID;
        //                details.HIS_DocID = model.HIS_DocID;
        //                details.HIS_DeptID = model.HIS_DeptID;
        //                details.IsActive = true;
        //                details.RefferdBy = model.RefferdBy;
        //                details.HIS_PatType = 0;
        //                details.PatientTypeID = model.PatientTypeID;

        //                //details.MobileNumber = model.MobileNumber;//add new mobile number for whatsapp


        //                //if (details.MobileNumber == null || details.MobileNumber == 0)
        //                //{
        //                //    details.MobileNumber = model.MobileNumber;
        //                //}

        //                //if (model.MobileNumber != null)
        //                //    patient.MobileNumber = (long)model.MobileNumber;
        //                //if (model.MobileNumber == null || model.MobileNumber == 0)
        //                //{
        //                //    patient.MobileNumber = patient.MobileNumber;
        //                //}
        //                //else
        //                //{
        //                //    patient.MobileNumber = (long)model.MobileNumber;
        //                //}
        //                //if (model.IsCompanyPatient)
        //                //{
        //                details.GroupId = model.GroupId;
        //                details.GroupName = model.GroupName;
        //                details.StaffID = model.StaffID;
        //                details.StaffDepartment = model.StaffDepartment;
        //                details.StaffDepartmentID = model.StaffDepartmentID;
        //                details.StaffDesignation = model.StaffDesignation;
        //                details.StaffDesignationID = model.StaffDesignationID;
        //                details.StaffAutorizedBy = model.StaffAutorizedBy;
        //                details.StaffPhone = model.StaffPhone;
        //                //details.MobileNumber = model.MobileNumber;
        //                //}
        //                patient.PatientID = PatientID;
        //                patient.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
        //                patient.ModifiedUser = HttpContext.Session.GetString("Userseqid");
        //                patient.ClinicID = ClinicID;
        //                int result = _patientRepo.CreateNewVist(details);
        //                isSuccess = _patientRepo.UpdatedPatientDetails(patient);
        //                string DoctorName = _patientRepo.GetDoctorNameByID((long)model.DoctorID);
        //                PatientAppointment appointment = new PatientAppointment
        //                {
        //                    DoctorID = (long)model.DoctorID,
        //                    HospitalID = Convert.ToInt64(model.HospitalID),
        //                    PatientSeqID = (long)model.DoctorID,
        //                    SlotId = 0,
        //                    ConsultationType = "Directconsultation",
        //                    Status = 2,
        //                    CallDuration = "",
        //                    IsAppointmentEnd = false,
        //                    CreatedDate = timezoneUtility.Gettimezone(Timezoneid),
        //                    ModifiedDate = timezoneUtility.Gettimezone(Timezoneid),
        //                    CreateUserID = DoctorName,
        //                    ModifiedUser = DoctorName,
        //                    VisitID = details.VisitID
        //                };
        //                int rowaffceted = _patientAppointmentRepo.CreateNewAppinntment(appointment);
        //                string EventName = "Patient Visit Created and UHID-" + model.PatientID;

        //                ASRCreateEventManagemnt(EventName);

        //            }
        //            catch (Exception ex)
        //            {
        //                _errorlog.WriteErrorLog(ex.ToString());
        //            }
        //        }






        [HttpPost("ASRCreateEventManagemnt")]

        private void ASRCreateEventManagemnt(string EventName)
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



        //        [HttpPost("ASRGetKShettPrint")]



        //        public void ASRGetKShettPrint(string PatientID, string VisitType, bool IsPrescription)
        //        {
        //            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
        //            DataTable dtResult = new DataTable();
        //            DataTable hdtresult = new DataTable();
        //            StringBuilder sb = new StringBuilder();
        //            string font1 = "\"Bar-Code 39\"";
        //            string PrintKSheet = "";
        //            long SeqId = 0;
        //            try
        //            {
        //                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //                dtResult = _patientRepo.GetPatientByID(PatientID, HospitalID);
        //                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
        //                string HospitalNames = lstHospital[0].HospitalName;
        //                hdtresult = _patientRepo.GetPrescriptionHospitalName();

        //                foreach (DataRow dtRow in hdtresult.Rows)
        //                {
        //                    string Hospital = dtRow["HospitalName"].ToString();
        //                    if (Hospital.Contains(HospitalNames))
        //                    {
        //                        SeqId = Convert.ToInt64(dtRow["SeqId"]);

        //                    }
        //                }
        //                if (SeqId == 1)
        //                {
        //                    string FirstName = Convert.ToString(dtResult.Rows[0]["FirstName"]);
        //                    string SecondName = Convert.ToString(dtResult.Rows[0]["SecondName"]);
        //                    string PatientAddress1 = Convert.ToString(dtResult.Rows[0]["PatientAddress1"]);
        //                    string PatientAddress2 = Convert.ToString(dtResult.Rows[0]["PatientAddress2"]);
        //                    if (PatientAddress1 == null)
        //                    {
        //                        PatientAddress1 = "";
        //                    }
        //                    if (PatientAddress2 == null)
        //                    {
        //                        PatientAddress2 = "";
        //                    }
        //                    string PatientName = FirstName + " " + SecondName;
        //                    string Address = PatientAddress1 + " " + PatientAddress2;
        //                    string BirthDate = Convert.ToString(dtResult.Rows[0]["BirthDate"]);


        //                    long AgeYear = 0;
        //                    long AgeMonth = 0;
        //                    long AgeDay = 0;
        //                    if (!string.IsNullOrWhiteSpace(BirthDate))
        //                    {
        //                        DateTime ageDate = DateTime.Now;
        //                        DateTime dob = getDataformat(BirthDate, ageDate);
        //                        Age age = new Age();
        //                        age = CommonSetting.GetAge(dob, DateTime.Today);
        //                        AgeYear = age.years;
        //                        AgeMonth = age.months;
        //                        AgeDay = age.days;
        //                    }
        //                    else
        //                    {
        //                        AgeYear = Convert.ToInt32(dtResult.Rows[0]["AgeYear"]);
        //                        AgeMonth = Convert.ToInt32(dtResult.Rows[0]["AgeMonth"]);
        //                        AgeDay = Convert.ToInt32(dtResult.Rows[0]["AgeDay"]);
        //                    }
        //                    var imageString = "";
        //                    var HospitalName = lstHospital[0].HospitalName;
        //                    var HospitalAddress = lstHospital[0].HospitalAddress;
        //                    var HospitalAddress1 = lstHospital[0].HospitalAddress1;
        //                    var HospitalAddress2 = lstHospital[0].HospitalAddress2;
        //                    var City = lstHospital[0].City;
        //                    var HospitalMobileNo = lstHospital[0].HospitalMobileNo;
        //                    var HospitalLogoUrl = lstHospital[0].HospitalLogoUrl;
        //                    var OtherLogoUrl = lstHospital[0].OtherLogoUrl;
        //                    var HospitalEmail = lstHospital[0].HospitalEmail;
        //                    var HospitalWebsite = lstHospital[0].HospitalWebsite;


        //                    if (lstHospital[0].HospitalLogo != null)
        //                    {
        //                        imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
        //                    }

        //                    sb.Append(@"<table style='width:50%;float:left;margin-top:5%;'>");
        //                    sb.Append(@"<tr>");
        //                    sb.Append(@"<td>");
        //                    sb.Append(@"</td>");
        //                    sb.Append(@"<td >");
        //                    sb.Append(@"<table style='width:100%;margin-left: 30%;' >");
        //                    sb.Append(@"<tr>");
        //                    sb.Append(@" <td><b></b>");
        //                    sb.Append(@"</td>");
        //                    sb.Append(@"<td><b></b><b></b><b></b><b></b></b><b></b><b></b><b></b><b style='display:none;'>:</b></td>");
        //                    sb.Append(@"<td style='font-size: 13px;'>" + dtResult.Rows[0]["PatientID"].ToString() + "</td>");
        //                    sb.Append(@"</tr>");
        //                    sb.Append(@" <tr>");
        //                    sb.Append(@" <td style='font-size: 13px;'><b></b>");
        //                    sb.Append(@"</td>");
        //                    sb.Append(@"<td><b></b><b></b><b></b><b></b></b><b></b><b style='display:none;'>:</b></td>");
        //                    sb.Append(@"<td style='font-size: 13px;'>" + PatientName + @"</td>");
        //                    sb.Append(@"</tr>");
        //                    sb.Append(@" <tr style='height:1px;border:1px solid gray;'>");
        //                    sb.Append(@" <td style='font-size: 13px;'><b></b>");
        //                    sb.Append(@"</td>");
        //                    sb.Append(@"<td><b></b><b></b><b></b><b></b><b></b><b></b><b style='display:none;'>:</b></td>");
        //                    sb.Append(@"<td style='font-size: 13px;'>" + dtResult.Rows[0]["VisitDatetime"].ToString() + @"</td>");
        //                    sb.Append(@"</tr>");
        //                    sb.Append(@"</table>");
        //                    sb.Append(@"</table>");
        //                    sb.Append(@"<table style='width:50%;float:right;margin-top:4%;'>");
        //                    sb.Append(@"<tr>");
        //                    sb.Append(@"<td>");
        //                    sb.Append(@"</td>");
        //                    sb.Append(@"<td >");
        //                    sb.Append(@"<table >");
        //                    sb.Append(@"<tr>");
        //                    sb.Append(@"<td style ='font-size: 13px;'><b> Age/Sex </b>");
        //                    sb.Append(@"</td>");
        //                    sb.Append(@"<td><b>:</b></td>");
        //                    sb.Append(@"<td style='font-size: 13px;'>" + AgeYear.ToString() + "Y/" + dtResult.Rows[0]["Gender"].ToString() + @"</td>");
        //                    sb.Append(@"</tr>");
        //                    sb.Append(@"<tr>");
        //                    sb.Append(@"<td style = 'font-size: 13px;'>");
        //                    sb.Append(@"</td>");
        //                    sb.Append(@"<td><b></b></td>");
        //                    sb.Append(@"<td style = 'font-size: 13px;' > " + dtResult.Rows[0]["PatientID"].ToString() + @" </td>");
        //                    sb.Append(@" </tr>");
        //                    sb.Append(@"");
        //                    sb.Append(@" <tr style='height:1px;border:1px solid gray;'>");
        //                    sb.Append(@" <td style='font-size: 13px;'><b>Address</b>");
        //                    sb.Append(@"</td>");
        //                    sb.Append(@"<td><b>:</b></td>");
        //                    sb.Append(@"<td style='font-size: 13px;'>" + Address + @"</td>");
        //                    sb.Append(@"</tr>");
        //                    sb.Append(@" <tr style='height:1px;border:1px solid gray;'>");
        //                    sb.Append(@" <td style='font-size: 13px;'><b>Phone</b>");
        //                    sb.Append(@"</td>");
        //                    sb.Append(@"<td><b>:</b></td>");
        //                    sb.Append(@"<td style='font-size: 13px;'>" + dtResult.Rows[0]["MobileNumber"].ToString() + @"</td>");
        //                    sb.Append(@"</tr>");
        //                    sb.Append(@"</table>");
        //                    sb.Append(@"</table>");





        //                    sb.Append(@"
        //                              <table style='width:100%;'>
        //                               <tr >
        //                            <td style='font-size: 18px;'>OUT PATIENT CASE RECORD
        //                            </td>
        //                             </tr >
        //                           </table>
        //                            <table align='center' style='margin-top: 14%;float:left;font-size:16px;width:50%;border-collapse:collapse;'>
        //                               <tr >
        //                            <td style='font-size: 13px;'>UHID
        //                            </td>
        //                            <td  ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["PatientID"].ToString() + @"</td>
        //                             </tr>

        //                            <tr >
        //                            <td style='font-size: 13px;'>Gender
        //                            </td>
        //                            <td><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["Gender"].ToString() + @"</td>
        //                             </tr>
        //                             <tr >
        //                            <td style='font-size: 13px;'>Name
        //                            </td>
        //                            <td ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + PatientName + @"</td>
        //                             </tr>
        //                              <tr >
        //                            <td style='font-size: 13px;'>Address
        //                            </td>
        //                            <td  ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + Address + @"</td>
        //                             </tr>
        //                              <tr >
        //                            <td style='font-size: 13px;'>Phone
        //                            </td>
        //                            <td  ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["MobileNumber"].ToString() + @"</td>
        //                             </tr>
        //                               </table>
        //                            <table align='center' style='margin-top: 14%;float:right;font-size:16px;width:50%;border-collapse:collapse;'>
        //                            <tr >
        //                              <td style='font-size: 13px;'>Age
        //                            </td>
        //                            <td  ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + AgeYear.ToString() + "Y/" + AgeMonth.ToString() + "M/" + AgeDay.ToString() + @"D</td>
        //                            </tr>
        //                             <tr >
        //                            <td style='font-size: 13px;'>Visit Date
        //                            <td ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["VisitDatetime"].ToString() + @"</td>
        //                            </td>
        //                             </tr> 
        //                            <tr>
        //                            <td style='font-size: 13px;'>Visit
        //                            </td>
        //                            <td  ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + VisitType + @"</td>
        //                            </tr>
        //                            <tr >
        //                            <td style='font-size: 13px;'>Consultant
        //                            </td>
        //                            <td style='font-size: 13px;'><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["DoctorName"].ToString() + @"</td>
        //                            </tr>
        //                                </table>



        //                            ");
        //                }
        //                else if (SeqId == 2)
        //                {
        //                    string urlpath = _configuration.GetSection("ConnectionStrings").GetSection("PhotoPortNumber").Value;
        //                    string path = _configuration.GetSection("ConnectionStrings").GetSection("PatientPhotoInsertPath").Value;
        //                    string PatientPhotoBase64 = "";
        //                    string UploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
        //                    //var filePath = Path.Combine(urlpath, "710Photo" + ".png");
        //                    //using (var handler = new HttpClientHandler { })
        //                    //using (var client = new HttpClient(handler))
        //                    //{
        //                    //    var bytes =  client.GetByteArrayAsync(filePath);
        //                    //   return "image/jpeg;base64," + Convert.ToBase64String(bytes);
        //                    //}
        //                    //if (System.IO.File.Exists(filePath))
        //                    //{
        //                    //byte[] imageArray = System.IO.File.ReadAllBytes(filePath);
        //                    //if (imageArray.Length > 0)
        //                    //{
        //                    //    string base64ImageRepresentation = Convert.ToBase64String(imageArray);
        //                    //    PatientPhotoBase64 = base64ImageRepresentation;
        //                    //}
        //                    //}
        //                    //else
        //                    //{
        //                    //    PatientPhotoBase64 = "";
        //                    //}
        //                    string FirstName = Convert.ToString(dtResult.Rows[0]["FirstName"]);
        //                    string SecondName = Convert.ToString(dtResult.Rows[0]["SecondName"]);
        //                    string PatientAddress1 = Convert.ToString(dtResult.Rows[0]["PatientAddress1"]);
        //                    string PatientAddress2 = Convert.ToString(dtResult.Rows[0]["PatientAddress2"]);
        //                    if (PatientAddress1 == null)
        //                    {
        //                        PatientAddress1 = "";
        //                    }
        //                    if (PatientAddress2 == null)
        //                    {
        //                        PatientAddress2 = "";
        //                    }
        //                    string PatientName = FirstName + " " + SecondName;
        //                    string Address = PatientAddress1 + " " + PatientAddress2;
        //                    string BirthDate = Convert.ToString(dtResult.Rows[0]["BirthDate"]);


        //                    long AgeYear = 0;
        //                    long AgeMonth = 0;
        //                    long AgeDay = 0;
        //                    if (!string.IsNullOrWhiteSpace(BirthDate))
        //                    {
        //                        DateTime ageDate = DateTime.Now;
        //                        DateTime dob = getDataformat(BirthDate, ageDate);
        //                        Age age = new Age();
        //                        age = CommonSetting.GetAge(dob, DateTime.Today);
        //                        AgeYear = age.years;
        //                        AgeMonth = age.months;
        //                        AgeDay = age.days;
        //                    }
        //                    else
        //                    {
        //                        AgeYear = Convert.ToInt32(dtResult.Rows[0]["AgeYear"]);
        //                        AgeMonth = Convert.ToInt32(dtResult.Rows[0]["AgeMonth"]);
        //                        AgeDay = Convert.ToInt32(dtResult.Rows[0]["AgeDay"]);
        //                    }
        //                    var imageString = "";
        //                    var HospitalName = lstHospital[0].HospitalName;
        //                    var HospitalAddress = lstHospital[0].HospitalAddress;
        //                    var HospitalAddress1 = lstHospital[0].HospitalAddress1;
        //                    var HospitalAddress2 = lstHospital[0].HospitalAddress2;
        //                    var City = lstHospital[0].City;
        //                    var HospitalMobileNo = lstHospital[0].HospitalMobileNo;
        //                    var HospitalLogoUrl = lstHospital[0].HospitalLogoUrl;
        //                    var OtherLogoUrl = lstHospital[0].OtherLogoUrl;
        //                    var HospitalEmail = lstHospital[0].HospitalEmail;
        //                    var HospitalWebsite = lstHospital[0].HospitalWebsite;

        //                    //if (lstHospital[0].HospitalLogo != null)
        //                    //{
        //                    //    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
        //                    //}
        //                    //sb.Append(@"<table style='width:100%;'>");
        //                    //sb.Append(@"<tr>");
        //                    //sb.Append(@"<td style = 'width:20%'>");
        //                    //sb.Append(@"<table>");
        //                    //sb.Append(@"<tr>");
        //                    //sb.Append(@"<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + HospitalLogoUrl + "' width='90%' style='margin-left: 25px;'></td>");
        //                    //sb.Append(@"</tr>");
        //                    //sb.Append(@"</table>");
        //                    //sb.Append(@"</td>");
        //                    //sb.Append(@"<td style = 'width:60%'>");
        //                    //sb.Append(@"<table style='width:100%;'>");
        //                    //sb.Append(@"<tr>");
        //                    //sb.Append(@"<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalName + "</td>");
        //                    //sb.Append(@"</tr>");
        //                    //sb.Append(@"<tr>");
        //                    //sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>");
        //                    //sb.Append(@"</tr>");
        //                    //if (HospitalAddress2 != "" || City != "")
        //                    //{
        //                    //    sb.Append(@"<tr>");
        //                    //    if (HospitalAddress2 != "" && City != "")
        //                    //    {
        //                    //        sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalAddress2 + ", " + City + "</td> ");
        //                    //    }
        //                    //    else if (HospitalAddress2 != "")
        //                    //    {
        //                    //        sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalAddress2 + "</td> ");
        //                    //    }
        //                    //    else if (City != "")
        //                    //    {
        //                    //        sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + City + "</td> ");
        //                    //    }
        //                    //    sb.Append(@"</tr>");
        //                    //}
        //                    //sb.Append(@"<tr>");
        //                    //sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>Phone: " + HospitalMobileNo + "</td>");
        //                    //sb.Append(@"</tr>");
        //                    ////if (HospitalEmail != "" || HospitalWebsite != "") {
        //                    //if (HospitalEmail != "")
        //                    //{
        //                    //    sb.Append(@"<tr>");
        //                    //    sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>");
        //                    //    sb.Append(@"" + HospitalEmail);
        //                    //    sb.Append(@"</td>");
        //                    //    sb.Append(@"</tr>");
        //                    //}
        //                    //if (HospitalWebsite != "")
        //                    //{
        //                    //    sb.Append(@"<tr>");
        //                    //    sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>");
        //                    //    sb.Append(@"" + HospitalWebsite);
        //                    //    sb.Append(@"</td>");
        //                    //    sb.Append(@"</tr>");
        //                    //}
        //                    //var NABL = false;
        //                    //sb.Append(@"</table>");
        //                    //sb.Append(@"</td>");
        //                    //sb.Append(@"<td style = 'width:20%'>");
        //                    //sb.Append(@"<table> ");
        //                    //sb.Append(@"<tr>");
        //                    //sb.Append(@"</table>");
        //                    //sb.Append(@"</table>");


        //                    sb.Append(@"
        //                               <table style='border:1px solid gray;width: 100%;height: 30px;background-color: #80808066;'>
        //                              <tr><td style='font-size: 13px;'><b>OUT PATIENT CASE RECORD</td>
        //                               </tr></table>
        //                            <table align='center' style='border:1px solid gray;float:left;font-size:16px;width:50%;border-collapse:collapse;'>
        //                            <tr>
        //                            <td style='font-size: 13px;'><b>Patient Name</b>
        //                            </td>
        //                            <td><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + PatientName + @"</td>
        //                             </tr>
        //                            <tr >
        //                            <td style='font-size: 13px;'><b>Gender</b>
        //                            </td>
        //                            <td><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["Gender"].ToString() + @"</td>
        //                             </tr>
        //                            <tr >
        //                            <td style='font-size: 13px;'><b>UHID</b>
        //                            </td>
        //                            <td  ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["PatientID"].ToString() + @"</td>
        //                             </tr>
        //                              <tr >
        //                            <td style='font-size: 13px;'><b>Address</b>
        //                            </td>
        //                            <td  ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + Address + @"</td>
        //                             </tr>

        //                            <table align='center' style='border:1px solid gray;float:left;font-size:16px;width:50%;border-collapse:collapse;'>
        //                            <tr >
        //                              <td style='font-size: 13px;'><b>Age</b>
        //                            </td>
        //                            <td  ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + AgeYear.ToString() + "Y/" + AgeMonth.ToString() + "M/" + AgeDay.ToString() + @"D</td>
        //                            </tr>
        //                             <tr >
        //                            <td style='font-size: 13px;'><b>Visit Date</b>
        //                            <td ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["VisitDatetime"].ToString() + @"</td>
        //                            </td>
        //                             </tr> 
        //                            <tr >
        //                            <td style='font-size: 13px;'><b>Visit</b>
        //                            </td>
        //                            <td  ><b>:</b></td>
        //                            <td style='font-size: 13px;'>" + VisitType + @"</td>
        //                            </tr>
        //                            <tr >
        //                            <td style='font-size: 13px;'><b>Consultant</b>
        //                            </td>
        //                            <td style='font-size: 13px;'><b>:</b></td>
        //                            <td >" + dtResult.Rows[0]["DoctorName"].ToString() + @"</td>
        //                            </tr>
        //                            </table>

        //                            <table  style='border: 1px solid gray;width: 100%;height: 120px;'>
        //                            <tr>
        //                            <td style='font-size: 13px;'><b>Chief Complaints:</b>
        //                            </td>
        //                             <tr>
        //                             </table>
        //                            <table  style='border: 1px solid gray;width: 100%;border-collapse: collapse;' table-bordered table-hover dataTable table-reflow>
        //                            <tr style='height: 30px;border:1px solid gray;border-collapse: collapse;'>
        //                            <td style='font-size: 13px;border-right:1px solid;'><b>Height</b>
        //                             </td>
        //                             <td style='font-size: 13px;border-right:1px solid;'><b>Weight</b>
        //                             </td>
        //                             <td style='font-size: 13px;border-right:1px solid;'><b>Pulse</b>
        //                              </td>
        //                             <td style='font-size: 13px;border-right:1px solid;'><b>BP</b>
        //                             </td>
        //                             <td style='font-size: 13px;border-right:1px solid;'><b>Temp</b>
        //                             </td>
        //                              <td style='font-size: 13px;border-right:1px solid;'><b>DM</b>
        //                             </td>
        //                               <td style='font-size: 13px;border-right:1px solid;'><b>HT</b>
        //                             </td>
        //                              <td style='font-size: 13px;border-right:1px solid;'><b>BA</b>
        //                             </td>
        //                               <td style='font-size: 13px;border-right:1px solid;'><b>FITS</b>
        //                             </td>
        //                               <td style='font-size: 13px;'><b>SPO2</b>
        //                             </td>

        //                             </tr>
        //                             <tr style='height: 40px;border:1px solid gray;'>
        //                            <td style='height:55px;border-right:1px solid;'>
        //                            </td>
        //                           <td style='height:55px;border-right:1px solid;'>
        //                             </td>
        //                              <td style='height:55px;border-right:1px solid;'>
        //                             </td>
        //                             <td style='height:55px;border-right:1px solid;'>
        //                              </td>
        //                              <td style='height:55px;border-right:1px solid;'>
        //                             </td>
        //                              <td style='height:55px;border-right:1px solid;'>
        //                             </td>  <td style='height:55px;border-right:1px solid;'>
        //                             </td>  <td style='height:55px;border-right:1px solid;'>
        //                             </td>  <td style='height:55px;border-right:1px solid;'>
        //                             </td>  <td style='height:55px;'>
        //                             </td>
        //                             </tr>
        //                             </table>
        //                             <table  style='border: 1px solid gray;width: 100%;height: 120px;'>
        //                            <tr>
        //                            <td style='font-size: 13px;'><b>Clinical Findings:</b>
        //                            </td>
        //                             <tr>
        //                             </table>
        //                               <table style='border: 1px solid gray;width: 100%;border-collapse: collapse;height:120px;'>
        //                              <tr><td style='font-size: 13px;'><b>Diagnosis</td>
        //                               </tr>
        //                               </table>
        //                              <table  style='border: 1px solid gray;width: 100%;border-collapse: collapse;'>
        //                             <tr style='height: 30px;border:1px solid gray;border-collapse: collapse;'>
        //                            <td style='font-size: 13px;border-right:1px solid;width: 50%;'><b>Investigations</b>
        //                             </td>
        //                             <td style='font-size: 13px;border-left:1px solid;'><b>Plan</b>
        //                             </td>
        //                             </tr>
        //                             <tr >
        //                            <td style='height:10px;border-left:1px solid;height: 200px;'>
        //                            </td>
        //                            <td style='height:10px;border-left:1px solid;>
        //                            </td>
        //                            </tr>
        //                               </table>
        //                    ");


        //                }
        //                else if (SeqId == 3)
        //                {
        //                    string FirstName = Convert.ToString(dtResult.Rows[0]["FirstName"]);
        //                    string SecondName = Convert.ToString(dtResult.Rows[0]["SecondName"]);
        //                    string PatientAddress1 = Convert.ToString(dtResult.Rows[0]["PatientAddress1"]);
        //                    string PatientAddress2 = Convert.ToString(dtResult.Rows[0]["PatientAddress2"]);
        //                    string DoctorName = Convert.ToString(dtResult.Rows[0]["DoctorName"]);
        //                    string DoctorDegree = Convert.ToString(dtResult.Rows[0]["DoctorDegree"]);
        //                    string PostGraduationDegree = Convert.ToString(dtResult.Rows[0]["PostGraduationDegree"]);
        //                    string SuperSpecialityDegree = Convert.ToString(dtResult.Rows[0]["SuperSpecialityDegree"]);
        //                    if (PatientAddress1 == null)
        //                    {
        //                        PatientAddress1 = "";
        //                    }
        //                    if (PatientAddress2 == null)
        //                    {
        //                        PatientAddress2 = "";
        //                    }
        //                    string PatientName = FirstName + " " + SecondName;
        //                    string PatientType = "";
        //                    if (Convert.ToInt16(dtResult.Rows[0]["PatType"]) == 0)
        //                    {
        //                        PatientType = "OP";
        //                    }
        //                    else
        //                    {
        //                        PatientType = "IP";
        //                    }
        //                    string Address = PatientAddress1 + " " + PatientAddress2;
        //                    string BirthDate = Convert.ToString(dtResult.Rows[0]["BirthDate"]);
        //                    string Doctor = DoctorName + " " + DoctorDegree + " " + PostGraduationDegree + " " + SuperSpecialityDegree;
        //                    long AgeYear = 0;
        //                    long AgeMonth = 0;
        //                    long AgeDay = 0;
        //                    if (!string.IsNullOrWhiteSpace(BirthDate))
        //                    {
        //                        DateTime ageDate = DateTime.Now;
        //                        DateTime dob = getDataformat(BirthDate, ageDate);
        //                        Age age = new Age();
        //                        age = CommonSetting.GetAge(dob, DateTime.Today);
        //                        AgeYear = age.years;
        //                        AgeMonth = age.months;
        //                        AgeDay = age.days;
        //                    }
        //                    else
        //                    {
        //                        AgeYear = Convert.ToInt32(dtResult.Rows[0]["AgeYear"]);
        //                        AgeMonth = Convert.ToInt32(dtResult.Rows[0]["AgeMonth"]);
        //                        AgeDay = Convert.ToInt32(dtResult.Rows[0]["AgeDay"]);
        //                    }
        //                    var HospitalimageString = "";
        //                    var OtherimageString = "";
        //                    var HospitalName = lstHospital[0].HospitalName;
        //                    var HospitalAddress = lstHospital[0].HospitalAddress;
        //                    var HospitalAddress1 = lstHospital[0].HospitalAddress1;
        //                    var HospitalAddress2 = lstHospital[0].HospitalAddress2;
        //                    var City = lstHospital[0].City;
        //                    var HospitalMobileNo = lstHospital[0].HospitalMobileNo;
        //                    var HospitalLandlineNo = lstHospital[0].HospitalLandlineNo;
        //                    var HospitalLandlineNo1 = lstHospital[0].HospitalLandlineNo1;
        //                    var HospitalLogo = lstHospital[0].HospitalLogo;
        //                    var OtherLogo = lstHospital[0].HospitalOtherLogo;
        //                    var HospitalEmail = lstHospital[0].HospitalEmail;
        //                    var HospitalWebsite = lstHospital[0].HospitalWebsite;
        //                    var HospitalPin = lstHospital[0].Pin;


        //                    if (lstHospital[0].HospitalLogo != null)
        //                    {
        //                        HospitalimageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
        //                    }
        //                    if (lstHospital[0].HospitalOtherLogo != null)
        //                    {
        //                        OtherimageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalOtherLogo));
        //                    }



        //                    sb.Append(@"
        //                <header style='display:flex;align-items: center;justify-content: space-between;'>    
        //                <img src=" + HospitalimageString + @" style='width: 75px;height: 75px;margin-left: 25px;'/>
        //                <div style='text-align:center;font-weight:bold;'>
        //                <p style='text-align:center;font-size:175%;margin:0;'>" + HospitalName + @"</p>
        //                <p style='text-align:center;margin:0;font-size:110%;'>We Treat God Heals<br /> </P>
        //                <p style='text-align:center;margin:1px;font-size:13px'> <span>" + HospitalAddress + ' ' + HospitalAddress1 + ' ' + HospitalAddress2 + ' ' + City + '-' + HospitalPin + '.' + @"</span></p>
        //                </div>
        //                <img src=" + OtherimageString + @" style='width: 90px;height: 80px;'margin-left: 25px;'/>
        //                <div style='text-align:center;font-weight:bold;'>
        //                </header>
        //                <div style='text-align:center;font-size:13px;'><b>
        //                Phone:<span>" + HospitalLandlineNo + ',' + HospitalLandlineNo1 + @"</span>
        //                Mobile:+91<span>" + HospitalMobileNo + @"</span>,
        //                <span>9159915333</span>,
        //                <span>9176691750</span>
        //                /Lab:<span>7305888010</span><br /></b>  
        //                <span style='text-align:center;color:DodgerBlue;'><u>" + HospitalWebsite + @"</u></span>  
        //                <span style='padding-left:15px'>Email:</span>  
        //                <span style='text-align:center;color:DodgerBlue;'><u>" + HospitalEmail + @"</u> </span>,
        //                <span style='text-align:center;color:DodgerBlue;'><u>jolenlab@gmail.com</u> </span>
        //                </div>
        //                <table style='width: 90%; margin: 0px auto; table-layout: fixed;' >
        //                <tr >
        //                <td style='font-size: 11px; text-align: left;font-weight:bold; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>" + Doctor + @"</td>
        //                </tr>
        //                </table>
        //                <table style='width: 90%; margin: 0px auto; table-layout: fixed;' >
        //                <tr>
        //                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Consultant</td>
        //                <td style='font-size: 12px; text-align: right;margin-right:90;font-weight:bold;padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Patient ID:" + dtResult.Rows[0]["PatientID"].ToString() + @"</td>
        //                </tr>
        //                </table>
        //                <hr style=' dashed black;width: 90%;' />
        //                <table style='width: 90%; margin: 0px auto; table-layout: fixed;' >
        //	                <tr >
        //	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Name : <B>" + PatientName + @" </B></td>
        //	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Gender : " + dtResult.Rows[0]["Gender"].ToString() + @"  </td>
        //	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Age : " + AgeYear.ToString() + "Y/" + AgeMonth.ToString() + "M/" + AgeDay.ToString() + @"D  </td>
        //	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Mobile: " + dtResult.Rows[0]["MobileNumber"].ToString() + @" </td>
        //	                </tr>
        //	                <tr>
        //	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Visit : " + VisitType + @"</td>
        //	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Type : " + PatientType + @" </td>
        //	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Visit Date : " + dtResult.Rows[0]["VisitDate"].ToString() + @" </td>
        //	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Visit Time : " + dtResult.Rows[0]["VisitTime"].ToString() + @" </td>
        //	                </tr>
        //                </table>
        //                <hr style='height:1px;width:90%;background-color:black; padding-top: 0px; padding-bottom: 0px;'>

        //                <table style='border-collapse:collapse;  width: 90%; margin: 0px auto; table-layout: fixed;' >
        //                  <caption style='text-align:left;font-size: 14px;'>VITALS</caption>      
        //	                <tr>
        //	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>Height :</span><span style='margin-left: 70px; text-align: right;'>cms</span></td>
        //	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>Weight :</span><span style='margin-left: 70px; text-align: right;'>kg</span></td>
        //	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>BMI :</span><span style='margin-left: 70px; text-align: right;'>kg/m<sup>2</sup></span></td>
        //	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>BP :</span><span style='margin-left: 70px; text-align: right;'>mm/Hg</span></td>
        //	                </tr>
        //	                <tr>
        //	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>CBG :</span><span style='margin-left: 75px; text-align: right;'>mg/dl</span></td>
        //	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>Temp :</span><span style='margin-left: 80px; text-align: right;'>&deg;F</span></td>
        //	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>PR :</span><span style='margin-left: 80px; text-align: right;'>bpm</span></td>
        //	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>SPO<sub>2</sub> :</span><span style='margin-left: 70px; text-align: right;'>%</span></td>
        //	                </tr>
        //                </table>

        //               <table style='border-collapse:collapse;  width: 90%; margin: 20px auto; table-layout: fixed;' >
        //	<tr bgcolor='Gainsboro'>
        //	<td style='font-size: 14px; border:1px solid black; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;' colspan='2'>PRESENTING ILLNESS:</td>
        //	</tr>
        //	<tr style='height:180px'>
        //	<td style='font-size: 14px; border:1px solid black;' colspan='2'></td>
        //    </tr>
        //    <tr bgcolor='Gainsboro'>
        //    <td style='font-size: 14px; border:1px solid black; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>INVESTIGATION:</td>
        //	<td style='font-size: 14px; border:1px solid black; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Rx:</td>
        //    </tr>
        //	<tr style='height:500px'>
        //    <td style='font-size: 14px; border:1px solid black;'></td>
        //	<td style='font-size: 14px; border:1px solid black;'></td>
        //    </tr>

        //    <td style='font-size: 14px; border:0px solid black; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'></td>

        //    </tr>	
        //</table>





        //          ");

        //                }


        //                PrintKSheet = sb.ToString();
        //                //HttpContext.Session.SetString("KSheetPrint", PrintKSheet);
        //                accessor.HttpContext.Session.SetString("KSheetPrint", PrintKSheet);

        //            }
        //            catch (Exception ex)
        //            {
        //                _errorlog.WriteErrorLog(ex.ToString());
        //            }

        //        }







        // PUT api/<ASRPatientController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ASRPatientController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
