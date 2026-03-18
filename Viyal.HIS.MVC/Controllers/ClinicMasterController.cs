using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Repo;
using BizLayer.Utilities;
using Emr_web.Models;
using Emr_web.Common;
using Syncfusion.EJ2.Navigations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Viyal.HIS.Resource;

namespace Emr_web.Controllers
{
    //[Authorize(AuthenticationSchemes = "Bearer")]
    public class ClinicMasterController : Controller
    {
        private IDBConnection _IDBConnection;
        private IClinicRepo _clinicrepo;
        private IPatientRepo _patientRepo;
        private IErrorlog _errorlog;
        public ClinicMasterController(IDBConnection iDBConnection, IClinicRepo ClinicRepo, IPatientRepo patientRepo, IErrorlog errorlog)
        {
            _IDBConnection = iDBConnection;
            _clinicrepo = ClinicRepo;
            _patientRepo = patientRepo;
            _errorlog = errorlog;
        }
        public async Task<IActionResult> ClinicMaster()
        {
            try
            {
                var myComplexObject = HttpContext.Session.GetObjectFromJsonList<MenuItem>("MenuList");
                ViewBag.mainMenuItems = myComplexObject;
                var myComplexObjectaccount = HttpContext.Session.GetObjectFromJsonList<MenuItem>("AccountList");
                ViewBag.AccountMenuItems = myComplexObjectaccount;
                GetCity();
                GetAllCountry();
                GetAllState(); 									
                GetAllHospital();
                GetAllTimezone1(); 											
                string Hospitalid = HttpContext.Session.GetString("Hospitalid");
                long Hospital = Convert.ToInt64(Hospitalid);
                var lst = await _clinicrepo.GetAllClinic(Hospitalid);
                List<ClinicConfig> lstClinicConfig = _patientRepo.GetClinicConfigByHospital(Hospital);
                if (lstClinicConfig != null && lstClinicConfig.Count > 0)
                {
                    for (int count = 0; count < lstClinicConfig.Count; count++)
                    {
                        long clinicID = lstClinicConfig[count].ClinicID;
                        bool isPrefix = lstClinicConfig.Any(x => x.ContentType == "PatientID" && x.ClinicID == clinicID);
                        if (isPrefix)
                        {
                            string Prefix = lstClinicConfig.FirstOrDefault(x => x.ContentType == "PatientID" && x.ClinicID == clinicID).Prefix;
                            lst.Where(x => x.ClinicID == clinicID).Select(S => { S.Prefix = Prefix; return S; }).ToList();
                        }
                        else
                        {
                            lst.Where(x => x.ClinicID == clinicID).Select(S => { S.Prefix = ""; return S; }).ToList();
                        }
                        bool isOPExists = lstClinicConfig.Any(x => x.ContentType == "OPOrderID" && x.ClinicID == clinicID);
                        if (isOPExists)
                        {
                            string OPPrefix = lstClinicConfig.FirstOrDefault(x => x.ContentType == "OPOrderID" && x.ClinicID == clinicID).Prefix;
                            lst.Where(x => x.ClinicID == clinicID).Select(S => { S.OPPrefix = OPPrefix; return S; }).ToList();
                        }
                        else
                        {
                            lst.Where(x => x.ClinicID == clinicID).Select(S => { S.OPPrefix = ""; return S; }).ToList();
                        }
                        bool isIPExists = lstClinicConfig.Any(x => x.ContentType == "IPOrderID" && x.ClinicID == clinicID);
                        if (isIPExists)
                        {
                            string IPPrefix = lstClinicConfig.FirstOrDefault(x => x.ContentType == "IPOrderID" && x.ClinicID == clinicID).Prefix;
                            lst.Where(x => x.ClinicID == clinicID).Select(S => { S.IPPrefix = IPPrefix; return S; }).ToList();
                        }
                        else
                        {
                            lst.Where(x => x.ClinicID == clinicID).Select(S => { S.IPPrefix = ""; return S; }).ToList();
                        }
                    }

                }
                if (lst != null)
                {
                    lst = lst as List<ClinicMaster>;

                    foreach (var i in lst)
                    {
                        if(i.EmailPassword != null)
                        {
                            i.EmailPassword = Encrypt_Decrypt.Decrypt(i.EmailPassword);
                        }

                    }
                    ViewBag.ClinicDetails = lst;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return View();
        }
        private void GetCity()
        {
            try
            {
                List<CityMaster> lstCity = _patientRepo.GetCityList();
                ViewBag.City = lstCity;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private void GetAllCountry()
        {
            try
            {
                List<CountryMaster> list = _patientRepo.GetAllCountry();
                ViewBag.Country = list;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private void GetAllState()
        {
            try
            {
                List<StateMaster> list = _patientRepo.GetAllState();
                ViewBag.State = list;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private void GetAllHospital()
        {
            try
            {
                List<HospitalMaster> list = _clinicrepo.GetHospitalList();
                ViewBag.Hospital = list;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        private void GetAllTimezone1()
        {
            try
            {
                List<TimezoneMaster> list = _clinicrepo.GetAlltimezone1();
                ViewBag.Timezone = list;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClinicSubmit([Bind]ClinicView model)
        {
            bool issuccess = false;
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                long Licenceid = Convert.ToInt64(HttpContext.Session.GetString("Licenceid"));
                int Cliniccount = _clinicrepo.GetClinicCount(Licenceid);
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                int TotalClinicCount = _clinicrepo.GetClinicCountByHospital(Hospitalid);
                TotalClinicCount = TotalClinicCount + 1;
                model.EmailPassword = Encrypt_Decrypt.Encrypt(model.EmailPassword);
                ///model.PrimaryPassword = Encrypt_Decrypt.Encrypt(model.PrimaryPassword);
                //model.SecondaryPassword=Encrypt_Decrypt.Encrypt(model.SecondaryPassword);
                ClinicMaster clinicMaster = new ClinicMaster();
                clinicMaster.HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                clinicMaster.ClinicIdentifier = model.ClinicIdentifier;
                clinicMaster.ClinicName = model.ClinicName;
                clinicMaster.ClinicMobileNo = model.ClinicMobileNo;
                clinicMaster.ClinicLandlineNo = model.ClinicLandlineNo;
                clinicMaster.ClinicLandlineNo1 = model.ClinicLandlineNo1;
                clinicMaster.ClinicAddress = model.ClinicAddress;
                clinicMaster.ClinicAddress1 = model.ClinicAddress1;
                clinicMaster.ClinicAddress2 = model.ClinicAddress2;
                clinicMaster.City = model.City;
                clinicMaster.Country = model.Country;
                clinicMaster.Pin = model.Pin;
                clinicMaster.State = model.State;
                clinicMaster.Bankname = model.Bankname;
                clinicMaster.AccountName = model.AccountName;
                clinicMaster.AccountNumber = model.AccountNumber;
                clinicMaster.IFSC = model.IFSC;
                clinicMaster.Swift = model.Swift;
                clinicMaster.UPI = model.UPI;
                clinicMaster.PanNumber = model.PanNumber;
                clinicMaster.TimezoneSeqID = model.TimezoneSeqID;
                clinicMaster.ClinicGraceTime = model.ClinicGraceTime;  
                clinicMaster.HospitalWebsite1 = model.HospitalWebsite1; 
                clinicMaster.StateSeqID = model.StateSeqID; 
                clinicMaster.ClientName = model.ClientName; 
                clinicMaster.NoOfBeds = model.NoOfBeds;
                clinicMaster.EmailAddress = model.EmailAddress;
                clinicMaster.Icmr = model.Icmr;
                clinicMaster.EmailAddress = model.EmailAddress;
                clinicMaster.EmailPassword = model.EmailPassword;
                clinicMaster.Prefix = model.Prefix;
                clinicMaster.OPPrefix = model.OPPrefix;
                clinicMaster.IPPrefix = model.IPPrefix;
                clinicMaster.EVitalRxAPIKey = model.EVitalRxAPIKey;
                clinicMaster.IsBedCalc = model.IsBedCalc;
                clinicMaster.IsAmenity = model.IsAmenity;
                clinicMaster.PrimaryEmailAddress = model.PrimaryEmailAddress;
                //clinicMaster.PrimaryPassword = model.PrimaryPassword;
                clinicMaster.SecondaryEmailAddress=model.SecondaryEmailAddress;
                //clinicMaster.SecondaryPassword = model.SecondaryPassword;
                if (model.FileClinic != null)
                {
                    if (model.FileClinic.Length > 0)
                        clinicMaster.CliniclLogo = CommonSetting.GetImageBytes(model.FileClinic);
                }
                if (model.FileClinic1 != null)
                {
                    if (model.FileClinic1.Length > 0)
                        clinicMaster.OtherLogo = CommonSetting.GetImageBytes(model.FileClinic1);
                }
                if (model.FileClinicSeal != null)
                {
                    if (model.FileClinicSeal.Length > 0)
                        clinicMaster.CliniclSeal = CommonSetting.GetImageBytes(model.FileClinicSeal);
                }
                clinicMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                clinicMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                clinicMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
                clinicMaster.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                clinicMaster.Isactive = true;
                if (model.ClinicID == 0)
                {
                    if (TotalClinicCount <= Cliniccount)
                    {
                        issuccess = _clinicrepo.InsertNewClinic(clinicMaster);
                    }
                    else
                    {
                        TempData["ClinicFailed"] = string.Format(ErrorResource.Login_Clinic_CountExceed, BusinessResource.Entity_Name);
                    }
                }
                else
                {
                    clinicMaster.ClinicID = model.ClinicID;
                    issuccess = _clinicrepo.UpdateClinic(clinicMaster);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return RedirectToAction("ClinicMaster", "ClinicMaster");
        }
    }
}