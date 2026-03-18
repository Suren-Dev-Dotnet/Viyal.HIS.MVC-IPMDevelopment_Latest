using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Repo;
using BizLayer.Utilities;
using Emr_web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Org.BouncyCastle.Asn1.IsisMtt.X509;
using System;
using System.Configuration;
using System.Security.Cryptography;
using Viyal.HIS.Model.PowerModel;

namespace Viyal.HIS.MVC.Controllers.PowerBI;

public class PrintController : Controller
{
    private readonly IPowerBiRepo _powerBiRepo;
    private readonly IConfiguration _configuration;
    private readonly IFinalBillRepo _finalBillRepo;   
    public PrintController(IPowerBiRepo PowerBiRepo, IConfiguration configuration, IFinalBillRepo FinalBillRepo)
    {
        _powerBiRepo = PowerBiRepo;
        _configuration = configuration;
        _finalBillRepo = FinalBillRepo;
        
    }


    public IActionResult RadiologyWorkflow(int? ClinicId, int? AdmissionId, int? HospitalId,  int? TestId, int? OrderId,string? PatientID)
    {
        string WorkspaceID = _configuration.GetValue<string>("PowerBI:WorkspaceId");
        var list = new List<PowerParameters>
        {
            new() { Name = "ClinicID", Value = ClinicId },
            new() { Name = "AdmissionID", Value = AdmissionId },
            new() { Name = "HospitalID", Value = HospitalId },
            new() { Name = "TestID", Value = TestId },
            new() { Name = "OrderID", Value = OrderId },
            new() { Name = "PatientID", Value =PatientID}

        };
        List<PowerBiConfigDetails> PBiConfigDtls = new List<PowerBiConfigDetails>();
        string ReportName = "Radiology OP";
        PBiConfigDtls = _powerBiRepo.GetReportId(WorkspaceID, ReportName);
        var ReportID = PBiConfigDtls[0].ReportID;
        // ViewBag.Title = ReportName;
        ViewBag.Title = "Radiology Print";
        ViewBag.MyData = ReportID;
        return View("../PowerBi/Demo", list);
    }

    public IActionResult RadiologyWorkflowIP(int? ClinicId, int? AdmissionId, int? HospitalId, int? TestId, int? OrderId)
    {
        string WorkspaceID = _configuration.GetValue<string>("PowerBI:WorkspaceId");
        var list = new List<PowerParameters>
        {
            new() { Name = "ClinicID", Value = ClinicId },
            new() { Name = "AdmissionID", Value = AdmissionId },
            new() { Name = "HospitalID", Value = HospitalId },
            new() { Name = "TestID", Value = TestId },
            new() { Name = "OrderID", Value = OrderId }
        };
        List<PowerBiConfigDetails> PBiConfigDtls = new List<PowerBiConfigDetails>();
        string ReportName = "Radiology IP";
        PBiConfigDtls = _powerBiRepo.GetReportId(WorkspaceID, ReportName);
        var ReportID = PBiConfigDtls[0].ReportID;
        ViewBag.Title = "Radiology Print";
        ViewBag.MyData = ReportID;
        return View("../PowerBi/Demo", list);
    }
    public IActionResult FinalBillSelf(int AID, int HID, int? CID, long? TID,string Username)
    {
        string WorkspaceID = _configuration.GetValue<string>("PowerBI:WorkspaceId");
        var list = new List<PowerParameters>
        {
            new() { Name = "AID", Value = AID },
            new() { Name = "HID", Value = HID },
            new() { Name = "CID", Value = CID },
            new() { Name = "TID", Value = TID },
            new() { Name = "Username", Value = Username }

        };
        List<PowerBiConfigDetails> PBiConfigDtls = new List<PowerBiConfigDetails>();
        string ReportName = "IP Self Patient";
        PBiConfigDtls = _powerBiRepo.GetReportId(WorkspaceID, ReportName);
        var ReportID = PBiConfigDtls[0].ReportID;
        ViewBag.Title = "Finalbill Print";
        ViewBag.MyData = ReportID;
        bool IsInsurance = false;
        var Result = _finalBillRepo.UpdateDischrageStatusByAdmitID(AID, HID, IsInsurance);
        return View("../PowerBi/Demo", list);
    }
    public IActionResult FinalBillComp(int AID, int HID, int? CID, long? TID, string Username)
    {
        string WorkspaceID = _configuration.GetValue<string>("PowerBI:WorkspaceId");
        var list = new List<PowerParameters>
        {
            new() { Name = "AID", Value = AID },
            new() { Name = "HID", Value = HID },
            new() { Name = "CID", Value = CID },
            new() { Name = "TID", Value = TID },
            new() { Name = "Username", Value = Username }

        };
        List<PowerBiConfigDetails> PBiConfigDtls = new List<PowerBiConfigDetails>();
        string ReportName = "IP Company Patient";
        PBiConfigDtls = _powerBiRepo.GetReportId(WorkspaceID, ReportName);
        var ReportID = PBiConfigDtls[0].ReportID;
        ViewBag.Title = "Finalbill Print";
        ViewBag.MyData = ReportID;
        bool IsInsurance = false;
        var Result = _finalBillRepo.UpdateDischrageStatusByAdmitID(AID, HID, IsInsurance);
        return View("../PowerBi/Demo", list);
    }
    public IActionResult FinalBillCompReprint(int AID, int HID, int? CID, long? TID, string Username)
    {
        string WorkspaceID = _configuration.GetValue<string>("PowerBI:WorkspaceId");
        var list = new List<PowerParameters>
        {
            new() { Name = "AID", Value = AID },
            new() { Name = "HID", Value = HID },
            new() { Name = "CID", Value = CID },
            new() { Name = "TID", Value = TID },
            new() { Name = "Username", Value = Username }

        };
        List<PowerBiConfigDetails> PBiConfigDtls = new List<PowerBiConfigDetails>();
        string ReportName = "IP Company Patient";
        PBiConfigDtls = _powerBiRepo.GetReportId(WorkspaceID, ReportName);
        var ReportID = PBiConfigDtls[0].ReportID;
        ViewBag.Title = "Finalbill Print";
        ViewBag.MyData = ReportID;
        bool IsInsurance = false;
        var Result = _finalBillRepo.UpdateDischrageStatusByAdmitID(AID, HID, IsInsurance);
        return View("../PowerBi/Demo", list);
    }

    public IActionResult FinalBillSelfReprint(int AID, int HID, int? CID, int? TID, string? Username)
    {
        string WorkspaceID = _configuration.GetValue<string>("PowerBI:WorkspaceId");
        var list = new List<PowerParameters>
        {
            new() { Name = "AID", Value = AID },
            new() { Name = "HID", Value = HID },
            new() { Name = "CID", Value = CID },
            new() { Name = "TID", Value = TID },
            new() { Name = "Username", Value = Username }
        };
        List<PowerBiConfigDetails> PBiConfigDtls = new List<PowerBiConfigDetails>();
        string ReportName = "IP Self Patient";
        PBiConfigDtls = _powerBiRepo.GetReportId(WorkspaceID, ReportName);
        var ReportID = PBiConfigDtls[0].ReportID;
        ViewBag.Title = "Finalbill Re-Print";
        ViewBag.MyData = ReportID;
        bool IsInsurance = false;
        var Result = _finalBillRepo.UpdateDischrageStatusByAdmitID(AID, HID, IsInsurance);
        return View("../PowerBi/Demo", list);
    }
    public IActionResult IpAdmissionSelf(int? HospitalId, int? AdmissionId, int? ClinicID, String? PatientID)
    {
        string WorkspaceID = _configuration.GetValue<string>("PowerBI:WorkspaceId");
        var list = new List<PowerParameters>
    {
        new() { Name = "HospitalId", Value = HospitalId },
        new() { Name = "AdmissionId", Value = AdmissionId },
        new() { Name = "ClinicID", Value = ClinicID },
        new() { Name = "PatientID",Value= PatientID }
    };
        List<PowerBiConfigDetails> PBiConfigDtls = new List<PowerBiConfigDetails>();
        string ReportName = "IP - Self patient admission print";
        PBiConfigDtls = _powerBiRepo.GetReportId(WorkspaceID, ReportName);
        var ReportID = PBiConfigDtls[0].ReportID;
        ViewBag.Title = "IP Admission Print";
        ViewBag.MyData = ReportID;
        return View("../PowerBi/Demo", list);
    }

    public IActionResult IpAdmissionCompany(int? HospitalId, int? AdmissionId, int? ClinicID, String? PatientID)
    {
        string WorkspaceID = _configuration.GetValue<string>("PowerBI:WorkspaceId");
        var list = new List<PowerParameters>
    {
        new() { Name = "HospitalId", Value = HospitalId },
        new() { Name = "AdmissionId", Value = AdmissionId },
        new() { Name = "ClinicID", Value = ClinicID },
        new() { Name = "PatientID",Value= PatientID }
    };
        List<PowerBiConfigDetails> PBiConfigDtls = new List<PowerBiConfigDetails>();
        string ReportName = "IP - Company patient admission print";
        PBiConfigDtls = _powerBiRepo.GetReportId(WorkspaceID, ReportName);
        var ReportID = PBiConfigDtls[0].ReportID;
        ViewBag.Title = "IP Admission Print";
        ViewBag.MyData = ReportID;
        return View("../PowerBi/Demo", list);
    }

    public IActionResult IpAdmissionInsurance(int? HospitalId, int? AdmissionId, int? ClinicID, String? PatientID)
    {
        string WorkspaceID = _configuration.GetValue<string>("PowerBI:WorkspaceId");
        var list = new List<PowerParameters>
    {
        new() { Name = "HospitalId", Value = HospitalId },
        new() { Name = "AdmissionId", Value = AdmissionId },
        new() { Name = "ClinicID", Value = ClinicID },
        new() { Name = "PatientID",Value= PatientID }
    };
        List<PowerBiConfigDetails> PBiConfigDtls = new List<PowerBiConfigDetails>();
        string ReportName = "IP - Insurance patient admission print";
        PBiConfigDtls = _powerBiRepo.GetReportId(WorkspaceID, ReportName);
        var ReportID = PBiConfigDtls[0].ReportID;
        ViewBag.Title = "IP Admission Print";
        ViewBag.MyData = ReportID;
        return View("../PowerBi/Demo", list);
    }
    public IActionResult IPAdvance(int AdvanceId, int HospitalId, int? ClinicID)
    {
        string WorkspaceID = _configuration.GetValue<string>("PowerBI:WorkspaceId");
        var list = new List<PowerParameters>
        {
            new() { Name = "AdvanceId", Value = AdvanceId },
            new() { Name = "HospitalId", Value = HospitalId },
            new() { Name = "ClinicID", Value = ClinicID }
        };
        List<PowerBiConfigDetails> PBiConfigDtls = new List<PowerBiConfigDetails>();
        string ReportName = "IP - Advance";
        PBiConfigDtls = _powerBiRepo.GetReportId(WorkspaceID, ReportName);
        var ReportID = PBiConfigDtls[0].ReportID;
        ViewBag.Title = "IP - Advance Print";
        ViewBag.MyData = ReportID;
        return View("../PowerBi/Demo", list);
    }

}