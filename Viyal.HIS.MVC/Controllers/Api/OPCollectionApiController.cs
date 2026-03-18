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
using System.Globalization;
using BizLayer.Repo;

namespace Emr_web.Controllers.Api
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    [ApiController]
    public class OPCollectionApiController : Controller
    {
        private readonly IDBConnection _IDBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IOPCollectionRepo _oPCollectionRepo;
        private readonly IUserRoleRepo _userRoleRepo;
        private readonly IHospitalRepo _hospitalRepo;
        public OPCollectionApiController(IDBConnection dBConnection, IErrorlog errorlog, IOPCollectionRepo oPCollectionRepo, IUserRoleRepo userRoleRepo, IHospitalRepo hospitalRepo)
        {
            _IDBConnection = dBConnection;
            _errorlog = errorlog;
            _oPCollectionRepo = oPCollectionRepo;
            _userRoleRepo = userRoleRepo;
            _hospitalRepo = hospitalRepo;
        }
        [HttpGet("GetOPCollectionReport")]
        public JsonResult GetOPCollectionReport(string fromdate, string todate, string PatientType, string User, string FromTime, string ToTime,long ClinicID)
        {
            DataSet ds = new DataSet();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            List<OPCollectionReport> CollectionResult = new List<OPCollectionReport>();
            List<OPCollectionReport> DueResult = new List<OPCollectionReport>();
            List<OPCollectionReport> RefundResult = new List<OPCollectionReport>();
            List<OPCollectionReport> DoctorResult = new List<OPCollectionReport>();
            List<OPCollectionReport> ReferralDue = new List<OPCollectionReport>();
            List<OPCollectionReport> ReferralCurrentDue = new List<OPCollectionReport>();
            List<OPCollectionReport> ReferralRefund = new List<OPCollectionReport>();
            List<OPCollectionReport> ReferralStudyWise = new List<OPCollectionReport>();
            List<HospitalMaster> lstHospital = new List<HospitalMaster>();

           
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");// add userseqid ticket no 225
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
            if (!isFeaturesExists)
            {
                ClinicID = logins[0].ClinicID;
            }
            try
            {
                string FromDate = "";
                string ToDate = "";
                string FromDateTime = "";
                string ToDateTime = "";

                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstHospital = _hospitalRepo.GetHospitalDetails(HospitalID);
                if (fromdate != "")
                {
                    FromDateTime = fromdate + " " + FromTime;
                    DateTime dtFrom = DateTime.Now;
                    FromDate = getDataformat(FromDateTime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                }
                if (todate != "")
                {
                    ToDateTime = todate + " " + ToTime;
                    DateTime dtTodate = DateTime.Now;
                    ToDate = getDataformat(ToDateTime, dtTodate).ToString("yyyy-MM-dd HH:mm:ss");
                }
              
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
              
                dt = _oPCollectionRepo.Get_AllPatient_CollectionReport(FromDate, ToDate, HospitalId, PatientType, User,ClinicID);
                dt1 = _oPCollectionRepo.Get_AllPatient_DueCollectionReport(FromDate, ToDate, HospitalId, PatientType, User, ClinicID);
                dt2 = _oPCollectionRepo.Get_AllPatient_RefundCollectionReport(FromDate, ToDate, HospitalId, PatientType, User, ClinicID);
                dt3 = _oPCollectionRepo.GetAllPatientStudyWiseReport(FromDate, ToDate, HospitalId, PatientType, User, ClinicID);
                CollectionResult = _oPCollectionRepo.GetUserCollectionDeatilsByUserId(FromDate, ToDate, HospitalId, PatientType, User, ClinicID);
                //for (int i = 0; i < CollectionResult.Count(); i++)
                //{
                //    CollectionResult[i].UserName = Encrypt_Decrypt.Decrypt(CollectionResult[i].UserName);
                //}
                DueResult = _oPCollectionRepo.GetUserDueDeatilsByUserId(FromDate, ToDate, HospitalId, PatientType, User,ClinicID);
                RefundResult = _oPCollectionRepo.GetUserRefundDeatilsByUserId(FromDate, ToDate, HospitalId, PatientType, User,ClinicID);
                DoctorResult = _oPCollectionRepo.GetDoctorDeatilsByUserId(FromDate, ToDate, HospitalId, PatientType, User,ClinicID);
                ReferralDue = _oPCollectionRepo.GetReferralDueDeatilsByUserId(FromDate, ToDate, HospitalId, PatientType, User,ClinicID);
                ReferralCurrentDue = _oPCollectionRepo.GetReferralCurrentDueDeatilsByUserId(FromDate, ToDate, HospitalId, PatientType, User,ClinicID);
                ReferralRefund = _oPCollectionRepo.GetReferralRefundDeatilsByUserId(FromDate, ToDate, HospitalId, PatientType, User,ClinicID);


                dt3.TableName = "dtReferralStudy";
                dt2.TableName = "dtcollectionRefund";
                dt1.TableName = "dtcollectionallDue";
                dt.TableName = "dtcollectionall";
                ds.Tables.Add(dt3);
                ds.Tables.Add(dt2);
                ds.Tables.Add(dt1);
                ds.Tables.Add(dt);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(new
            {
                ds = ds.GetXml(),
                CollectionResult = CollectionResult,
                DueResult = DueResult,
                RefundResult = RefundResult,
                DoctorResult = DoctorResult,
                ReferralDue = ReferralDue,
                ReferralCurrentDue = ReferralCurrentDue,
                ReferralRefund = ReferralRefund,
                Hospital = lstHospital,

            });
        }
        public static DateTime getDataformat(string DateValue, DateTime date)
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
        [HttpGet("GetUserListByHospitalId")]
        public List<Login> GetUserListByHospitalId(long hospitalId,long clinicid)
        {
            List<Login> lstResult = new List<Login>();
            try
            {
               long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (clinicid > 0)
                {
                    lstResult = _oPCollectionRepo.GetUserListByHospitalId(HospitalId, clinicid);

                }
                else
                {
                    lstResult = _oPCollectionRepo.GetUserListByHospitalId(HospitalId, 0);

                }

                for (int i = 0; i < lstResult.Count(); i++)
                {
                    lstResult[i].UserName = Encrypt_Decrypt.Decrypt(lstResult[i].UserName);
                }


            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return lstResult;
        }
        [HttpGet("FromTimePinclick")]
        public bool FromTimePinclick(string FromTime)
        {
            long result = 0;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                DateTime dtFrom = DateTime.Now;
                FromTime = getDataformat(FromTime, dtFrom).ToString("HH:mm:ss");

                OrderScreenPin orderScreenPin = new OrderScreenPin()
                {

                    FromTime = FromTime,
                    UserId = Convert.ToInt64(HttpContext.Session.GetString("Userseqid")),
                    CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid)
                };
                result = _oPCollectionRepo.FromTimePinclick(orderScreenPin);
                if (result > 0)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return false;
        }

        [HttpGet("ToTimePinclick")]
        public bool ToTimePinclick(string ToTime, string FromTime)
        {
            long result = 0;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                DateTime dtFrom = DateTime.Now;
                FromTime = getDataformat(FromTime, dtFrom).ToString("HH:mm:ss");
                ToTime = getDataformat(ToTime, dtFrom).ToString("HH:mm:ss");

                OrderScreenPin orderScreenPin = new OrderScreenPin()
                {

                    ToTime = ToTime,
                    FromTime = FromTime,
                    UserId = Convert.ToInt64(HttpContext.Session.GetString("Userseqid")),
                    CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                    ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid)
                };
                result = _oPCollectionRepo.ToTimePinclick(orderScreenPin);
                if (result > 0)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return false;
        }
        [HttpGet("GetPinFromToTime")]
        public JsonResult GetPinFromToTime()
        {
            long UserId = 0;
            List<OrderScreenPin> lstPinClinic = new List<OrderScreenPin>();
            try
            {
                UserId = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                lstPinClinic = _oPCollectionRepo.GetPinFromToTime(UserId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPinClinic);
        }
        [HttpGet("GetIPCollectionReport")]
        public JsonResult GetIPCollectionReport(string fromdate, string todate, string PatientType, string User, string FromTime, string ToTime)
        {

            List<IPCollectionReport> IPCollection = new List<IPCollectionReport>();
            DataTable dt3 = new DataTable();
            try
            {
                string FromDate = "";
                string ToDate = "";
                string FromDateTime = "";
                string ToDateTime = "";
                if (fromdate != "")
                {
                    FromDateTime = fromdate + " " + FromTime;
                    DateTime dtFrom = DateTime.Now;
                    FromDate = getDataformat(FromDateTime, dtFrom).ToString("yyyy-MM-dd HH:mm:ss");
                }
                if (todate != "")
                {
                    ToDateTime = todate + " " + ToTime;
                    DateTime dtTodate = DateTime.Now;
                    ToDate = getDataformat(ToDateTime, dtTodate).ToString("yyyy-MM-dd HH:mm:ss");
                }
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                IPCollection = _oPCollectionRepo.Get_AllIP_CollectionReport(FromDate, ToDate, HospitalId, PatientType, User);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(new
            {
                IPCollection = IPCollection
            });
        }
        [HttpGet("GetDepartmentWiseReport")]
        public List<DepartmentMaster> GetDepartmentWiseReport()
        {
            List<DepartmentMaster> lstResult = new List<DepartmentMaster>();
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _oPCollectionRepo.GetDepartmentWiseReport(HospitalId);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return lstResult;
        }
        [HttpGet("GetFeturesByViewAllClinic")]
        public JsonResult GetFeturesByViewAllClinic()
        {
            long RoleID = Convert.ToInt64(HttpContext.Session.GetString("Roleid"));
            string Status = "";
            try
            {
                bool isFeaturesExists = _userRoleRepo.GetFeaturesByFeatureName(RoleID, "Order", "View All Clinic Report");
                if (isFeaturesExists)
                    Status = "Yes";
                else
                    Status = "No";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }
    }
}
