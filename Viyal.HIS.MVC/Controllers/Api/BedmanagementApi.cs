using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BizLayer.Utilities;
using BizLayer.Interface;
using BizLayer.Domain;
using System.IO;
using System.Globalization;
using Emr_web.Common;
using BizLayer.Repo;

namespace Emr_web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class BedmanagementApi : Controller
    {
        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private IBedMasterRepo _bedMasterRepo;
        private IOrderRepo _orderRepo;
        private IFinalBillRepo _finalBillRepo;
        private IHospitalRepo _hospitalRepo;
        public BedmanagementApi(IDBConnection iDBConnection, IErrorlog errorlog, IBedMasterRepo bedMasterRepo, IOrderRepo orderRepo, IFinalBillRepo finalBillRepo, IHospitalRepo hospitalRepo)
        {
            _IDBConnection = iDBConnection;
            _errorlog = errorlog;
            _bedMasterRepo = bedMasterRepo;
            _orderRepo = orderRepo;
            _finalBillRepo = finalBillRepo;
            _hospitalRepo = hospitalRepo;
        }
        [HttpGet("GetAdmissionDtlByID")]
        public JsonResult GetAdmissionDtlByID(int AdmitID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<AdmissionInfo> lstResult = new List<AdmissionInfo>();
            try
            {
                lstResult = _bedMasterRepo.GetAdmissionDtlByID(AdmitID, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllBedManagementPatients")]
        public JsonResult GetAllBedManagementPatients()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<AdmissionInfo> lstResult = new List<AdmissionInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                lstResult = _bedMasterRepo.GetAllBedManagementPatients(HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("SaveBedManagement")]
        public JsonResult SaveBedManagement([FromBody] BedmanagementInfo bedmanagementInfo)
        {
            string Result = "";
            int ResultCount = 0;
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                bool isSetPrimary = false;
                DateTime ExDate = DateTime.Now;
                DateTime TransDate = GetDataformat(bedmanagementInfo.Transdate, ExDate);
                if (bedmanagementInfo.SetAsPrimary == "Yes")
                    isSetPrimary = true;
                else
                    isSetPrimary = false;
                if (string.IsNullOrWhiteSpace(bedmanagementInfo.BedID))
                    bedmanagementInfo.BedID = "0";
                Bedmovement bedmovement = new Bedmovement()
                {
                    HIS_IP_BEDID = Convert.ToInt32(bedmanagementInfo.BedID),
                    HIS_IP_ADMITID = Convert.ToInt32(bedmanagementInfo.PatattmitID),
                    HIS_IP_BED_INDATE = TransDate.ToString("yyyy-MM-dd"),
                    HIS_IP_BED_INTIME = bedmanagementInfo.TransTime,
                    HIS_IP_BED_PRIMARY = isSetPrimary,
                    HIS_IP_TRANSFER_USERCODE = HttpContext.Session.GetString("Userseqid").ToString(),
                    HIS_IP_TRANSACT_DTTIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    HIS_IP_IS_BEDMOVEMENT_Active = true,
                    HIS_IP_CREATEDDATETIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    HIS_IP_CREATEDUSER = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                    HIS_IP_MODIFIEDDATETIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    HIS_IP_MODIFIEDUSER = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                    HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"))
                };
                if (bedmanagementInfo.SelectionType == "TransferBed")
                {
                    bedmovement.HIS_IP_BEDID = Convert.ToInt32(bedmanagementInfo.OldBedID);
                    bedmovement.HIS_IP_BED_OUTDATE = TransDate.ToString("yyyy-MM-dd");
                    bedmovement.HIS_IP_BED_OUT_TIME = bedmanagementInfo.TransTime;
                    bedmovement.HIS_IP_BED_PRIMARY = true;
                    bedmovement.HIS_IP_MOVEMENT_TYPE = "Transfer Bed";
                    ResultCount = _bedMasterRepo.UpdateBedPatMovement(bedmovement);
                    if (ResultCount > 0)
                    {
                        bedmovement.HIS_IP_BEDID = Convert.ToInt32(bedmanagementInfo.BedID);
                        bedmovement.HIS_IP_BED_INDATE = TransDate.ToString("yyyy-MM-dd");
                        bedmovement.HIS_IP_BED_INTIME = bedmanagementInfo.TransTime;
                        bedmovement.HIS_IP_BED_OUTDATE = null;
                        bedmovement.HIS_IP_BED_OUT_TIME = null;
                        bedmovement.Comments = bedmanagementInfo.Comments;
                        bedmovement.HIS_IP_MOVEMENT_TYPE = "Transfer Bed";
                        ResultCount = _bedMasterRepo.InsertBedPatMovement(bedmovement);
                        if (ResultCount > 0)
                        {

                            ResultCount = _bedMasterRepo.UpdateIpAdmissionBedStatus(bedmovement.HIS_IP_ADMITID, bedmovement.HIS_IP_BEDID, 0);
                            if (ResultCount > 0)
                            {
                                int StatusID = _bedMasterRepo.GetStatusIDByDesc("ADMITTED");
                                ResultCount = _bedMasterRepo.UpdateBedStatusByBedID(StatusID, bedmovement.HIS_IP_BEDID);
                                if (ResultCount > 0)
                                {
                                    StatusID = _bedMasterRepo.GetStatusIDByDesc("VACANT");
                                    int OldBedId = Convert.ToInt32(bedmanagementInfo.OldBedID);
                                    ResultCount = _bedMasterRepo.UpdateBedStatusByBedID(StatusID, OldBedId);
                                    Result = "Save Success";
                                }
                            }
                        }
                    }
                }
                if (bedmanagementInfo.SelectionType == "ExtraBed")
                {
                    bedmovement.HIS_IP_BEDID = Convert.ToInt32(bedmanagementInfo.BedID);
                    bedmovement.HIS_IP_BED_INDATE = TransDate.ToString("yyyy-MM-dd");
                    bedmovement.HIS_IP_BED_INTIME = bedmanagementInfo.TransTime;
                    bedmovement.HIS_IP_BED_OUTDATE = null;
                    bedmovement.HIS_IP_BED_OUT_TIME = null;
                    bedmovement.HIS_IP_BED_PRIMARY = isSetPrimary;
                    bedmovement.Comments = bedmanagementInfo.Comments;
                    bedmovement.HIS_IP_MOVEMENT_TYPE = "Extra Bed";
                    ResultCount = _bedMasterRepo.InsertBedPatMovement(bedmovement);
                    if (ResultCount > 0)
                    {
                        int OldBedID = Convert.ToInt32(bedmanagementInfo.OldBedID);
                        if (isSetPrimary)
                            ResultCount = _bedMasterRepo.UpdateIpAdmissionBedStatus(bedmovement.HIS_IP_ADMITID, bedmovement.HIS_IP_BEDID, OldBedID);
                        else
                            ResultCount = _bedMasterRepo.UpdateIpAdmissionBedStatus(bedmovement.HIS_IP_ADMITID, OldBedID, bedmovement.HIS_IP_BEDID);
                        if (ResultCount > 0)
                        {
                            int StatusID = _bedMasterRepo.GetStatusIDByDesc("ADMITTED");
                            ResultCount = _bedMasterRepo.UpdateBedStatusByBedID(StatusID, bedmovement.HIS_IP_BEDID);
                            if (ResultCount > 0)
                            {
                                Result = "Save Success";
                            }
                        }
                    }
                }
                if (bedmanagementInfo.SelectionType == "ReleaseBed")
                {
                    bedmovement.HIS_IP_BEDID = Convert.ToInt32(bedmanagementInfo.ReleaseBedID);
                    bedmovement.HIS_IP_BED_OUTDATE = TransDate.ToString("yyyy-MM-dd");
                    bedmovement.HIS_IP_BED_OUT_TIME = bedmanagementInfo.TransTime;
                    bedmovement.HIS_IP_BED_PRIMARY = true;
                    bedmovement.Comments = bedmanagementInfo.Comments;
                    bedmovement.HIS_IP_MOVEMENT_TYPE = "Release Bed";
                    ResultCount = _bedMasterRepo.UpdateBedPatMovement(bedmovement);
                    if (ResultCount > 0)
                    {

                        List<AdmissionInfo> lstResult = new List<AdmissionInfo>();
                        int AdmitID = Convert.ToInt32(bedmanagementInfo.PatattmitID);
                        lstResult = _bedMasterRepo.GetAdmissionDtlByID(AdmitID, HospitalID);
                        if (lstResult.Count > 0)
                        {
                            int PrimaryBedID = Convert.ToInt32(lstResult[0].HIS_Primary_BedID);
                            int SecondryBedID = Convert.ToInt32(lstResult[0].HIS_Second_BedID);
                            int ReleaseBedID = Convert.ToInt32(bedmanagementInfo.ReleaseBedID);
                            if (PrimaryBedID == ReleaseBedID)
                            {
                                ResultCount = _bedMasterRepo.UpdateIpAdmissionBedStatus(bedmovement.HIS_IP_ADMITID, SecondryBedID, 0);
                            }
                            else
                            {
                                ResultCount = _bedMasterRepo.UpdateIpAdmissionBedStatus(bedmovement.HIS_IP_ADMITID, PrimaryBedID, 0);
                            }
                            if (ResultCount > 0)
                            {
                                int StatusID = _bedMasterRepo.GetStatusIDByDesc("VACANT");
                                int OldBedId = Convert.ToInt32(bedmanagementInfo.ReleaseBedID);
                                ResultCount = _bedMasterRepo.UpdateBedStatusByBedID(StatusID, OldBedId);
                                Result = "Save Success";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        public static DateTime GetDataformat(string DateValue, DateTime date)
        {
            string sysFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            try
            {
                if (DateValue != null || DateValue != "")
                {
                    IFormatProvider cultureDDMMYYYY = new CultureInfo("fr-Fr", true);
                    IFormatProvider cultureMMDDYYYY = new CultureInfo("en-US", true);
                    DateTime currentDate = DateTime.Now;
                    IFormatProvider culture = cultureDDMMYYYY;
                    DateTime.TryParse(DateValue, culture, DateTimeStyles.NoCurrentDateDefault, out date);
                }
            }
            catch (Exception ex)
            {


            }
            return date;
        }
        [HttpGet("GetAllBedByAdmitID")]
        public JsonResult GetAllBedByAdmitID(int AdmitID)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                lstResult = _bedMasterRepo.GetAllBedByAdmitID(AdmitID, HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllBedByAdmitIDCount")]
        public JsonResult GetAllBedByAdmitIDCount(int AdmitID)
        {
            int Count = 0;
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                lstResult = _bedMasterRepo.GetAllBedByAdmitID(AdmitID, HospitalID, ClinicID);
                Count = lstResult.Count;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Count);
        }

        #region ABdullah
        [HttpGet("GetIPBedMasterDetails")]
        public List<BedMasterInfo> GetIPBedMasterDetails()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            try
            {
                lstResult = _bedMasterRepo.GetIPBedMasterDetails(HospitalID,ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }       
        /* [HttpGet("GetWardWiseBeds")]
         public List<BedMasterInfo> GetWardWiseBeds(string Ward, string Type)
         {

             long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
             List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
             try
             {
                 lstResult = _bedMasterRepo.GetWardWiseBeds(HospitalID, Ward, Type);
             }
             catch (Exception ex)
             {
                 _errorlog.WriteErrorLog(ex.ToString());
             }
             return lstResult;
         }*/
        [HttpGet("GetBedDetailsBySearch")]
        public List<BedMasterInfo> GetBedDetailsBySearch(string? Search, string? BedDesc, string Category, string Ward, string Type) //add new
        {

            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicID = logins[0].ClinicID;
            List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
            try
            {
                lstResult = _bedMasterRepo.GetBedDetailsBySearch(HospitalID, Search, BedDesc, Category, Ward, Type, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetPatientDetailsByBeds")]
        public List<Patient> GetPatientDetailsByBeds(long AdmissionId)
        {

            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<Patient> lstResult = new List<Patient>();
            try
            {
                lstResult = _bedMasterRepo.GetPatientDetailsByBeds(HospitalID, AdmissionId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        #endregion

        #region IPBedResolve - Habib 23/06/2022
        [HttpGet("GetConflictBedsByAdmitID")]
        public JsonResult GetConflictBedsByAdmitID(int AdmitID)
        {
            List<BedResolve> conflictBeds = new List<BedResolve>();
            long HospitalID = 0;
            try
            {
                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                conflictBeds = _bedMasterRepo.GetConflictBedsByAdmitID(AdmitID, HospitalID);
                //conflictBeds = conflictBeds.GroupBy(a => new { a.HIS_IP_BED_INDATE, a.HIS_IP_BED_OUTDATE }).Select(c => c.First()).ToList();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(conflictBeds);
        }
        [HttpPost("SaveBedResolve")]
        public JsonResult SaveBedResolve([FromBody] BedResolveView bedResolveView)
        {
            bool IsSuccess = false;
            long HospitalID = 0;
            int User = 0;
            List<BedDetailsView> bedDetails = new List<BedDetailsView>();

            string Result = "";
            string Intime = "";
            string In_date = "";
            try
            {
                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                User = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));

                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                if (bedResolveView.AdmitID > 0 && bedResolveView.IsResolve)
                {
                    bedDetails = _orderRepo.GetIPStatementBedDetails_Nongrouped("", bedResolveView.AdmitID, HospitalID);
                    if (bedDetails.Count > 0)
                    {
                        string BedDate = "";
                        TimeSpan BedTime;
                        decimal BedAmount = 0;
                        int BedId = 0;
                        string Datetime = "";
                        string intstartdate = "";
                        decimal bedselected = 0;
                        decimal bedselectedamount = 0;

                        for (int i = 0; i < bedDetails.Count; i++)
                        {
                            bool IsSelect = true;
                            Intime = bedDetails[i].HIS_IP_BED_INTIME.ToString();
                            TimeSpan Outtime = bedDetails[i].HIS_IP_BED_OUT_TIME;
                            TimeSpan Out_time = bedDetails[i].Trans_Out_Time;
                            In_date = bedDetails[i].INDATE;
                            string Out_date = bedDetails[i].OUTDATE;
                            string Bed_Date = bedDetails[i].TransDate_LoG.ToString();
                            string BedName = bedDetails[i].HIS_IP_BEDID;
                            DateTime startDate = DateTime.ParseExact(In_date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                            DateTime endDate = DateTime.ParseExact(Out_date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                            DateOnly BD_BedDate = DateOnly.ParseExact(Bed_Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                            string SBD_BedDate = BD_BedDate.ToString("dd/MM/yyyy");
                            int Noofbeddays = bedDetails[i].NoofBedDays;
                            //startDate = endDate.AddDays((-1*Noofbeddays));

                            if (startDate != endDate) endDate = DateTime.ParseExact(bedDetails[i].TransDate_LoG, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                            if (Noofbeddays > 0)
                            {
                                BedId = Convert.ToInt32(bedDetails[i].BedId);
                                for (var dd = startDate; dd <= endDate;)
                                {
                                    BedDate = endDate.ToString("dd/MM/yyyy");
                                    BedDate = BedDate.Replace("-", "/");
                                    BedTime = Out_time;
                                    BedAmount = bedDetails[i].HIS_M_Category_Rate;

                                    //if (dd == endDate)
                                    //    BedTime = Outtime;

                                    if (bedResolveView.bedResolveDetail.Count > 0)
                                    {
                                        List<BedResolveDetailView> lstdetail = bedResolveView.bedResolveDetail;
                                        if (lstdetail.Exists(e => e.Bill_Date == SBD_BedDate && e.IsSelected == true))
                                        {
                                            foreach (var bedresolve in lstdetail.Where(c => c.BedID == BedId && c.Bill_Date == SBD_BedDate && c.Bed_Out_Time == Outtime && c.IsSelected == false))
                                            {
                                                BedAmount = 0;
                                            }

                                            foreach (var bedresolve in lstdetail.Where(c => c.BedID == BedId && c.Date == BedDate.ToString() && c.Bill_Date == SBD_BedDate && c.Bed_Out_Time == Outtime && c.IsSelected == true))
                                            {
                                                BedTime = Out_time;
                                            }
                                        }
                                        foreach (var bedresolve in lstdetail.Where(c => c.BedID == BedId && c.Bed_Out_Time == Outtime && c.IsSelected == false))
                                        {
                                            IsSelect = false;
                                        }
                                    }
                                    //if (bedDetails[i].HIS_IP_BED_INTIME > bedDetails[i].HIS_IP_BED_OUT_TIME && dd == endDate)
                                    //{
                                    //    BedAmount = 0;
                                    //}
                                    string CurrentDateTime = timezoneUtility.Gettimezone(Timezoneid);
                                    //if (bedResolveView.AdmitID > 0 && bedResolveView.IsResolve)
                                    if (BedAmount > 0 && bedselected == 0 && intstartdate == dd.ToString("dd/MM/yyyy"))
                                    {
                                        intstartdate = dd.ToString("dd/MM/yyyy");
                                        bedselected = BedId;
                                        bedselectedamount = BedAmount;
                                    }
                                    else if (BedAmount > 0 && bedselected == BedId && intstartdate == dd.ToString("dd/MM/yyyy"))
                                    {
                                        BedAmount = 0;
                                    }

                                    IPBedResolveDetails iPBedResolveDetails = new IPBedResolveDetails()
                                    {
                                        HIS_IP_BED_MOVEMENTID = bedDetails[i].HIS_IP_BEDTRANSID,
                                        HIS_IP_ADMITID = bedResolveView.AdmitID,
                                        HIS_IP_BEDID = BedId,
                                        HIS_IP_BED_DATE = BD_BedDate.ToString("yyyy/MM/dd"),
                                        HIS_IP_BED_TIME = BedTime.ToString(),
                                        HIS_IP_BED_AMOUNT = BedAmount,
                                        IsActive = true,
                                        CREATEDUSER = User,
                                        CREATEDDATETIME = CurrentDateTime,
                                        HospitalID = HospitalID
                                    };
                                    Datetime = dd.ToString("yyyy/MM/dd") + " " + BedTime;
                                    int result = _bedMasterRepo.CreateNewBedResolveDetail(iPBedResolveDetails);


                                    dd = dd.AddDays(1);
                                }
                            }
                            //if (IsSelect == true)
                            //{

                            //    long retvalue = _finalBillRepo.CreateInsuranceBedDeatilsByAdmitId(BedName, bedResolveView.AdmitID, 0, Datetime, HospitalID);
                            //}
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(IsSuccess);
        }
        [HttpGet("CheckIsBedResolveExists")]
        public JsonResult CheckIsBedResolveExists(int AdmitID)
        {
            bool IsExists = false;
            List<IPBedResolveDetails> lstBedResolve = new List<IPBedResolveDetails>();
            decimal BedAmount = 0;
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstBedResolve = _bedMasterRepo.GetIPBedResolveDetails(Convert.ToInt32(AdmitID), HospitalId);
                if (lstBedResolve.Count > 0)
                {
                    IsExists = true;
                    BedAmount = lstBedResolve.Sum(x => x.HIS_IP_BED_AMOUNT);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(new { ResolveIsExists = IsExists, TotBedAmount = BedAmount });
        }
        [HttpGet("GetBedCountByClinicID")]
        public List<HospitalMaster> GetBedCountByClinicID()
        {
            List<HospitalMaster> lst = new List<HospitalMaster>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicId = logins[0].ClinicID;
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lst = _hospitalRepo.GetClinicByClinicID(ClinicId);
                //string Userseqid = HttpContext.Session.GetString("Userseqid");
                //string Hospitalname = _patientRepo.GetHospitalname(Userseqid);
                //Success = Hospitalname;
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lst;
        }

        #endregion

        /* [HttpGet("GetBedDetailsByBedNumber")]//RK
         public List<BedMasterInfo> GetBedDetailsByBedNumber(string Search)
         {

             long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

             List<BedMasterInfo> lstResult = new List<BedMasterInfo>();
             try
             {
                 lstResult = _bedMasterRepo.GetBedDetailsByBedNumber(HospitalID, Search);
             }
             catch (Exception ex)
             {
                 _errorlog.WriteErrorLog(ex.ToString());
             }
             return lstResult;
         }*/



    }


}
