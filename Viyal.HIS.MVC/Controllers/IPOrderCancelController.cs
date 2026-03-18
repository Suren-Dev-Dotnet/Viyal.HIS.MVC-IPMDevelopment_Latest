using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BizLayer.Utilities;
using BizLayer.Interface;
using BizLayer.Domain;
using System.Text.RegularExpressions;
using System.Data;
using Emr_web.Common;
using BizLayer.Repo;

namespace Emr_web.Controllers
{
    public class IPOrderCancelController : Controller
    {
        private readonly IErrorlog _errorlog;
        private readonly IIPOrderCancelRepo _iPOrderCancelRepo;
        private readonly IOrderRepo _orderRepo;

        public IPOrderCancelController(IErrorlog errorlog, IIPOrderCancelRepo iPOrderCancelRepo, IOrderRepo orderRepo)
        {
            _iPOrderCancelRepo = iPOrderCancelRepo;
            _errorlog = errorlog;
            _orderRepo = orderRepo;
        }
        public IActionResult IPOrderCancel()
        {
            return View();
        }
        public IActionResult IPPatientOrderCancel()
        {
            return View();
        }
        public List<IPOrderCancel> GetIPPatientDetails(string Fromdate, string Todate)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPOrderCancel> lstResult = new List<IPOrderCancel>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                if (Fromdate != null && Todate != null)
                {
                    string[] FromDatesplit = Fromdate.Split("/");
                    string[] ToDatesplit = Todate.Split("/");
                    Fromdate = FromDatesplit[2] + "-" + FromDatesplit[1] + "-" + FromDatesplit[0] + " " + "00:00:00";
                    Todate = ToDatesplit[2] + "-" + ToDatesplit[1] + "-" + ToDatesplit[0] + " " + "23:59:59";
                }
                lstResult = _iPOrderCancelRepo.GetIPPatientDetailsByHospitalId(HospitalID, ClinicID, Fromdate, Todate);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }

        public List<IPOrderCancel> GetIPPatientDetailsBySearch(string Search, string Fromdate, string Todate)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPOrderCancel> lstResult = new List<IPOrderCancel>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                if (Fromdate != null && Todate != null)
                {
                    string[] FromDatesplit = Fromdate.Split("/");
                    string[] ToDatesplit = Todate.Split("/");
                    Fromdate = FromDatesplit[2] + "-" + FromDatesplit[1] + "-" + FromDatesplit[0] + " " + "00:00:00";
                    Todate = ToDatesplit[2] + "-" + ToDatesplit[1] + "-" + ToDatesplit[0] + " " + "23:59:59";
                }
                if (Search == null)
                    Search = "";
                lstResult = _iPOrderCancelRepo.GetIPPatientDetailsBySearch(HospitalID, Search,ClinicID, Fromdate, Todate);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }
        public List<IPOrderCancel> GetIPOrderDetails(long OrderId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<IPOrderCancel> lstResult = new List<IPOrderCancel>();
            try
            {
                lstResult = _iPOrderCancelRepo.GetIPOrderDetails(HospitalID , OrderId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;

        }

        public int IPOrdersCancel([FromBody] List<IPOrderCancel> iPOrderCancel)
        {
             int  retValue = 0;
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                //iPOrderCancel.HospitalId = HospitalID;
                for(int i = 0; i < iPOrderCancel.Count(); i++)
                {
                    retValue = _iPOrderCancelRepo.IPOrderCancel(iPOrderCancel[i]);
                    _iPOrderCancelRepo.UpdateIPCancelledTestsInNumericResult(iPOrderCancel[i], HospitalID);
                    _iPOrderCancelRepo.UpdateLandingScreenForIPCancelledTests(iPOrderCancel[i], HospitalID);
                }
                
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;

        }

    }
}
