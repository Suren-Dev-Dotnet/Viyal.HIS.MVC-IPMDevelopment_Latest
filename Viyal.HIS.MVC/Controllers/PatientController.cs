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



namespace Emr_web.Controllers
{
    //[Authorize(AuthenticationSchemes = "Bearer")]
    public class PatientController : Controller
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
        public IActionResult LabRegistration()
        {
            //GetGenderCount();
            //GetGenderCollection();
            //GetAllGender();
            GetGenderValue();
            GetReleationType();
            //GetRefferedByDetails();
            GetAllCorporateMaster();
            GetDoctorByHospitalID();
            //GetDepartmentByHospitalID();
            GetCity();
            GetAllState();
            GetAllPro();
            GetAllCountry();
            GetOccupationDetails();
            GetMaritalStatuseDetails();
            GetPatientMobileNoBySearch();
            GetSalutaions();
            GetAllClinic();
            GetNationalItyDetails();
            return View();
        }
        public PatientController(IHttpContextAccessor httpContextAccessor, IDBConnection iDBConnection, IPatientRepo patientRepo,
            IHISPatientRepo HISPatientRepo, IErrorlog errorlog, IHospitalRepo hospitalRepo, ICountryRepo countryRepo,
            IStateRepo stateRepo, ICityRepo cityRepo, IEmrRepo emrRepo, IMobileUserRepo mobileUserRepo,
            IPatientAppointmentRepo patientAppointmentRepo, IDrugMastersRepo drugMastersRepo, IDoctorRepo doctorRepo,
            IConfiguration configuration, ICorporateMasterRepo corporateMasterRepo, IOrderRepo orderRepo, ILabsetupRepo labsetupRepo,
            IBedMasterRepo bedMasterRepo, IFinalBillRepo finalBillRepo, ICashBillRepo cashBillRepo, IEVitalRxRepo eVitalRxRepo,IUserRoleRepo userRoleRepo, IEmrSqlDataSource context)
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
        public IActionResult PatientRegistration()
        {
            GetAllGender();
            GetGenderValue();
            GetReleationType();
            GetDoctorByHospitalID();
            GetDepartmentByHospitalID();
            GetCity();
            GetAllState();
            GetAllCountry();
            GetAllClinic();
            GetAllSpeciality();
            GetBloodGroup();
            GetRefferedTypeDetails();
            GetGenderCount();
            GetGenderCollection();
            //GetRefferedByDetails();
            GetAllCorporateMaster();
            GetOccupationDetails();
            GetMaritalStatuseDetails();
            GetPatientMobileNoBySearch();
            GetSalutaions();
            GetNationalItyDetails();
            GetIdCardTypeDetails();

            var myComplexObject = HttpContext.Session.GetObjectFromJsonList<MenuItem>("MenuList");
            ViewBag.mainMenuItems = myComplexObject;
            var myComplexObjectaccount = HttpContext.Session.GetObjectFromJsonList<MenuItem>("AccountList");
            ViewBag.AccountMenuItems = myComplexObjectaccount;
            ViewBag.maxDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

            return View();
        }
        public IActionResult PatientRegistrationNew()
        {
            GetAllGender();
            GetGenderValue();
            GetReleationType();
            GetDoctorByHospitalID();
            GetDepartmentByHospitalID();
            GetCity();
            GetAllState();
            GetAllCountry();
            GetAllClinic();
            GetAllSpeciality();
            GetBloodGroup();
            GetRefferedTypeDetails();
            GetGenderCount();
            GetGenderCollection();
            //GetRefferedByDetails();
            GetAllCorporateMaster();
            GetOccupationDetails();
            GetMaritalStatuseDetails();
            GetPatientMobileNoBySearch();
            GetSalutaions();
            GetNationalItyDetails();
            GetIdCardTypeDetails();

            var myComplexObject = HttpContext.Session.GetObjectFromJsonList<MenuItem>("MenuList");
            ViewBag.mainMenuItems = myComplexObject;
            var myComplexObjectaccount = HttpContext.Session.GetObjectFromJsonList<MenuItem>("AccountList");
            ViewBag.AccountMenuItems = myComplexObjectaccount;
            ViewBag.maxDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

            return View();

        }
        private void GetCity()
        {
            List<CityMaster> lstCity = _patientRepo.GetCityList();
            ViewBag.City = lstCity;
        }
        public List<CityMaster> GetCityDetails()
        {
            List<CityMaster> lstCity = _patientRepo.GetCityList();
            //ViewBag.City = lstCity;

            return lstCity;
        }

        //private void GetGenderValue()
        //{
        //    List<string> GenderLst = new List<string>();
        //    GenderLst.Add("Male");
        //    GenderLst.Add("Female");
        //    GenderLst.Add("Others");
        //    ViewBag.Gender = GenderLst;
        //}
        private void GetGenderValue()
        {
            List<string> GenderLst = new List<string>();
            GenderLst.Add("Male");
            GenderLst.Add("Female");
            GenderLst.Add("Others");
            ViewBag.Gender = GenderLst;
        }
        private void GetReleationType()
        {
            List<string> RelType = new List<string>();
            RelType.Add("S/o");
            RelType.Add("D/o");
            RelType.Add("W/o");
            RelType.Add("C/o");
            ViewBag.RelType = RelType;
        }
        public List<ReleationTypeMaster> GetReleationTypeByHospitalId()
        {
            List<ReleationTypeMaster> RelType = new List<ReleationTypeMaster>();
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            RelType = _patientRepo.GetReleationTypeByHospitalId(HospitalId);
            //ViewBag.Doctor = list;
            return RelType;
        }
        private void GetBloodGroup()
        {
            List<BloodGroupMaster> lstBloodGroup = new List<BloodGroupMaster>();
            lstBloodGroup = _patientRepo.GetAllBloodGroup();
            ViewBag.BloodGroup = lstBloodGroup;
        }
        public List<BloodGroupMaster> GetBloodGroupDetails()
        {
            List<BloodGroupMaster> lstBloodGroup = new List<BloodGroupMaster>();
            lstBloodGroup = _patientRepo.GetAllBloodGroup();
            //ViewBag.BloodGroup = lstBloodGroup;
            return lstBloodGroup;
        }
        //private void GetGender()
        //{
        //    List<GenderMaster> lstGender = new List<GenderMaster>();
        //    lstGender = _patientRepo.GetAllGender();
        //    ViewBag.Gender = lstGender;
        //}
        //private void GetGender()
        //{
        //    List<GenderMaster> lstGender = new List<GenderMaster>();
        //    lstGender = _patientRepo.GetAllGender();
        //    ViewBag.Gender = lstGender;
        //}
        [HttpGet]
        public List<GenderMaster> GetAllGender()
        {
            List<GenderMaster> lstGender = new List<GenderMaster>();
            lstGender = _patientRepo.GetAllGender();
            //ViewBag.Gender = lstGender;
            return lstGender;
        }
        private void GetDoctorByHospitalID()
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorMaster> list = new List<DoctorMaster>();
            list = _patientRepo.GetDoctorByHospitalID(HospitalId);
            ViewBag.Doctor = list;
        }
        [HttpGet]
        public List<DoctorMaster> GetDoctorByHospitalIDForIPAdmission()
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorMaster> list = new List<DoctorMaster>();
            list = _patientRepo.GetDoctorByHospitalID(HospitalId);
            return list;
        }
        private void GetDepartmentByHospitalID()
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DepartmentMaster> list = new List<DepartmentMaster>();
            list = _patientRepo.GetDepartmentByHospitalID();
            ViewBag.Department = list;
        }
        public List<DepartmentMaster> GetDepartmentDetailsByHospitalID()
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DepartmentMaster> list = new List<DepartmentMaster>();
            list = _patientRepo.GetDepartmentByHospitalID();
            return list;
        }
        private void GetAllState()
        {
            List<StateMaster> list = _patientRepo.GetAllState();
            ViewBag.State = list;
        }
        public List<ProMaster> GetAllPro()
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ProMaster> list = _patientRepo.GetAllPro(HospitalId);
            ViewBag.PRO = list;

            return list;
        }

        public List<StateMaster> GetAllStateDetails()
        {
            List<StateMaster> list = _patientRepo.GetAllState();
            return list;
        }
        private void GetAllCountry()
        {
            List<CountryMaster> list = _patientRepo.GetAllCountry();
            ViewBag.Country = list;
        }
        private void GetAllClinic()
        {
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ClinicMaster> list = new List<ClinicMaster>();
            list = _patientRepo.GetClinicByHospitalID(HospitalId);
            list = list.Where(x => x.ClinicID == ClinicID).ToList();
            ViewBag.Clinic = list;
        }
        private void GetAllSpeciality()
        {
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<SpecialityMaster> list = new List<SpecialityMaster>();
                list = _patientRepo.GetAllSpeciality();
                ViewBag.Speciality = list;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private void GetGenderCount()
        {
            try
            {
                string[] colors = new string[] { "aquamarine", "blue", "green", "red" };
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<GenderCountChart> list = new List<GenderCountChart>();
                list = _patientRepo.GetGenderCount(HospitalId);
                for (int i = 0; i < list.Count(); i++)
                {
                    list[i].fill = colors[i];
                }
                ViewBag.GenderCount = list;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private void GetGenderCollection()
        {
            try
            {
                string[] colors = new string[] { "aquamarine", "blue", "green", "red" };
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<GenderwiseCollection> list = new List<GenderwiseCollection>();
                list = _patientRepo.GetGenderCollection(HospitalId);
                for (int i = 0; i < list.Count(); i++)
                {
                    list[i].fill = colors[i];
                }
                ViewBag.TotalCollection = list;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        [HttpPost]
        public JsonResult UpdatePatientMaster([FromBody] PatientView model)
        {
            List<PatientView> lstResult = new List<PatientView>();
            try
            {
                if (model != null)
                {
                    UpdatePatient(model);
                    if (model.RefferdBy != 0 && model.RefferdBy != null)
                    {
                        long ReferredID = _patientRepo.IsReferredByCorporate((int)model.RefferdBy);
                        if (ReferredID > 0)
                        {
                            model.PatientTypeID = 2;
                        }
                        else
                        {
                            model.PatientTypeID = 1;
                        }
                    }
                    else if (model.GroupId > 0)
                    {
                        model.PatientTypeID = 2;
                    }
                    else
                    {
                        model.PatientTypeID = 1;
                    }
                    UpdatePatientRegDetail(model);
                    string Gender = model.Gender;
                    string Age = model.AgeYear.ToString();
                    string Name = model.FirstName + " " + model.SecondName;
                    string patID = model.PatientID;
                    string Releation = model.RelationName;
                    int Count = _cashBillRepo.UpdatePharmacyPatDeatilsByPatID(Gender, Name, Age, patID, Releation);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { Header = lstResult });
        }

        [HttpPost]
        public void SavePatientPhoto()
        {
            try
            {
                var files = HttpContext.Request.Form.Files;
                PatientPhoto = files;
                if (files != null)
                {
                    byte[] phbyte = CommonSetting.GetImageBytes(files[0]);
                    HttpContext.Session.SetObjectAsJson("PatientPhotoByte", phbyte);
                    //Session["PatientPhotoByte"] = phbyte;
                }
                //else
                //{
                //    HttpContext.Session.SetString("PatientPhotoByte","");
                //}


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        [HttpPost]
        public IActionResult PatientRegistration([Bind] PatientView model)
        {

            string PrintKSheet = "";
            string VisitType = "";
            long HospitalID = 0;
            long ClinicID = 0;
            string featuresName = "";
            try
            {
                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                List<HospitalMaster> lst = new List<HospitalMaster>();
                Patient patient = new Patient();
                //var files = HttpContext.Request.Form.Files;
                //PatientPhoto = files[0];
                if (model.PatientID == "" || model.PatientID == null)
                {
                    VisitType = "New";
                    model.VisitType = VisitType;
                }
                else
                {
                    VisitType = "Follow";
                    model.VisitType = VisitType;
                }

                //SavePatientPhotoInFolder();

                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                string ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                if (model.Country == null || model.Country == 0)
                {
                    string Countryname = model.CountryName;
                    string Countrycode = model.CountryCode;
                    string Userid = HttpContext.Session.GetString("Userseqid");
                    int CountrySeqId = _countryRepo.InsertnewCountry(Countryname, Countrycode, Userid, CreatedDatetime, ModifiedDatetime);
                    model.Country = CountrySeqId;
                }
                if (model.State == null || model.State == 0)
                {
                    string Statename = model.StateName;
                    int CountryID = Convert.ToInt32(model.Country);
                    string Userid = HttpContext.Session.GetString("Userseqid");
                    int StateSeqId = _stateRepo.InsertnewState(Statename, CountryID, Userid, CreatedDatetime, ModifiedDatetime);
                    model.State = StateSeqId;
                }
                if (model.City == null || model.City == 0)
                {
                    string Cityname = model.CityName;
                    int CountryID = Convert.ToInt32(model.Country);
                    int StateID = Convert.ToInt32(model.State);
                    string Userid = HttpContext.Session.GetString("Userseqid");
                    int CitySeqId = _cityRepo.InsertnewCity(Cityname, CountryID, StateID, Userid, CreatedDatetime, ModifiedDatetime);
                    model.City = Convert.ToInt32(CitySeqId);
                }
                if (model.GroupId > 0 && !string.IsNullOrEmpty(model.StaffDepartment) && !string.IsNullOrWhiteSpace(model.StaffDepartment))
                {
                    model.StaffDepartment = model.StaffDepartment.ToUpper();
                    model.StaffDepartmentID = 0;
                    StaffDepartmentMaster staffDepartment = new StaffDepartmentMaster()
                    {
                        DepartmentName = model.StaffDepartment,
                        CompanyID = model.GroupId,
                        CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        CreatedDatetime = CreatedDatetime,
                        ClinicID = ClinicID,
                        HospitalID = HospitalID
                    };
                    if (!_patientRepo.IsStaffDepartmentExists(staffDepartment, out long DepartmentID))
                    {
                        model.StaffDepartmentID = _patientRepo.CreateNewStaffDepartment(staffDepartment);
                    }
                    else if (DepartmentID > 0)
                    {
                        model.StaffDepartmentID = DepartmentID;
                    }
                }
                if (model.GroupId > 0 && !string.IsNullOrEmpty(model.StaffDesignation) && !string.IsNullOrWhiteSpace(model.StaffDesignation))
                {
                    model.StaffDesignation = model.StaffDesignation.ToUpper();
                    model.StaffDesignationID = 0;
                    StaffDesignationMaster staffDesignation = new StaffDesignationMaster()
                    {
                        DesignationName = model.StaffDesignation,
                        CompanyID = model.GroupId,
                        CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        CreatedDatetime = CreatedDatetime,
                        ClinicID = ClinicID,
                        HospitalID = HospitalID
                    };

                    if (!_patientRepo.IsStaffDesignationExists(staffDesignation, out long DesignationID))
                    {
                        model.StaffDesignationID = _patientRepo.CreateNewStaffDesignation(staffDesignation);
                    }
                    else if (DesignationID > 0)
                    {
                        model.StaffDesignationID = DesignationID;
                    }
                }
                //if (model.PatientTypeID == null)
                //{
                //    model.PatientTypeID = 1;
                //}
                if (model.RefferdBy != 0 && model.RefferdBy != null)
                {
                    long ReferredID = _patientRepo.IsReferredByCorporate((int)model.RefferdBy);
                    if (ReferredID > 0)
                    {
                        model.PatientTypeID = 2;
                    }
                    else
                    {
                        model.PatientTypeID = 1;
                    }
                }
                else if (model.GroupId > 0)
                {
                    model.PatientTypeID = 2;
                }
                else
                {
                    model.PatientTypeID = 1;
                }

                if (!string.IsNullOrWhiteSpace(model.PatientID))
                {
                    if (_patientRepo.IsPatientExists(model.PatientID, HospitalID))
                    {
                        if (!_patientRepo.IsRegTodayDocPatientExists(model.PatientID, (int)model.DoctorID, CreatedDatetime, ClinicID))
                            InsertNewVisit(model);
                    }
                    else
                    {
                        InsertNewPatient(model);
                        TempData["Register"] = "Patient Create Success full";
                    }
                }
                else
                {
                    InsertNewPatient(model);
                    TempData["Register"] = "Patient Create Success full";
                }
                if (model.IsPrescription == true)
                {
                    lst = _hospitalRepo.GetHospitalDetails(HospitalID);
                    bool IsPrescription = lst[0].IsPrescription;
                    GetKShettPrint(model.PatientID, VisitType, IsPrescription);
                }
                else
                {
                    accessor.HttpContext.Session.SetString("KSheetPrint", "");
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            if (model.ToOrderScreen)
            {
                accessor.HttpContext.Session.SetString("PatientID", model.PatientID);
                accessor.HttpContext.Session.SetString("ToOrderScreen", "True");
            }
            else
            {
                accessor.HttpContext.Session.SetString("PatientID", "");
                accessor.HttpContext.Session.SetString("ToOrderScreen", "False");
            }

            List<PatientView> lstPatview = new List<PatientView>();
            List<FeaturesInfo> lstfeatures = new List<FeaturesInfo>();
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));

            lstPatview.Add(model);
            HttpContext.Session.SetObjectAsJsonLsit("PatientViewData", lstPatview.ToArray());
            lstfeatures = _userRoleRepo.GetAllFeaturesByRoleID(RoleID);

            bool isWhatsappFeaturePresent = lstfeatures.Any(f => f.FeatureName == "Registration Whatsapp");

            if (isWhatsappFeaturePresent)
            {
                return RedirectToAction("WhatsappSend", "Patient");
            }
            else
            {
                return RedirectToAction("PatientRegistrationNew", "Patient");
            }


        }
        public async Task<IActionResult> WhatsappSend()
        {
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));

                List<PatientView> lstModel = HttpContext.Session.GetObjectFromJsonList<PatientView>("PatientViewData");
                PatientView model = lstModel[0];

                var template = await _context.WhatsAppTemplate
                    .Where(p => p.TemplateKey!.Key == Constants.WhatsApp.Templates.Registration
                                && p.HospitalId == HospitalID
                                && p.ClinicId == ClinicID)
                    .FirstOrDefaultAsync();

                var PatientName = string.IsNullOrWhiteSpace(model.SecondName) ? model.FirstName : model.FirstName + " " + model.SecondName;               
                if (template != null)
                {
                    model.WhatsappDesc = string.Format(template.FormatString ?? BusinessResource.template_registration, PatientName, model.PatientID);
                }
                else
                {
                    model.WhatsappDesc = string.Empty; 
                }

                return View(model);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                return StatusCode(500, "Internal server error");
            }
        }




        public void ClearKSheetValue()
        {
            accessor.HttpContext.Session.SetString("KSheetPrint", "");
        }
        public void ClearToOrderScreen()
        {
            accessor.HttpContext.Session.SetString("PatientID", "");
            accessor.HttpContext.Session.SetString("ToOrderScreen", "");
        }
        public void GetKShettPrint(string PatientID, string VisitType, bool IsPrescription)
        {
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            DataTable dtResult = new DataTable();
            DataTable hdtresult = new DataTable();
            StringBuilder sb = new StringBuilder();
            string font1 = "\"Bar-Code 39\"";
            string PrintKSheet = "";
            long SeqId = 0;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                dtResult = _patientRepo.GetPatientByID(PatientID, HospitalID);
                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                string HospitalNames = lstHospital[0].HospitalName;
                hdtresult = _patientRepo.GetPrescriptionHospitalName();

                foreach (DataRow dtRow in hdtresult.Rows)
                {
                    string Hospital = dtRow["HospitalName"].ToString();
                    if (Hospital.Contains(HospitalNames))
                    {
                        SeqId = Convert.ToInt64(dtRow["SeqId"]);

                    }
                }
                if (SeqId == 1)
                {
                    string FirstName = Convert.ToString(dtResult.Rows[0]["FirstName"]);
                    string SecondName = Convert.ToString(dtResult.Rows[0]["SecondName"]);
                    string PatientAddress1 = Convert.ToString(dtResult.Rows[0]["PatientAddress1"]);
                    string PatientAddress2 = Convert.ToString(dtResult.Rows[0]["PatientAddress2"]);
                    if (PatientAddress1 == null)
                    {
                        PatientAddress1 = "";
                    }
                    if (PatientAddress2 == null)
                    {
                        PatientAddress2 = "";
                    }
                    string PatientName = FirstName + " " + SecondName;
                    string Address = PatientAddress1 + " " + PatientAddress2;
                    string BirthDate = Convert.ToString(dtResult.Rows[0]["BirthDate"]);


                    long AgeYear = 0;
                    long AgeMonth = 0;
                    long AgeDay = 0;
                    if (!string.IsNullOrWhiteSpace(BirthDate))
                    {
                        DateTime ageDate = DateTime.Now;
                        DateTime dob = getDataformat(BirthDate, ageDate);
                        Age age = new Age();
                        age = CommonSetting.GetAge(dob, DateTime.Today);
                        AgeYear = age.years;
                        AgeMonth = age.months;
                        AgeDay = age.days;
                    }
                    else
                    {
                        AgeYear = Convert.ToInt32(dtResult.Rows[0]["AgeYear"]);
                        AgeMonth = Convert.ToInt32(dtResult.Rows[0]["AgeMonth"]);
                        AgeDay = Convert.ToInt32(dtResult.Rows[0]["AgeDay"]);
                    }
                    var imageString = "";
                    var HospitalName = lstHospital[0].HospitalName;
                    var HospitalAddress = lstHospital[0].HospitalAddress;
                    var HospitalAddress1 = lstHospital[0].HospitalAddress1;
                    var HospitalAddress2 = lstHospital[0].HospitalAddress2;
                    var City = lstHospital[0].City;
                    var HospitalMobileNo = lstHospital[0].HospitalMobileNo;
                    var HospitalLogoUrl = lstHospital[0].HospitalLogoUrl;
                    var OtherLogoUrl = lstHospital[0].OtherLogoUrl;
                    var HospitalEmail = lstHospital[0].HospitalEmail;
                    var HospitalWebsite = lstHospital[0].HospitalWebsite;


                    if (lstHospital[0].HospitalLogo != null)
                    {
                        imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                    }

                    sb.Append(@"<table style='width:50%;float:left;margin-top:5%;'>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td >");
                    sb.Append(@"<table style='width:100%;margin-left: 30%;' >");
                    sb.Append(@"<tr>");
                    sb.Append(@" <td><b></b>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td><b></b><b></b><b></b><b></b></b><b></b><b></b><b></b><b style='display:none;'>:</b></td>");
                    sb.Append(@"<td style='font-size: 13px;'>" + dtResult.Rows[0]["PatientID"].ToString() + "</td>");
                    sb.Append(@"</tr>");
                    sb.Append(@" <tr>");
                    sb.Append(@" <td style='font-size: 13px;'><b></b>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td><b></b><b></b><b></b><b></b></b><b></b><b style='display:none;'>:</b></td>");
                    sb.Append(@"<td style='font-size: 13px;'>" + PatientName + @"</td>");
                    sb.Append(@"</tr>");
                    sb.Append(@" <tr style='height:1px;border:1px solid gray;'>");
                    sb.Append(@" <td style='font-size: 13px;'><b></b>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td><b></b><b></b><b></b><b></b><b></b><b></b><b style='display:none;'>:</b></td>");
                    sb.Append(@"<td style='font-size: 13px;'>" + dtResult.Rows[0]["VisitDatetime"].ToString() + @"</td>");
                    sb.Append(@"</tr>");
                    sb.Append(@"</table>");
                    sb.Append(@"</table>");
                    sb.Append(@"<table style='width:50%;float:right;margin-top:4%;'>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td >");
                    sb.Append(@"<table >");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style ='font-size: 13px;'><b> Age/Sex </b>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td><b>:</b></td>");
                    sb.Append(@"<td style='font-size: 13px;'>" + AgeYear.ToString() + "Y/" + dtResult.Rows[0]["Gender"].ToString() + @"</td>");
                    sb.Append(@"</tr>");
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style = 'font-size: 13px;'>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td><b></b></td>");
                    sb.Append(@"<td style = 'font-size: 13px;' > " + dtResult.Rows[0]["PatientID"].ToString() + @" </td>");
                    sb.Append(@" </tr>");
                    sb.Append(@"");
                    sb.Append(@" <tr style='height:1px;border:1px solid gray;'>");
                    sb.Append(@" <td style='font-size: 13px;'><b>Address</b>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td><b>:</b></td>");
                    sb.Append(@"<td style='font-size: 13px;'>" + Address + @"</td>");
                    sb.Append(@"</tr>");
                    sb.Append(@" <tr style='height:1px;border:1px solid gray;'>");
                    sb.Append(@" <td style='font-size: 13px;'><b>Phone</b>");
                    sb.Append(@"</td>");
                    sb.Append(@"<td><b>:</b></td>");
                    sb.Append(@"<td style='font-size: 13px;'>" + dtResult.Rows[0]["MobileNumber"].ToString() + @"</td>");
                    sb.Append(@"</tr>");
                    sb.Append(@"</table>");
                    sb.Append(@"</table>");





                    sb.Append(@"
                              <table style='width:100%;'>
                               <tr >
                            <td style='font-size: 18px;'>OUT PATIENT CASE RECORD
                            </td>
                             </tr >
                           </table>
                            <table align='center' style='margin-top: 14%;float:left;font-size:16px;width:50%;border-collapse:collapse;'>
                               <tr >
                            <td style='font-size: 13px;'>UHID
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["PatientID"].ToString() + @"</td>
                             </tr>
                          
                            <tr >
                            <td style='font-size: 13px;'>Gender
                            </td>
                            <td><b>:</b></td>
                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["Gender"].ToString() + @"</td>
                             </tr>
                             <tr >
                            <td style='font-size: 13px;'>Name
                            </td>
                            <td ><b>:</b></td>
                            <td style='font-size: 13px;'>" + PatientName + @"</td>
                             </tr>
                              <tr >
                            <td style='font-size: 13px;'>Address
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + Address + @"</td>
                             </tr>
                              <tr >
                            <td style='font-size: 13px;'>Phone
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["MobileNumber"].ToString() + @"</td>
                             </tr>
                               </table>
                            <table align='center' style='margin-top: 14%;float:right;font-size:16px;width:50%;border-collapse:collapse;'>
                            <tr >
                              <td style='font-size: 13px;'>Age
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + AgeYear.ToString() + "Y/" + AgeMonth.ToString() + "M/" + AgeDay.ToString() + @"D</td>
                            </tr>
                             <tr >
                            <td style='font-size: 13px;'>Visit Date
                            <td ><b>:</b></td>
                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["VisitDatetime"].ToString() + @"</td>
                            </td>
                             </tr> 
                            <tr>
                            <td style='font-size: 13px;'>Visit
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + VisitType + @"</td>
                            </tr>
                            <tr >
                            <td style='font-size: 13px;'>Consultant
                            </td>
                            <td style='font-size: 13px;'><b>:</b></td>
                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["DoctorName"].ToString() + @"</td>
                            </tr>
                                </table>
                         

                           
                            ");
                }
                else if (SeqId == 2)
                {
                    string urlpath = _configuration.GetSection("ConnectionStrings").GetSection("PhotoPortNumber").Value;
                    string path = _configuration.GetSection("ConnectionStrings").GetSection("PatientPhotoInsertPath").Value;
                    string PatientPhotoBase64 = "";
                    string UploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
                    //var filePath = Path.Combine(urlpath, "710Photo" + ".png");
                    //using (var handler = new HttpClientHandler { })
                    //using (var client = new HttpClient(handler))
                    //{
                    //    var bytes =  client.GetByteArrayAsync(filePath);
                    //   return "image/jpeg;base64," + Convert.ToBase64String(bytes);
                    //}
                    //if (System.IO.File.Exists(filePath))
                    //{
                    //byte[] imageArray = System.IO.File.ReadAllBytes(filePath);
                    //if (imageArray.Length > 0)
                    //{
                    //    string base64ImageRepresentation = Convert.ToBase64String(imageArray);
                    //    PatientPhotoBase64 = base64ImageRepresentation;
                    //}
                    //}
                    //else
                    //{
                    //    PatientPhotoBase64 = "";
                    //}
                    string FirstName = Convert.ToString(dtResult.Rows[0]["FirstName"]);
                    string SecondName = Convert.ToString(dtResult.Rows[0]["SecondName"]);
                    string PatientAddress1 = Convert.ToString(dtResult.Rows[0]["PatientAddress1"]);
                    string PatientAddress2 = Convert.ToString(dtResult.Rows[0]["PatientAddress2"]);
                    if (PatientAddress1 == null)
                    {
                        PatientAddress1 = "";
                    }
                    if (PatientAddress2 == null)
                    {
                        PatientAddress2 = "";
                    }
                    string PatientName = FirstName + " " + SecondName;
                    string Address = PatientAddress1 + " " + PatientAddress2;
                    string BirthDate = Convert.ToString(dtResult.Rows[0]["BirthDate"]);


                    long AgeYear = 0;
                    long AgeMonth = 0;
                    long AgeDay = 0;
                    if (!string.IsNullOrWhiteSpace(BirthDate))
                    {
                        DateTime ageDate = DateTime.Now;
                        DateTime dob = getDataformat(BirthDate, ageDate);
                        Age age = new Age();
                        age = CommonSetting.GetAge(dob, DateTime.Today);
                        AgeYear = age.years;
                        AgeMonth = age.months;
                        AgeDay = age.days;
                    }
                    else
                    {
                        AgeYear = Convert.ToInt32(dtResult.Rows[0]["AgeYear"]);
                        AgeMonth = Convert.ToInt32(dtResult.Rows[0]["AgeMonth"]);
                        AgeDay = Convert.ToInt32(dtResult.Rows[0]["AgeDay"]);
                    }
                    var imageString = "";
                    var HospitalName = lstHospital[0].HospitalName;
                    var HospitalAddress = lstHospital[0].HospitalAddress;
                    var HospitalAddress1 = lstHospital[0].HospitalAddress1;
                    var HospitalAddress2 = lstHospital[0].HospitalAddress2;
                    var City = lstHospital[0].City;
                    var HospitalMobileNo = lstHospital[0].HospitalMobileNo;
                    var HospitalLogoUrl = lstHospital[0].HospitalLogoUrl;
                    var OtherLogoUrl = lstHospital[0].OtherLogoUrl;
                    var HospitalEmail = lstHospital[0].HospitalEmail;
                    var HospitalWebsite = lstHospital[0].HospitalWebsite;

                    //if (lstHospital[0].HospitalLogo != null)
                    //{
                    //    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                    //}
                    //sb.Append(@"<table style='width:100%;'>");
                    //sb.Append(@"<tr>");
                    //sb.Append(@"<td style = 'width:20%'>");
                    //sb.Append(@"<table>");
                    //sb.Append(@"<tr>");
                    //sb.Append(@"<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + HospitalLogoUrl + "' width='90%' style='margin-left: 25px;'></td>");
                    //sb.Append(@"</tr>");
                    //sb.Append(@"</table>");
                    //sb.Append(@"</td>");
                    //sb.Append(@"<td style = 'width:60%'>");
                    //sb.Append(@"<table style='width:100%;'>");
                    //sb.Append(@"<tr>");
                    //sb.Append(@"<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalName + "</td>");
                    //sb.Append(@"</tr>");
                    //sb.Append(@"<tr>");
                    //sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>");
                    //sb.Append(@"</tr>");
                    //if (HospitalAddress2 != "" || City != "")
                    //{
                    //    sb.Append(@"<tr>");
                    //    if (HospitalAddress2 != "" && City != "")
                    //    {
                    //        sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalAddress2 + ", " + City + "</td> ");
                    //    }
                    //    else if (HospitalAddress2 != "")
                    //    {
                    //        sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalAddress2 + "</td> ");
                    //    }
                    //    else if (City != "")
                    //    {
                    //        sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + City + "</td> ");
                    //    }
                    //    sb.Append(@"</tr>");
                    //}
                    //sb.Append(@"<tr>");
                    //sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>Phone: " + HospitalMobileNo + "</td>");
                    //sb.Append(@"</tr>");
                    ////if (HospitalEmail != "" || HospitalWebsite != "") {
                    //if (HospitalEmail != "")
                    //{
                    //    sb.Append(@"<tr>");
                    //    sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>");
                    //    sb.Append(@"" + HospitalEmail);
                    //    sb.Append(@"</td>");
                    //    sb.Append(@"</tr>");
                    //}
                    //if (HospitalWebsite != "")
                    //{
                    //    sb.Append(@"<tr>");
                    //    sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>");
                    //    sb.Append(@"" + HospitalWebsite);
                    //    sb.Append(@"</td>");
                    //    sb.Append(@"</tr>");
                    //}
                    //var NABL = false;
                    //sb.Append(@"</table>");
                    //sb.Append(@"</td>");
                    //sb.Append(@"<td style = 'width:20%'>");
                    //sb.Append(@"<table> ");
                    //sb.Append(@"<tr>");
                    //sb.Append(@"</table>");
                    //sb.Append(@"</table>");


                    sb.Append(@"
                               <table style='border:1px solid gray;width: 100%;height: 30px;background-color: #80808066;'>
                              <tr><td style='font-size: 13px;'><b>OUT PATIENT CASE RECORD</td>
                               </tr></table>
                            <table align='center' style='border:1px solid gray;float:left;font-size:16px;width:50%;border-collapse:collapse;'>
                            <tr>
                            <td style='font-size: 13px;'><b>Patient Name</b>
                            </td>
                            <td><b>:</b></td>
                            <td style='font-size: 13px;'>" + PatientName + @"</td>
                             </tr>
                            <tr >
                            <td style='font-size: 13px;'><b>Gender</b>
                            </td>
                            <td><b>:</b></td>
                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["Gender"].ToString() + @"</td>
                             </tr>
                            <tr >
                            <td style='font-size: 13px;'><b>UHID</b>
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["PatientID"].ToString() + @"</td>
                             </tr>
                              <tr >
                            <td style='font-size: 13px;'><b>Address</b>
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + Address + @"</td>
                             </tr>
                            
                            <table align='center' style='border:1px solid gray;float:left;font-size:16px;width:50%;border-collapse:collapse;'>
                            <tr >
                              <td style='font-size: 13px;'><b>Age</b>
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + AgeYear.ToString() + "Y/" + AgeMonth.ToString() + "M/" + AgeDay.ToString() + @"D</td>
                            </tr>
                             <tr >
                            <td style='font-size: 13px;'><b>Visit Date</b>
                            <td ><b>:</b></td>
                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["VisitDatetime"].ToString() + @"</td>
                            </td>
                             </tr> 
                            <tr >
                            <td style='font-size: 13px;'><b>Visit</b>
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + VisitType + @"</td>
                            </tr>
                            <tr >
                            <td style='font-size: 13px;'><b>Consultant</b>
                            </td>
                            <td style='font-size: 13px;'><b>:</b></td>
                            <td >" + dtResult.Rows[0]["DoctorName"].ToString() + @"</td>
                            </tr>
                            </table>
                          
                            <table  style='border: 1px solid gray;width: 100%;height: 120px;'>
                            <tr>
                            <td style='font-size: 13px;'><b>Chief Complaints:</b>
                            </td>
                             <tr>
                             </table>
                            <table  style='border: 1px solid gray;width: 100%;border-collapse: collapse;' table-bordered table-hover dataTable table-reflow>
                            <tr style='height: 30px;border:1px solid gray;border-collapse: collapse;'>
                            <td style='font-size: 13px;border-right:1px solid;'><b>Height</b>
                             </td>
                             <td style='font-size: 13px;border-right:1px solid;'><b>Weight</b>
                             </td>
                             <td style='font-size: 13px;border-right:1px solid;'><b>Pulse</b>
                              </td>
                             <td style='font-size: 13px;border-right:1px solid;'><b>BP</b>
                             </td>
                             <td style='font-size: 13px;border-right:1px solid;'><b>Temp</b>
                             </td>
                              <td style='font-size: 13px;border-right:1px solid;'><b>DM</b>
                             </td>
                               <td style='font-size: 13px;border-right:1px solid;'><b>HT</b>
                             </td>
                              <td style='font-size: 13px;border-right:1px solid;'><b>BA</b>
                             </td>
                               <td style='font-size: 13px;border-right:1px solid;'><b>FITS</b>
                             </td>
                               <td style='font-size: 13px;'><b>SPO2</b>
                             </td>
                               
                             </tr>
                             <tr style='height: 40px;border:1px solid gray;'>
                            <td style='height:55px;border-right:1px solid;'>
                            </td>
                           <td style='height:55px;border-right:1px solid;'>
                             </td>
                              <td style='height:55px;border-right:1px solid;'>
                             </td>
                             <td style='height:55px;border-right:1px solid;'>
                              </td>
                              <td style='height:55px;border-right:1px solid;'>
                             </td>
                              <td style='height:55px;border-right:1px solid;'>
                             </td>  <td style='height:55px;border-right:1px solid;'>
                             </td>  <td style='height:55px;border-right:1px solid;'>
                             </td>  <td style='height:55px;border-right:1px solid;'>
                             </td>  <td style='height:55px;'>
                             </td>
                             </tr>
                             </table>
                             <table  style='border: 1px solid gray;width: 100%;height: 120px;'>
                            <tr>
                            <td style='font-size: 13px;'><b>Clinical Findings:</b>
                            </td>
                             <tr>
                             </table>
                               <table style='border: 1px solid gray;width: 100%;border-collapse: collapse;height:120px;'>
                              <tr><td style='font-size: 13px;'><b>Diagnosis</td>
                               </tr>
                               </table>
                              <table  style='border: 1px solid gray;width: 100%;border-collapse: collapse;'>
                             <tr style='height: 30px;border:1px solid gray;border-collapse: collapse;'>
                            <td style='font-size: 13px;border-right:1px solid;width: 50%;'><b>Investigations</b>
                             </td>
                             <td style='font-size: 13px;border-left:1px solid;'><b>Plan</b>
                             </td>
                             </tr>
                             <tr >
                            <td style='height:10px;border-left:1px solid;height: 200px;'>
                            </td>
                            <td style='height:10px;border-left:1px solid;>
                            </td>
                            </tr>
                               </table>
                    ");


                }
                else if (SeqId == 3)
                {
                    string FirstName = Convert.ToString(dtResult.Rows[0]["FirstName"]);
                    string SecondName = Convert.ToString(dtResult.Rows[0]["SecondName"]);
                    string PatientAddress1 = Convert.ToString(dtResult.Rows[0]["PatientAddress1"]);
                    string PatientAddress2 = Convert.ToString(dtResult.Rows[0]["PatientAddress2"]);
                    string DoctorName = Convert.ToString(dtResult.Rows[0]["DoctorName"]);
                    string DoctorDegree = Convert.ToString(dtResult.Rows[0]["DoctorDegree"]);
                    string PostGraduationDegree = Convert.ToString(dtResult.Rows[0]["PostGraduationDegree"]);
                    string SuperSpecialityDegree = Convert.ToString(dtResult.Rows[0]["SuperSpecialityDegree"]);
                    if (PatientAddress1 == null)
                    {
                        PatientAddress1 = "";
                    }
                    if (PatientAddress2 == null)
                    {
                        PatientAddress2 = "";
                    }
                    string PatientName = FirstName + " " + SecondName;
                    string PatientType = "";
                    if (Convert.ToInt16(dtResult.Rows[0]["PatType"]) == 0)
                    {
                        PatientType = "OP";
                    }
                    else
                    {
                        PatientType = "IP";
                    }
                    string Address = PatientAddress1 + " " + PatientAddress2;
                    string BirthDate = Convert.ToString(dtResult.Rows[0]["BirthDate"]);
                    string Doctor = DoctorName + " " + DoctorDegree + " " + PostGraduationDegree + " " + SuperSpecialityDegree;
                    long AgeYear = 0;
                    long AgeMonth = 0;
                    long AgeDay = 0;
                    if (!string.IsNullOrWhiteSpace(BirthDate))
                    {
                        DateTime ageDate = DateTime.Now;
                        DateTime dob = getDataformat(BirthDate, ageDate);
                        Age age = new Age();
                        age = CommonSetting.GetAge(dob, DateTime.Today);
                        AgeYear = age.years;
                        AgeMonth = age.months;
                        AgeDay = age.days;
                    }
                    else
                    {
                        AgeYear = Convert.ToInt32(dtResult.Rows[0]["AgeYear"]);
                        AgeMonth = Convert.ToInt32(dtResult.Rows[0]["AgeMonth"]);
                        AgeDay = Convert.ToInt32(dtResult.Rows[0]["AgeDay"]);
                    }
                    var HospitalimageString = "";
                    var OtherimageString = "";
                    var HospitalName = lstHospital[0].HospitalName;
                    var HospitalAddress = lstHospital[0].HospitalAddress;
                    var HospitalAddress1 = lstHospital[0].HospitalAddress1;
                    var HospitalAddress2 = lstHospital[0].HospitalAddress2;
                    var City = lstHospital[0].City;
                    var HospitalMobileNo = lstHospital[0].HospitalMobileNo;
                    var HospitalLandlineNo= lstHospital[0].HospitalLandlineNo;
                    var HospitalLandlineNo1= lstHospital[0].HospitalLandlineNo1;
                    var HospitalLogo = lstHospital[0].HospitalLogo;
                    var OtherLogo = lstHospital[0].HospitalOtherLogo;
                    var HospitalEmail = lstHospital[0].HospitalEmail;
                    var HospitalWebsite = lstHospital[0].HospitalWebsite;
                    var HospitalPin = lstHospital[0].Pin;
                   

                    if (lstHospital[0].HospitalLogo != null)
                    {
                        HospitalimageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                    }
                    if (lstHospital[0].HospitalOtherLogo != null)
                    {
                        OtherimageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalOtherLogo));
                    }



                    sb.Append(@"
                <header style='display:flex;align-items: center;justify-content: space-between;'>    
                <img src=" + HospitalimageString + @" style='width: 75px;height: 75px;margin-left: 25px;'/>
                <div style='text-align:center;font-weight:bold;'>
                <p style='text-align:center;font-size:175%;margin:0;'>" + HospitalName + @"</p>
                <p style='text-align:center;margin:0;font-size:110%;'>We Treat God Heals<br /> </P>
                <p style='text-align:center;margin:1px;font-size:13px'> <span>" + HospitalAddress + ' ' + HospitalAddress1 + ' ' + HospitalAddress2 + ' ' + City + '-'+ HospitalPin + '.' + @"</span></p>
                </div>
                <img src=" + OtherimageString + @" style='width: 90px;height: 80px;'margin-left: 25px;'/>
                <div style='text-align:center;font-weight:bold;'>
                </header>
                <div style='text-align:center;font-size:13px;'><b>
                Phone:<span>" + HospitalLandlineNo + ',' + HospitalLandlineNo1 + @"</span>
                Mobile:+91<span>" + HospitalMobileNo + @"</span>,
                <span>9159915333</span>,
                <span>9176691750</span>
                /Lab:<span>7305888010</span><br /></b>  
                <span style='text-align:center;color:DodgerBlue;'><u>" + HospitalWebsite + @"</u></span>  
                <span style='padding-left:15px'>Email:</span>  
                <span style='text-align:center;color:DodgerBlue;'><u>"+ HospitalEmail + @"</u> </span>,
                <span style='text-align:center;color:DodgerBlue;'><u>jolenlab@gmail.com</u> </span>
                </div>
                <table style='width: 90%; margin: 0px auto; table-layout: fixed;' >
                <tr >
                <td style='font-size: 11px; text-align: left;font-weight:bold; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>" + Doctor + @"</td>
                </tr>
                </table>
                <table style='width: 90%; margin: 0px auto; table-layout: fixed;' >
                <tr>
                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Consultant</td>
                <td style='font-size: 12px; text-align: right;margin-right:90;font-weight:bold;padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Patient ID:" + dtResult.Rows[0]["PatientID"].ToString() + @"</td>
                </tr>
                </table>
                <hr style=' dashed black;width: 90%;' />
                <table style='width: 90%; margin: 0px auto; table-layout: fixed;' >
	                <tr >
	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Name : <B>" + PatientName + @" </B></td>
	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Gender : " + dtResult.Rows[0]["Gender"].ToString() + @"  </td>
	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Age : " + AgeYear.ToString() + "Y/" + AgeMonth.ToString() + "M/" + AgeDay.ToString() + @"D  </td>
	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Mobile: " + dtResult.Rows[0]["MobileNumber"].ToString() + @" </td>
	                </tr>
	                <tr>
	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Visit : " + VisitType + @"</td>
	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Type : " + PatientType + @" </td>
	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Visit Date : " + dtResult.Rows[0]["VisitDate"].ToString() + @" </td>
	                <td style='font-size: 13px; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Visit Time : " + dtResult.Rows[0]["VisitTime"].ToString() + @" </td>
	                </tr>
                </table>
                <hr style='height:1px;width:90%;background-color:black; padding-top: 0px; padding-bottom: 0px;'>

                <table style='border-collapse:collapse;  width: 90%; margin: 0px auto; table-layout: fixed;' >
                  <caption style='text-align:left;font-size: 14px;'>VITALS</caption>      
	                <tr>
	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>Height :</span><span style='margin-left: 70px; text-align: right;'>cms</span></td>
	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>Weight :</span><span style='margin-left: 70px; text-align: right;'>kg</span></td>
	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>BMI :</span><span style='margin-left: 70px; text-align: right;'>kg/m<sup>2</sup></span></td>
	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>BP :</span><span style='margin-left: 70px; text-align: right;'>mm/Hg</span></td>
	                </tr>
	                <tr>
	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>CBG :</span><span style='margin-left: 75px; text-align: right;'>mg/dl</span></td>
	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>Temp :</span><span style='margin-left: 80px; text-align: right;'>&deg;F</span></td>
	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>PR :</span><span style='margin-left: 80px; text-align: right;'>bpm</span></td>
	                <td style='font-size: 13px; border:1px solid black; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'><span style='text-align: left;'>SPO<sub>2</sub> :</span><span style='margin-left: 70px; text-align: right;'>%</span></td>
	                </tr>
                </table>

               <table style='border-collapse:collapse;  width: 90%; margin: 20px auto; table-layout: fixed;' >
	<tr bgcolor='Gainsboro'>
	<td style='font-size: 14px; border:1px solid black; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;' colspan='2'>PRESENTING ILLNESS:</td>
	</tr>
	<tr style='height:180px'>
	<td style='font-size: 14px; border:1px solid black;' colspan='2'></td>
    </tr>
    <tr bgcolor='Gainsboro'>
    <td style='font-size: 14px; border:1px solid black; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>INVESTIGATION:</td>
	<td style='font-size: 14px; border:1px solid black; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'>Rx:</td>
    </tr>
	<tr style='height:500px'>
    <td style='font-size: 14px; border:1px solid black;'></td>
	<td style='font-size: 14px; border:1px solid black;'></td>
    </tr>
	
    <td style='font-size: 14px; border:0px solid black; text-align: left; padding: 0.5rem; padding-top: 0px; padding-bottom: 0px;'></td>
	
    </tr>	
</table>

                
        

         
          ");

                }


                PrintKSheet = sb.ToString();
                //HttpContext.Session.SetString("KSheetPrint", PrintKSheet);
                accessor.HttpContext.Session.SetString("KSheetPrint", PrintKSheet);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

        }

        public int GetReprintKShettPrint(string PatientID, string VisitType)
        {
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();
            DataTable dtResult = new DataTable();
            StringBuilder sb = new StringBuilder();
            string font1 = "\"Bar-Code 39\"";
            string PrintKSheet = "";
            int retValue = 1;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                dtResult = _patientRepo.GetPatientByID(PatientID, HospitalID);
                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                string urlpath = _configuration.GetSection("ConnectionStrings").GetSection("PhotoPortNumber").Value;
                string path = _configuration.GetSection("ConnectionStrings").GetSection("PatientPhotoInsertPath").Value;
                string PatientPhotoBase64 = "";
                string UploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
                //var filePath = Path.Combine(urlpath, "710Photo" + ".png");
                //using (var handler = new HttpClientHandler { })
                //using (var client = new HttpClient(handler))
                //{
                //    var bytes =  client.GetByteArrayAsync(filePath);
                //   return "image/jpeg;base64," + Convert.ToBase64String(bytes);
                //}
                //if (System.IO.File.Exists(filePath))
                //{
                //byte[] imageArray = System.IO.File.ReadAllBytes(filePath);
                //if (imageArray.Length > 0)
                //{
                //    string base64ImageRepresentation = Convert.ToBase64String(imageArray);
                //    PatientPhotoBase64 = base64ImageRepresentation;
                //}
                //}
                //else
                //{
                //    PatientPhotoBase64 = "";
                //}
                string FirstName = Convert.ToString(dtResult.Rows[0]["FirstName"]);
                string SecondName = Convert.ToString(dtResult.Rows[0]["SecondName"]);
                string PatientAddress1 = Convert.ToString(dtResult.Rows[0]["PatientAddress1"]);
                string PatientAddress2 = Convert.ToString(dtResult.Rows[0]["PatientAddress2"]);
                if (PatientAddress1 == null)
                {
                    PatientAddress1 = "";
                }
                if (PatientAddress2 == null)
                {
                    PatientAddress2 = "";
                }
                string PatientName = FirstName + " " + SecondName;
                string Address = PatientAddress1 + " " + PatientAddress2;
                string BirthDate = Convert.ToString(dtResult.Rows[0]["BirthDate"]);


                long AgeYear = 0;
                long AgeMonth = 0;
                long AgeDay = 0;
                if (!string.IsNullOrWhiteSpace(BirthDate))
                {
                    DateTime ageDate = DateTime.Now;
                    DateTime dob = getDataformat(BirthDate, ageDate);
                    Age age = new Age();
                    age = CommonSetting.GetAge(dob, DateTime.Today);
                    AgeYear = age.years;
                    AgeMonth = age.months;
                    AgeDay = age.days;
                }
                else
                {
                    AgeYear = Convert.ToInt32(dtResult.Rows[0]["AgeYear"]);
                    AgeMonth = Convert.ToInt32(dtResult.Rows[0]["AgeMonth"]);
                    AgeDay = Convert.ToInt32(dtResult.Rows[0]["AgeDay"]);
                }
                var imageString = "";
                var HospitalName = lstHospital[0].HospitalName;
                var HospitalAddress = lstHospital[0].HospitalAddress;
                var HospitalAddress1 = lstHospital[0].HospitalAddress1;
                var HospitalAddress2 = lstHospital[0].HospitalAddress2;
                var City = lstHospital[0].City;
                var HospitalMobileNo = lstHospital[0].HospitalMobileNo;
                var HospitalLogoUrl = lstHospital[0].HospitalLogoUrl;
                var OtherLogoUrl = lstHospital[0].OtherLogoUrl;
                var HospitalEmail = lstHospital[0].HospitalEmail;
                var HospitalWebsite = lstHospital[0].HospitalWebsite;

                if (lstHospital[0].HospitalLogo != null)
                {
                    imageString = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(lstHospital[0].HospitalLogo));
                }
                sb.Append(@"<table style='width:100%;'>");
                sb.Append(@"<tr>");
                sb.Append(@"<td style = 'width:20%'>");
                sb.Append(@"<table>");
                sb.Append(@"<tr>");
                sb.Append(@"<td  style='border-left-color: white;border-right-color: white;border-top-color: white;'><img src='" + HospitalLogoUrl + "' width='90%' style='margin-left: 25px;'></td>");
                sb.Append(@"</tr>");
                sb.Append(@"</table>");
                sb.Append(@"</td>");
                sb.Append(@"<td style = 'width:60%'>");
                sb.Append(@"<table style='width:100%;'>");
                sb.Append(@"<tr>");
                sb.Append(@"<td style='text-align:center;font-size:20px;width:100%;'>" + HospitalName + "</td>");
                sb.Append(@"</tr>");
                sb.Append(@"<tr>");
                sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalAddress + " " + HospitalAddress1 + "</td>");
                sb.Append(@"</tr>");
                if (HospitalAddress2 != "" || City != "")
                {
                    sb.Append(@"<tr>");
                    if (HospitalAddress2 != "" && City != "")
                    {
                        sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalAddress2 + ", " + City + "</td> ");
                    }
                    else if (HospitalAddress2 != "")
                    {
                        sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + HospitalAddress2 + "</td> ");
                    }
                    else if (City != "")
                    {
                        sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>" + City + "</td> ");
                    }
                    sb.Append(@"</tr>");
                }
                sb.Append(@"<tr>");
                sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>Phone: " + HospitalMobileNo + "</td>");
                sb.Append(@"</tr>");
                //if (HospitalEmail != "" || HospitalWebsite != "") {
                if (HospitalEmail != "")
                {
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>");
                    sb.Append(@"" + HospitalEmail);
                    sb.Append(@"</td>");
                    sb.Append(@"</tr>");
                }
                if (HospitalWebsite != "")
                {
                    sb.Append(@"<tr>");
                    sb.Append(@"<td style='text-align:center;font-size:12px;width:100%;'>");
                    sb.Append(@"" + HospitalWebsite);
                    sb.Append(@"</td>");
                    sb.Append(@"</tr>");
                }
                var NABL = false;
                sb.Append(@"</table>");
                sb.Append(@"</td>");
                sb.Append(@"<td style = 'width:20%'>");
                sb.Append(@"<table> ");
                sb.Append(@"<tr>");
                sb.Append(@"</table>");
                sb.Append(@"</table>");


                sb.Append(@"
                               <table style='border:1px solid gray;width: 100%;height: 50px;'>
                              <tr><td style='font-size: 13px;'><b>OUT PATIENT CASE RECORD</td>
                               </tr></table>
                            <table align='center' style='border:1px solid gray;float:left;font-size:16px;width:50%;border-collapse:collapse;'>
                            <tr>
                            <td style='font-size: 13px;'><b>Patient Name</b>
                            </td>
                            <td><b>:</b></td>
                            <td style='font-size: 13px;'>" + PatientName + @"</td>
                             </tr>
                            <tr >
                            <td style='font-size: 13px;'><b>Gender</b>
                            </td>
                            <td><b>:</b></td>
                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["Gender"].ToString() + @"</td>
                             </tr>
                            <tr >
                            <td style='font-size: 13px;'><b>UHID</b>
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["PatientID"].ToString() + @"</td>
                             </tr>
                              <tr >
                            <td style='font-size: 13px;'><b>Address</b>
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + Address + @"</td>
                             </tr>
                            
                            <table align='center' style='border:1px solid gray;float:left;font-size:16px;width:50%;border-collapse:collapse;'>
                            <tr >
                              <td style='font-size: 13px;'><b>Age</b>
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + AgeYear.ToString() + "Y/" + AgeMonth.ToString() + "M/" + AgeDay.ToString() + @"D</td>
                            </tr>
                             <tr >
                            <td style='font-size: 13px;'><b>Visit Date</b>
                            <td ><b>:</b></td>
                            <td style='font-size: 13px;'>" + dtResult.Rows[0]["VisitDatetime"].ToString() + @"</td>
                            </td>
                             </tr> 
                            <tr >
                            <td style='font-size: 13px;'><b>Visit</b>
                            </td>
                            <td  ><b>:</b></td>
                            <td style='font-size: 13px;'>" + VisitType + @"</td>
                            </tr>
                            <tr >
                            <td style='font-size: 13px;'><b>Consultant</b>
                            </td>
                            <td style='font-size: 13px;'><b>:</b></td>
                            <td >" + dtResult.Rows[0]["DoctorName"].ToString() + @"</td>
                            </tr>
                            </table>
                          
                              <table align='left' style='border: 1px solid gray;float: left;border-right: none;width: 30%;height: 300px;'>
                            <tr>
                            <td style='font-size: 13px;'><b>Chief Complaints:</b>
                            </td>
                             <tr>
                            <td style='font-size: 13px;'><b>Other Complaints:</b>
                            </td>
                             </tr>
                             </table>
                             <table align='center' style='border:1px solid gray;border-right: none;border-left: none;width: 40%;height: 300px;margin-left: 30%;'>
                                <tr>
                              <td><img style='width: 60%;margin-left: 35%;' src='" + "data: image / png; base64," + "" + dtResult.Rows[0]["PatientPhoto"].ToString() + @"'/></td>
                              </tr>
                            </table>
                            <table align='right' style='border: 1px solid gray;border-left: none;width: 30%;height: 300px;border-collapse: collapse;margin-top:-43%;'>
                             <tr style='height:1px;border:1px solid gray;'>
                            <td style='font-size: 13px;'><b>Initial Assessment</b>
                            </td>
                             </tr>
                            <tr style='height:1px;border:1px solid gray;'>
                            <td style='font-size: 13px;'><b>Height:</b>
                            </td>
                             </tr>
                            <tr style='height:1px;border:1px solid gray;'>
                            <td style='font-size: 13px;'><b>Weight:</b>
                            </td>
                             </tr>
                              <tr style='height:1px;border:1px solid gray;'>
                            <td style='font-size: 13px;'><b>Pulse:</b>
                            </td>
                             </tr>
                             <tr style='height:1px;border:1px solid gray;'>
                            <td style='font-size: 13px;'><b>BP:</b>
                            </td>
                             </tr>
                            <tr style='height:1px;border:1px solid gray;'>
                            <td style='font-size: 13px;'><b>Temp:</b>
                            </td>
                             </tr>
                             </table>
                    ");

                PrintKSheet = sb.ToString();
                //HttpContext.Session.SetString("KSheetPrint", PrintKSheet);
                accessor.HttpContext.Session.SetString("KSheetPrint", PrintKSheet);




            }
            catch (Exception ex)
            {

            }
            return retValue;

        }
        //public async Task<IActionResult> UrlDatasource([FromBody] DataManagerRequest dm)
        //{
        //    TimezoneUtility timezoneUtility = new TimezoneUtility();
        //    string Timezoneid = HttpContext.Session.GetString("TimezoneID");
        //    if (Timezoneid == "" || Timezoneid == null)
        //        Timezoneid = "India Standard Time";
        //    int Pageindex = dm.Skip;
        //    if (Pageindex > 0)
        //        Pageindex = Pageindex / dm.Take + 1;
        //    else
        //        Pageindex = 1;
        //    int Pagesize = dm.Take;
        //    string Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
        //    string Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
        //    IEnumerable DataSource = await _HISPatientRepo.GetAllPatientByPageIndex(Pageindex, Pagesize, Fromdate, Todate);
        //    DataOperations operation = new DataOperations();
        //    int count = 0;
        //    try
        //    {
        //        count = 500;
        //        if (dm.Search != null && dm.Search.Count > 0)
        //        {
        //            string key = dm.Search[0].Key;
        //            DataSource = operation.PerformSearching(DataSource, dm.Search);  //Search
        //        }
        //        if (dm.Where != null && dm.Where.Count > 0) //Filtering
        //        {
        //            DataSource = operation.PerformFiltering(DataSource, dm.Where, dm.Where[0].Operator);
        //        }


        //    }
        //    catch (Exception ex)
        //    {

        //        throw;
        //    }

        //    return dm.RequiresCounts ? Json(new { result = DataSource, count = count }) : Json(DataSource);
        //}
        private async void InsertNewPatient(PatientView model)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                Patient patient = new Patient();
                PatientRequest PatientData = new PatientRequest();
                //PatientFamilyMemberRequest patientFamilyMemberRequest = new PatientFamilyMemberRequest();
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");

                if (string.IsNullOrWhiteSpace(model.PatientID))
                {
                    patient.PatientID = _patientRepo.AutoGenreationPatientID(HospitalID);
                    model.PatientID = patient.PatientID;
                }
                else
                    patient.PatientID = model.PatientID;
                patient.FirstName = model.FirstName;
                patient.SecondName = model.SecondName;
                patient.Gender = model.Gender;
                string DOB = model.BirthDate;
                if (!string.IsNullOrWhiteSpace(model.BirthDate))
                {
                    DateTime ageDate = DateTime.Now;
                    DateTime dob1 = getDataformat(model.BirthDate, ageDate);
                    patient.BirthDate = dob1;
                }
                patient.PhoneNumber = model.PhoneNumber;
                if (model.MobileNumber != null)
                    patient.MobileNumber = (long)model.MobileNumber;
                patient.Email = model.Email;
                patient.RelationType = model.RelationType;
                patient.RelationName = model.RelationName;
                patient.PatientAddress1 = model.PatientAddress1;
                patient.PatientAddress2 = model.PatientAddress2;
                if (model.City != null)
                    patient.City = (int)model.City;
                if (model.State != null)
                    patient.State = (int)model.State;
                if (model.Country != null)
                    patient.Country = (int)model.Country;
                patient.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                patient.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                patient.CreatedUser = HttpContext.Session.GetString("Userseqid");
                patient.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                patient.HospitalID = HttpContext.Session.GetString("Hospitalid");
                patient.IsActive = true;
                patient.CityCode = model.CityCode;
                patient.CountryCode = model.CountryCode;
                patient.RefferdBy = model.RefferdBy;
                patient.RefferalType = model.RefferalType;
                patient.MaritalStatus = model.MaritalStatus;
                patient.Nationality = model.Nationality;
                patient.Occupation = model.Occupation;
                patient.IDcardNumber = model.IDcardNumber;
                patient.IDCardType = model.IDCardType;
                patient.BloodGroup = model.BloodGroup;
                patient.Area = model.Area;
                patient.Title = model.Title;
                patient.ClinicID = model.ClinicID;
                patient.AadharNo = model.AadharNo;
                patient.Passport = model.Passport;
                patient.IsPhotoPresent = model.IsPhotoPresent;
                if (model.WhatsAppNo != null)
                    patient.WhatsAppNo = (long)model.WhatsAppNo;

                List<Patient> IsPatientIDExists = _patientRepo.IsPatientIDExists(patient.PatientID, HospitalID);
                if (IsPatientIDExists.Count > 0)
                {
                    patient.PatientID = _patientRepo.AutoGenreationPatientID(HospitalID);
                    model.PatientID = patient.PatientID;
                }
                List<ClinicConfig> lstConfig = _patientRepo.GetClinicConfigByID("PatientID", model.ClinicID,HospitalID);
                string NameSpace = _patientRepo.GetNameSpace("PatientID");
                if (lstConfig.Count > 0)
                {
                    byte[] LastTimeStamp = lstConfig[0].LastTimeStamp;
                    lstConfig = _patientRepo.GetClinicConfigTimeStamp("PatientID", model.ClinicID, HospitalID,LastTimeStamp);
                   
                    if(lstConfig.Count > 0)
                    {
                        long MaxCount= lstConfig[0].MaxCount + 1;
                        patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
                        model.PatientID = patient.PatientID;
                    }
                    else
                    {
                        lstConfig = _patientRepo.GetClinicConfigByID("PatientID", model.ClinicID, HospitalID);
                        long MaxCount = lstConfig[0].MaxCount + 1;
                        patient.PatientID = lstConfig[0].Prefix + NameSpace + MaxCount;
                        model.PatientID = patient.PatientID;
                }
                   // bool isSuccess = _patientRepo.CreateNewPatient(patient);
                if (model.IsPhotoPresent)
                    {
                        var PatientPhotoByte = HttpContext.Session.GetObjectFromJson<byte[]>("PatientPhotoByte");
                        if (PatientPhotoByte != null && PatientPhotoByte.Length > 0)
                        {
                            string UploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
                            var filePath = Path.Combine(UploadPath, patient.PatSeqID + "Photo.png");
                            if (System.IO.File.Exists(filePath))
                            {
                                System.IO.File.Delete(filePath);
                                System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
                            }
                            else
                            {
                                System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
                            }
                            byte[] imageArray = System.IO.File.ReadAllBytes(filePath);
                            if (imageArray.Length > 0)
                            {
                                string base64ImageRepresentation = Convert.ToBase64String(imageArray);
                                patient.PatientPhoto = base64ImageRepresentation;
                            }
                        }
                        bool Success = _patientRepo.UpdateNewPatient(patient);
                    }
                PatientData.First_name = patient.FirstName;
                PatientData.Last_name = patient.SecondName;
                PatientData.Gender = patient.Gender;
                PatientData.Mobile = patient.MobileNumber.ToString();
                PatientData.Birthdate = patient.BirthDate;
                PatientData.Blood_group = patient.BloodGroup.ToString();
                PatientData.Hospital_id = long.Parse(patient.HospitalID);
                PatientData.Clinic_id = patient.ClinicID;
                    List<Patient> retValue = new List<Patient>();
                    string mobNum = "";
                    if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(patient.ClinicID))
                    {
                        EVitalRxResponse<List<PatientResponse>>? patientDtls = await _eVitalRxRepo.GetPatient(PatientData);
                        
                           
                        
                        //retValue = GetPatientDeatilsByMobileNo(PatientData.Mobile);

                        //if (retValue.Count > 0)
                        if(patientDtls != null && patientDtls.Data != null)
                        {
                            //if (retValue[0].EVitalRxPatientID != null)
                            if(patientDtls.Data != null)
                            {
                                //mobNum = retValue[0].MobileNumber.ToString();
                                PatientData.First_name = patient.FirstName;
                                PatientData.Last_name = patient.SecondName;
                                PatientData.Mobile = patient.MobileNumber.ToString();
                                PatientData.Dob = patient.DOB;

                                PatientData.Relation = "Brother";
                                EVitalRxResponse<PatientResponse>? patientFamilyDetail = await _eVitalRxRepo.AddPatientFamilyMember(PatientData, mobNum);
                                if (patientFamilyDetail != null && patientFamilyDetail.Data != null)
                                    patient.EVitalRxPatientID = patientFamilyDetail.Data.patient_family_member_id;
                            }
                            else
                            {
                                EVitalRxResponse<PatientResponse>? patientDetail = await _eVitalRxRepo.AddPatient(PatientData);
                                if (patientDetail != null && patientDetail.Data != null)
                                {
                                    patient.EVitalRxPatientID = patientDetail.Data.Patient_id;
                                }
                            }
                        }
                        else
                        {
                            EVitalRxResponse<PatientResponse>? patientDetail = await _eVitalRxRepo.AddPatient(PatientData);
                            if (patientDetail != null && patientDetail.Data != null)
                            {
                                patient.EVitalRxPatientID = patientDetail.Data.Patient_id;
                            }
                        }
                        
                    }                    
                    bool isSuccess = _patientRepo.CreateNewPatient(patient);

                if (model.IsPhotoPresent)
                {
                    var PatientPhotoByte = HttpContext.Session.GetObjectFromJson<byte[]>("PatientPhotoByte");
                    if (PatientPhotoByte != null && PatientPhotoByte.Length > 0)
                    {
                        string UploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
                        var filePath = Path.Combine(UploadPath, patient.PatSeqID + "Photo.png");
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                            System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
                        }
                        else
                        {
                            System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
                        }
                        byte[] imageArray = System.IO.File.ReadAllBytes(filePath);
                        if (imageArray.Length > 0)
                        {
                            string base64ImageRepresentation = Convert.ToBase64String(imageArray);
                            patient.PatientPhoto = base64ImageRepresentation;
                        }
                    }
                    bool Success = _patientRepo.UpdateNewPatient(patient);
                }

                if (isSuccess)
                {
                    _patientRepo.UpdateMaxPatientID(HospitalID);
                    PatientRegistrationDetails details = new PatientRegistrationDetails();
                    details.PatSeqID = patient.PatSeqID;
                    details.VisitID = Common.CommonSetting.generateStudyID();
                    details.VisitDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    details.VisitType = model.VisitType;
                    if (model.AgeYear != null)
                        details.AgeYear = (int)model.AgeYear;
                    if (model.AgeMonth != null)
                        details.AgeMonth = (int)model.AgeMonth;
                    if (model.AgeDay != null)
                        details.AgeDay = (int)model.AgeDay;
                    if (model.DoctorID != null)
                        details.DoctorID = (int)model.DoctorID;
                    if (model.DeptID != null)
                        details.DeptID = (int)model.DeptID;
                    if (model.SpecialityID != 0)
                        details.SpecialityID = model.SpecialityID;
                    details.ClinicID = model.ClinicID;
                    details.Status = "Checked-In";
                    details.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    details.CreatedUser = patient.CreatedUser;
                    details.ModifiedUser = patient.ModifiedUser;
                    details.HIS_VisitID = model.HIS_VisitID;
                    details.HIS_DocID = model.HIS_DocID;
                    details.HIS_DeptID = model.HIS_DeptID;
                    details.RefferdBy = model.RefferdBy;
                    details.IsActive = true;
                    details.HIS_PatType = 0;
                    details.PatientTypeID = model.PatientTypeID;
                    details.PRO = model.Pro;
                    details.GroupId = model.GroupId;
                    details.GroupName = model.GroupName;
                    details.StaffID = model.StaffID;
                    details.StaffDepartment = model.StaffDepartment;
                    details.StaffDepartmentID = model.StaffDepartmentID;
                    details.StaffDesignation = model.StaffDesignation;
                    details.StaffDesignationID = model.StaffDesignationID;
                    details.StaffAutorizedBy = model.StaffAutorizedBy;
                    details.StaffPhone = model.StaffPhone;

                    int result = _patientRepo.CreateNewVist(details);
                    string EventName = "Patient Registration Success and UHID-" + patient.PatientID;
                    long Mob = Convert.ToInt64(model.MobileNumber);
                    bool isUserExists = _mobileUserRepo.IsUserAlreadyExist(Convert.ToInt64(model.MobileNumber));
                    if (isUserExists)
                    {
                        MobileUserInfo mobileUserInfo = new MobileUserInfo()
                        {
                            FirstName = model.FirstName + " " + model.SecondName,
                            Email = model.Email,
                            MobileNo = (long)model.MobileNumber,
                            IsActive = true,
                            UserType = "Patient",
                            City = model.CityName,
                            ZipCode = ""
                        };
                        int rowaffected = _mobileUserRepo.CreateNewMobileUser(mobileUserInfo);
                    }
                    string DoctorName = "";
                    if (model.DoctorID != null)
                    {
                        DoctorName = _patientRepo.GetDoctorNameByID((long)model.DoctorID);
                    }
                    MobileUserInfo mobileUser = _mobileUserRepo.GetMobileUserInfoByMobile((long)model.MobileNumber);
                    PatientAppointment appointment = new PatientAppointment
                    {
                        DoctorID = (long)model.DoctorID,
                        HospitalID = Convert.ToInt64(model.HospitalID),
                        PatientSeqID = mobileUser.UserSeqId,
                        SlotId = 0,
                        ConsultationType = "Directconsultation",
                        Status = 2,
                        CallDuration = "",
                        IsAppointmentEnd = false,
                        CreatedDate = timezoneUtility.Gettimezone(Timezoneid),
                        ModifiedDate = timezoneUtility.Gettimezone(Timezoneid),
                        CreateUserID = DoctorName,
                        ModifiedUser = DoctorName,
                        VisitID = details.VisitID
                    };
                    int rowaffceted = _patientAppointmentRepo.CreateNewAppinntment(appointment);

                    //SavePatientPhotoInFolder();

                    //if (model.IsPhotoPresent)
                    //{
                    //    var PatientPhotoByte = HttpContext.Session.GetObjectFromJson<byte[]>("PatientPhotoByte");
                    //    if (PatientPhotoByte != null && PatientPhotoByte.Length > 0)
                    //    {
                    //        string UploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
                    //        var filePath = Path.Combine(UploadPath, patient.PatSeqID + "Photo.png");
                    //        if (System.IO.File.Exists(filePath))
                    //        {
                    //            System.IO.File.Delete(filePath);
                    //            System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
                    //        }
                    //        else
                    //        {
                    //            System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
                    //        }
                    //    }
                    //}

                    CreateEventManagemnt(EventName);
                }
            }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private void SavePatientPhotoInFolder()
        {
            if (PatientPhoto != null)
            {
                foreach (var file in PatientPhoto)
                {
                    if (file.Length > 0)
                    {
                        // Getting Filename  
                        var fileName = file.FileName;
                        // Unique filename "Guid"  
                        var myUniqueFileName = Convert.ToString(Guid.NewGuid());
                        // Getting Extension  
                        var fileExtension = Path.GetExtension(fileName);
                        // Concating filename + fileExtension (unique filename)  
                        var newFileName = string.Concat(myUniqueFileName, fileExtension);
                        //  Generating Path to store photo   
                        var filepath = Path.Combine("D:/", "CameraPhotos") + $@"\{newFileName}";

                        if (!string.IsNullOrEmpty(filepath))
                        {
                            // Storing Image in Folder  
                            StoreInFolder(file, filepath);
                        }

                        //var imageBytes = System.IO.File.ReadAllBytes(filepath);
                        //if (imageBytes != null)
                        //{
                        //    // Storing Image in Folder  
                        //    StoreInDatabase(imageBytes);
                        //}

                    }
                }
            }
        }
        private void StoreInFolder(IFormFile file, string fileName)
        {
            using (FileStream fs = System.IO.File.Create(fileName))
            {
                file.CopyTo(fs);
                fs.Flush();
            }
        }
        private void InsertNewVisit(PatientView model)
        {
            bool isSuccess = false;
            try
            {
                Patient patient = new Patient();
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                DataTable dtResult = _patientRepo.GetPatientByID(model.PatientID, HospitalID);
                long patSeqID = 0;
                string PatientID = model.PatientID;
                if (dtResult.Rows.Count > 0)
                    patSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);
               // Patient patient = new Patient();

                PatientRegistrationDetails details = new PatientRegistrationDetails();
                details.PatSeqID = patSeqID;
                details.VisitID = Common.CommonSetting.generateStudyID();
                details.VisitDatetime = timezoneUtility.Gettimezone(Timezoneid);
                details.VisitType = model.VisitType;
                if (model.AgeYear != null)
                    details.AgeYear = (int)model.AgeYear;
                if (model.AgeMonth != null)
                    details.AgeMonth = (int)model.AgeMonth;
                if (model.AgeDay != null)
                    details.AgeDay = (int)model.AgeDay;
                if (model.DoctorID != null)
                    details.DoctorID = (int)model.DoctorID;
                if (model.DeptID != null)
                    details.DeptID = (int)model.DeptID;
                if (model.SpecialityID != 0)
                    details.SpecialityID = model.SpecialityID;
                details.PatientID = model.PatientID;
                details.ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid")); 
                details.Status = "Checked-In";
                details.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                details.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                details.CreatedUser = HttpContext.Session.GetString("Userseqid");
                details.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                details.HIS_VisitID = model.HIS_VisitID;
                details.HIS_DocID = model.HIS_DocID;
                details.HIS_DeptID = model.HIS_DeptID;
                details.IsActive = true;
                details.RefferdBy = model.RefferdBy;
                details.HIS_PatType = 0;
                details.PatientTypeID = model.PatientTypeID;

                //details.MobileNumber = model.MobileNumber;//add new mobile number for whatsapp


                //if (details.MobileNumber == null || details.MobileNumber == 0)
                //{
                //    details.MobileNumber = model.MobileNumber;
                //}

                //if (model.MobileNumber != null)
                //    patient.MobileNumber = (long)model.MobileNumber;
                //if (model.MobileNumber == null || model.MobileNumber == 0)
                //{
                //    patient.MobileNumber = patient.MobileNumber;
                //}
                //else
                //{
                //    patient.MobileNumber = (long)model.MobileNumber;
                //}
                //if (model.IsCompanyPatient)
                //{
                details.GroupId = model.GroupId;
                details.GroupName = model.GroupName;
                details.StaffID = model.StaffID;
                details.StaffDepartment = model.StaffDepartment;
                details.StaffDepartmentID = model.StaffDepartmentID;
                details.StaffDesignation = model.StaffDesignation;
                details.StaffDesignationID = model.StaffDesignationID;
                details.StaffAutorizedBy = model.StaffAutorizedBy;
                details.StaffPhone = model.StaffPhone;
                //details.MobileNumber = model.MobileNumber;
                //}
                patient.PatientID = PatientID;
                patient.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                patient.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                patient.ClinicID = ClinicID;               
                int result = _patientRepo.CreateNewVist(details);
                isSuccess = _patientRepo.UpdatedPatientDetails(patient);
                string DoctorName = _patientRepo.GetDoctorNameByID((long)model.DoctorID);
                PatientAppointment appointment = new PatientAppointment
                {
                    DoctorID = (long)model.DoctorID,
                    HospitalID = Convert.ToInt64(model.HospitalID),
                    PatientSeqID = (long)model.DoctorID,
                    SlotId = 0,
                    ConsultationType = "Directconsultation",
                    Status = 2,
                    CallDuration = "",
                    IsAppointmentEnd = false,
                    CreatedDate = timezoneUtility.Gettimezone(Timezoneid),
                    ModifiedDate = timezoneUtility.Gettimezone(Timezoneid),
                    CreateUserID = DoctorName,
                    ModifiedUser = DoctorName,
                    VisitID = details.VisitID
                };
                int rowaffceted = _patientAppointmentRepo.CreateNewAppinntment(appointment);
                string EventName = "Patient Visit Created and UHID-" + model.PatientID;

                CreateEventManagemnt(EventName);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private async Task<bool> UpdatePatient(PatientView model)
        {
            bool isSuccess = false;
            long HospitalId = 0;
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                string ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                Patient patient = new Patient();
                PatientRequest PatientData = new PatientRequest();
                patient.PatientID = model.PatientID;
                patient.FirstName = model.FirstName;
                patient.SecondName = model.SecondName;
                //if (model.Gender == "2")
                //{
                //    model.Gender = "Male";
                //}
                //if (model.Gender == "3")
                //{
                //    model.Gender = "Female";
                //}
                //if (model.Gender == "4")
                //{
                //    model.Gender = "Transgender";
                //}
                patient.Gender = model.Gender;
                if (!string.IsNullOrWhiteSpace(model.BirthDate))
                {
                    DateTime ageDate = DateTime.Now;
                    DateTime dob1 = getDataformat(model.BirthDate, ageDate);
                    patient.BirthDate = dob1;
                }
                patient.PhoneNumber = model.PhoneNumber;
                if (model.MobileNumber != null)
                    patient.MobileNumber = (long)model.MobileNumber;
                patient.Email = model.Email;
                patient.RelationType = model.RelationType;
                patient.RelationName = model.RelationName;
                patient.PatientAddress1 = model.PatientAddress1;
                patient.PatientAddress2 = model.PatientAddress2;
                if (model.Country == null || model.Country == 0)
                {
                    string Countryname = model.CountryName;
                    string Countrycode = model.CountryCode;
                    string Userid = HttpContext.Session.GetString("Userseqid");
                    int CountrySeqId = _countryRepo.InsertnewCountry(Countryname, Countrycode, Userid, CreatedDatetime, ModifiedDatetime);
                    model.Country = CountrySeqId;
                }
                if (model.State == null || model.State == 0)
                {
                    string Statename = model.StateName;
                    int CountryID = Convert.ToInt32(model.Country);
                    string Userid = HttpContext.Session.GetString("Userseqid");
                    int StateSeqId = _stateRepo.InsertnewState(Statename, CountryID, Userid, CreatedDatetime, ModifiedDatetime);
                    model.State = StateSeqId;
                }
                if (model.City == null || model.City == 0)
                {
                    string Cityname = model.CityName;
                    int CountryID = Convert.ToInt32(model.Country);
                    int StateID = Convert.ToInt32(model.State);
                    string Userid = HttpContext.Session.GetString("Userseqid");
                    int CitySeqId = _cityRepo.InsertnewCity(Cityname, CountryID, StateID, Userid, CreatedDatetime, ModifiedDatetime);
                    model.City = Convert.ToInt32(CitySeqId);
                }
                if (model.City != null)
                    patient.City = (int)model.City;
                if (model.State != null)
                    patient.State = (int)model.State;
                if (model.Country != null)
                    patient.Country = (int)model.Country;
                patient.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                patient.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                patient.CityCode = model.CityCode;
                patient.CountryCode = model.CountryCode;
                patient.BloodGroup = model.BloodGroup;
                patient.RefferdBy = model.RefferdBy;
                patient.RefferalType = model.RefferalType;
                patient.Nationality = model.Nationality;
                patient.Occupation = model.Occupation;
                patient.MaritalStatus = model.MaritalStatus;
                patient.IDcardNumber = model.IDcardNumber;
                patient.IDCardType = model.IDCardType;
                patient.Area = model.Area;
                patient.Title = model.Title;
                patient.AadharNo = model.AadharNo;
                patient.Passport = model.Passport;
                patient.WhatsAppNo = (long)model.WhatsAppNo;
                patient.ClinicID=model.ClinicID;


                PatientData.First_name = patient.FirstName;
                PatientData.Last_name = patient.SecondName;
                PatientData.Gender = patient.Gender;
                PatientData.Mobile = patient.MobileNumber.ToString();
                PatientData.Birthdate = patient.BirthDate;
                PatientData.Blood_group = patient.BloodGroup.ToString();
                PatientData.Hospital_id = HospitalId;
                PatientData.Clinic_id = model.ClinicID;
                
                DataTable dtResult = _patientRepo.GetPatientByID(model.PatientID, HospitalId);
                patient.EVitalRxPatientID = dtResult.Rows[0]["EVitalRxPatientID"].ToString();
                
                if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(model.ClinicID))
                {
                    if(patient.EVitalRxPatientID == null || patient.EVitalRxPatientID =="")
                    {
                        EVitalRxResponse<PatientResponse>? patientDetail = await _eVitalRxRepo.AddPatient(PatientData);
                        if (patientDetail != null && patientDetail.Data != null)
                            patient.EVitalRxPatientID = patientDetail.Data.Patient_id;
                    }
                }
                isSuccess = _patientRepo.UpdatePatient(patient);
                string salutation = "";
                if (model.Title > 0)
                {
                    List<SalutaionMaster> lstsalutation = _patientRepo.GetGenderBySalutaions(HospitalId, Convert.ToInt64(model.Title));
                    if (lstsalutation.Count > 0)
                    {
                        salutation = lstsalutation[0].Title;
                    }
                }

                CashBillPatInfo cashBillPatInfo = new CashBillPatInfo();
                cashBillPatInfo.PatientID = model.PatientID;
                cashBillPatInfo.PatientName = model.FirstName + ' ' + model.SecondName;
                cashBillPatInfo.PatSaluation = salutation;
                cashBillPatInfo.PatSex = model.Gender;
                cashBillPatInfo.PatinetAge = model.AgeYear.ToString();
                cashBillPatInfo.Relation = model.RelationName;
                cashBillPatInfo.HospitalID = Convert.ToInt32(HospitalId);

                _cashBillRepo.UpdatePatientInDispense(cashBillPatInfo);
                //if (model.IsPhotoPresent)
                //{
                //    var PatientPhotoByte = HttpContext.Session.GetObjectFromJson<byte[]>("PatientPhotoByte");
                //    if (PatientPhotoByte != null && PatientPhotoByte.Length > 0)
                //    {
                //        string UploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
                //        var filePath = Path.Combine(UploadPath, patient.PatSeqID + "Photo.png");
                //        if (System.IO.File.Exists(filePath))
                //        {
                //            System.IO.File.Delete(filePath);
                //            System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
                //        }
                //        else
                //        {
                //            System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
                //        }
                //    }
                //}

                if (model.IsPhotoPresent)
                {
                    var PatientPhotoByte = HttpContext.Session.GetObjectFromJson<byte[]>("PatientPhotoByte");
                    if (PatientPhotoByte != null && PatientPhotoByte.Length > 0)
                    {
                        string UploadPath = _configuration.GetConnectionString("PatientRegPhotoPath");
                        var filePath = Path.Combine(UploadPath, patient.PatSeqID + "Photo.png");
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                            System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
                        }
                        else
                        {
                            System.IO.File.WriteAllBytes(filePath, PatientPhotoByte);
                        }
                        byte[] imageArray = System.IO.File.ReadAllBytes(filePath);
                        if (imageArray.Length > 0)
                        {
                            string base64ImageRepresentation = Convert.ToBase64String(imageArray);
                            patient.PatientPhoto = base64ImageRepresentation;
                        }
                    }
                    bool Success = _patientRepo.UpdateNewPatient(patient);
                }

                string EventName = "Patient Deatils Updated  and UHID-" + model.PatientID;
                CreateEventManagemnt(EventName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return isSuccess;
        }
        private void UpdatePatientRegDetail(PatientView model)
        {
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                DataTable dtResult = _patientRepo.GetPatientByID(model.PatientID, Hospitalid);
                long patSeqID = 0;
                int DoctorId = 0;
                int HIS_PatType = 0;
                long GroupId = 0;
                string GroupName = "";
                string VisitID = "";
                if (dtResult.Rows.Count > 0)
                {
                    patSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);
                    DoctorId = Convert.ToInt32(dtResult.Rows[0]["DoctorID"]);
                    HIS_PatType = Convert.ToInt32(dtResult.Rows[0]["HIS_PatType"]);
                    GroupId = Convert.ToInt64(dtResult.Rows[0]["GroupId"]);
                    GroupName = Convert.ToString(dtResult.Rows[0]["GroupName"]);
                    VisitID = dtResult.Rows[0]["VisitID"].ToString();
                }

                PatientRegistrationDetails details = new PatientRegistrationDetails();
                details.PatSeqID = patSeqID;
                details.DoctorID = DoctorId;
                details.VisitID = VisitID;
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
                details.HIS_PatType = HIS_PatType;
                details.PatientTypeID = model.PatientTypeID;
                details.PRO = model.Pro;
                details.GroupId = model.GroupId;
                details.GroupName = model.GroupName;
                details.StaffID = model.StaffID;
                details.StaffDepartment = model.StaffDepartment;
                details.StaffDesignation = model.StaffDesignation;
                details.StaffAutorizedBy = model.StaffAutorizedBy;
                details.StaffPhone = model.StaffPhone;
                int result = _patientRepo.UpdateVist(details);
                if (result > 0)
                {
                    //Update Has Errors When it is partially paid - 25/10/2022 Habib
                    //if (GroupId != model.GroupId && model.GroupId != 0)
                    //{
                    //    long retValue = _patientRepo.UpdateCompanyBillByVisitDate(details.VisitID, model.GroupId, Hospitalid);
                    //}
                }

                string EventName = "Patient Visit Details Updated  and UHID-" + model.PatientID;
                CreateEventManagemnt(EventName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        public async Task<IActionResult> EMRUrlDatasource([FromBody] DataManagerRequest dm)
        {
            //DateTime stdatetime = DateTime.Now;
            //DateTime enddatetime = DateTime.Now.AddYears(-10);
            long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long Doctorid = Convert.ToInt64(HttpContext.Session.GetString("Doctorid"));
            int Pageindex = dm.Skip;
            if (Pageindex > 0)
                Pageindex = Pageindex / dm.Take + 1;
            else
                Pageindex = 1;
            int Pagesize = dm.Take;
            IEnumerable DataSource = null;
            int count = 0;
            if (dm.Search != null && dm.Search.Count > 0)
            {
                string key = dm.Search[0].Key;
                DataSource = await _patientRepo.GetEmrAllPatientbySearch(Pageindex, Pagesize, key, Hospitalid, Doctorid);
                count = DataSource.Cast<MyPatient>().Count();
            }
            else
            {
                DataSource = await _patientRepo.GetEmrAllPatient(Pageindex, Pagesize, Hospitalid, Doctorid);
                count = _patientRepo.PatientCount();
            }
            return dm.RequiresCounts ? Json(new { result = DataSource, count = count }) : Json(DataSource);
        }
        [HttpGet]
        public bool UpdateClinicPin(long Cliniccode)
        {
            bool result = false;
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                result = _hospitalRepo.UpdateClinicPin(Cliniccode, Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return result;
        }
        [HttpGet]
        public JsonResult GetAllEmrPatinetByHospoital()//long HospitalID,DateTime FromDate, DateTime ToDate)//add three parameter
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));//add long
            List<MyPatient> lstPatient = _patientRepo.GetAllEmrPatinetByHospoital(HospitalID);//, FromDate, ToDate); //add new hospital, FromDate, ToDate
            return Json(lstPatient);
        }
        public JsonResult GetAllPatinetByHospoital()//long HospitalID,DateTime FromDate, DateTime ToDate)//add three parameter
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));//add long
            List<MyPatient> lstPatient = _patientRepo.GetAllPatinetByHospoital(HospitalID);//, FromDate, ToDate); //add new hospital, FromDate, ToDate
            return Json(lstPatient);
        }
        [HttpGet]
        public JsonResult GetAllEmrLabPatinetByHospoital()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<MyPatient> lstPatient = _patientRepo.GetAllEmrLabPatinetByHospoital(HospitalID);
            return Json(lstPatient);
        }
        [HttpGet]
        public JsonResult GetAllEmrPatinetBySearch(string SearchTerm, string Fromdate, string Todate)//, DateTime FromDate,DateTime ToDate)//add new from and todate
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            Fromdate = getDataformat(Fromdate, DateTime.Now).ToString("yyyy-MM-dd 00:00:00");
            Todate = getDataformat(Todate, DateTime.Now).ToString("yyyy-MM-dd 23:59:59");
            List<MyPatient> lstPatient = null;
            if (!string.IsNullOrWhiteSpace(SearchTerm))
                lstPatient = _patientRepo.GetAllEmrPatinetBySearch(HospitalID, SearchTerm, Fromdate, Todate);//, FromDate, ToDate);//add FromDate and Todate
            //else
            //    lstPatient = _patientRepo.GetAllEmrPatinetByHospoital(HospitalID);//, FromDate, ToDate);//add new hospital FromDate, ToDate
            return Json(lstPatient);
        }

        //add new sp

        [HttpGet]
        public JsonResult GetAllEmrPatinetByFromDateSearch(DateTime FromDate, DateTime ToDate)//add new from and todate
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<MyPatient> lstPatient = null;
            if (!string.IsNullOrWhiteSpace(""))
                lstPatient = _patientRepo.GetAllEmrPatinetByFromDateSearch(HospitalID, FromDate, ToDate);//add FromDate and Todate
            else
                lstPatient = _patientRepo.GetAllEmrPatinetByFromDateSearch(HospitalID, FromDate, ToDate);//add new hospital FromDate, ToDate
            return Json(lstPatient);
        }


        //selva new date sp
        [HttpGet]
        public JsonResult GetMedicalExaminationWithDateFilter(string FromDate, string ToDate, string SearchTerm)//add new from and todate
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<MyPatient> lstPatient = null;
            FromDate = getDataformat(FromDate, DateTime.Now).ToString("yyyy-MM-dd 00:00:00");
            ToDate = getDataformat(ToDate, DateTime.Now).ToString("yyyy-MM-dd 23:59:59");
            lstPatient = _patientRepo.GetMedicalExaminationWithDateFilter(HospitalID, FromDate, ToDate, SearchTerm);//add FromDate and Todate
            return Json(lstPatient);
        }

        [HttpGet]
        public JsonResult GetMedicalExaminationPatient(DateTime FromDate, DateTime ToDate, string SearchTerm)//add new from and todate
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<MyPatient> lstPatient = null;
            lstPatient = _patientRepo.GetMedicalExaminationPatient(HospitalID, FromDate, ToDate, SearchTerm);//add FromDate and Todate
            return Json(lstPatient);
        }


        [HttpGet]
        public JsonResult GetAllIPPatinetBySearch(string SearchTerm)//,DateTime FromDate,DateTime ToDate )//add from and todate hopital
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<MyPatient> lstPatient = null;
            if (!string.IsNullOrWhiteSpace(SearchTerm))
                lstPatient = _patientRepo.GetAllIPPatinetBySearch(HospitalID, SearchTerm);
            else
                lstPatient = _patientRepo.GetAllEmrPatinetByHospoital(HospitalID);//,FromDate,ToDate); //add from and todate hopital
            return Json(lstPatient);
        }
        [HttpGet]
        public JsonResult GetAllEmrPatinetByDateSearch(string fromdate, string todate, string Searchterm)
        {
           List<MyPatient> lstPatient = null;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                fromdate = getDataformat(fromdate, DateTime.Now).ToString("yyyy-MM-dd 00:00:00");
                todate = getDataformat(todate, DateTime.Now).ToString("yyyy-MM-dd 23:59:59");
                lstPatient = _patientRepo.GetAllEmrPatinetByDateSearch(HospitalID, fromdate, todate, Searchterm);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }
        [HttpGet]
        public JsonResult GetAllIPPatinetByDateSearch(string fromdate, string todate)
        {
            List<MyPatient> lstPatient = null;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                fromdate = getDataformat(fromdate, DateTime.Now).ToString("yyyy-MM-dd 00:00:00");
                todate = getDataformat(todate, DateTime.Now).ToString("yyyy-MM-dd 23:59:59");
                lstPatient = _patientRepo.GetAllIPPatinetByDateSearch(HospitalID, fromdate, todate);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }

        [HttpGet]
        public JsonResult GetAllIPPatinetByHospitalId()
        {
            List<MyPatient> lstPatient = null;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _patientRepo.GetAllIPPatinetByHospitalId(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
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

        #region HIS_Patient Migration
        [HttpGet]
        public string UpdatePatientIdInPatientRegs()
        {
            long HospitalId = 0;
            List<Patient> lstPatient = new List<Patient>();
            try
            {
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstPatient = _patientRepo.GetAllPatients(HospitalId);
                if (lstPatient.Count > 0)
                {
                    for (int i = 0; i < lstPatient.Count; i++)
                    {
                        bool IsSuccess = false;
                        string PatientId = lstPatient[i].PatientID;
                        long PatSeqId = lstPatient[i].PatSeqID;
                        int AgeYear = lstPatient[i].Lis_AgeYear;
                        int AgeMonth = lstPatient[i].Lis_AgeMonth;
                        int AgeDays = lstPatient[i].Lis_AgeDays;

                        IsSuccess = _patientRepo.UpdatePatientIdIn_HIS_PatientRegs(PatSeqId, PatientId, AgeYear, AgeMonth, AgeDays);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return "Success";
        }
        [HttpGet]
        public string CurrentStock_Update()
        {
            long HospitalId = 0;
            List<PharmacyBizLayer.Domain.DrugMaster> lstDrug = new List<PharmacyBizLayer.Domain.DrugMaster>();
            try
            {
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstDrug = _drugMasterRepo.GetAllDrugListByHospitalId(HospitalId);
                if (lstDrug.Count > 0)
                {
                    for (int d = 0; d < lstDrug.Count; d++)
                    {
                        long OldDrugCode = lstDrug[d].PH_ITEM_OldDrugCode;
                        long DrugCode = lstDrug[d].PH_ITEM_DrugCode;
                        bool Issucess = _drugMasterRepo.UpdateCurrentStockWithDrugCode(DrugCode, OldDrugCode, HospitalId);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return "Success";
        }
        [HttpGet]
        public void UpdateItemCatId_DrugMaster()
        {
            long HospitalId = 0;
            List<DrugCategory> lstDrugCategory = new List<DrugCategory>();
            try
            {
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstDrugCategory = _drugMasterRepo.GetDrugCategoryByHospitalId(HospitalId);
                if (lstDrugCategory.Count > 0)
                {
                    for (int c = 0; c < lstDrugCategory.Count; c++)
                    {
                        long DrugCatId = lstDrugCategory[c].PH_ItemCatID;
                        long OldDrugCatId = lstDrugCategory[c].PH_OldItemCatId;

                        bool Success = _drugMasterRepo.UpdateDrugMaster_WithDrugCategory(DrugCatId, OldDrugCatId, HospitalId);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        #endregion

        #region ABdullah 
        [HttpGet]
        public List<SalutaionMaster> GetSalutaions()
        {
            List<SalutaionMaster> lstResult = new List<SalutaionMaster>();
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _patientRepo.GetSalutaionsDetails(HospitalId);
                ViewBag.Salutation = lstResult;
                //GetGenderBySalutaions(1);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }
        [HttpGet]
        public List<SalutaionMaster> GetGenderBySalutaions(long TitleId)
        {

            List<SalutaionMaster> lstResult = new List<SalutaionMaster>();
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _patientRepo.GetGenderBySalutaions(HospitalId, TitleId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet]
        public List<CityMaster> GetCityDetails(string Search)
        {
            List<CityMaster> lstCity = _patientRepo.GetCityListBySearch(Search);
            ViewBag.City = lstCity;

            return lstCity;
        }
        public List<CountryMaster> GetAllCountryDetails()
        {
            List<CountryMaster> list = _patientRepo.GetAllCountry();
            return list;
        }
        public List<MaritalStatusMaster> GetMaritalStatuseDetails()
        {

            List<MaritalStatusMaster> lstResult = new List<MaritalStatusMaster>();
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _patientRepo.GetMaritalStatuseDetails(HospitalId);
                ViewBag.MaritalStatus = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }
        public List<DoctorMaster> GetRefferedByDetails()
        {
            List<DoctorMaster> lstResult = new List<DoctorMaster>();
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _patientRepo.GetRefferedByDetails(HospitalId);
                ViewBag.RefferalBy = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<CorporateMaster> GetAllCorporateMaster()
        {
            List<CorporateMaster> lstResult = new List<CorporateMaster>();
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _corporateMasterRepo.GetAllCorporateMaster(HospitalId);
                ViewBag.RefferalBy = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        public List<OccupationMaster> GetOccupationDetails()
        {

            List<OccupationMaster> lstResult = new List<OccupationMaster>();
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _patientRepo.GetOccupationDetails(HospitalId);
                ViewBag.Occupation = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;


        }
        public long CreateMartialStatus(string MaritalStatus)
        {
            long retValue = 0;

            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                retValue = _patientRepo.GetMaritalStatusByName(MaritalStatus, HospitalId);
                if (retValue > 0)
                {
                    retValue = 0;
                    return retValue;

                }
                else
                {
                    retValue = _patientRepo.CreateMaritalStatus(MaritalStatus, HospitalId);
                    GetMaritalStatuseDetails();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public long CreateNewOccupation(string Occupation)
        {
            long retValue = 0;

            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                retValue = _patientRepo.GetOccupationDetailsByName(Occupation, HospitalId);
                if (retValue > 0)
                {
                    retValue = 0;
                    return retValue;
                }
                retValue = _patientRepo.CreateNewOccupation(Occupation, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        public List<Patient> GetPatientMobileNoBySearch()
        {
            List<Patient> retValue = new List<Patient>();

            string Search = "";
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

            retValue = _patientRepo.GetPatientMobileNoBySearch(HospitalId, Search);
            ViewBag.Mobile = retValue;

            return retValue;
        }
        public List<Patient> GetPatientDeatilsByMobileNo(string MobileNo)
        {
            List<Patient> retValue = new List<Patient>();


            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

            retValue = _patientRepo.GetPatientDeatilsByMobileNo(HospitalId, MobileNo);


            return retValue;
        }
        [HttpPost]
        public IActionResult LabRegistration([Bind] PatientView model)
        {
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                string ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                if (model.Country == null || model.Country == 0)
                {
                    string Countryname = model.CountryName;
                    string Countrycode = model.CountryCode;
                    string Userid = HttpContext.Session.GetString("Userseqid");
                    int CountrySeqId = _countryRepo.InsertnewCountry(Countryname, Countrycode, Userid, CreatedDatetime, ModifiedDatetime);
                    model.Country = CountrySeqId;
                }
                if (model.State == null || model.State == 0)
                {
                    string Statename = model.StateName;
                    int CountryID = Convert.ToInt32(model.Country);
                    string Userid = HttpContext.Session.GetString("Userseqid");
                    int StateSeqId = _stateRepo.InsertnewState(Statename, CountryID, Userid, CreatedDatetime, ModifiedDatetime);
                    model.State = StateSeqId;
                }
                if (model.City == null || model.City == 0)
                {
                    string Cityname = model.CityName;
                    int CountryID = Convert.ToInt32(model.Country);
                    int StateID = Convert.ToInt32(model.State);
                    string Userid = HttpContext.Session.GetString("Userseqid");
                    int CitySeqId = _cityRepo.InsertnewCity(Cityname, CountryID, StateID, Userid, CreatedDatetime, ModifiedDatetime);
                    model.City = Convert.ToInt32(CitySeqId);
                }
                if (model.RefferdBy != 0 && model.RefferdBy != null)
                {
                    long ReferredID = _patientRepo.IsReferredByCorporate((int)model.RefferdBy);
                    if (ReferredID > 0)
                    {
                        model.PatientTypeID = 2;
                    }
                    else
                    {
                        model.PatientTypeID = 1;
                    }
                }
                else
                {
                    model.PatientTypeID = 1;
                }
                if (!string.IsNullOrWhiteSpace(model.PatientID))
                {
                    if (_patientRepo.IsPatientExists(model.PatientID, HospitalId))
                    {
                        model.VisitType = "Follow";
                        if (!_patientRepo.IsRegTodayDocPatientExists(model.PatientID, (int)model.DoctorID, CreatedDatetime, ClinicID))
                            InsertLabNewVisit(model);
                    }
                    else
                    {
                        model.VisitType = "New";
                        InsertNewPatient(model);
                        TempData["Register"] = "Patient Create Success full";
                    }
                }
                else
                {
                    model.VisitType = "New";
                    InsertNewPatient(model);
                    TempData["Register"] = "Patient Create Success full";
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return RedirectToAction("LabRegistration", "Patient");
        }

        public long CreateNewDoctorMaster([FromBody] DoctorMaster doctorMaster)
        {
            long retValue = 0;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            string Timezoneid = HttpContext.Session.GetString("TimezoneID");
            if (Timezoneid == "" || Timezoneid == null)
                Timezoneid = "India Standard Time";
            try
            {
                doctorMaster.HospitalID = HttpContext.Session.GetString("Hospitalid");
                doctorMaster.CreatedDate = timezoneUtility.Gettimezone(Timezoneid);
                doctorMaster.ModifyDate = timezoneUtility.Gettimezone(Timezoneid);
                doctorMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
                doctorMaster.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                doctorMaster.DoctorType = "2";
                retValue = _doctorRepo.CreateNewDoctor(doctorMaster);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;

        }
        private void InsertLabNewVisit(PatientView model)
        {
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                DataTable dtResult = _patientRepo.GetPatientByID(model.PatientID, HospitalID);
                long patSeqID = 0;
                if (dtResult.Rows.Count > 0)
                    patSeqID = Convert.ToInt64(dtResult.Rows[0]["PatSeqID"]);
                PatientRegistrationDetails details = new PatientRegistrationDetails();
                details.PatSeqID = patSeqID;
                details.VisitID = Common.CommonSetting.generateStudyID();
                details.VisitDatetime = timezoneUtility.Gettimezone(Timezoneid);
                details.VisitType = model.VisitType;
                if (model.AgeYear != null)
                    details.AgeYear = (int)model.AgeYear;
                if (model.AgeMonth != null)
                    details.AgeMonth = (int)model.AgeMonth;
                if (model.AgeDay != null)
                    details.AgeDay = (int)model.AgeDay;
                if (model.DoctorID != null)
                    details.DoctorID = (int)model.DoctorID;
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
                details.HIS_PatType = 0;
                details.PatientTypeID = model.PatientTypeID;
                details.PRO = model.Pro;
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
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        public bool CreateOrUpdateRegistrationClinicPin(long ClinicId)
        {
            long result = 0;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                OrderScreenPin orderScreenPin = new OrderScreenPin()
                {
                    ClinicId = ClinicId,
                    UserId = Convert.ToInt64(HttpContext.Session.GetString("Userseqid")),
                    CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid)
                };
                result = _patientRepo.CreateOrUpdateRegistrationClinicPin(orderScreenPin);
                if (result > 0)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return false;
        }
        public JsonResult GetPinnedRegistrationClinic()
        {
            long UserId = 0;
            List<OrderScreenPin> lstPinClinic = new List<OrderScreenPin>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                UserId = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                lstPinClinic = _patientRepo.GetPinnedRegistrationClinic(UserId);
                if (lstPinClinic != null)
                {
                    if (lstPinClinic.Count > 0)
                        lstPinClinic[0].ClinicId = ClinicID;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPinClinic);
        }
        #endregion

        #region ABdullah

        public long CreatetitleMaster(string title)
        {
            long retValue = 0;
            try
            {

                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                string Title = title.Trim();
                retValue = _patientRepo.GetGenderBySalutaionsByTitle(HospitalId, Title);
                if (retValue > 0)
                {
                    retValue = 0;
                    return retValue;
                }
                else
                {
                    retValue = _patientRepo.CreatetitleMaster(title, HospitalId);
                }


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;


        }

        public long CreateCompanyDepartmentMaster(string Department, string CompanyId)
        {
            long retValue = 0;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            string Timezoneid = HttpContext.Session.GetString("TimezoneID");
            if (Timezoneid == "" || Timezoneid == null)
                Timezoneid = "India Standard Time";
            try
            {
                string Departments = Department.Trim();
                CompanyDepartmentMaster CompanyDepartment = new CompanyDepartmentMaster();
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                CompanyDepartment.DeptName = Departments;
                CompanyDepartment.CompanyID = Convert.ToInt64(CompanyId);
                CompanyDepartment.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                CompanyDepartment.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                retValue = _patientRepo.CreateCompanyDepartmentMaster(HospitalId, CompanyDepartment);
                if (retValue > 0)
                {
                    retValue = 0;
                    return retValue;
                }
                else
                {
                    retValue = _patientRepo.CreateCompanyDepartmentMaster(HospitalId, CompanyDepartment);
                }


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;


        }

        public void GetSalutaionsDetails()
        {
            List<SalutaionMaster> lstResult = new List<SalutaionMaster>();
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _patientRepo.GetSalutaionsDetails(HospitalId);
                ViewBag.Salutation = lstResult;
                //GetGenderBySalutaions(1);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

        }
        //public List<SalutaionMaster> GetSalutaions()
        //{
        //    List<SalutaionMaster> lstResult = new List<SalutaionMaster>();
        //    try
        //    {
        //        var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        lstResult = _patientRepo.GetSalutaionsDetails(HospitalId);
        //        ViewBag.Salutation = lstResult;
        //        //GetGenderBySalutaions(1);
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return lstResult;

        //}
        //public List<SalutaionMaster> GetGenderBySalutaions(long TitleId)
        //{

        //    List<SalutaionMaster> lstResult = new List<SalutaionMaster>();
        //    try
        //    {
        //        var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        lstResult = _patientRepo.GetGenderBySalutaions(HospitalId, TitleId);
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return lstResult;
        //}

        //public int CreateRefferedByMaster(string RefferedBy)
        //{
        //    int retValue = 0;
        //    try
        //    {
        //        var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        retValue = _patientRepo.CreateRefferedTypeMaster(RefferedBy, HospitalId);
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return retValue;
        //}

        public int CreateRefferedTypeMaster(string RefferedType)
        {
            int retValue = 0;
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                retValue = _patientRepo.CreateRefferedTypeMaster(RefferedType, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }


        //public long CreateMartialStatus(string MaritalStatus)
        //{
        //    long retValue = 0;

        //    try
        //    {
        //        var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        retValue = _patientRepo.GetMaritalStatusByName(MaritalStatus, HospitalId);
        //        if (retValue > 0)
        //        {
        //            retValue = 0;
        //            return retValue;

        //        }
        //        else
        //        {
        //            retValue = _patientRepo.CreateMaritalStatus(MaritalStatus, HospitalId);
        //            GetMaritalStatuseDetails();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return retValue;
        //}
        public long CreateNewNationality(string Nationality)
        {
            long retValue = 0;

            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                retValue = _patientRepo.GetNationalItyByName(Nationality, HospitalId);
                if (retValue > 0)
                {
                    retValue = 0;
                    return retValue;

                }
                else
                {
                    retValue = _patientRepo.CreateNewNationality(Nationality, HospitalId);
                    GetNationalItyDetails();
                }


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        public int CreateNewProMaster([FromBody] ProMaster proMaster)
        {
            int retValue = 0;
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                proMaster.HospitalId = HospitalId;
                proMaster.IsActive = true;

                retValue = _patientRepo.CreateNewProMaster(proMaster);
                //GetAllPro();


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }




        //public long CreateNewOccupation(string Occupation)
        //{
        //    long retValue = 0;

        //    try
        //    {
        //        var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

        //        retValue = _patientRepo.GetOccupationDetailsByName(Occupation, HospitalId);
        //        if (retValue > 0)
        //        {
        //            retValue = 0;
        //            return retValue;
        //        }
        //        retValue = _patientRepo.CreateNewOccupation(Occupation, HospitalId);
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return retValue;
        //}
        public long CreateIdCardMaster(string IdCardType)
        {
            List<IdCardTypeMaster> lstResult = new List<IdCardTypeMaster>();
            long retValue = 0;

            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                retValue = _patientRepo.GetIdCardDeatils(IdCardType, HospitalId);
                if (retValue > 0)
                {
                    retValue = 0;
                    return retValue;
                }

                retValue = _patientRepo.CreateIdCardMaster(IdCardType, HospitalId);


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        //public List<DoctorMaster> GetRefferedByDetails()
        //{
        //    List<DoctorMaster> lstResult = new List<DoctorMaster>();
        //    try
        //    {
        //        var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        lstResult = _patientRepo.GetRefferedByDetails(HospitalId);
        //        ;
        //    }


        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return lstResult;
        //}

        public List<RefferalTypeMaster> GetRefferedTypeDetails()
        {
            List<RefferalTypeMaster> lstResult = new List<RefferalTypeMaster>();
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _patientRepo.GetRefferedTypeDetails(HospitalId);
                ViewBag.RefferedType = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }
        //public List<MaritalStatusMaster> GetMaritalStatuseDetails()
        //{

        //    List<MaritalStatusMaster> lstResult = new List<MaritalStatusMaster>();
        //    try
        //    {
        //        var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        lstResult = _patientRepo.GetMaritalStatuseDetails(HospitalId);
        //        //ViewBag.MaritalStatus = lstResult;
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return lstResult;

        //}
        public List<NationalityMaster> GetNationalItyDetails()
        {

            List<NationalityMaster> lstResult = new List<NationalityMaster>();
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _patientRepo.GetNationalItyDetails(HospitalId);
                ViewBag.Nationality = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;


        }
        public List<IdCardTypeMaster> GetIdCardTypeDetails()
        {

            List<IdCardTypeMaster> lstResult = new List<IdCardTypeMaster>();
            try
            {
                var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _patientRepo.GetIdCardTypeDetails(HospitalId);
                ViewBag.IdCardType = lstResult;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        //public List<OccupationMaster> GetOccupationDetails()
        //{

        //    List<OccupationMaster> lstResult = new List<OccupationMaster>();
        //    try
        //    {
        //        var HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //        lstResult = _patientRepo.GetOccupationDetails(HospitalId);
        //        //ViewBag.Occupation = lstResult;
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return lstResult;


        //}
        private void GetDocMedicalCouncil()
        {
            List<MedicalCouncilMaster> lstMedicalCouncil = _patientRepo.GetAllMedicalCouncil();
            ViewBag.DocMedicalCouncil = lstMedicalCouncil;
        }

        [HttpGet]
        public List<SpecialityMaster> GetAllSpecialityDetails()
        {
            List<SpecialityMaster> list = new List<SpecialityMaster>();
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                list = _patientRepo.GetAllSpeciality();

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return list;
        }

        //public long CreateNewDoctorMaster([FromBody] DoctorMaster doctorMaster)
        //{
        //    long retValue = 0;
        //    TimezoneUtility timezoneUtility = new TimezoneUtility();
        //    string Timezoneid = HttpContext.Session.GetString("TimezoneID");
        //    if (Timezoneid == "" || Timezoneid == null)
        //        Timezoneid = "India Standard Time";
        //    try
        //    {
        //        doctorMaster.HospitalID = HttpContext.Session.GetString("Hospitalid");
        //        doctorMaster.CreatedDate = timezoneUtility.Gettimezone(Timezoneid);
        //        doctorMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
        //        doctorMaster.ModifyDate = timezoneUtility.Gettimezone(Timezoneid);
        //        doctorMaster.ModifiedUser = HttpContext.Session.GetString("Userseqid");
        //        doctorMaster.DoctorType = "2";
        //        retValue = _doctorRepo.CreateNewDoctor(doctorMaster);
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return retValue;

        //}

        #endregion
        public JsonResult GetCountyIDByHospitalID()
        {
            long result = 0;
            List<CountryMaster> lstresult = new List<CountryMaster>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                result = _patientRepo.GetCountyIDByHospitalID(HospitalID);
                lstresult = _patientRepo.GetCountryDetails(HospitalID, result);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstresult);
        }
        [HttpGet]
        public async Task<JsonResult> GetAllAdvancePatinetBySearch(string SearchTerm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPAdmission> lstPatient = null;
            List<ClinicMaster> lst = new List<ClinicMaster>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                lst = _orderRepo.GetClinicIsBedCalc(HospitalID, ClinicID);
                string fromDate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00");
                string toDate = DateTime.Now.ToString("yyyy-MM-dd 23:59:59");
                if (!string.IsNullOrWhiteSpace(SearchTerm))
                    lstPatient = _patientRepo.GetAllAdmissionPatientBySearch(HospitalID, SearchTerm, fromDate, toDate,ClinicID,lst[0].IsBedCalc);
                    //lstPatient = _patientRepo.GetAllAdmissionPatientBySearch(HospitalID, SearchTerm, fromDate, toDate, ClinicID);
                else
                   lstPatient = _patientRepo.GetAllAdmissionPatientByHospital(HospitalID, fromDate, toDate, ClinicID, lst[0].IsBedCalc);
                // lstPatient = _patientRepo.GetAllAdmissionPatientByHospital(HospitalID, fromDate, toDate, ClinicID);
                if (lstPatient.Count > 0)
                {
                    for (int i = 0; i < lstPatient.Count; i++)
                    {
                        if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(0, lstPatient[i].HIS_PatientID))
                        {
                            decimal TotlCreditAmt = 0;
                            PatientOrderResponse? orderDetail = await _eVitalRxRepo.GetAllOrdersByPatient(lstPatient[i].HIS_PatientID);
                            if (orderDetail.Results.Count > 0)
                            {
                                if (orderDetail != null && orderDetail.Results != null)
                                {                                 
                                for (int j = 0; j < orderDetail.Results.Count; j++)
                                {
                                    decimal CreditAmt = orderDetail.Results[j].Amount;
                                    TotlCreditAmt += CreditAmt;
                                }
                                lstPatient[i].Billed = lstPatient[i].Billed + TotlCreditAmt;
                                lstPatient[i].Balance = lstPatient[i].Balance - TotlCreditAmt;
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
            return Json(lstPatient);
        }
        [HttpGet]
        public async Task<JsonResult> GetAllStatementPatinetBySearch(string SearchTerm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPAdmission> lstPatient = null;
            List<ClinicMaster> lst = new List<ClinicMaster>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
               lst = _orderRepo.GetClinicIsBedCalc(HospitalID, ClinicID);               
                if (!string.IsNullOrWhiteSpace(SearchTerm))
                    //    lstPatient = _patientRepo.GetAllStatementPatientBySearch(HospitalID, SearchTerm, ClinicID);
                    //else
                    //    lstPatient = _patientRepo.GetAllStatementPatientByHospital(HospitalID, ClinicID);
                    lstPatient = _patientRepo.GetAllStatementPatientBySearch(HospitalID, SearchTerm, ClinicID, lst[0].IsBedCalc);
                else
                    lstPatient = _patientRepo.GetAllStatementPatientByHospital(HospitalID, ClinicID, lst[0].IsBedCalc);
                if (lstPatient.Count > 0)
                {
                    for (int i = 0; i < lstPatient.Count; i++)
                    {
                        if (_eVitalRxRepo.ValidateEvitalRxIntegrationEnabled(0, lstPatient[i].HIS_PatientID))
                        {
                            decimal TotlCreditAmt = 0;
                            PatientOrderResponse? orderDetail = await _eVitalRxRepo.GetAllOrdersByPatient(lstPatient[i].HIS_PatientID);
                            if (orderDetail.Results.Count > 0)
                            {
                                if (orderDetail != null && orderDetail.Results != null)
                                {                                 
                                for (int j = 0; j < orderDetail.Results.Count; j++)
                                {
                                    decimal CreditAmt = orderDetail.Results[j].Amount;
                                    TotlCreditAmt += CreditAmt;
                                }
                                lstPatient[i].Billed = lstPatient[i].Billed + TotlCreditAmt;
                                lstPatient[i].Balance = lstPatient[i].Balance - TotlCreditAmt;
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
            return Json(lstPatient);
        }
        [HttpGet]
        public JsonResult GetAllAdvancePatinetAmt(string PatID, int AdmitID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            List<AdvanceInfo> lstPatient = null;
            try
            {
                lstPatient = _patientRepo.GetAllAdvancePatinetAmt(HospitalID, PatID, AdmitID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new
            {
                lstPatient = lstPatient,
                HospitalId = HospitalID,
                ClinicId = ClinicID
            });
        }
        [HttpGet]
        public JsonResult GetAllFinalBillPatinetBySearch(string SearchTerm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPAdmission> lstPatient = null;
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                if (!string.IsNullOrWhiteSpace(SearchTerm))
                    lstPatient = _patientRepo.GetAllFinalBillPatientBySearch(HospitalID, SearchTerm, ClinicID);
                else
                    lstPatient = _patientRepo.GetAllFinalBillPatientByHospital(HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }


        [HttpGet]
        public JsonResult GetInsuranceFinalBillPatinetBySearch(string SearchTerm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

            int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long ClinicID = logins[0].ClinicID;// add userseqid ticket no 225
            List<IPAdmission> lstPatient = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(SearchTerm))
                    lstPatient = _patientRepo.GetInsuranceFinalBillPatientBySearch(HospitalID, SearchTerm, ClinicID);
                else
                    lstPatient = _patientRepo.GetInsuranceFinalBillPatientByHospital(HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }
        [HttpGet]
        public List<ProMaster> CheckProExistsByHospitalId(long MobileNo)
        {
            List<ProMaster> lstResult = new List<ProMaster>();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                lstResult = _patientRepo.CheckProExistsByHospitalId(MobileNo, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpGet]
        public JsonResult GetInsuranceFinalBillEditByFinalBillId(long FinalBill, long AdmitId, string PatId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPAdmission> lstPatient = new List<IPAdmission>();
            List<ServiceCategory> lstService = new List<ServiceCategory>();
            List<IPStatementView> lstStatement = new List<IPStatementView>();
            List<IPStatementView> lstResults = new List<IPStatementView>();
            List<IPStatementView> lstInsResults = new List<IPStatementView>();
            List<IPStatementView> lsStatements = new List<IPStatementView>();
            List<IPStatementView> lstStatemnt = new List<IPStatementView>();
            List<IPStatementView> lstres = new List<IPStatementView>();
            List<BedDetailsView> lstHeader = new List<BedDetailsView>();
            List<IPStatementView> lstResult = new List<IPStatementView>();
            List<IPBedResolveDetails> lstBedResolve = new List<IPBedResolveDetails>();
            List<AdmissionInfo> lstadmitDetails = new List<AdmissionInfo>();
            List<IPFinalBillHeader> lstFinalHdr = new List<IPFinalBillHeader>();

            try
            {

                decimal TotCreditAmt = 0;
                string BedParticular = "";
                string Result = "";
                string Intime = "";
                string In_date = "";
                string Out_date = "";
                lstadmitDetails = _bedMasterRepo.GetAdmissionDtlByID(Convert.ToInt32(AdmitId), HospitalID);
                lstBedResolve = _bedMasterRepo.GetIPBedResolveByMovement(Convert.ToInt32(AdmitId), HospitalID);
                lstFinalHdr = _finalBillRepo.GetInsFinalBillHeaderByAdmintID(Convert.ToInt32(AdmitId), HospitalID);
                if (lstBedResolve.Count > 0)
                {
                    for (int a = 0; a < lstBedResolve.Count; a++)
                    {
                        In_date = lstBedResolve[a].HIS_IP_BED_INDATE;
                        Out_date = lstBedResolve[a].HIS_IP_BED_OUTDATE;
                        string bedName = "Bed:   ";
                        IPStatementView iPStatementViews = new IPStatementView();
                        iPStatementViews.SNO = a + 1;
                        iPStatementViews.TestName = bedName + lstBedResolve[a].HIS_M_BEDDESC + " Charges From " + In_date + " To " + Out_date + "";
                        iPStatementViews.DATE = In_date;
                        iPStatementViews.DEBITAMOUNT = lstBedResolve[a].HIS_IP_BED_AMOUNT;
                        iPStatementViews.CREDITAMOUNT = 0;
                        iPStatementViews.IPOrderQty = lstBedResolve[a].BedDays;
                        iPStatementViews.AdmitID = Convert.ToInt32(AdmitId);
                        iPStatementViews.PatientID = PatId;
                        iPStatementViews.OrderID = 0;
                        iPStatementViews.BedId = lstBedResolve[a].HIS_IP_BEDID;
                        lstResult.Add(iPStatementViews);
                    }

                }
                else
                {
                    lstHeader = _orderRepo.GetIPStatementBedDetails(PatId, AdmitId, HospitalID);
                    if (lstHeader.Count > 0)
                    {
                        for (int i = 0; i < lstHeader.Count; i++)
                        {
                            int tothour = 0;
                            int totmin = 0;
                            int totday = 0;

                            Intime = lstHeader[i].HIS_IP_BED_INTIME.ToString();
                            string Outtime = lstHeader[i].HIS_IP_BED_OUT_TIME.ToString();
                            In_date = lstHeader[i].INDATE;
                            Out_date = lstHeader[i].OUTDATE;
                            string a;
                            string[] b;
                            a = In_date;
                            b = a.Split('/');
                            int date = Convert.ToInt32(b[0]);
                            int month = Convert.ToInt32(b[1]);
                            int year = Convert.ToInt32(b[2]);
                            a = Intime;
                            b = a.Split(':');
                            int hour = Convert.ToInt32(b[0]);
                            int min = Convert.ToInt32(b[1]);
                            int sec = Convert.ToInt32(b[1]);
                            DateTime locatIndate = new DateTime(year, month, date, hour, min, sec);
                            if (Out_date == "" || Out_date == "01/01/1900" || Out_date == null)
                            {
                                Out_date = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                                Outtime = DateTime.Now.ToString("HH:mm:ss");
                            }
                            a = Out_date;
                            b = a.Split('/');
                            int date1 = Convert.ToInt32(b[0]);
                            int month1 = Convert.ToInt32(b[1]);
                            int year1 = Convert.ToInt32(b[2]);
                            a = Outtime;
                            b = a.Split(':');
                            int hour1 = Convert.ToInt32(b[0]);
                            int min1 = Convert.ToInt32(b[1]);
                            int sec1 = Convert.ToInt32(b[1]);
                            DateTime locatOutdate = new DateTime(year1, month1, date1, hour1, min1, sec1);
                            TimeSpan time = locatOutdate.Subtract(locatIndate);
                            int hh = time.Hours;
                            int mm = time.Minutes;
                            int days = time.Days;
                            string chkdate = " Day ";
                            string chkhour = " Hour And ";
                            string chkMin = " Minutes";
                            if (days == 0)
                            {
                                if (hh > 1)
                                    chkhour = " Hours And";
                                Result = hh + chkhour + mm + " Minutes";
                                tothour = tothour + hh;
                                totmin = totmin + mm;
                            }
                            else
                            {
                                if (days > 1)
                                    chkdate = " Days ";
                                if (hh > 1)
                                    chkhour = " Hours And ";
                                if (mm > 1)
                                    chkMin = " Minutes";


                                Result = days + chkdate + hh + chkhour + mm + chkMin;
                                totday = totday + days;
                                tothour = tothour + hh;
                                totmin = totmin + mm;
                            }
                            if (totmin > 60)
                            {
                                tothour = tothour + 1;
                                totmin = totmin - 60;
                            }

                            if (tothour > 24)
                            {
                                totday = totday + 1;
                                tothour = tothour - 24;
                            }
                            if (tothour > 1)
                            {
                                totday = totday + 1;
                            }
                            else if (totmin > 1)
                            {
                                totday = totday + 1;
                            }

                            if (totday == 0)
                            {
                                totday = 1;
                            }
                            totday= lstHeader[i].NoofBedDays;
                            IPStatementView iPStatementView = new IPStatementView();
                            iPStatementView.SNO = i + 1;
                            //iPStatementView.TestName = "Bed Charges from " + In_date + " To " + Out_date + "";
                            iPStatementView.TestName = lstHeader[i].HIS_IP_BEDID + " Charges From " + In_date + " To " + Out_date + "";
                            iPStatementView.DATE = In_date;
                            iPStatementView.ServiceRate = lstHeader[i].HIS_M_Category_Rate;
                            iPStatementView.DEBITAMOUNT = lstHeader[i].BedAmount;
                            iPStatementView.CREDITAMOUNT = 0;
                            iPStatementView.IPOrderQty = totday;
                            iPStatementView.AdmitID = Convert.ToInt32(AdmitId);
                            iPStatementView.PatientID = PatId;
                            iPStatementView.HIS_Autobed = true;
                            iPStatementView.HIS_IP_MOVEMENT_TYPE = lstHeader[i].HIS_IP_MOVEMENT_TYPE;
                            iPStatementView.BedId = lstHeader[i].BedId;
                            lstResult.Add(iPStatementView);
                        }

                    }
                }


                lstService = _labsetupRepo.GetAllServiceCategory(HospitalID);
                if (lstService.Count > 0)
                {
                    for (int i = 0; i < lstService.Count; i++)
                    {
                        long Category_ID = lstService[i].Category_ID;
                        List<IPStatementView> lstStatements = _orderRepo.GetIPStatementServicewiseView(PatId, AdmitId, HospitalID, Category_ID);
                        if (lstStatements.Count > 0)
                        {
                            IPStatementView iPStatementView = new IPStatementView();
                            iPStatementView.PARTICULARS = lstStatements[0].PARTICULARS;
                            iPStatementView.DATE = "";
                            iPStatementView.DEBITAMOUNT = 0;
                            iPStatementView.AdmitID = lstStatements[0].AdmitID;
                            iPStatementView.PatientID = lstStatements[0].PatientID;
                            iPStatementView.OrderID = 0;
                            iPStatementView.ServiceID = Category_ID;
                            for (int j = 0; j < lstStatements.Count; j++)
                            {
                                decimal CreditAmt = lstStatements[j].CREDITAMOUNT;
                                TotCreditAmt = TotCreditAmt + CreditAmt;
                            }
                            iPStatementView.CREDITAMOUNT = TotCreditAmt;
                            lstStatement.Add(iPStatementView);
                        }
                    }
                }
                if (lstStatement.Count() > 0)
                {
                    for (int i = 0; i < lstStatement.Count; i++)
                    {
                        if (lstStatement[i].PARTICULARS != BedParticular)
                        {
                            //
                            string Particulars = lstStatement[i].PARTICULARS;
                            if (Particulars == "Pharmacy" || Particulars == "Consumables")
                                lstResults = _orderRepo.GetIPPharmacyDetailsbyAdmitID(AdmitId, HospitalID);
                            else
                                lstResults = _orderRepo.GetIPFinalDetailedInsuranceStatementServicewiseView(PatId, AdmitId, HospitalID, lstStatement[i].ServiceID);
                            //if (lstStatement[i].ServiceID == 13)
                            //{
                            //    lstResults = lstResults.GroupBy(c => new { c.OPOrderId }).Select(c => c.First()).ToList();
                            //}
                            lsStatements.AddRange(lstResults);
                            //lstPatient = _patientRepo.GetInsuranceFinalBillPatientByHospital(FinalBill, AdmitId, HospitalID);
                        }
                    }
                    lsStatements = lsStatements.OrderBy(a => a.HIS_IP_PatOrderID).ToList();
                }

                lstInsResults = _orderRepo.GetInsuranceBedDeatilsByAdmitId(AdmitId, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { lstResults = lsStatements, lstBedDetails = lstResult, ClaimBedDetails = lstInsResults, lstFinalBill = lstFinalHdr });
        }

        [HttpGet]
        public JsonResult GetAllPreInsuranceFinalBillPatinetBySearch(string SearchTerm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

            int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
          long  ClinicID = logins[0].ClinicID;// add userseqid ticket no 225


            List<IPAdmission> lstPatient = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(SearchTerm))
                    lstPatient = _patientRepo.GetAllPreInsuranceFinalBillPatientBySearch(HospitalID, SearchTerm, ClinicID);
                else
                    lstPatient = _patientRepo.GetAllPreInsuranceFinalBillPatientByHospital(HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }

        [HttpGet]
        public List<DoctorMaster> GetIPMDoctorByHospitalIDForIPAdmission(long hospitalId)
        {
           /// long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorMaster> list = new List<DoctorMaster>();
            list = _patientRepo.GetIPMAllDoctorByHospitalID(hospitalId);
            return list;
        }
    }
}