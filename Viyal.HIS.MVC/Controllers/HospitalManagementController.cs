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
using System.IO;
using Microsoft.Extensions.Configuration;
using BoldReports.RDL.DOM;

namespace Emr_web.Controllers
{
    //[Authorize(AuthenticationSchemes = "Bearer")]
    public class HospitalManagementController : Controller
    {
        private IDBConnection _IDBConnection;
        private IHospitalRepo _hospitalRepo;
        private IPatientRepo _patientRepo;
        private IErrorlog _errorlog;
        private IConfiguration _configuration;
        public HospitalManagementController(IDBConnection iDBConnection, IHospitalRepo hospitalRepo, IPatientRepo patientRepo, IErrorlog errorlog, IConfiguration configuration)
        {
            _IDBConnection = iDBConnection;
            _hospitalRepo = hospitalRepo;
            _patientRepo = patientRepo;
            _errorlog = errorlog;
            _configuration = configuration;
        }
        public async Task<IActionResult> HospitalManagement()
        {
            try
            {
                var myComplexObject = HttpContext.Session.GetObjectFromJsonList<MenuItem>("MenuList");
                ViewBag.mainMenuItems = myComplexObject;
                var myComplexObjectaccount = HttpContext.Session.GetObjectFromJsonList<MenuItem>("AccountList");
                ViewBag.AccountMenuItems = myComplexObjectaccount;
                GetCity();
                GetAllCountry();
                GetAllState(); // add new  ticket no 245											
                GetAllTimezone();
                string Hospitalid = HttpContext.Session.GetString("Hospitalid");
                var lst = await _hospitalRepo.GetAllHospital(Hospitalid);
                if (lst != null)
                {
                    lst = lst as List<HospitalMaster>;
                    ViewBag.HospitalDetails = lst;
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
        private void GetAllTimezone()
        {
            try
            {
                List<TimezoneMaster> list = _hospitalRepo.GetAlltimezone();
                ViewBag.Timezone = list;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        [HttpGet]
        public List<ClinicInfo> GetGroupingClincbyClinicID()
        {
            List<ClinicInfo> lstClinic = new List<ClinicInfo>();
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstClinic = _hospitalRepo.GetGroupingClincbyClinicID(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstClinic;
        }
        public JsonResult GetBillingClinicByClinicID(int Grouperid)
        {
            List<ClinicInfo> lstClinic = new List<ClinicInfo>();
            try
            {

                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                lstClinic = _hospitalRepo.GetBillingClinicByClinicID(Grouperid, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstClinic);
        }
        public JsonResult DeleteGrouperclinic(int Grouperid)
        {
            string Status = "";
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                long Result = _hospitalRepo.DeleteGrouperclinic(Grouperid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }





        //[ValidateAntiForgeryToken]
        public IActionResult HospitalMaster([Bind] HospitalView model)
        {
            bool issuccess = false;
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string UploadPath = _configuration.GetConnectionString("HospitalLogoInsertPath");
                string UploadgetPath = _configuration.GetConnectionString("HospitalLogogetPath");
                string Location = Path.Combine(UploadPath, "NoImage.png");
                string GetLocation = Path.Combine(UploadgetPath, "NoImage.png");
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                string HospitalName = model.HospitalName;
                ClinicInfo clinicInfo = new ClinicInfo();

                HospitalMaster hospitalMaster = new HospitalMaster
                {
                    HospitalID = HospitalID,
                    HospitalMobileNo = model.HospitalMobileNo,
                    HospitalLandlineNo = model.HospitalLandlineNo,
                    HospitalLandlineNo1 = model.HospitalLandlineNo1,
                    HospitalAddress = model.HospitalAddress,
                    HospitalAddress1 = model.HospitalAddress1,
                    HospitalAddress2 = model.HospitalAddress2,
                    City = model.City,
                    Country = model.Country,
                    StateSeqID = model.StateSeqID,
                    Bankname = model.Bankname,
                    AccountName = model.AccountName,
                    AccountNumber = model.AccountNumber,
                    IFSC = model.IFSC,
                    Swift = model.Swift,
                    UPI = model.UPI,
                    HospitalPanNo = model.HospitalPanNo,
                    Pin = model.Pin,
                    Prefix = model.Prefix,
                    TimezoneSeqID = model.TimezoneSeqID,
                    HospitalEmail = model.HospitalEmail,
                    HospitalWebsite = model.HospitalWebsite,
                    NoOfBeds = model.NoOfBeds,
                    GraceTime = model.GraceTime,
                    OPOrderPrefix = model.OPOrderPrefix,
                    IPOrderPrefix = model.IPOrderPrefix,
                    DueVoucherPrefix = model.DueVoucherPrefix,
                    RefundVoucherPrefix = model.RefundVoucherPrefix,
                    IPFinalBillPrefix = model.IPFinalBillPrefix
                };
                clinicInfo.ClinicID = model.GroupId;
                clinicInfo.ClinicName = Convert.ToString(model.BillId);


                /*if (model.FileHospital != null)
                {
                    if (model.FileHospital.Length > 0)
                    {
                        hospitalMaster.HospitalLogo = CommonSetting.GetImageBytes(model.FileHospital);
                        string ImageName = HospitalID.ToString() + HospitalName;
                        string urlpath = Path.Combine(UploadPath, ImageName + "Logo.png");
                        string urlgetpath = Path.Combine(UploadgetPath, ImageName + "Logo.png");
                        var filePath = urlpath;
                        if (!System.IO.File.Exists(filePath))
                        {
                            System.IO.File.WriteAllBytes(filePath, hospitalMaster.HospitalLogo);
                        }
                        hospitalMaster.HospitalLogoUrl = urlgetpath;
                    }
                }
                else
                {
                    List<HospitalMaster> lstResult = _hospitalRepo.GetHospitalImagebytes(HospitalID);
                    byte[] img = lstResult[0].HospitalLogo;
                    if (img != null && img.Length > 0)
                    {
                        hospitalMaster.HospitalLogoUrl = lstResult[0].HospitalLogoUrl;
                    }
                    else
                    {
                        string urlgetpath = Path.Combine(UploadgetPath, "NoImage.png");
                        hospitalMaster.HospitalLogoUrl = urlgetpath;
                    }
                }*/

                if (model.FileHospital != null)
                {
                    if (model.FileHospital.Length > 0)
                        hospitalMaster.HospitalLogo = CommonSetting.GetImageBytes(model.FileHospital);
                }
                if (model.FileHospital1 != null)
                {
                    if (model.FileHospital1.Length > 0)
                        hospitalMaster.HospitalOtherLogo = CommonSetting.GetImageBytes(model.FileHospital1);
                }
                if (model.FileHospitalSeal != null)
                {
                    if (model.FileHospitalSeal.Length > 0)
                        hospitalMaster.HospitalSeal = CommonSetting.GetImageBytes(model.FileHospitalSeal);
                }

                hospitalMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                hospitalMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                hospitalMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
                hospitalMaster.ModifiedUser = HttpContext.Session.GetString("Userseqid");
                hospitalMaster.Isactive = true;
                issuccess = _hospitalRepo.UpdateHospital(hospitalMaster);
                //long value = _hospitalRepo.DeleteGrouperclinic(model.GroupId); 
                if (model.GroupId > 0)
                {
                    long value = _hospitalRepo.DeleteGrouperclinic(model.GroupId);
                    if (model.BillId != null)
                    {
                        if (model.BillId.Length > 0)
                        {
                            for (int count = 0; count < model.BillId.Length; count++)
                            {
                                Grouperclinic grouperclinic = new Grouperclinic()
                                {
                                    GrouperID = model.GroupId,
                                    BillingClinicID = model.BillId[count],
                                    HospitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid")),
                                    IsActive = Convert.ToBoolean(model.Isactive),
                                    CreateDateTime = timezoneUtility.Gettimezone(Timezoneid),
                                    CreatedBy = Convert.ToInt16(HttpContext.Session.GetString("Userseqid")),
                                    ModifiedDateTime = timezoneUtility.Gettimezone(Timezoneid),
                                    ModifiedBy = Convert.ToInt16(HttpContext.Session.GetString("Userseqid")),
                                    // ModifiedBy = Convert.ToInt16(model.ModifiedUser),
                                };
                                value = _hospitalRepo.InsertGrouperClinic(grouperclinic);
                            }
                        }
                    }
                    else
                    {
                        Grouperclinic grouperclinic = new Grouperclinic()
                        {
                            GrouperID = model.GroupId,
                            BillingClinicID = 0,
                            HospitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid")),
                            IsActive = Convert.ToBoolean(model.Isactive),
                            CreateDateTime = timezoneUtility.Gettimezone(Timezoneid),
                            CreatedBy = Convert.ToInt16(HttpContext.Session.GetString("Userseqid")),
                            ModifiedDateTime = timezoneUtility.Gettimezone(Timezoneid),
                            ModifiedBy = Convert.ToInt16(HttpContext.Session.GetString("Userseqid")),
                            // ModifiedBy = Convert.ToInt16(model.ModifiedUser),
                        };
                        value = _hospitalRepo.InsertGrouperClinic(grouperclinic);
                    }

                    var lstResult = _hospitalRepo.GetGroupingClincbyClinicID(HospitalID);

                    if (lstResult.Count > 0)
                    {
                        clinicInfo.ClinicID = lstResult[0].ClinicID;
                        clinicInfo.ClinicName = lstResult[0].ClinicName;
                        clinicInfo.GrouperClinicType = lstResult[0].GrouperClinicType;
                    }

                    //var lstClinic = _hospitalRepo.GetBillingClinicByClinicID(model.GroupId, HospitalID);

                    //if( lstClinic.Count > 0 )
                    //{
                    //    clinicInfo.ClinicID=lstClinic[0].ClinicID;
                    //    clinicInfo.ClinicName=lstClinic[0].ClinicName;
                    //    clinicInfo.GrouperClinicType= lstClinic[0].GrouperClinicType;
                    //}
                }




            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return RedirectToAction("HospitalManagement", "HospitalManagement");
        }
    }
}