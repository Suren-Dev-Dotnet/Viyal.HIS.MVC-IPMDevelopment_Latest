using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BizLayer.Domain;
using BizLayer.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Emr_web.Controllers
{
    public class GroupMasterController : Controller
    {
        private IPatientRepo _patientRepo;
        private IErrorlog _errorlog;
        public GroupMasterController(IPatientRepo patientRepo, IErrorlog errorlog)
        {
            _patientRepo = patientRepo;
            _errorlog = errorlog;
        }

        public IActionResult GroupMaster()
        {
            GetCity();
            GetAllState();
            GetAllCountry();
            return View();
        }
        public IActionResult GroupTestMapping()
        {
            return View();
        }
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
