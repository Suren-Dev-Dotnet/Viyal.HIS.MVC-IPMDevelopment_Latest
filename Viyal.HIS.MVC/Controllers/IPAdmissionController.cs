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
using Syncfusion.EJ2.Base;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using Syncfusion.EJ2.Navigations;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using System.IO;
using Microsoft.Extensions.Configuration;
using System.Text;

namespace Emr_web.Controllers
{
    public class IPAdmissionController : Controller
    {
        private IPatientRepo _patientRepo;
        private IBedMasterRepo _bedMasterRepo;
        private IErrorlog _errorlog;
        public IActionResult IPAdmission()
        {
            return View();
        }
        public IActionResult IPAdmissionDetails()
        {
            return View();
        }
        public IActionResult IPAdmissionEdit()
        {
            return View();
        }
        

        public IPAdmissionController(IPatientRepo patientRepo, IErrorlog errorlog, IBedMasterRepo bedMasterRepo)
        {
            _patientRepo = patientRepo;
            _bedMasterRepo = bedMasterRepo;
            _errorlog = errorlog;
        }
        public IActionResult IPAdmissionAdmit()
        {
            GetAllGender();
            GetGenderValue();
            GetCity();
            GetAllState();
            GetAllCountry();
            GetBloodGroup();
            GetDoctorByHospitalID();
            GetDepartmentByHospitalID();
            return View();
        }
        public IActionResult NewBabyRegistration()
        {
            GetAllGender();
            GetGenderValue();
            GetDoctorByHospitalID();
            return View();
        }

        private void GetBloodGroup()
        {
            List<BloodGroupMaster> lstBloodGroup = new List<BloodGroupMaster>();
            lstBloodGroup = _patientRepo.GetAllBloodGroup();
            ViewBag.BloodGroup = lstBloodGroup;
        }
        private void GetAllCountry()
        {
            List<CountryMaster> list = _patientRepo.GetAllCountry();
            ViewBag.Country = list;
        }
        [HttpGet]
        public List<GenderMaster> GetAllGender()
        {
            List<GenderMaster> lstGender = new List<GenderMaster>();
            lstGender = _patientRepo.GetAllGender();
            //ViewBag.Gender = lstGender;
            return lstGender;
        }
        private void GetCity()
        {
            List<CityMaster> lstCity = _patientRepo.GetCityList();
            ViewBag.City = lstCity;
        }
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
        private void GetGenderValue()
        {
            List<string> GenderLst = new List<string>();
            GenderLst.Add("Male");
            GenderLst.Add("Female");
            GenderLst.Add("Others");
            ViewBag.Gender = GenderLst;
        }
        private void GetAllState()
        {
            List<StateMaster> list = _patientRepo.GetAllState();
            ViewBag.State = list;
        }
        private void GetDoctorByHospitalID()
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorMaster> list = new List<DoctorMaster>();
            list = _patientRepo.GetDoctorByHospitalID(HospitalId);
            ViewBag.Doctor = list;
        }
        private void GetDepartmentByHospitalID()
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DepartmentMaster> list = new List<DepartmentMaster>();
            list = _patientRepo.GetDepartmentByHospitalID();
            ViewBag.Department = list;
        }
        [HttpGet]
        public JsonResult GetAllEmrPatinetbyDateSearch(string fromdate, string todate, string Searchterm)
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
        public JsonResult GetAllEmrPatinetbySearch(string SearchTerm, string Fromdate, string Todate)//, DateTime FromDate,DateTime ToDate)//add new From and to date
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            Fromdate = getDataformat(Fromdate, DateTime.Now).ToString("yyyy-MM-dd 00:00:00");
            Todate = getDataformat(Todate, DateTime.Now).ToString("yyyy-MM-dd 23:59:59");
            List<MyPatient> lstPatient = null;
            if (!string.IsNullOrWhiteSpace(SearchTerm))
                lstPatient = _patientRepo.GetAllEmrPatinetBySearch(HospitalID, SearchTerm, Fromdate, Todate);//, FromDate, ToDate);//add new one FromDate and Todate
            //else
            //    lstPatient = _patientRepo.GetAllEmrPatinetByHospoital(HospitalID);//, FromDate, ToDate);
            return Json(lstPatient);
        }


        //add from date new sp 
        public JsonResult GetAllEmrPatinetByFromDateSearch(long HospitalID, DateTime FromDate, DateTime ToDate)//, DateTime FromDate,DateTime ToDate)//add new From and to date
        {
             HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<MyPatient> lstPatient = null;
            if (!string.IsNullOrWhiteSpace(""))
                lstPatient = _patientRepo.GetAllEmrPatinetByFromDateSearch(HospitalID, FromDate, ToDate);//add new one FromDate and Todate
            else
                lstPatient = _patientRepo.GetAllEmrPatinetByFromDateSearch(HospitalID, FromDate, ToDate);
            return Json(lstPatient);
        }


        //selva new date sp

        public JsonResult GetMedicalExaminationPatient(long HospitalID, DateTime FromDate, DateTime ToDate, string SearchTerm)//, DateTime FromDate,DateTime ToDate)//add new From and to date
        {
            HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<MyPatient> lstPatient = null;
            if (!string.IsNullOrWhiteSpace(""))
                lstPatient = _patientRepo.GetMedicalExaminationPatient(HospitalID, FromDate, ToDate, SearchTerm);//add new one FromDate and Todate
            else
                lstPatient = _patientRepo.GetMedicalExaminationPatient(HospitalID, FromDate, ToDate, SearchTerm);
            return Json(lstPatient);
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

    }
}
