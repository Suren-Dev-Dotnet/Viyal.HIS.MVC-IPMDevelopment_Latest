using BizLayer.Interface;
using BizLayer.Utilities;
//using Grpc.Core;
using Microsoft.AspNetCore.Mvc;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using System.Globalization;
using System.Text;

namespace Emr_web.Areas.Pharmacy.Api
{
    [Route("api/ProfitMarginReport")]
    [ApiController]
    public class ProfitMarginController : Controller
    {

        private readonly IDBConnection _dBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IProfitMarginRepo _IProfitMarginRepo;
        private readonly IPurchaseOrderRepo _IPurchaseOrderRepo;

        public ProfitMarginController(IDBConnection dBConnection, IErrorlog errorlog, IProfitMarginRepo ProfitMarginRepo, IPurchaseOrderRepo purchaseOrderRepo)
        {

            _dBConnection = dBConnection;
            _errorlog = errorlog;
            _IProfitMarginRepo = ProfitMarginRepo;
            _IPurchaseOrderRepo = purchaseOrderRepo; 
        }
        [HttpPost("GetProfitMarginDetails")]
        public JsonResult GetProfitMarginDetails([FromBody] ProfitMarginModel ProfitMarginModel)
        {
            List<ProfitMargin> lstResult = new List<ProfitMargin>();
            List<ProfitMargin> lstResultTotal = new List<ProfitMargin>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                DateTime FromDatePM = DateTime.ParseExact(ProfitMarginModel.FromDate, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                DateTime ToDatePM = DateTime.ParseExact(ProfitMarginModel.ToDate, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                ProfitMarginModel.FromDate = FromDatePM.ToString("yyyy-MM-dd 00:00:00");
                ProfitMarginModel.ToDate = ToDatePM.ToString("yyyy-MM-dd 23:59:59");

                lstResult = _IProfitMarginRepo.GetProfitMarginDetails(ProfitMarginModel, Hospitalid);
                lstResultTotal = _IProfitMarginRepo.GetProfitMarginDetailsTotalLine(ProfitMarginModel, Hospitalid, "Default");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { lstProfitMargin = lstResult, ProfitMarginTotal = lstResultTotal });
        }

        [HttpPost("GetProfitMarginDetailsBySearch")]
        public JsonResult GetProfitMarginDetailsBySearch([FromBody] ProfitMarginModel ProfitMarginModel)
        {
            List<ProfitMargin> lstResult = new List<ProfitMargin>();
            List<ProfitMargin> lstResultTotal = new List<ProfitMargin>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                DateTime FromDatePM = DateTime.ParseExact(ProfitMarginModel.FromDate, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                DateTime ToDatePM = DateTime.ParseExact(ProfitMarginModel.ToDate, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                ProfitMarginModel.FromDate = FromDatePM.ToString("yyyy-MM-dd 00:00:00");
                ProfitMarginModel.ToDate = ToDatePM.ToString("yyyy-MM-dd 23:59:59");

                lstResult = _IProfitMarginRepo.GetProfitMarginDetailsBySearch(ProfitMarginModel, Hospitalid, ClinicID);
                lstResultTotal = _IProfitMarginRepo.GetProfitMarginDetailsTotalLine(ProfitMarginModel, Hospitalid, "Search");
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { lstProfitMargin = lstResult, ProfitMarginTotal = lstResultTotal });
        }

        [HttpGet("GetWarehouseNameProfitMargin")]
        public List<ProfitMargin> GetWarehouseNameProfitMargin(int ClientID)
        {
            List<ProfitMargin> lstResult = new List<ProfitMargin>();
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                
                lstResult = _IProfitMarginRepo.GetWarehouseNameProfitMargin(HospitalId, ClientID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }


        [HttpPost("GetProfitMarginPrint")]
        public JsonResult GetProfitMarginPrint([FromBody] ProfitMarginModel ProfitMarginModel)
        {
            List<ProfitMargin> lstResult = new List<ProfitMargin>();
            List<ClientDeatilsInfo> lstClient = new List<ClientDeatilsInfo>();
            List<ProfitMargin> lstResultTotal = new List<ProfitMargin>();

            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                DateTime FromDatePM = DateTime.ParseExact(ProfitMarginModel.FromDate, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                DateTime ToDatePM = DateTime.ParseExact(ProfitMarginModel.ToDate, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                ProfitMarginModel.FromDate = FromDatePM.ToString("yyyy-MM-dd 00:00:00");
                ProfitMarginModel.ToDate = ToDatePM.ToString("yyyy-MM-dd 23:59:59");

                lstResult = _IProfitMarginRepo.GetWarehouseNameProfitMargin(Hospitalid, ProfitMarginModel.ClientID);
                lstResultTotal = _IProfitMarginRepo.GetProfitMarginDetailsTotalLine(ProfitMarginModel, Hospitalid, "Search");
                if (lstResult.Count > 0)
                {
                    long WarehouseId = Convert.ToInt64(lstResult[0].WarehouseID);
                    lstClient = _IPurchaseOrderRepo.GetClientDetailsByWarehouseId(WarehouseId, Hospitalid);
                }

                lstResult = _IProfitMarginRepo.GetProfitMarginDetailsBySearch(ProfitMarginModel, Hospitalid, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { lstProfitMargin = lstResult, ProfitMarginTotal = lstResultTotal, Client = lstClient });

        }

    }

}
