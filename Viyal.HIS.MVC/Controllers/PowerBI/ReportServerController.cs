using BizLayer.Domain;
using BizLayer.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
namespace Viyal.HIS.MVC.Controllers.PowerBI;

public class ReportServerController : Controller
{
    private readonly IPowerBiRepo _powerBiRepo;
    public ReportServerController(IPowerBiRepo PowerBiRepo)
    {
        _powerBiRepo = PowerBiRepo;
    }
    public JsonResult OPRadiologyPrint(string ReportName)
    {
        long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
        List<PowerBiReportServerDetails> lstResult = new List<PowerBiReportServerDetails>();
        lstResult = _powerBiRepo.GetPowerBiReportServerDetails(ReportName);
        return Json(lstResult);
    }
    public JsonResult IPRadiologyPrint(string ReportName)
    {
        long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
        List<PowerBiReportServerDetails> lstResult = new List<PowerBiReportServerDetails>();
        lstResult = _powerBiRepo.GetPowerBiReportServerDetails(ReportName);
        return Json(lstResult);
    }
}

