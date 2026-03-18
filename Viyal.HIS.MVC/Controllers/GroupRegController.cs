using BizLayer.Domain;
using BizLayer.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Emr_web.Controllers
{
    public class GroupRegController : Controller
    {
        private IPatientRepo _patientRepo;

        public GroupRegController(IPatientRepo patientRepo)
        {
            _patientRepo = patientRepo;
        }
        public IActionResult GroupRegistration()
        {
            GetDoctorByHospitalID();
            return View();
        }

        private void GetDoctorByHospitalID()
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DoctorMaster> list = new List<DoctorMaster>();
            list = _patientRepo.GetDoctorByHospitalID(HospitalId);
            ViewBag.Doctor = list;
        }
    }
}
