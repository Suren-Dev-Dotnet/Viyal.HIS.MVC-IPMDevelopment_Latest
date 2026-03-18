using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using PharmacyBizLayer.Repo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Emr_web.Areas.Pharmacy.Api
{
    [Route("api/ExpiryReport")]
    [ApiController]
    public class ExpiryReportController : Controller
    {
        private readonly IErrorlog _errorlog;
        private readonly IExpiryReportRepo _IExpiryReportRepo;
        public ExpiryReportController(IErrorlog errorlog, IExpiryReportRepo expiryReportRepo)
        {
            _errorlog = errorlog;
            _IExpiryReportRepo = expiryReportRepo;
        }
        [HttpGet("GetExpiryDateDetailsBySearch")]
        public List<CurrentStockInfo> GetExpiryDateDetailsBySearch(int Search, string Warehouse, int ClientID)
        {
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstResult = _IExpiryReportRepo.GetExpiryDateDetailsBySearch(Search, HospitalID, Warehouse, ClientID,ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        //vedha
        [HttpGet("GetClientDetailsByWarehosueIDExpiryReport")]
        public List<ClientMaster> GetClientDetailsByWarehosueIDExpiryReport(int WarehouseID)
        {
            List<ClientMaster> lstResult = new List<ClientMaster>();

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                lstResult = _IExpiryReportRepo.GetClientDetailsByWarehosueIDExpiryReport(HospitalID, WarehouseID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetWarehouseNameByCilentID")]
        public List<CurrentStockInfo>GetWarehouseNameByCilentID (int ClientID)
        {
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

                lstResult = _IExpiryReportRepo.GetWarehouseNameByCilentID(HospitalID, ClientID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetExpiredDateDetailsBySearch")]
        public List<CurrentStockInfo> GetExpiredDateDetailsBySearch(int Search, string Warehouse, int ClientID)
        {
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstResult = _IExpiryReportRepo.GetExpiredDateDetailsBySearch(Search, HospitalID, Warehouse, ClientID,ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
    }
}
