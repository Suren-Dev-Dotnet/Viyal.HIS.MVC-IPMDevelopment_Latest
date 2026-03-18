using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Emr_web.Common;
using Emr_web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.IdentityModel.Tokens;
using Syncfusion.EJ2.Navigations;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Viyal.HIS.DataAccess.DataServices.DataSource;
using Viyal.HIS.MVC.Common;
using Viyal.HIS.Resource;

namespace Emr_web.Controllers
{
    public class LoginController : Controller
    {
        private IDBConnection _IDBConnection;
        private ILoginRepo _loginrepo;
        private IErrorlog _errorlog;
        private IInvestigationRepo _investigationRepo;
        private IHospitalRepo _hospitalRepo;
        private ILicenceRepo _licenceRepo;
        private readonly IEmrRepo _emrRepo;
        private IPatientRepo _patientRepo;
        private ISubMenuRepo _subMenuRepo;
        private IHospitalIprangeDataService _hospitalIprangeDataService;
        public SelectListItem[] TimezoneList { get; set; }
        public LoginController(IDBConnection iDBConnection, ILoginRepo loginrepo, IErrorlog errorlog, IInvestigationRepo investigationRepo, IHospitalRepo hospitalRepo, ILicenceRepo licenceRepo, IEmrRepo emrRepo, IPatientRepo patientRepo, ISubMenuRepo subMenuRepo, IHospitalIprangeDataService hospitalIprangeDataService)
        {
            _IDBConnection = iDBConnection;
            _loginrepo = loginrepo;
            _errorlog = errorlog;
            _investigationRepo = investigationRepo;
            _hospitalRepo = hospitalRepo;
            _licenceRepo = licenceRepo;
            _emrRepo = emrRepo;
            _patientRepo = patientRepo;
            _subMenuRepo = subMenuRepo;
            _hospitalIprangeDataService= hospitalIprangeDataService;
        }
        public IActionResult Login()
        {
            try
            {
                bool IsConnectedHIS = _investigationRepo.GetConnectedHIS();
                if (IsConnectedHIS == true)
                    HttpContext.Session.SetString("IsConnectedHIS", "1");
                else
                    HttpContext.Session.SetString("IsConnectedHIS", "0");
                HttpContext.Session.SetString("JWToken", "");


                // Expire the ApiKey cookie
                Response.Cookies.Append("ApiKey", "", new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTime.UtcNow.AddDays(-1) 
                });

                



            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return View();
        }

        private string GenerateJSONWebToken(Claim[] claims)
        {
            var token = new JwtSecurityToken();
            try
            {
                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ThisisalliedonenineSecretKey"));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
                token = new JwtSecurityToken("AlliedJeenah", "AlliedJeenah",
                  claims: claims,
                  expires: DateTime.Now.AddMinutes(120),

                  signingCredentials: credentials);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost]
        public IActionResult Loginuser([Bind] LoginView loginView)
        {
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CurrentDatetime = timezoneUtility.Gettimezone(Timezoneid);
                if (ModelState.IsValid)
                {
                    //string HospitalUniqueno = loginView.HospitalUniqueno;
                    //long Hospitalid = _hospitalRepo.GetHospIDByUniqueno(HospitalUniqueno);
                    long Licenceid = _licenceRepo.GetLicenceidByUser(loginView.Userid);
                    bool logincheck = _loginrepo.GetLogin(loginView.Userid, loginView.Password);
                    if (logincheck == true)
                    {
                        List<Login> logins = new List<Login>();
                        logins = _loginrepo.GetUserDetails(loginView.Userid, CurrentDatetime);
                        HttpContext.Session.SetObjectAsJsonLsit("LoginDetails", logins.ToArray());
                        bool IsSuspend = logins[0].IsSuspend;
                        if (!IsSuspend)
                        {
                            bool isTrailUser = logins[0].IsTrailUser;
                            if (isTrailUser)
                            {
                                long TrailDays = logins[0].TrailDays;
                                if (TrailDays > 0)
                                {
                                    bool isAllowed = IPRange((int)logins[0].HospitalID);
                                    if (isAllowed)
                                    {
                                        var claims = new Claim[]
                                           {
                                            new Claim("username", "alliedonenine"),
                                            new Claim("role", "admin")
                                           };
                                        string token = GenerateJSONWebToken(claims);
                                        HttpContext.Session.SetString("JWToken", token);
                                        if (Licenceid == 0)
                                        {
                                            string EventName = "User Login-" + loginView.Userid;
                                            CreateEventManagemnt(EventName, logins[0].UserSeqid, logins[0].HospitalID);
                                            _loginrepo.UpdateIsLoggedIn(logins[0].UserSeqid, true);

                                            #region Setting Values In Session
                                            ViewBag.FrommaxDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
                                            ViewBag.TomaxDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
                                            int PatientSubmenuid = _subMenuRepo.GetPatientScreenSubmenuid();
                                            List<Config> myconfig = _patientRepo.GetConfig();
                                            bool HISConnected = myconfig[0].IsConnectedHIS;
                                            bool PharmacyConnected = myconfig[0].IsConnectedPharmacy;
                                            long roleid = logins[0].RoleID;
                                            long userseqid = logins[0].UserSeqid;
                                            long Hospitalid = logins[0].HospitalID;
                                            long Clinicid = logins[0].ClinicID;
                                            long Doctorid = logins[0].DoctorID;
                                            long SessionLicenceid = logins[0].LicenceID;
                                            long Roleid = logins[0].RoleID;
                                            string UserName = Encrypt_Decrypt.Decrypt(logins[0].UserName);
                                            string Userid = Encrypt_Decrypt.Decrypt(logins[0].Userid);
                                            string TimezoneID = logins[0].TimezoneID;
                                            long Mobilenumber = logins[0].MobileNumber;
                                            HttpContext.Session.SetString("Userid", Userid);
                                            HttpContext.Session.SetString("UserName", UserName);
                                            HttpContext.Session.SetString("Userseqid", userseqid.ToString());
                                            HttpContext.Session.SetString("Clinicid", Clinicid.ToString());
                                            HttpContext.Session.SetString("Hospitalid", Hospitalid.ToString());
                                            HttpContext.Session.SetString("Doctorid", Doctorid.ToString());
                                            HttpContext.Session.SetString("Licenceid", SessionLicenceid.ToString());
                                            HttpContext.Session.SetString("Roleid", Roleid.ToString());
                                            HttpContext.Session.SetString("PatientSubmenuid", PatientSubmenuid.ToString());
                                            HttpContext.Session.SetString("MobileNumber", Mobilenumber.ToString());
                                            if (TimezoneID != "" && TimezoneID != null)
                                                HttpContext.Session.SetString("TimezoneID", TimezoneID.ToString());
                                            else
                                                HttpContext.Session.SetString("TimezoneID", "India Standard Time");

                                            DataTable dtmainmenu = new DataTable();
                                            DataTable dtsubmenu = new DataTable();
                                            DataTable dtCommonMenu = new DataTable();
                                            dtmainmenu = _patientRepo.GetAllMainmenus(roleid);
                                            dtCommonMenu = _patientRepo.GetAllCommonMenu();
                                            if (dtCommonMenu.Rows.Count > 0)
                                            {
                                                for (int com = 0; com < dtCommonMenu.Rows.Count; com++)
                                                {
                                                    //One of the method to add row in a table.
                                                    //DataRow drcommon = dtmainmenu.NewRow();
                                                    //drcommon = dtCommonMenu.Rows[com];
                                                    //dtmainmenu.Rows.Add(drcommon);

                                                    //Another method to add row in a table.
                                                    DataRow drcommon = dtCommonMenu.Rows[com];
                                                    dtmainmenu.ImportRow(drcommon);
                                                }
                                            }
                                            if (dtmainmenu.Rows.Count > 0)
                                            {
                                                List<MenuItem> mainMenuItem = new List<MenuItem>();
                                                for (int i = 0; i < dtmainmenu.Rows.Count; i++)
                                                {
                                                    MenuItem menuItem = new MenuItem();
                                                    long Menuid = Convert.ToInt64(dtmainmenu.Rows[i]["M_Menu_id"]);
                                                    string Menuname = dtmainmenu.Rows[i]["M_Menuname"].ToString();
                                                    menuItem.Text = Menuname;
                                                    if (HISConnected == true)
                                                    {
                                                        if (Menuname != "Registration")
                                                        {
                                                            menuItem.IconCss = "icon-user icon";
                                                            dtsubmenu = _patientRepo.GetAllsubmenus(Menuid, roleid);
                                                            if (dtsubmenu.Rows.Count > 0)
                                                            {
                                                                List<MenuItem> submenuitem = new List<MenuItem>();
                                                                MenuItem sub = new MenuItem();
                                                                for (int j = 0; j < dtsubmenu.Rows.Count; j++)
                                                                {
                                                                    sub = new MenuItem();
                                                                    long Submenuid = Convert.ToInt64(dtsubmenu.Rows[j]["Submenuid"]);
                                                                    string Submenuname = dtsubmenu.Rows[j]["Submenuname"].ToString();
                                                                    string Menulink = dtsubmenu.Rows[j]["Submenulink"].ToString();
                                                                    sub.Text = Submenuname;
                                                                    sub.Url = Menulink;
                                                                    submenuitem.Add(sub);
                                                                }
                                                                menuItem.Items = submenuitem;
                                                                mainMenuItem.Add(menuItem);
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        menuItem.IconCss = "icon-user icon";
                                                        dtsubmenu = _patientRepo.GetAllsubmenus(Menuid, roleid);
                                                        if (dtsubmenu.Rows.Count > 0)
                                                        {
                                                            List<MenuItem> submenuitem = new List<MenuItem>();
                                                            MenuItem sub = new MenuItem();
                                                            for (int j = 0; j < dtsubmenu.Rows.Count; j++)
                                                            {
                                                                sub = new MenuItem();
                                                                long Submenuid = Convert.ToInt64(dtsubmenu.Rows[j]["Submenuid"]);
                                                                string Submenuname = dtsubmenu.Rows[j]["Submenuname"].ToString();
                                                                string Menulink = dtsubmenu.Rows[j]["Submenulink"].ToString();
                                                                sub.Text = Submenuname;
                                                                sub.Url = Menulink;
                                                                submenuitem.Add(sub);
                                                            }
                                                            menuItem.Items = submenuitem;
                                                            mainMenuItem.Add(menuItem);
                                                        }
                                                    }
                                                }
                                                ViewBag.mainMenuItems = mainMenuItem;
                                                HttpContext.Session.SetObjectAsJsonLsit("MenuList", mainMenuItem.ToArray());

                                            }
                                            List<MenuItem> AccountMenuItems = new List<MenuItem>();
                                            AccountMenuItems.Add(new MenuItem
                                            {
                                                Text = Userid,
                                                Items = new List<MenuItem>()
                                            {
                                                new MenuItem { Text = "Profile" },
                                                new MenuItem { Text = "Sign out", Url = "/Login/Login" }
                                            }
                                            });
                                            ViewBag.AccountMenuItems = AccountMenuItems;
                                            HttpContext.Session.SetObjectAsJsonLsit("AccountList", AccountMenuItems.ToArray());

                                            #endregion

                                            List<MainMenu> mainMenus = new List<MainMenu>();
                                            mainMenus = _patientRepo.GetAllMainmenusByRole(roleid);
                                            if (mainMenus.Count > 0)
                                            {
                                                if (mainMenus[0].M_Href != null)
                                                {
                                                    var menu_path = mainMenus[0].M_Href.Split("/");
                                                    if (menu_path.Length >= 2)
                                                    {
                                                        if (menu_path.Length == 4)
                                                        {
                                                            return RedirectToAction(menu_path[3].Trim(), menu_path[2].Trim(), new { area = menu_path[1].Trim() });
                                                        }
                                                        else if (menu_path.Length == 3)
                                                            return RedirectToAction(menu_path[2].Trim(), menu_path[1].Trim());
                                                    }
                                                }
                                                else
                                                {
                                                    List<SubMenu> subMenus = _patientRepo.GetAllsubmenuByMainMenu(roleid, mainMenus[0].M_Menu_id);
                                                    if (subMenus.Count > 0 && subMenus[0].Submenulink != null)
                                                    {
                                                        var submenu_path = subMenus[0].Submenulink.Split("/");
                                                        if (submenu_path.Length >= 2)
                                                        {
                                                            if (submenu_path.Length == 4)
                                                            {
                                                                return RedirectToAction(submenu_path[3].Trim(), submenu_path[2].Trim(), new { area = submenu_path[1].Trim() });
                                                            }
                                                            else if (submenu_path.Length == 3)
                                                                return RedirectToAction(submenu_path[2].Trim(), submenu_path[1].Trim());
                                                        }
                                                    }
                                                }

                                                if (mainMenus.Any(a => a.M_Menuname == "Dashboard"))
                                                {
                                                    return RedirectToAction("Dashboard", "Home");
                                                }
                                                else if (mainMenus.Any(a => a.M_Menuname == "Registration"))
                                                {
                                                    return RedirectToAction("PatientRegistrationNew", "Patient");
                                                }
                                                else
                                                {
                                                    return RedirectToAction("LabRegistration", "Patient");
                                                }
                                            }
                                        }
                                        else
                                        {
                                            string EventName = "User Login-" + loginView.Userid;
                                            CreateEventManagemnt(EventName, logins[0].UserSeqid, logins[0].HospitalID);
                                            return RedirectToAction("ChangePassword", "ChangePassword");
                                        }
                                    }
                                    else
                                    {
                                        var clientIp = Request.HttpContext.Connection.RemoteIpAddress!.ToString();
                                        TempData["UserLoginFailed"] = "IP Not In Range" + " " + clientIp;
                                        return View("Login");
                                    }
                                }
                                else
                                {
                                    TempData["UserLoginFailed"] = "Trail Licence Expired";
                                    return View("Login");
                                }
                            }
                            else
                            {
                                var claims = new Claim[]
                                   {
                                        new Claim("username", "alliedonenine"),
                                        new Claim("role", "admin")
                                   };
                                string token = GenerateJSONWebToken(claims);
                                HttpContext.Session.SetString("JWToken", token);
                                if (Licenceid == 0)
                                {
                                    string EventName = "User Login-" + loginView.Userid;
                                    CreateEventManagemnt(EventName, logins[0].UserSeqid, logins[0].HospitalID);
                                    _loginrepo.UpdateIsLoggedIn(logins[0].UserSeqid, true);
                                    return RedirectToAction("Index", "Home");
                                }
                                else
                                {
                                    string EventName = "User Login-" + loginView.Userid;
                                    CreateEventManagemnt(EventName, logins[0].UserSeqid, logins[0].HospitalID);
                                    return RedirectToAction("ChangePassword", "ChangePassword");
                                }
                            }
                        }
                        else
                        {
                            TempData["UserLoginFailed"] = "This User Has Been Suspended. Please Contact Admin.";
                            return View("Login");
                        }
                    }
                    else
                    {
                        TempData["UserLoginFailed"] = ErrorResource.Login_Failed;//. "Login Failed.Please Enter Correct Credentials";
                        return View("Login");
                    }
                }
                else
                    return View();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return View();
        }
        public IActionResult LoginSubmit()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register()
        {
            return RedirectToAction("Register", "Register");
        }
        private void CreateEventManagemnt(string EventName, long UserId, long HospitalID)
        {
            EventManagemntInfo eventManagemntInfo = new EventManagemntInfo();
            eventManagemntInfo.EventName = EventName;
            eventManagemntInfo.UserID = UserId;
            eventManagemntInfo.HospitalID = HospitalID;
            _emrRepo.NewEventCreateion(eventManagemntInfo);
        }
        private bool IPRange(int HospitalID)
        {
            var isAllowed = false;
            var allowedRanges = _hospitalIprangeDataService.GetHospitalIPRangebyID(HospitalID).ToList();
            if (allowedRanges.Count > 0)
            {
                //string strHostName = System.Net.Dns.GetHostName();
                //IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
                //IPAddress[] addr = ipEntry.AddressList;
                //string ip = addr[1].ToString();
                var clientIp = Request.HttpContext.Connection.RemoteIpAddress!.ToString();
                // var clientIp1 = Request.HttpContext.Connection.RemoteIpAddress;

                var requestIp = IPAddressUtils.ConvertIPToBytes(clientIp).Reverse().ToArray();

                foreach (var item in allowedRanges)
                {
                    if (IPAddressUtils.IsIPInRange(requestIp, item.StartIp, item.EndIp))
                    {
                        isAllowed = true;
                        break;
                    }
                }
            }
            else
            {
                isAllowed = true;
            }
            return isAllowed;
        }
    }
}