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

namespace Emr_web.Controllers
{
    public class CorporateMasterController : Controller
    {
        private IPatientRepo _patientRepo;
        private IErrorlog _errorlog;

        public CorporateMasterController(IPatientRepo patientRepo, IErrorlog errorlog)
        {
            _patientRepo = patientRepo;
            _errorlog = errorlog;
        }
        public IActionResult CorporateMaster()
        {
            GetCity();
            GetAllState();
            GetAllCountry();
            return View();
        }
        [HttpGet]
        private void GetCity()
        {
            List<CityMaster> lstCity = _patientRepo.GetCityList();
            ViewBag.City = lstCity;
        }
        private void GetAllState()
        {
            List<StateMaster> list = _patientRepo.GetAllState();
            ViewBag.State = list;
        }
        private void GetAllCountry()
        {
            List<CountryMaster> list = _patientRepo.GetAllCountry();
            ViewBag.Country = list;
        }
    }
}
