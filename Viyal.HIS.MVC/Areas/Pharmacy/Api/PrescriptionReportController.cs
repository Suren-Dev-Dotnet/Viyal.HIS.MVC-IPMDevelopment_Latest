using BizLayer.Interface;
using Microsoft.AspNetCore.Mvc;
using PharmacyBizLayer.Interface;
using PharmacyBizLayer.Domain;
using System.Collections.Generic;
using System;
using Microsoft.AspNetCore.Http;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace Emr_web.Areas.Pharmacy.Api
{
    [Route("api/PrescriptionReportApi")]
    [ApiController]
    public class PrescriptionReportController : Controller
    {
        private readonly IErrorlog _errorlog;
        private readonly IPrescriptionReportRepo _prescriptionReportRepo;
        private readonly IClientMasterRepo _clientMasterRepo;
        private readonly IPurchaseOrderRepo _purchaseOrderRepo;

        public PrescriptionReportController(IErrorlog errorlog, IPrescriptionReportRepo PrescriptionReportRepo, IClientMasterRepo clientMasterRepo, IPurchaseOrderRepo purchaseOrderRepo)
        {
            _errorlog = errorlog;
            _prescriptionReportRepo = PrescriptionReportRepo;
            _clientMasterRepo = clientMasterRepo;
            _purchaseOrderRepo = purchaseOrderRepo;
        }

        [HttpGet("GetPrescriptionReportDetails")]
        public JsonResult GetPrescriptionReportDetails (String WarehouseName)
        {
            List<PrescriptionReportInfo> lstreport = new List<PrescriptionReportInfo>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstreport = _prescriptionReportRepo.GetPrescriptionReportDetails(WarehouseName,Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetPrescriptionReportDetails" + ex.ToString());
            }
            return Json(lstreport);
        }

        [HttpGet("GetPrescriptionReportDetailsBySearch")]
        public JsonResult GetPrescriptionReportDetailsBySearch(String FromDate, String ToDate, String WarehouseName, String PatientType)
        {
            List<PrescriptionReportInfo> lstreport = new List<PrescriptionReportInfo>();
            string FromDateTime = "";
            string ToDateTime = "";
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                DateTime frmdattm = DateTime.ParseExact(FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todatm = DateTime.ParseExact(ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                FromDateTime = frmdattm.ToString("yyyy-MM-dd 00:00:00");
                ToDateTime = todatm.ToString("yyyy-MM-dd 23:59:59");
                lstreport = _prescriptionReportRepo.GetPrescriptionReportDetailsBySearch(FromDateTime, ToDateTime, WarehouseName, PatientType, Hospitalid,ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("GetPrescriptionReportDetailsBySearch" + ex.ToString());
            }
            return Json(lstreport);
        }

        [HttpGet("GetPrescriptionReportPrint")]
        public JsonResult GetPrescriptionReportPrint(string FromDate, string ToDate, string WarehouseName, string PatientType)
        {
            List<PrescriptionReportInfo> lstresult = new List<PrescriptionReportInfo>();
            List<ClientDeatilsInfo> lstClient = new List<ClientDeatilsInfo>();
            List<StoreNameInfo> lstWarehouse = new List<StoreNameInfo>();
            long WarehouseId = 0;
            string FromDateTime = "";
            string ToDateTime = "";
            string StoreName = "";
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));

                lstWarehouse = _clientMasterRepo.GetWarehouseDetailsByName(WarehouseName, HospitalId);
                if (lstWarehouse.Count > 0)
                {
                    WarehouseId = lstWarehouse[0].HIS_PH_STOREMASTER;
                    StoreName = lstWarehouse[0].HIS_PH_STORENAME;
                    lstClient = _purchaseOrderRepo.GetWarehouseDeatilsByStoreName(StoreName, HospitalId);
                }
                DateTime frmdattm = DateTime.ParseExact(FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todatm = DateTime.ParseExact(ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                FromDateTime = frmdattm.ToString("yyyy-MM-dd 00:00:00");
                ToDateTime = todatm.ToString("yyyy-MM-dd 23:59:59");
                lstresult = _prescriptionReportRepo.GetPrescriptionReportDetailsBySearch(FromDateTime, ToDateTime, WarehouseName, PatientType, HospitalId, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { PrpReportData = lstresult, Client = lstClient });
        }
    }
}
