using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Repo;
using BizLayer.Utilities;
using Emr_web.Common;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Syncfusion.DocIO.DLS;
using System.Data;
using static Dapper.SqlMapper;

namespace Emr_web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class IPDischargeApiController : Controller
    {
        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private IIPDischargeRepo _iPDischargeRepo;
        private IWorkflowRepo _workflowRepo;
        private readonly IIPAdmissionRepo _iPAdmissionRepo;
        private IPatientRepo _patientRepo;
        private IHospitalRepo _hospitalRepo;
        private object httpClient;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly IFinalBillRepo _finalBillRepo;

        public IPDischargeApiController(IDBConnection iDBConnection, IErrorlog errorlog, IIPDischargeRepo iPDischargeRepo,
            IWorkflowRepo workflowRepo, IIPAdmissionRepo iPAdmissionRepo, IPatientRepo patientRepo, IHospitalRepo hospitalMaster, IConfiguration configuration, IFinalBillRepo finalBillRepo)
        {
            _IDBConnection = iDBConnection;
            _iPDischargeRepo = iPDischargeRepo;
            _errorlog = errorlog;
            _workflowRepo = workflowRepo;
            _iPAdmissionRepo = iPAdmissionRepo;
            _patientRepo = patientRepo;
            _hospitalRepo = hospitalMaster;
            _configuration = configuration;
            _finalBillRepo = finalBillRepo;
        }
        [HttpGet("GetDischageAdmissionDeatils")]
        public JsonResult GetDischageAdmissionDeatils(string? searchText)
 
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<AdmissionInfo> lstResult = new List<AdmissionInfo>();
            List<AdmissionInfo> lstResults = new List<AdmissionInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                if (searchText == null)
                    searchText = "";
                lstResult = _iPDischargeRepo.GetDischagePatientDeatils(HospitalID, searchText, ClinicID);
                lstResults = lstResult.GroupBy(c => new { c.HIS_Pat_AdmissionID }).Select(c => c.First()).ToList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResults);
        }
        [HttpGet("GetDischageReprintPatientDeatils")]
        public JsonResult GetDischageReprintPatientDeatils(string? Search, long ClinicID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

            int UserID = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));// add userseqid ticket no 225
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            ClinicID = logins[0].ClinicID;// add userseqid ticket no 225  

            List<AdmissionInfo> lstResult = new List<AdmissionInfo>();
            List<AdmissionInfo> lstResults = new List<AdmissionInfo>();
            try
            {
                if (Search != null)
                {
                    lstResult = _iPDischargeRepo.GetDischageReprintPatientDeatilsBySearch(Search, HospitalID, ClinicID);
                    lstResults = lstResult.GroupBy(c => new { c.HIS_Pat_AdmissionID }).Select(c => c.First()).ToList();
                }
                else
                {
                    lstResult = _iPDischargeRepo.GetDischageReprintPatientDeatils(HospitalID, ClinicID);
                    lstResults = lstResult.GroupBy(c => new { c.HIS_Pat_AdmissionID }).Select(c => c.First()).ToList();
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResults);
        }



        

        [HttpGet("GetDischageDetailsByAdmitID")]
        public JsonResult GetDischageDetailsByAdmitID(int AdmitID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<AdmissionInfo> lstResult = new List<AdmissionInfo>();
            try
            {
                lstResult = _iPDischargeRepo.GetDischagePatientDetailsByAdmitID(AdmitID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        //[HttpGet("GetOTBillingPatientDetailsByAdmitID")]
        //public async Task<JsonResult> GetOTBillingPatientDetailsByAdmitID([FromQuery] string PatientID)
        //{
        //    OTBillingPatientDetails? lstResult = null;

        //    OTBillingPatientDetails? lstResults = null;


        //    try
        //    {
        //        _errorlog.WriteErrorLog("Received PatientID: " + PatientID);

        //        if (string.IsNullOrWhiteSpace(PatientID))
        //        {
        //            return Json(new { success = false, message = "PatientID is required", data = (object?)null });
        //        }
        //        string baseUrl = _configuration.GetValue<string>("OTSbilling:OTSbillingport");
        //        //string requestUrl = $"{baseUrl}/api/OtBilling/Billing/by-uhid?uhid={PatientID}";


        //        string endpoint = OtherAppApi.OTBilingIPdischarge + PatientID;

        //        string requestUrl = $"{baseUrl}{endpoint}";


        //        using (var httpClient = new HttpClient())
        //        {
        //            var response = await httpClient.GetAsync(requestUrl);

        //            if (response.IsSuccessStatusCode)
        //            {
        //                var content = await response.Content.ReadAsStringAsync();
        //                var json = JObject.Parse(content);
        //                var resultJson = json["result"]?.ToString();

        //                if (!string.IsNullOrEmpty(resultJson))
        //                {
        //                    lstResult = JsonConvert.DeserializeObject<OTBillingPatientDetails>(resultJson);
        //                }
        //            }
        //            else
        //            {
        //                _errorlog.WriteErrorLog($"Microservice returned status code: {response.StatusCode}");
        //                return Json(new { success = false, message = "Microservice call failed", data = (object?)null });
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog("Exception in GetOTBillingPatientDetailsByAdmitID: " + ex.ToString());
        //        return Json(new { success = false, message = "Internal server error", data = (object?)null });
        //    }

        //    return Json(new { success = true, data = lstResult });
        //}


        [HttpGet("GetOTBillingPatientDetailsByAdmitID")]
        public async Task<JsonResult> GetOTBillingPatientDetailsByAdmitID([FromQuery] string PatientID)
        {
            List<OTBillingPatientDetails>? billingDetailsList = null;

            try
            {
                _errorlog.WriteErrorLog("Received PatientID: " + PatientID);

                if (string.IsNullOrWhiteSpace(PatientID))
                {
                    return Json(new { success = false, message = "PatientID is required", data = (object?)null });
                }

                string baseUrl = _configuration.GetValue<string>("OTSbilling:OTSbillingport");
                string endpoint = OtherAppApi.OTBilingIPdischarge + PatientID;
                string requestUrl = $"{baseUrl}{endpoint}";

                using (var httpClient = new HttpClient())
                {
                    var response = await httpClient.GetAsync(requestUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var json = JObject.Parse(content);
                        var resultJson = json["result"]?.ToString();

                        if (!string.IsNullOrEmpty(resultJson))
                        {
                            billingDetailsList = JsonConvert.DeserializeObject<List<OTBillingPatientDetails>>(resultJson);
                        }
                    }
                    else
                    {
                        _errorlog.WriteErrorLog($"Microservice returned status code: {response.StatusCode}");
                        return Json(new { success = false, message = "Microservice call failed", data = (object?)null });
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog("Exception in GetOTBillingPatientDetailsByAdmitID: " + ex.ToString());
                return Json(new { success = false, message = "Internal server error", data = (object?)null });
            }

            return Json(new { success = true, data = billingDetailsList });
        }





        [HttpGet("GetDischargePickListByHospital")]
        public JsonResult GetDischargePickListByHospital()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<PickList> lstResult = new List<PickList>();
            try
            {
                lstResult = _iPDischargeRepo.GetDischargePickListByHospital(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetDischargePickListByID")]
        public JsonResult GetDischargePickListByID(int PickListID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<PickList> lstResult = new List<PickList>();
            try
            {
                lstResult = _iPDischargeRepo.GetDischargePickListByID(PickListID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpPost("CreateNewDischargeSummary")]
        public JsonResult CreateNewDischargeSummary([FromBody] DischargeSummaryInfo dischargeSummaryInfo)
        {
            string retValue = "";
            long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                long isDischargeExists = _iPDischargeRepo.IsDischargeSummaryExists(dischargeSummaryInfo.ADMISSIONID, Hospitalid);
                if (isDischargeExists > 0)
                {
                    dischargeSummaryInfo.CREATEDDATE = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    dischargeSummaryInfo.HospitalID = Hospitalid;
                    int Result = _iPDischargeRepo.CreateNewDischargeSummary(dischargeSummaryInfo);
                    if (Result > 0)
                        retValue = "Save Success";
                }
                else
                {
                    int Result = _iPDischargeRepo.UpdateDischargeSummary(dischargeSummaryInfo);
                    if (Result > 0)
                        retValue = "Save Success";
                }
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return Json(retValue);
        }
        [HttpGet("GetDischargeSummaryByHospital")]
        public JsonResult GetDischargeSummaryByHospital()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<AdmissionInfo> lstResult = new List<AdmissionInfo>();
            try
            {
                lstResult = _iPDischargeRepo.GetDischargeSummaryByHospital(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetTestDetailsByAdmitID")]
        public JsonResult GetTestDetailsByAdmitID(int AdmitID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DischargeTestDetails> lstResult = new List<DischargeTestDetails>();
            try
            {
                lstResult = _iPDischargeRepo.GetIPTestDetailsByAdmitID(AdmitID, HospitalID);
                if (lstResult.Count > 0)
                {
                    for (int count = 0; count < lstResult.Count; count++)
                    {
                        bool isProfile = lstResult[count].IsProfile;
                        int OrderID = lstResult[count].HIS_OP_Orderid;
                        int TestID = lstResult[count].TestId;
                        string TestResult = _iPDischargeRepo.GetTestResultByOrderAndTest(OrderID, TestID);
                        lstResult[count].TestResult = TestResult;
                        if (isProfile)
                        {
                            int Profileid = lstResult[count].ProfileID;
                            List<ResultEntryInfo> entryInfos = new List<ResultEntryInfo>();
                            entryInfos = _workflowRepo.GetTestByProfileID(Profileid, HospitalID);
                            if (entryInfos.Count > 0)
                            {
                                for (int i = 0; i < entryInfos.Count; i++)
                                {
                                    TestID = Convert.ToInt32(entryInfos[i].TestId);
                                    TestResult = _iPDischargeRepo.GetTestResultByOrderAndTest(OrderID, TestID);
                                    DischargeTestDetails dischargeTestDetails = new DischargeTestDetails();
                                    dischargeTestDetails.HIS_OP_Orderid = OrderID;
                                    dischargeTestDetails.OrderDate = lstResult[count].OrderDate;
                                    dischargeTestDetails.ServiceId = 1;
                                    dischargeTestDetails.TestId = Convert.ToInt32(entryInfos[i].TestId);
                                    dischargeTestDetails.TestName = entryInfos[i].TestName;
                                    dischargeTestDetails.TestResult = TestResult;
                                    lstResult.Add(dischargeTestDetails);
                                }
                                lstResult.RemoveAll(x => x.ProfileID == Profileid);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("UpdateClinicalDischargeStatus")]
        public JsonResult UpdateClinicalDischargeStatus(int AdmitID, bool isDischarge, int DischargeType, string? remarks)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            string CurrentDateTime = "";
            string CurrentTime = "";
            AdmissionInfo admissionInfo = null;//add new
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                CurrentTime = timezoneUtility.GettimeBytimezone(Timezoneid);
                if (!isDischarge)
                    CurrentDateTime = null;

                admissionInfo = _iPDischargeRepo.UpdateClinicalDischargeStatus(isDischarge, AdmitID, CurrentDateTime, DischargeType, HospitalID, remarks);//add new
                //DischargeTime = admissionInfo.His_Clinicaldischargedttm;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new
            {
                DischargeTime = admissionInfo.His_Clinicaldischargedttm,   //add new
                Remarks = admissionInfo.HIS_Remarks
            });
        }
        [HttpGet("GetDischargeSummatyByAdmitID")]
        public JsonResult GetDischargeSummatyByAdmitID(int AdmitID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DischargeSummaryInfo> lstResult = new List<DischargeSummaryInfo>();
            try
            {
                lstResult = _iPDischargeRepo.GetDischargeSummatyByAdmitID(AdmitID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("UpdatePhysicalDischargeStatus")]
        public JsonResult UpdatePhysicalDischargeStatus(AdmissionInfo admission)
        {
            long HospitalID = 0;
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            int Result = 0;
            string CurrentDateTime = "";
            string CurrentDate = "";
            string CurrentTime = "";
            string DischargeTime = "";
            int AdmitID = 0;
            bool isDischarge = false;
            try
            {
                AdmitID = admission.HIS_Pat_AdmissionID;
                isDischarge = admission.isDischarge;

                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                CurrentDate = timezoneUtility.GetDateBytimezone(Timezoneid);
                CurrentTime = timezoneUtility.GettimeBytimezone(Timezoneid);
                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                string BedStatus = "VACANT";
                string AdmitBedStatus = "ADMITTED";
                lstResult = _iPAdmissionRepo.GetBedStatusIdByBedStatus(BedStatus);
                int bedStatusId = lstResult[0].HIS_BEDSTATUSID;
                lstResult = _iPAdmissionRepo.GetBedStatusIdByBedStatus(AdmitBedStatus);
                int BedAdmitStatusId = lstResult[0].HIS_BEDSTATUSID;

                List<IPPatAdmissionMain> lstBed = _iPAdmissionRepo.GetBedListByBedStatusID(BedAdmitStatusId, AdmitID, HospitalID);
                if (lstBed.Count > 0)
                {
                    for (int b = 0; b < lstBed.Count; b++)
                    {
                        _iPDischargeRepo.UpdateBedOutTimeByBedID(lstBed[b].HIS_AdmitBedID, CurrentDate, CurrentTime, AdmitID, HospitalID);
                        _iPAdmissionRepo.UpdateBedStatusByBedId(bedStatusId, lstBed[b].HIS_AdmitBedID, HospitalID);
                    }
                }

                AdmissionInfo admissionInfo = _iPDischargeRepo.UpdatePhysicalDischargeStatus(isDischarge, AdmitID, CurrentDateTime, HospitalID);
                DischargeTime = admissionInfo.His_PhysicalDischargedttm;

                bool isUpdated = _patientRepo.UpdateCheckedOutStatus(AdmitID, HospitalID);

                if (admission.lstBabyInfo.Count > 0)
                {
                    for (int c = 0; c < admission.lstBabyInfo.Count; c++)
                    {
                        AdmitID = admission.lstBabyInfo[c].HIS_Pat_AdmissionID;
                        List<IPPatAdmissionMain> lstCBed = _iPAdmissionRepo.GetBedListByBedStatusID(BedAdmitStatusId, AdmitID, HospitalID);
                        if (lstCBed.Count > 0)
                        {
                            for (int b = 0; b < lstCBed.Count; b++)
                            {
                                _iPDischargeRepo.UpdateBedOutTimeByBedID(lstCBed[b].HIS_AdmitBedID, CurrentDate, CurrentTime, AdmitID, HospitalID);
                                _iPAdmissionRepo.UpdateBedStatusByBedId(bedStatusId, lstCBed[b].HIS_AdmitBedID, HospitalID);
                            }
                        }
                        List<IPAdmission> lstAdmitDetails = _iPAdmissionRepo.GetPrintAdmissionDetailsByAdmissionId(AdmitID, HospitalID);
                        if (lstAdmitDetails.Count > 0)
                        {
                            if (!lstAdmitDetails[0].His_Clinicaldischarge)
                            {
                                _iPDischargeRepo.UpdateClinicalDischargeStatus(isDischarge, AdmitID, CurrentDateTime, admissionInfo.DischargeTypeID, HospitalID, admissionInfo.HIS_Remarks); //add new
                            }
                        }
                        _iPDischargeRepo.UpdatePhysicalDischargeStatus(isDischarge, AdmitID, CurrentDateTime, HospitalID);
                        _patientRepo.UpdateCheckedOutStatus(AdmitID, HospitalID);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { DischargeTime = DischargeTime });
        }
        [HttpGet("GetDischargeType")]
        public JsonResult GetDischargeType()
        {
            List<IPDischargeTypeMaster> lstResult = new List<IPDischargeTypeMaster>();
            try
            {
                lstResult = _iPDischargeRepo.GetDischargeType();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetHospitalDetails")]
        public JsonResult GetHospitalDetails()
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _hospitalRepo.GetHospitalDetails(HospitalID);    
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("GetClinicList")]
        public JsonResult GetClinicList()
        {
            List<HospitalMaster> lstResult = new List<HospitalMaster>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicID = logins[0].ClinicID;
                lstResult = _hospitalRepo.GetClinicList(HospitalID, ClinicID);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }


        [HttpGet("CheckBabyAdmitExists")]
        public JsonResult CheckBabyAdmitExists(int AdmitID)
        {
            List<AdmissionInfo> lstResult = new List<AdmissionInfo>();
            long HospitalID = 0;
            try
            {
                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _iPDischargeRepo.CheckBabyAdmitExists(AdmitID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstResult);
        }

        [HttpPut("UpdateIPMClinicalDischargeStatus")]
        public JsonResult UpdateIPMClinicalDischargeStatus([FromBody] IPMDischargeRequest iPMDischargeRequest)
        {
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<AdmissionInfo> lstResult = new List<AdmissionInfo>();
            string CurrentDateTime = "";
            AdmissionInfo admissionInfo = null;//add new
            AdmissionInfo admissionInfoPhysical = null;//add new

            int Result = 0;
            bool IsInsurance = false;
            try
            {
                if (iPMDischargeRequest.Timezoneid == "" || iPMDischargeRequest.Timezoneid == null)
                    iPMDischargeRequest.Timezoneid = "India Standard Time";
                CurrentDateTime = timezoneUtility.Gettimezone(iPMDischargeRequest.Timezoneid);

                lstResult = _finalBillRepo.GetAdmissionInfoByAdmissionID(iPMDischargeRequest.AdmissionID, iPMDischargeRequest.HospitalId);
                if (!iPMDischargeRequest.isClinicalDischarge && !iPMDischargeRequest.isPhysicalDischarge)
                    CurrentDateTime = null;
                if (iPMDischargeRequest.isClinicalDischarge && lstResult[0].His_Clinicaldischarge != true)
                {
                    admissionInfo = _iPDischargeRepo.UpdateClinicalDischargeStatus(iPMDischargeRequest.isClinicalDischarge, lstResult[0].HIS_Pat_AdmissionID, CurrentDateTime, iPMDischargeRequest.ClinicalDischargeType, iPMDischargeRequest.HospitalId, iPMDischargeRequest.ClinicalRemarks);//add new
                }
                if (iPMDischargeRequest.isPhysicalDischarge && lstResult[0].His_PhysicalDischarge != true)
                {

                    admissionInfoPhysical = _iPDischargeRepo.UpdatePhysicalDischargeStatus(iPMDischargeRequest.isPhysicalDischarge, lstResult[0].HIS_Pat_AdmissionID, CurrentDateTime, iPMDischargeRequest.HospitalId);
                }
                if (iPMDischargeRequest.IsDischargeFinalized && lstResult[0].HIS_IS_DISCHARGE != true)
                {
                    Result = _finalBillRepo.UpdateDischrageStatusByAdmitID(lstResult[0].HIS_Pat_AdmissionID, iPMDischargeRequest.HospitalId, IsInsurance);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            var response = new Dictionary<string, object>();
            var statusMessages = new List<string>();

            bool anyDischargeOrBillDone =
    (admissionInfo?.His_Clinicaldischarge == true) ||
    (admissionInfoPhysical?.His_PhysicalDischarge == true) ||
    (Result > 0);

            if (admissionInfo?.His_Clinicaldischarge == true)
            {
                response["IsClinicalDischarged"] = true;
                statusMessages.Add("Patient clinically discharged successfully.");
            }

            if (!string.IsNullOrWhiteSpace(admissionInfo?.His_Clinicaldischargedttm))
                response["ClinicalDischargeTime"] = admissionInfo.His_Clinicaldischargedttm;

            if (admissionInfoPhysical?.His_PhysicalDischarge == true)
            {
                response["IsPhysicalDischarged"] = true;
                statusMessages.Add("Patient physically discharged successfully.");
            }

            if (!string.IsNullOrWhiteSpace(admissionInfoPhysical?.His_PhysicalDischargedttm))
                response["PhysicalDischargeTime"] = admissionInfoPhysical.His_PhysicalDischargedttm;

            if (Result > 0)
            {
                response["IsFinalBillCleared"] = true;
                statusMessages.Add("Patient final bill cleared successfully.");
            }

            if (anyDischargeOrBillDone && !string.IsNullOrEmpty(lstResult[0]?.HIS_PatientID))
            {
                statusMessages.Add($"Patient ID = {lstResult[0].HIS_PatientID}");
            }

            // Add messages to the response
            if (statusMessages.Count > 0)
            {
                response["Messages"] = statusMessages;
            }

            return Json(response);
        }


    }
}