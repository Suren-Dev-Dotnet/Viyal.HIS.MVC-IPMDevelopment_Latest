using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Globalization;
using System.IO;
using Viyal.HIS.Resource;
using Emr_web.Common;
using PharmacyBizLayer.Domain;
using Emr_web.Models;

namespace Emr_web.Controllers.Api
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class LabSetupApiController : Controller
    {
        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private ILabsetupRepo _labsetupRepo;
        private IPatientRepo _patientRepo;
        private IHospitalRepo _hospitalRepo;
        private IBedMasterRepo _bedMasterRepo;

        private ILoginRepo _loginRepo;
        public LabSetupApiController(IDBConnection iDBConnection, IErrorlog errorlog, ILabsetupRepo labsetupRepo, IPatientRepo patientRepo, IHospitalRepo hospitalRepo, IBedMasterRepo bedMasterRepo, ILoginRepo loginRepo)
        {
            _IDBConnection = iDBConnection;
            _labsetupRepo = labsetupRepo;
            _errorlog = errorlog;
            _patientRepo = patientRepo;
            _hospitalRepo = hospitalRepo;
            _bedMasterRepo = bedMasterRepo;
            _loginRepo = loginRepo;
        }


        //Ticket no 425 labreagent Name drp

        [HttpGet("GetLabReagentNameDrp")]
        public JsonResult GetLabReagentNameDrp()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                lstResult = _labsetupRepo.GetLabReagentNameDrp(HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }

        [HttpGet("GetReagentStockDetailsbyTestID")]
        public JsonResult GetReagentStockDetailsbyTestID(long ClinicID, long TestID, long HospitalID, long ReagentName1, long OrderID, long ReagentName2, long ReagentName3, string Batch1, string Batch2, string Batch3)
        {
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                lstResult = _labsetupRepo.GetReagentStockDetailsbyTestID(ClinicID, TestID, HospitalID, ReagentName1, OrderID, ReagentName2, ReagentName3, Batch1, Batch2, Batch3);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }




        //Ticket no 425 labreagent Name drp2

        [HttpGet("GetLabReagentNameDrp2")]
        public JsonResult GetLabReagentNameDrp2()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                lstResult = _labsetupRepo.GetLabReagentNameDrp2(HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }

        //Ticket no 425 labreagent Name drp3
        [HttpGet("GetLabReagentNameDrp3")]
        public JsonResult GetLabReagentNameDrp3()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                lstResult = _labsetupRepo.GetLabReagentNameDrp3(HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);

        }

        //Ticket no 425 Bind labreagent Name drp2
        [HttpGet("BindLabReagentNameDrp2")]
        public JsonResult BindLabReagentNameDrp2(long SeqId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                lstResult = _labsetupRepo.BindLabReagentNameDrp2(SeqId, HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }



        //Ticket no 425 bind labreagent name drp3

        [HttpGet("BindLabReagentNameDrp3")]
        public JsonResult BindLabReagentNameDrp3(long SeqId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                lstResult = _labsetupRepo.BindLabReagentNameDrp3(SeqId, HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }


        //Ticket no 425 uom auto pic

        [HttpGet("BindLabReagentUOMvalue")]
        public JsonResult BindLabReagentUOMvalue(long SeqId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                lstResult = _labsetupRepo.BindLabReagentUOMvalue(SeqId, HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }


        //Ticket no 425 auto pic

        [HttpGet("BindLabReagentUOMvalue2")]
        public JsonResult BindLabReagentUOMvalue2(long SeqId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                lstResult = _labsetupRepo.BindLabReagentUOMvalue2(SeqId, HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }


        //Ticket no 425  UOM3 auto pic


        [HttpGet("BindLabReagentUOMvalue3")]
        public JsonResult BindLabReagentUOMvalue3(long SeqId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                lstResult = _labsetupRepo.BindLabReagentUOMvalue3(SeqId, HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }



        [HttpGet("GetAllServiceCategory")]
        public JsonResult GetAllServiceCategory()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ServiceCategory> lstResult = new List<ServiceCategory>();
            try
            {
                lstResult = _labsetupRepo.GetAllServiceCategory(HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }



        [HttpGet("GetAllRoleName")]
        public JsonResult GetAllRoleName()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<OTSRoleName> lstResult = new List<OTSRoleName>();
            try
            {
                lstResult = _labsetupRepo.GetAllRoleName(HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }

      
        [HttpGet("OTSRoleNameuserdetails")]
        public JsonResult OTSRoleNameuserdetails(long Userseqid)
        {
            List<OTSRoleName> lstResult = new List<OTSRoleName>();
            List<OTSLogin> OTSLogins = new List<OTSLogin>();
            DataSet ds = new DataSet();
            DataTable dtResult = new DataTable();
            LoginView loginView = new LoginView();
            List<LoginView> lstuserid = new List<LoginView>();
           

            try
            {
                OTSLogins = _labsetupRepo.OTSRoleNameuserdetails(Userseqid);

            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(OTSLogins);
        }


        //Update user otsrole
        [HttpGet("GetAllRoleName1")]
        public JsonResult GetAllRoleName1()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<OTSRoleName> lstResult = new List<OTSRoleName>();
            try
            {
                lstResult = _labsetupRepo.GetAllRoleName(HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }

        [HttpGet("GetAllLabSetupTypes")]
        public JsonResult GetAllLabSetupTypes()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<LISLabSetupTypesInfo> lstResult = new List<LISLabSetupTypesInfo>();
            try
            {
                lstResult = _labsetupRepo.GetAllLabSetupTypes(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("GetAllTestPropertyByHospital")]
        public JsonResult GetAllTestPropertyByHospital()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestPropertyInfo> lstResult = new List<TestPropertyInfo>();
            try
            {
                lstResult = _labsetupRepo.GetAllTestPropertyByHospital(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("GetAllLabUnitTypes")]
        public JsonResult GetAllLabUnitTypes()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<LabUnitTypesInfo> lstResult = new List<LabUnitTypesInfo>();
            try
            {
                lstResult = _labsetupRepo.GetAllLabUnitTypes(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllSpecimen")]
        public JsonResult GetAllSpecimen()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<SpecimenInfo> lstResult = new List<SpecimenInfo>();
            try
            {
                lstResult = _labsetupRepo.GetAllSpecimen(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllContainer")]
        public JsonResult GetAllContainer()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TubecontainerInfo> lstResult = new List<TubecontainerInfo>();
            try
            {
                lstResult = _labsetupRepo.GetAllContainer(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllGender")]
        public JsonResult GetAllGender()
        {
            List<GenderMaster> lstResult = new List<GenderMaster>();
            try
            {
                lstResult = _labsetupRepo.GetAllGender();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllSampleRunCenter")]
        public JsonResult GetAllSampleRunCenter()
        {
            List<SampleRunCenterInfo> lstResult = new List<SampleRunCenterInfo>();
            try
            {
                lstResult = _labsetupRepo.GetAllSampleRunCenter();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        // used toget machine name 
        [HttpGet("GetAllMachine")]
        public JsonResult GetAllMachine()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<MachineMaster> lstResult = new List<MachineMaster>();
            try
            {
                lstResult = _labsetupRepo.GetAllMachine(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        // used toget Profile name 
        [HttpGet("GetAllProfile")]
        public JsonResult GetAllProfile(string Search)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ProfileMaster> lstResult = new List<ProfileMaster>();
            try
            {
                if (Search == null)
                {
                    Search = "";
                }
                lstResult = _labsetupRepo.GetAllProfile(HospitalID, Search);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("GetAllLabDepartmentTypes")]
        public JsonResult GetAllLabDepartmentTypes()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DepartmentMaster> lstResult = new List<DepartmentMaster>();
            try
            {
                lstResult = _labsetupRepo.GetAllLabDepartmentTypes(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllServiceUom")]
        public JsonResult GetAllServiceUom()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<LISServiceUom> lstResult = new List<LISServiceUom>();
            try
            {
                lstResult = _labsetupRepo.GetAllServiceUom(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        #region Selvendiran
        [HttpPost("SaveServiceCategory")]
        //Create Service Category by selvendiran 02-09-2021
        public JsonResult SaveServiceCategory([FromBody] ServiceCategory serviceCategory)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.IsServiceCategoryExists(serviceCategory.Category_Name, HospitalID);
                    if (isCatExists > 0)
                    {
                        serviceCategory.HospitalID = HospitalID;
                        serviceCategory.ISCommon = false;
                        int Result = _labsetupRepo.CreateNewServiceCategory(serviceCategory);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "Service Category Name Already Exists";
                    }

                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }




        //#region RK
        [HttpPost("OTSRoleName")]
        public JsonResult OTSRoleName([FromBody] OTSRoleName OTSRoleName)
        {
            string Status = "";


            TimezoneUtility timezoneUtility = new TimezoneUtility();
            string Timezoneid = HttpContext.Session.GetString("TimezoneID");
            if (Timezoneid == "" || Timezoneid == null)
                Timezoneid = "India Standard Time";
            OTSRoleName.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);

            var myComplexObject = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            List<Login> logins = myComplexObject;
            OTSRoleName.CreatedUser = HttpContext.Session.GetString("Userseqid");
            //OTSRoleName.ModifiedUser = HttpContext.Session.GetString("Userseqid");

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.OTSRoleNameExists(OTSRoleName.RoleName, HospitalID);
                    if (isCatExists > 0)
                    {
                        OTSRoleName.HospitalID = HospitalID;
                        int Result = _labsetupRepo.CreateNewOTSRoleName(OTSRoleName);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "OTSRole Name Already Exists";
                    }

                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }



        [HttpPost("CreateNewProperty")]
        //Create Lab Test Property by selvendiran 23-09-2021
        public JsonResult CreateNewProperty([FromBody] TestPropertyInfo testPropertyInfo)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.IsLISTestPropertyExists(testPropertyInfo.LISPropertyName, HospitalID);
                    if (isCatExists > 0)
                    {
                        testPropertyInfo.HospitalID = HospitalID;
                        int Result = _labsetupRepo.CreateNewProperty(testPropertyInfo);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "Units Already Exists";
                    }

                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpPost("CreateLabUnits")]
        //Create Lab Test Units by selvendiran 23-09-2021
        public JsonResult CreateLabUnits([FromBody] LabUnitTypesInfo labUnitTypesInfo)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.IsLISTestUnitExists(labUnitTypesInfo.LIS_UNITS, HospitalID);
                    if (isCatExists > 0)
                    {
                        labUnitTypesInfo.LIS_CREATEDDTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        labUnitTypesInfo.LIS_CREATEDBY = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                        labUnitTypesInfo.LIS_MODIFIEDDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        labUnitTypesInfo.LIS_MODIFIEDBY = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                        labUnitTypesInfo.LIS_HospitalID = HospitalID;
                        labUnitTypesInfo.ISCommon = false;
                        int Result = _labsetupRepo.CreateLabUnits(labUnitTypesInfo);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "UOM Already Exists";
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpPost("CreateNewSpecimen")]
        //Create Lab  Specimen by selvendiran 23-09-2021
        public JsonResult CreateNewSpecimen([FromBody] SpecimenInfo specimenInfo)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.IsSpecimenNameExists(specimenInfo.Lis_Samplename, HospitalID);
                    if (isCatExists > 0)
                    {
                        specimenInfo.Lis_HospitalID = HospitalID;
                        specimenInfo.Iscommon = false;
                        int Result = _labsetupRepo.CreateNewSpecimen(specimenInfo);

                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "Specimen Name Already Exists";
                    }

                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpPost("CreateNewTubeContainer")]
        //Create Lab  Specimen by selvendiran 23-09-2021
        public JsonResult CreateNewTubeContainer([FromBody] TubecontainerInfo tubecontainerInfo)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.IsTubeContainerExists(tubecontainerInfo.Lis_Tubename, HospitalID);
                    if (isCatExists > 0)
                    {
                        tubecontainerInfo.Lis_HospitalID = HospitalID;
                        tubecontainerInfo.Iscommon = false;
                        int Result = _labsetupRepo.CreateNewTubeContainer(tubecontainerInfo);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "Container Name Already Exists";
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }

        [HttpPost("CreateNewTestMaster")]
        //Create Lab  Specimen by selvendiran 23-09-2021
        public JsonResult CreateNewTestMaster([FromBody] TestView testView)
        {
            string Status = "";
            List<TestParameter> lstTestDetails = new List<TestParameter>();
            List<TestParameter> lstPackageTestDetails = new List<TestParameter>();
            List<TestView> lstResult = new List<TestView>();
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                long isServiceExists = _labsetupRepo.IsServiceNameExists(testView.TestName, HospitalID);
                if (isServiceExists > 0)
                {
                    DateTime ExDate = DateTime.Now;
                    DateTime EffetvieDate = GetDataformat(testView.EffectiveDate, ExDate);
                    bool isParamenter = false;
                    bool isProfile = false;
                    int ProfileId = 0;
                    int PackageId = 0;
                    bool isPackage = false;
                    if (testView.TestTypeString.Equals("Parameter"))
                        isParamenter = true;
                    else if (testView.TestTypeString.Equals("Profile"))
                    {
                        isProfile = true;
                        ProfileId = (_hospitalRepo.GetMaxProfileId(HospitalID)) + 1;

                    }
                    else if (testView.TestTypeString.Equals("Package"))
                    {
                        isPackage = true;
                        PackageId = (_hospitalRepo.GetMaxPackageId(HospitalID)) + 1;
                    }

                    if (HospitalID > 0)
                    {
                        TestInfo testInfo = new TestInfo()
                        {
                            TestName = testView.TestName,
                            TestShortCode = testView.TestShortCode,
                            TestAliasNames = testView.TestAliasNames,
                            DeptType = testView.DeptType,
                            Methodology = "",
                            Sampletype = testView.Sampletype,
                            ContainerType = testView.ContainerType,
                            TestType = testView.TestType,
                            RequiredVolume = testView.RequiredVolume,
                            Format = "",
                            IsParameter = isParamenter,
                            IsInterface = testView.IsInterface,
                            IsProfile = isProfile,
                            ProfileID = ProfileId,
                            IsPackage = isPackage,
                            PackageID = PackageId,
                            IsCalculated = testView.IsCalculated,
                            TestActive = testView.TestActive,
                            CreateDT = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            LocationsID = "",
                            ServiceId = testView.ServiceId,
                            MSERVICESCODE = "",
                            HospitalID = HospitalID.ToString(),
                            Radio_Modality = testView.Radio_Modality,
                            StaticTestID = false,
                            PrefixedTest = false,
                            Gender = testView.Gender,
                            Hemoflag = false,
                            QTY_Enable = testView.QTY_Enable,
                            RATE_Enable = testView.RATE_Enable,
                            Outsourcelab_id = 0,
                            Outsource_flag = false,
                            Period = testView.Period,
                            Is_Micro = false,
                            RefDrRate = 0,
                            PerformDrRate = 0,
                            HospitalRate = 0,
                            Printflag = false,
                            INVESTIGATIONFLAG = false,
                            Comments = "",
                            Centerflag = "",
                            Processingdays = testView.Processingdays,
                            HSN_CODE_NUMBER = "",
                            TestProperty = testView.TestProperty,
                            TestUom = testView.TestUom,
                            ContainerColor = testView.ContainerColor,
                            SampleRunAt = testView.SampleRunAt,
                            RequiredVolumeUom = testView.RequiredVolumeUom,
                            ProcedureName = testView.ProcedureName,
                            TemplateID = testView.TemplateID,
                            LabID = testView.LabID,
                            ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            ModifiedBy = HttpContext.Session.GetString("Userseqid").ToString(),
                            IsNABL = testView.IsNABL,
                            Method = testView.Method,
                            PreDocRate = true,
                            RefDocRate = testView.RefDocRate,
                            IsDoctorOnly = testView.IsDoctorOnly,
                            ServiceUom = testView.ServiceUom
                        };
                        if (testView.TestActive)
                        {
                            testInfo.EffectiveDatetime = EffetvieDate.ToString("yyyy-MM-dd " + testView.EffesctiveTime.ToString() + ":00");
                        }
                        long TestID = _labsetupRepo.CreateNewTestMaster(testInfo);
                        if (TestID > 0)
                        {
                            if (isProfile)
                            {
                                _hospitalRepo.UpdateMaxProfileId(ProfileId, HospitalID);
                                lstResult = _labsetupRepo.GetTestDeatilsByDisplayName(testView.TestAliasNames);
                                if (lstResult.Count > 0)
                                {
                                    lstTestDetails = _labsetupRepo.GetProfileTestDetailsById(lstResult[0].ProfileID, HospitalID);
                                    if (lstTestDetails.Count > 0)
                                    {
                                        for (int i = 0; i < lstTestDetails.Count; i++)
                                        {
                                            string Testname = lstTestDetails[i].TestName;
                                            string TestAliasNames = lstTestDetails[i].TestAliasNames;
                                            //TestID = _labsetupRepo.GetTestIdByTestName(Testname, HospitalId);
                                            int TestId = _labsetupRepo.GetTestIdByDisplayName(TestAliasNames, HospitalID);

                                            //TestID = Convert.ToInt32(rowaffected);
                                            List<CalculatedParamater> lstCalcFormula = _labsetupRepo.GetCalcFormulaByTestId_ProfileId(testView.ProfileID, TestId, HospitalID);
                                            if (lstCalcFormula.Count > 0)
                                            {
                                                CalculatedParamater calculatedParamater = new CalculatedParamater()
                                                {
                                                    Test_id = TestId,
                                                    Formula = lstCalcFormula[0].Formula,
                                                    ProfileID = ProfileId,
                                                    CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    ModifiedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                                                    ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                                                    HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid")),
                                                    IsActive = true
                                                };
                                                _labsetupRepo.SaveFormulaByTestId(calculatedParamater);
                                            }


                                            ProfileTest profileTest = new ProfileTest()
                                            {
                                                LIS_ProfileID = ProfileId,
                                                LIS_TestID = Convert.ToInt32(TestId),
                                                LIS_DISPLAYORDER = lstTestDetails[i].LIS_DISPLAYORDER,
                                                LIS_ProfileCreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                LIS_CreateUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                LIS_TestRatioAmtCommon = 0,
                                                LIS_TestRatioAmtRefDr = 0,
                                                LIS_TestRatioAmtRefLab = 0,
                                                LIS_TestRatioAmtSPL = 0,
                                                LIS_ProfileActiveFrom = timezoneUtility.GetDateBytimezone(Timezoneid),
                                                HospitalID = HospitalID
                                            };
                                            bool IsSuccess = _labsetupRepo.InsertProfileTest(profileTest);

                                        }
                                    }
                                }
                            }
                            if (isPackage)
                            {
                                _hospitalRepo.UpdateMaxPackageId(PackageId, HospitalID);
                                lstResult = _labsetupRepo.GetTestDeatilsByDisplayName(testView.TestAliasNames);
                                if (lstResult.Count > 0)
                                {
                                    lstPackageTestDetails = _labsetupRepo.GetPackageTestDetailsById(lstResult[0].PackageID, HospitalID);
                                }
                                //Timezoneid = HttpContext.Session.GetString("TimezoneID");
                                //if (Timezoneid == "" || Timezoneid == null)
                                //    Timezoneid = "India Standard Time";
                                //TimezoneUtility timezoneUtility = new TimezoneUtility();
                                if (lstPackageTestDetails.Count() > 0)
                                {
                                    int PackageID = PackageId;
                                    decimal PackageAmt = lstPackageTestDetails[0].OPRate;
                                    string DiscountType = lstPackageTestDetails[0].PackageDiscountType;
                                    decimal DiscountAmt = lstPackageTestDetails[0].PackageDiscountAmt;
                                    decimal AdjustedAmt = lstPackageTestDetails[0].PackageAdjustedAmt;
                                    decimal PackageTotAmt = lstPackageTestDetails[0].PackageTotalAmt;

                                    string OPDiscountType = lstPackageTestDetails[0].OPPackageDiscountType;
                                    decimal OPDiscountAmt = lstPackageTestDetails[0].PackageDiscountAmt;
                                    decimal OPAdjustedAmt = lstPackageTestDetails[0].PackageAdjustedAmt;
                                    decimal OPPackageTotAmt = lstPackageTestDetails[0].PackageTotalAmt;

                                    bool UpdateAmt = _labsetupRepo.UpdatePackageAmt(PackageID, HospitalID, PackageAmt, DiscountType,
                                        DiscountAmt, AdjustedAmt, PackageTotAmt, OPPackageTotAmt, OPDiscountType, OPDiscountAmt, OPAdjustedAmt);
                                    //bool IsPackageExists = _labsetupRepo.IsPackageIdExistsInPackageTest(PackageID, HospitalID);
                                    //if (IsPackageExists)
                                    //{
                                    //    bool IsDelete = _labsetupRepo.DeletePackageTestById(PackageID, HospitalID);
                                    //}
                                    for (int i = 0; i < lstPackageTestDetails.Count(); i++)
                                    {
                                        int TestId = Convert.ToInt32(lstPackageTestDetails[i].TestId);
                                        PackageTest packageTest = new PackageTest()
                                        {

                                            LIS_PackageID = PackageId,
                                            LIS_TestID = TestId,
                                            LIS_DISPLAYORDER = lstPackageTestDetails[i].LIS_DISPLAYORDER,
                                            LIS_PackageCreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                            LIS_CreateUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            LIS_TestRatioAmtCommon = 0,
                                            LIS_TestRatioAmtRefDr = 0,
                                            LIS_TestRatioAmtRefLab = 0,
                                            LIS_TestRatioAmtSPL = 0,
                                            LIS_ProfileActiveFrom = timezoneUtility.GetDateBytimezone(Timezoneid),
                                            HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"))
                                        };
                                        bool IsSuccess = _labsetupRepo.InsertPackageTest(packageTest);
                                    }
                                }

                            }
                            TestRateInfo testRateInfo = new TestRateInfo()
                            {
                                TestId = TestID,
                                TestRateCommon = 0,
                                OPRate = testView.OPRate,
                                IPRate = testView.IPRate,
                                TestRateRefLab = 0,
                                TestRateRefDr = 0,
                                TestRateSPL = 0,
                                RateCommonCreatDt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                RateRefLabCreateDt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                RateRefDrCreateDt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                RateRefSPLCreateDt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                Isactive = true,
                                CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                ModUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                TestParameterActiveFrom = DateTime.Now.ToString("yyyy-MM-dd"),
                                LocationID = "",
                                MSERVICESCODE = "",
                                Mainlocationid = "",
                                ServiceId = testView.ServiceId,
                                HospitalID = HospitalID,
                                RefDoctorAmt = testView.RefDoctorAmt,
                                PreDoctorAmt = testView.PreDoctorAmt,
                                HospitalRate = testView.HospitalRate
                            };

                            int Result = _labsetupRepo.CreateNewTestParameterRate(testRateInfo);
                            if (Result > 0)
                            {
                                Status = "Save Success";
                                if (testView.ComboArray != null)
                                {
                                    if (testView.ComboArray.Length > 0)
                                    {
                                        for (int count = 0; count < testView.ComboArray.Length; count++)
                                        {
                                            ComboMasterInfo comboMasterInfo = new ComboMasterInfo()
                                            {
                                                ComboName = testView.ComboArray[count].ComboName,
                                                IsDefault = testView.ComboArray[count].IsDefault,
                                                Testid = TestID,
                                                CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                                ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                                CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                ModifiedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                HospitalID = HospitalID
                                            };
                                            Result = _labsetupRepo.CreateNewComboMaster(comboMasterInfo);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    Status = "Preferred Name Already Exists";
                }

            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
                _errorlog.WriteErrorLog(ErrorMsg);
                Status = "Logical Error";
            }
            return Json(Status);
        }
        [HttpPost("CreateServiceUom")]
        //Create Service Uom by habib 13-06-2022
        public JsonResult CreateServiceUom([FromBody] LISServiceUom lisServiceUom)
        {
            string Status = "";
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    lisServiceUom.LIS_CREATEDDTM = timezoneUtility.Gettimezone(Timezoneid);
                    lisServiceUom.LIS_CREATEDBY = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                    lisServiceUom.LIS_HospitalID = HospitalID;
                    lisServiceUom.ISCommon = false;

                    long isCatExists = _labsetupRepo.IsLISServiceUomExists(lisServiceUom.LIS_UNITS, HospitalID);
                    if (isCatExists > 0)
                    {
                        int Result = _labsetupRepo.CreateServiceUom(lisServiceUom);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "UOM Already Exists";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }
        [HttpPost("UpdateServiceUom")]
        //Update Service Uom by habib 13-06-2022
        public JsonResult UpdateServiceUom([FromBody] LISServiceUom lisServiceUom)
        {
            string Status = "";
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    lisServiceUom.LIS_MODIFIEDDTTM = timezoneUtility.Gettimezone(Timezoneid);
                    lisServiceUom.LIS_MODIFIEDBY = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                    lisServiceUom.LIS_HospitalID = HospitalID;
                    lisServiceUom.ISCommon = false;

                    long isCatExists = _labsetupRepo.IsLISServiceUomExists(lisServiceUom.LIS_UNITS, HospitalID);
                    if (isCatExists > 0)
                    {
                        Status = "UOM Not Exists";
                    }
                    else
                    {
                        int Result = _labsetupRepo.UpdateServiceUom(lisServiceUom);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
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
        #endregion
        [HttpGet("TestNameFreeSearch")]
        public JsonResult TestNameFreeSearch(string SearchTearm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<string> lstResult = new List<string>();
            try
            {
                lstResult = _labsetupRepo.TestNameFreeSearch(SearchTearm, HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
        [HttpGet("TestAliasNamesFreeSearch")]
        public JsonResult TestAliasNamesFreeSearch(string SearchTearm, string ServiceName)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<string> lstResult = new List<string>();
            try
            {
                lstResult = _labsetupRepo.TestAliasNamesFreeSearch(SearchTearm, HospitalID, ServiceName);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
        [HttpGet("TestShortCodeFreeSearch")]
        public JsonResult TestShortCodeFreeSearch(string SearchTearm, string ServiceName)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<string> lstResult = new List<string>();
            try
            {
                lstResult = _labsetupRepo.TestShortCodeFreeSearch(SearchTearm, HospitalID, ServiceName);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
        [HttpPost("CreateNewLisTestUOM")]
        //Create Lab Test Property by selvendiran 23-09-2021
        public JsonResult CreateNewLisTestUOM([FromBody] TestUom testUom)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.IsTestUomExists(testUom.TestUomName, HospitalID);
                    if (isCatExists > 0)
                    {
                        testUom.HospitalID = HospitalID;
                        testUom.ISCommon = false;
                        int Result = _labsetupRepo.CreateNewLisTestUOM(testUom);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "UOM Already Exists";
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpGet("GetTestUomByHospital")]
        public JsonResult GetTestUomByHospital()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestUom> lstResult = new List<TestUom>();
            try
            {
                lstResult = _labsetupRepo.GetTestUomByHospital(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllServiceMasterByHospitalID")]
        public JsonResult GetAllServiceMasterByHospitalID(string ServiceName)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                lstResult = _labsetupRepo.GetAllServiceMasterByHospitalID(HospitalID, ServiceName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetTestDeatilsByTestId")]
        public JsonResult GetTestDeatilsByTestId(long TestId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                lstResult = _labsetupRepo.GetTestDeatilsByTestId(TestId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("UpdateTestMaster")]
        //Create Lab  Specimen by selvendiran 23-09-2021
        public JsonResult UpdateTestMaster([FromBody] TestView testView)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                DateTime ExDate = DateTime.Now;
                DateTime EffetvieDate = GetDataformat(testView.EffectiveDate, ExDate);
                bool isParamenter = false;
                bool isProfile = false;
                bool isPackage = false;
                int ProfileId = 0;
                if (testView.TestTypeString.Equals("Parameter"))
                    isParamenter = true;
                else if (testView.TestTypeString.Equals("Profile"))
                {
                    isProfile = true;
                    ProfileId = _labsetupRepo.GetProfileIdByTestId(testView.TestId, HospitalID);
                }
                else if (testView.TestTypeString.Equals("Package"))
                    isPackage = true;
                if (HospitalID > 0)
                {
                    TestInfo testInfo = new TestInfo()
                    {
                        TestName = testView.TestName,
                        TestShortCode = testView.TestShortCode,
                        TestAliasNames = testView.TestAliasNames,
                        DeptType = testView.DeptType,
                        Methodology = "",
                        Sampletype = testView.Sampletype,
                        ContainerType = testView.ContainerType,
                        TestType = testView.TestType,
                        RequiredVolume = testView.RequiredVolume,
                        Format = "",
                        IsParameter = isParamenter,
                        IsInterface = testView.IsInterface,
                        IsProfile = isProfile,
                        ProfileID = ProfileId,
                        IsPackage = isPackage,
                        PackageID = 0,
                        IsCalculated = testView.IsCalculated,
                        TestActive = testView.TestActive,
                        CreateDT = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        LocationsID = "",
                        ServiceId = testView.ServiceId,
                        MSERVICESCODE = "",
                        HospitalID = HospitalID.ToString(),
                        Radio_Modality = testView.Radio_Modality,
                        StaticTestID = false,
                        PrefixedTest = false,
                        Gender = testView.Gender,
                        Hemoflag = false,
                        QTY_Enable = testView.QTY_Enable,
                        RATE_Enable = testView.RATE_Enable,
                        Outsourcelab_id = 0,
                        Outsource_flag = false,
                        Period = testView.Period,
                        Is_Micro = false,
                        RefDrRate = 0,
                        PerformDrRate = 0,
                        HospitalRate = 0,
                        Printflag = false,
                        INVESTIGATIONFLAG = false,
                        Comments = "",
                        Centerflag = "",
                        Processingdays = testView.Processingdays,
                        HSN_CODE_NUMBER = "",
                        TestProperty = testView.TestProperty,
                        TestUom = testView.TestUom,
                        ContainerColor = testView.ContainerColor,
                        SampleRunAt = testView.SampleRunAt,
                        RequiredVolumeUom = testView.RequiredVolumeUom,
                        TestId = testView.TestId,
                        ProcedureName = testView.ProcedureName,
                        LabID = testView.LabID,
                        ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        ModifiedBy = HttpContext.Session.GetString("Userseqid").ToString(),
                        IsNABL = testView.IsNABL,
                        Method = testView.Method,
                        PreDocRate = true,
                        RefDocRate = testView.RefDocRate,
                        IsDoctorOnly = testView.IsDoctorOnly,
                        ServiceUom = testView.ServiceUom
                    };
                    if (testView.TestActive)
                    {
                        testInfo.EffectiveDatetime = EffetvieDate.ToString("yyyy-MM-dd " + testView.EffesctiveTime.ToString() + ":00");
                    }
                    long TestID = _labsetupRepo.UpdateTestMaster(testInfo);
                    if (TestID > 0)
                    {
                        int Result = _labsetupRepo.UpdateTestRate(testView.OPRate, testView.IPRate, testView.TestId,
                            testView.RefDoctorAmt, testView.PreDoctorAmt, testView.HospitalRate);
                        if (Result > 0)
                        {
                            Status = "Updated Successfully";
                            if (testView.ComboArray != null)
                            {
                                if (testView.ComboArray.Length > 0)
                                {
                                    long DeleteCombo = _labsetupRepo.DeleteComboMaster(testView.TestId);
                                    for (int count = 0; count < testView.ComboArray.Length; count++)
                                    {
                                        ComboMasterInfo comboMasterInfo = new ComboMasterInfo()
                                        {
                                            ComboName = testView.ComboArray[count].ComboName,
                                            IsDefault = testView.ComboArray[count].IsDefault,
                                            Testid = testView.TestId,
                                            CreatedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                            ModifiedDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                            CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            ModifiedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            HospitalID = HospitalID
                                        };
                                        Result = _labsetupRepo.CreateNewComboMaster(comboMasterInfo);
                                    }
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
                _errorlog.WriteErrorLog(ErrorMsg);
                Status = "Logical Error";
            }
            return Json(Status);
        }

        [HttpGet("GetAllServiceMasterBySearch")]
        public JsonResult GetAllServiceMasterBySearch(string Search, string Service)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                if (!string.IsNullOrWhiteSpace(Search))
                {
                    lstResult = _labsetupRepo.GetAllServiceMasterBySearch(HospitalID, Search, Service);
                }
                else
                {
                    lstResult = _labsetupRepo.GetAllServiceMasterByHospitalID(HospitalID, Service);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetTestDeatilsByDisplayName")]
        public JsonResult GetTestDeatilsByDisplayName(string DisplayName)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                lstResult = _labsetupRepo.GetTestDeatilsByDisplayName(DisplayName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetModalityMasterByHospitalID")]
        public JsonResult GetModalityMasterByHospitalID(string ServiceName)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ModalityMasterInfo> lstResult = new List<ModalityMasterInfo>();
            try
            {
                lstResult = _labsetupRepo.GetModalityMasterByHospitalID(HospitalID, ServiceName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("AddNewModalityMaster")]
        public JsonResult AddNewModalityMaster([FromBody] ModalityMasterInfo modalityMasterInfo)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.IsModalityExists(modalityMasterInfo.Modality, HospitalID, modalityMasterInfo.ServiceName);
                    if (isCatExists > 0)
                    {
                        modalityMasterInfo.HospitalID = HospitalID;
                        modalityMasterInfo.IsCommon = false;
                        modalityMasterInfo.IsOtherServiceCommon = false;
                        int Result = _labsetupRepo.AddNewModalityMaster(modalityMasterInfo);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "Modality Already Exists";
                    }

                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpGet("GetRadiologyProcByHospital")]
        public JsonResult GetRadiologyProcByHospital(string ServiceName)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<RadiologyProcedureInfo> lstResult = new List<RadiologyProcedureInfo>();
            try
            {
                lstResult = _labsetupRepo.GetRadiologyProcByHospital(HospitalID, ServiceName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("CreateNewRadiologyProc")]
        //Create Radiology Procedure Test Property by selvendiran 23-09-2021
        public JsonResult CreateNewRadiologyProc([FromBody] RadiologyProcedureInfo radiology)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.IsRadiologyProcExists(radiology.ProcedureName, HospitalID);
                    if (isCatExists > 0)
                    {
                        radiology.HospitalID = HospitalID;
                        radiology.Iscommon = false;
                        int Result = _labsetupRepo.CreateNewRadiologyProc(radiology);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "Procedure Already Exists";
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpGet("GetAllClinic")]
        public JsonResult GetAllClinic()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ClinicMaster> lstResult = new List<ClinicMaster>();
            try
            {
                lstResult = _patientRepo.GetClinicByHospitalID(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("ServiceFreeSearch")]
        public JsonResult ServiceFreeSearch(string SearchTearm, string ServiceName)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<string> lstResult = new List<string>();
            try
            {
                lstResult = _labsetupRepo.ServiceFreeSearch(SearchTearm, HospitalID, ServiceName);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllDepartmentTypes")]
        public JsonResult GetAllDepartmentTypes()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DepartmentMaster> lstResult = new List<DepartmentMaster>();
            try
            {
                lstResult = _labsetupRepo.GetAllDepartmentTypes(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetComboMasterByTestid")]
        public JsonResult GetComboMasterByTestid(long Testid)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ComboInfo> lstResult = new List<ComboInfo>();
            try
            {
                lstResult = _labsetupRepo.GetComboMasterByTestid(Testid, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("CreateNewMethodMaster")]
        //Create Lab Test Property by selvendiran 23-09-2021
        public JsonResult CreateNewMethodMaster([FromBody] MethodInfo methodInfo)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.IsMethodExists(methodInfo.MethodName, HospitalID);
                    if (isCatExists > 0)
                    {
                        methodInfo.HospitalID = HospitalID;
                        methodInfo.IsCommon = false;
                        int Result = _labsetupRepo.CreateNewMethodMaster(methodInfo);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "Method Already Exists";
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpGet("GetMethodByHospital")]
        public JsonResult GetMethodByHospital()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<MethodInfo> lstResult = new List<MethodInfo>();
            try
            {
                lstResult = _labsetupRepo.GetMethodByHospital(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetContainerMappingColor")]
        public JsonResult GetContainerMappingColor(int Container)
        {
            string Result = "";
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));

            try
            {
                Result = _labsetupRepo.GetContainerMappingColor(Container, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpGet("GetPickListTypeMaster")]
        public JsonResult GetPickListTypeMaster(int Container)
        {
            List<PickListTypeMaster> lstResult = new List<PickListTypeMaster>();
            try
            {
                lstResult = _labsetupRepo.GetPickListTypeMaster();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        //[HttpGet("GetTestIdByPickListTypeMaster")]
        //public JsonResult GetTestIdByPickListTypeMaster()
        //{
        //    List<TestView> lstResult = new List<TestView>();
        //    try
        //    {
        //        lstResult = _labsetupRepo.GetTestIdByPickListTypeMaster();
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return Json(lstResult);
        //}
        #region Habib
        [HttpGet("GetAllTestList")]
        public JsonResult GetAllTestList()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                lstResult = _labsetupRepo.GetAllTestList(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllPackTestList")]
        public JsonResult GetAllPackTestList()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                lstResult = _labsetupRepo.GetAllPackTestList(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        //Ticket no 425 edit btn 
        [HttpGet("GetLabReagentmappingBySeqId")]

        public List<LabReagentMapping> GetLabReagentmappingBySeqId(long TestId, long ClinicID)
        {
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                lstResult = _labsetupRepo.GetLabReagentmappingBySeqId(TestId, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        ////Ticket no 425 edit btn 
        //[HttpGet("GetLabReagentmappingByClinicID")]

        //public List<LabReagentMapping> GetLabReagentmappingByClinicID(long TestId, long ClinicID)
        //{
        //    List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
        //    try
        //    {
        //        lstResult = _labsetupRepo.GetLabReagentmappingByClinicID(TestId, ClinicID);
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return lstResult;
        //}




        [HttpGet("GetTestDetailsById")]
        public JsonResult GetTestDetailsById(int ProfileId, int TestId)
        {
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetTestDetailsById(ProfileId, TestId, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("SaveProfile")]
        public JsonResult SaveProfile([FromBody] ProfileTest[] profileTests)
        {
            string sb = "";
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            //int ProfileId = 0;
            string Timezoneid = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                //ProfileId = _labsetupRepo.GetProfileIdByTestId(testParameter.TestId);
                if (profileTests.Length > 0)
                {
                    int ProfileID = profileTests[0].LIS_ProfileID;
                    bool IsProfileExists = _labsetupRepo.IsProfileIdExistsInProfileTest(ProfileID, HospitalID);
                    if (IsProfileExists)
                    {
                        bool IsDelete = _labsetupRepo.DeleteProfileTestById(ProfileID, HospitalID);
                        //for (int i = 0; i < profileTests.Length; i++)
                        //{
                        //    ProfileTest profileTest = new ProfileTest()
                        //    {
                        //        LIS_ProfileID = profileTests[i].LIS_ProfileID,
                        //        LIS_TestID = profileTests[i].LIS_TestID,
                        //        LIS_DISPLAYORDER = profileTests[i].LIS_DISPLAYORDER,
                        //        LIS_ProfileCreatDt = timezoneUtility.Gettimezone(Timezoneid),
                        //        LIS_ModUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        //        LIS_TestRatioAmtCommon = 0,
                        //        LIS_TestRatioAmtRefDr = 0,
                        //        LIS_TestRatioAmtRefLab = 0,
                        //        LIS_TestRatioAmtSPL = 0,
                        //        LIS_ProfileActiveFrom = timezoneUtility.GetDateBytimezone(Timezoneid),
                        //        HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"))
                        //    };
                        //    bool IsSuccess = _labsetupRepo.UpdateProfileTest(profileTest);
                        //}
                    }
                    for (int i = 0; i < profileTests.Length; i++)
                    {
                        ProfileTest profileTest = new ProfileTest()
                        {
                            LIS_ProfileID = profileTests[i].LIS_ProfileID,
                            LIS_TestID = profileTests[i].LIS_TestID,
                            LIS_DISPLAYORDER = profileTests[i].LIS_DISPLAYORDER,
                            LIS_ProfileCreatDt = timezoneUtility.Gettimezone(Timezoneid),
                            LIS_CreateUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            LIS_TestRatioAmtCommon = 0,
                            LIS_TestRatioAmtRefDr = 0,
                            LIS_TestRatioAmtRefLab = 0,
                            LIS_TestRatioAmtSPL = 0,
                            LIS_ProfileActiveFrom = timezoneUtility.GetDateBytimezone(Timezoneid),
                            HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"))
                        };
                        bool IsSuccess = _labsetupRepo.InsertProfileTest(profileTest);
                    }

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json("Success");
        }
        [HttpPost("SaveFormulaByTestId")]
        //public JsonResult SaveFormulaByTestId([FromBody] CalculatedParamater calculatedParamater)
        public JsonResult SaveFormulaByTestId(int TestId, string Formula, int ProfileID)
        {
            bool result = false;
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            string Timezoneid = "";
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";

                if (TestId != 0 && ProfileID != 0)
                {
                    CalculatedParamater calculatedParamater = new CalculatedParamater()
                    {
                        Test_id = TestId,
                        Formula = Formula,
                        ProfileID = ProfileID,
                        CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        ModifiedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                        CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                        ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                        HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid")),
                        IsActive = true
                    };

                    bool IsExists = _labsetupRepo.IsCalcExistsByTestId_ProfileID(ProfileID, TestId, HospitalID);
                    if (IsExists)
                    {
                        if (Formula == null || Formula == "")
                        {
                            calculatedParamater.IsActive = false;
                        }
                        result = _labsetupRepo.UpdateFormulaByTestId_ProfileId(calculatedParamater);
                    }
                    else
                    {
                        if (Formula != null && Formula != "")
                        {
                            result = _labsetupRepo.SaveFormulaByTestId(calculatedParamater);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(result);
        }
        [HttpGet("IsCalcExistsByTestId_ProfileID")]
        public JsonResult IsCalcExistsByTestId_ProfileID(int ProfileID, int TestId)
        {
            bool IsExists = false;
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                IsExists = _labsetupRepo.IsCalcExistsByTestId_ProfileID(ProfileID, TestId, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(IsExists);
        }
        [HttpGet("GetProfileTestDetailsById")]
        public JsonResult GetProfileTestDetailsById(int ProfileId)
        {
            //List<ProfileTest> lstProfileTest = new List<ProfileTest>();
            List<TestParameter> lstTestDetails = new List<TestParameter>();

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstTestDetails = _labsetupRepo.GetProfileTestDetailsById(ProfileId, HospitalID);
                if(lstTestDetails.Count==0)
                {
                    lstTestDetails = _labsetupRepo.GetAllTestListByDeparmentType(ProfileId, HospitalID);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstTestDetails);
        }
        [HttpGet("GetCalcFormulaByTestId_ProfileId")]
        public JsonResult GetCalcFormulaByTestId_ProfileId(int ProfileId, int TestId)
        {
            List<CalculatedParamater> lstCalcFormula = new List<CalculatedParamater>();
            List<CalculatedParamater> lstFormula = new List<CalculatedParamater>();

            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstCalcFormula = _labsetupRepo.GetCalcFormulaByTestId_ProfileId(ProfileId, TestId, HospitalID);
                if (lstCalcFormula.Count > 0)
                {
                    DataSet ds = new DataSet();
                    using (StringReader stringReader = new StringReader(lstCalcFormula[0].Formula.ToString()))
                    {
                        ds = new DataSet();
                        ds.ReadXml(stringReader);
                    }
                    DataTable dt = ds.Tables[0];

                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string formula = dt.Rows[i].ItemArray[0].ToString();
                        string FormulaTestId = "";
                        string TestName = "";
                        if (formula != "")
                        {
                            if (IsDigitsOnly(formula))
                            {
                                TestName = formula;
                                List<TestView> testViews = _labsetupRepo.GetTestDetailsByTestID(Convert.ToInt32(formula));
                                if (testViews.Count > 0)
                                {
                                    formula = testViews[0].TestName;
                                }
                            }
                        }

                        CalculatedParamater calculatedParamater = new CalculatedParamater()
                        {
                            Formula = formula,
                            TestName = TestName
                        };

                        lstFormula.Add(calculatedParamater);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstFormula);
        }
        [HttpGet("IsTestExistInFormula")]
        public JsonResult IsTestExistInFormula(int ProfileId, int TestId)
        {
            List<CalculatedParamater> lstCalcFormula = new List<CalculatedParamater>();
            List<CalculatedParamater> lstFormula = new List<CalculatedParamater>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstCalcFormula = _labsetupRepo.GetFormulaByProfileId(ProfileId, HospitalID);
                if (lstCalcFormula.Count > 0)
                {
                    for (int f = 0; f < lstCalcFormula.Count; f++)
                    {
                        DataSet ds = new DataSet();
                        using (StringReader stringReader = new StringReader(lstCalcFormula[f].Formula.ToString()))
                        {
                            ds = new DataSet();
                            ds.ReadXml(stringReader);
                        }
                        DataTable dt = ds.Tables[0];

                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            string formula = dt.Rows[i].ItemArray[0].ToString();
                            string TestName = "";
                            if (formula != "")
                            {
                                if (IsDigitsOnly(formula))
                                {
                                    int FormulaTestId = Convert.ToInt32(formula);
                                    if (FormulaTestId == TestId)
                                    {
                                        List<TestView> testViews = _labsetupRepo.GetTestDetailsByTestID(lstCalcFormula[f].Test_id);
                                        if (testViews.Count > 0)
                                        {
                                            TestName = testViews[0].TestName;
                                        }
                                        CalculatedParamater calculatedParamater = new CalculatedParamater()
                                        {
                                            TestName = TestName
                                        };
                                        lstFormula.Add(calculatedParamater);
                                    }
                                }
                            }
                            if (lstFormula.Count > 0)
                            {
                                break;
                            }
                        }
                        if (lstFormula.Count > 0)
                        {
                            break;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            return Json(lstFormula);
        }
        private bool IsDigitsOnly(string str)
        {
            foreach (char c in str)
            {
                if (c < '0' || c > '9')
                    return false;
            }

            return true;
        }
        [HttpGet("GetProfileListByHospitalId")]
        public JsonResult GetProfileListByHospitalId(string Search)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ProfileMaster> lstResult = new List<ProfileMaster>();
            try
            {
                if (Search == null)
                {
                    Search = "";
                }
                lstResult = _labsetupRepo.GetProfileListByHospitalId(HospitalID, Search);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        #endregion

        #region Abdullah

        [HttpGet("GetTestDetailsByTestID")]
        public JsonResult GetTestDetailsByTestID(long TestID)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                lstResult = _labsetupRepo.GetTestDetailsByTestID(TestID);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("CreateNewReferenceValue")]
        public int CreateNewReferenceValue([FromBody] ReferenceValue referenceValue)
        {
            int retValue = 0;
            try
            {
                if (referenceValue.ReferenceValuesMapping.Length > 0)
                {
                    long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                    for (int i = 0; i < referenceValue.ReferenceValuesMapping.Length; i++)
                    {
                        ReferenceValueMappings referenceValueMappings = new ReferenceValueMappings();
                        referenceValueMappings.IsActive = true;
                        referenceValueMappings.LIMM_ID = referenceValue.ReferenceValuesMapping[i].LIMM_ID;
                        referenceValueMappings.LIR_CREATEDDTTM = DateTime.Now;
                        referenceValueMappings.LIR_CREATEDBY = HttpContext.Session.GetString("Userseqid");
                        referenceValueMappings.LIS_TESTID = referenceValue.ReferenceValuesMapping[i].LIS_TESTID;
                        referenceValueMappings.LIS_GENDER = referenceValue.ReferenceValuesMapping[i].LIS_GENDER;
                        referenceValueMappings.LIR_RESULTVALUE = referenceValue.ReferenceValuesMapping[i].LIR_RESULTVALUE;
                        referenceValueMappings.Comments = referenceValue.ReferenceValuesMapping[i].Comments;
                        referenceValueMappings.RefComments = referenceValue.ReferenceValuesMapping[i].RefComments;
                        referenceValueMappings.LIR_CONDITION1 = referenceValue.ReferenceValuesMapping[i].LIR_CONDITION1;
                        referenceValueMappings.LIR_VALUE1 = referenceValue.ReferenceValuesMapping[i].LIR_VALUE1;
                        referenceValueMappings.LIR_AGEVALUE1 = referenceValue.ReferenceValuesMapping[i].LIR_AGEVALUE1;
                        referenceValueMappings.LIR_LOGIC1 = referenceValue.ReferenceValuesMapping[i].LIR_LOGIC1;
                        referenceValueMappings.LIR_CONDITION2 = referenceValue.ReferenceValuesMapping[i].LIR_CONDITION2;
                        referenceValueMappings.LIR_VALUE2 = referenceValue.ReferenceValuesMapping[i].LIR_VALUE2;
                        referenceValueMappings.LIR_AGEVALUE2 = referenceValue.ReferenceValuesMapping[i].LIR_AGEVALUE2;
                        referenceValueMappings.LIR_REFFERENCENAME = referenceValue.ReferenceValuesMapping[i].LIR_REFFERENCENAME;
                        referenceValueMappings.LIR_LocationID = referenceValue.ReferenceValuesMapping[i].LIR_LocationID;
                        referenceValueMappings.LIR_MINIMUM_VALUE_CONDITION = referenceValue.ReferenceValuesMapping[i].LIR_MINIMUM_VALUE_CONDITION;
                        referenceValueMappings.LIR_MINIMUM_VALUE = referenceValue.ReferenceValuesMapping[i].LIR_MINIMUM_VALUE;
                        referenceValueMappings.LIR_MAXIMUM_VALUE_CONDITION = referenceValue.ReferenceValuesMapping[i].LIR_MAXIMUM_VALUE_CONDITION;
                        referenceValueMappings.LIR_MAXIMUM_VALUE = referenceValue.ReferenceValuesMapping[i].LIR_MAXIMUM_VALUE;
                        referenceValueMappings.Abnormal_Result_Value_lower = referenceValue.ReferenceValuesMapping[i].Abnormal_Result_Value_lower;
                        referenceValueMappings.Critical_Result_Value_lower = referenceValue.ReferenceValuesMapping[i].Critical_Result_Value_lower;
                        referenceValueMappings.Highly_Critical_Result_Value_lower = referenceValue.ReferenceValuesMapping[i].Highly_Critical_Result_Value_lower;
                        referenceValueMappings.Abnormal_Result_Value = referenceValue.ReferenceValuesMapping[i].Abnormal_Result_Value;
                        referenceValueMappings.Critical_Result_Value = referenceValue.ReferenceValuesMapping[i].Critical_Result_Value;
                        referenceValueMappings.Highly_Critical_Result_Value = referenceValue.ReferenceValuesMapping[i].Highly_Critical_Result_Value;
                        referenceValueMappings.LowerComments = referenceValue.ReferenceValuesMapping[i].LowerComments;
                        referenceValueMappings.HigherComments = referenceValue.ReferenceValuesMapping[i].HigherComments;
                        referenceValueMappings.IsLowerComments = referenceValue.ReferenceValuesMapping[i].IsLowerComments;

                        retValue = _labsetupRepo.CreateNewReferenceValue(referenceValueMappings, Hospitalid);
                    }
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        [HttpGet("GetReferenceValueByTestID")]
        public List<ReferenceValueMappings> GetReferenceValueByTestID(long TestID, string Gender)
        {
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetReferenceValueByTestID(TestID, Gender, Hospitalid);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetPickListTestNameByHospitalId")]
        public List<TestView> GetPickListTestNameByHospitalId(string Search)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPickListTestNameByHospitalId(Hospitalid, Search);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetPickListTestNameByHospita")]
        public List<TestView> GetPickListTestNameByHospita()
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPickListTestNameByHospita(Hospitalid);
                ViewBag.TestName = lstResult;
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }
        [HttpPost("CreateNewPickListDetails")]
        public int CreateNewPickListDetails([FromBody] PickList pickList)
        {
            int retValue = 0;
            long PickListId = 0;

            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                retValue = _labsetupRepo.CreateNewPickListDetails(Hospitalid, pickList);
                //PickListId = retValue;
                //for (int i =0; i< pickList.pickListTestMappings.Length; i++)
                //{
                //    PickListTestMappings pickListTestMappings = new PickListTestMappings();
                //    {


                //        pickList.LIS_PICKLIST_TESTID = pickList.pickListTestMappings[i].TestId;
                //        
                //        retValue= _labsetupRepo.CreateNewPickListTestMappings(PickListId, pickList );
                //        ;

                //    }


                //}

            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return retValue;
        }
        [HttpGet("GetPickListByHospitalId")]
        public List<PickList> GetPickListByHospitalId()
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPickListByHospitalId(Hospitalid);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }


        [HttpGet("GetPickListDetailsById")]
        public List<PickList> GetPickListDetailsById(long pickListId)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPickListDetailsById(Hospitalid, pickListId);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }

        [HttpPost("UpdateNewPickListDetails")]
        public int UpdateNewPickListDetails([FromBody] PickList pickList)
        {
            int retValue = 0;

            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                retValue = _labsetupRepo.UpdateNewPickListDetails(Hospitalid, pickList);
                //for (int i = 0; i < pickList.pickListTestMappings.Length; i++)
                //{
                //    PickListTestMappings pickListTestMappings = new PickListTestMappings();
                //    {

                //        pickList.LIS_PICKLIST_TESTID = pickList.pickListTestMappings[i].TestId;
                //        pickList.IsActive = true;
                //        retValue = _labsetupRepo.UpdateNewPickListDetails(Hospitalid, pickList);

                //    }


                //}

            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return retValue;
        }

        [HttpGet("GetPickListNameDetails")]
        public List<PickList> GetPickListNameDetails(string Search, string TestName)
        {
            List<PickList> lstResult = new List<PickList>();

            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPickListNameDetails(Hospitalid, Search, TestName);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetPickListNameDetailsByTestID")]
        public List<PickList> GetPickListNameDetailsByTestID(long TestID)
        {
            List<PickList> lstResult = new List<PickList>();

            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPickListNameDetailsByTestID(Hospitalid, TestID);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetPickDetailsBySearch")]
        public List<PickList> GetPickDetailsBySearch(string Search)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPickDetailsBySearch(Hospitalid, Search);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }


        [HttpGet("GetPickListExistsDetails")]
        public List<PickList> GetPickListExistsDetails(string Name, string TestId)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPickListExistsDetails(Name, TestId);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetPickListDeatilsBySearch")]

        public List<PickList> GetPickListDeatilsBySearch(string PickList)
        {
            List<PickList> lstResult = new List<PickList>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPickDetailsBySearch(Hospitalid, PickList);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;


        }

        [HttpGet("GetRefDetailsByTestId")]
        public List<ReferenceValueMappings> GetRefDetailsByTestId(long TestId, string MachineId)
        {
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                int Machine = Convert.ToInt32(MachineId);
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetRefDetailsByTestId(Hospitalid, TestId, Machine);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetRefNewDetailsByWithoutMacID")]
        public List<ReferenceValueMappings> GetRefNewDetailsByWithoutMacID(long TestId)
        {
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetRefNewDetailsByWithoutMacID(Hospitalid, TestId);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetRefDetailsByRefId")]
        public List<ReferenceValueMappings> GetRefDetailsByRefId(long RefId)
        {
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetRefDetailsByRefId(Hospitalid, RefId);
                if (lstResult.Count > 0)
                {
                    if (lstResult[0].LowerComments != null)
                    {
                        //lstResult[0].LowerComments = lstResult[0].LowerComments.Replace("&lt;", "<");
                        //lstResult[0].LowerComments = lstResult[0].LowerComments.Replace("&gt;", ">");
                        lstResult[0].LowerComments = lstResult[0].LowerComments.Replace("&gt;=", ">=");
                        lstResult[0].LowerComments = lstResult[0].LowerComments.Replace("&gt;", ">");
                        lstResult[0].LowerComments = lstResult[0].LowerComments.Replace("&lt;=", "<=");
                        lstResult[0].LowerComments = lstResult[0].LowerComments.Replace("&lt;", "<");
                    }
                }

            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;
        }
        [HttpPost("UpdateReferenceValue")]
        public int UpdateReferenceValue([FromBody] ReferenceValueMappings referenceValueMappings)
        {
            int retValue = 0;
            try
            {
                referenceValueMappings.LIR_CREATEDDTTM = DateTime.Now;
                referenceValueMappings.LIR_CREATEDBY = HttpContext.Session.GetString("Userseqid");
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                retValue = _labsetupRepo.UpdateReferenceValue(referenceValueMappings, Hospitalid);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return retValue;
        }
        [HttpGet("GetTestNamebySearch")]
        public List<TestView> GetTestNamebySearch(string Search)
        {
            List<TestView> lstResult = new List<TestView>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetTestBySearch(Search, Hospitalid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetReferenceRangeByTestId")]
        public List<ReferenceValueMappings> GetReferenceRangeByTestId(long Testid, long MachineId, string Gender)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ReferenceValueMappings> lstResult = new List<ReferenceValueMappings>();
            try
            {
                lstResult = _labsetupRepo.GetReferenceRangeByTestId(HospitalID, Testid, MachineId, Gender);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion

        #region Test Order Mapping

        [HttpGet("GetAllLabDepartment")]
        public JsonResult GetAllLabDepartment()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long UserSeqID = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
            List<DepartmentMaster> lstResult = new List<DepartmentMaster>();
            try
            {
                lstResult = _labsetupRepo.GetAllLabDepartment(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        //Ticket no 425 LabReagent Mapping

        [HttpGet("GetAllLabReagentWarehouse")]
        public JsonResult GetAllLabReagentWarehouse()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));

            long UserSeqID = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                lstResult = _labsetupRepo.GetAllLabReagentWarehouse(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }



        //Ticket no 425 labreagent mapping


        [HttpGet("GetTestLabReagentMapping")]
        public JsonResult GetTestLabReagentMapping(int WarehouseID, long ClinicID)
        {
            //long ClinicId = 0;
            List<LabReagentMapping> orderPatient = new List<LabReagentMapping>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                //ClinicId = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));


                orderPatient = _labsetupRepo.GetAllTestLabReagentMapping(WarehouseID, HospitalID, ClinicID);

                //else
                //{
                //    orderPatient = _labsetupRepo.GetAllLabReagentByWarehouse(WarehouseID, HospitalID, ClinicID); // suren add changes and removed warehouse == 0 condition.
                //}
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
            //return Json(new { orderPatient, userClinicID = ClinicId});  // changed by suren 17/6/24

        }



        //Ticket no 425 save btn 
        [HttpPost("GetSaveLabReagentMapping")]
        //public int GetSaveLabReagentMapping(LabReagentMapping LabReagentMapping)

        public int GetSaveLabReagentMapping([FromBody] LabReagentMapping LabReagentMapping, long ClinicID)
        {
            int retvalue = 0;
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string CreatedDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + timezoneUtility.GettimeBytimezone(Timezoneid);
                string CurDatetime = timezoneUtility.Gettimezone(Timezoneid);
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                // long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                retvalue = _labsetupRepo.GetSaveLabReagentMapping(LabReagentMapping, CreatedDatetime, HospitalID, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }


        [HttpPost("GetLabReagentClinicByStorename")]
        //public int GetSaveLabReagentMapping(LabReagentMapping LabReagentMapping)

        public int GetLabReagentClinicByStorename(long IsReagentWarehouseid, long ClinicID)
        {
            int retvalue = 0;
            try
            {
                //TimezoneUtility timezoneUtility = new TimezoneUtility();
                //string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                //if (Timezoneid == "" || Timezoneid == null)
                //    Timezoneid = "India Standard Time";
                //string CreatedDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + timezoneUtility.GettimeBytimezone(Timezoneid);
                //string CurDatetime = timezoneUtility.Gettimezone(Timezoneid);
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                retvalue = _labsetupRepo.GetLabReagentClinicByStorename(IsReagentWarehouseid, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retvalue;
        }




        [HttpGet("GetBindLabReagentClinicNameandStorename")]
        public JsonResult GetBindLabReagentClinicNameandStorename(long ClinicID)
        {
            //long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            //long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));

            //long UserSeqID = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                lstResult = _labsetupRepo.GetBindLabReagentClinicNameandStorename(ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }


        //Ticket no 425 Labreaget mapping update btn

        [HttpPost("GetUpdateLabReagentMapping")]
        //public int GetUpdateLabReagentMapping(LabReagentMapping LabReagentMapping)

        public int GetUpdateLabReagentMapping([FromBody] LabReagentMapping LabReagentMapping, long ClinicID)
        {
            int retvalue = 0;
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string modifiedDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + timezoneUtility.GettimeBytimezone(Timezoneid);
                //string CurDatetime = timezoneUtility.Gettimezone(Timezoneid);
                // long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                // retvalue = _labsetupRepo.GetUpdateLabReagentMapping(LabReagentMapping, modifiedDatetime, HospitalID);
                retvalue = _labsetupRepo.GetUpdateLabReagentMapping(LabReagentMapping, modifiedDatetime, ClinicID);//, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());

            }
            return retvalue;
        }


        //Ticket no 425 delte btn 

        [HttpPost("DeleteLabReagentmappingBySeqId")]

        public int DeleteLabReagentmappingBySeqId(int Testid)//long SeqId)
        {
            int i = 0;

            try
            {
                i = _labsetupRepo.DeleteLabReagentmappingBySeqId(Testid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return i;
        }


        //Ticket no 425 toggle button work
        [HttpPost("CreateNewStatus")]
        public JsonResult CreateNewStatus([FromBody] LabReagentMapping LabReagentMapping, long ClinicID)
        {
            string Status = "";
            // TimezoneUtility timezoneUtility = new TimezoneUtility();
            try
            {
                //long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid")); 

                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {

                    TimezoneUtility timezoneUtility = new TimezoneUtility();
                    string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                    if (Timezoneid == "" || Timezoneid == null)
                        Timezoneid = "India Standard Time";
                    string modifiedDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + timezoneUtility.GettimeBytimezone(Timezoneid);
                    // LabReagentMapping.CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));
                    //  LabReagentMapping.ModifiedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid"));

                    string CreatedDatetime = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + timezoneUtility.GettimeBytimezone(Timezoneid);
                    string CurDatetime = timezoneUtility.Gettimezone(Timezoneid);

                    // LabReagentMapping.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    //LabReagentMapping.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    LabReagentMapping.HospitalID = HospitalID;
                    //LabReagentMapping.ClinicID = ClinicID;
                    LabReagentMapping.IsActive = true;
                    // LabReagentMapping.IsStatus = true;
                    int Result = _labsetupRepo.CreateNewStatus(LabReagentMapping, ClinicID);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Status);
        }


        //Ticket no 425 Labreagent bind reagent name 

        [HttpGet("BindLabReagentNameDrp")]
        public JsonResult BindLabReagentNameDrp(long SeqId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<SurgicalLabReagent1> lstResult = new List<SurgicalLabReagent1>();
            try
            {
                lstResult = _labsetupRepo.BindLabReagentNameDrp(SeqId, HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }



        //Ticket no 425 labreagentmapping searchbar 
        [HttpGet("GetReagentmappingBySearch")]

        public List<LabReagentMapping> GetReagentmappingBySearch(string SearchTerm)
        {
            List<LabReagentMapping> lstResult = new List<LabReagentMapping>();
            try
            {
                long Hospitalid = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetReagentmappingBySearch(Hospitalid, SearchTerm);
            }
            catch (Exception exp)
            {
                _errorlog.WriteErrorLog(exp.ToString());
            }
            return lstResult;


        }

        [HttpGet("GetTestOrderDetails")]
        public JsonResult GetTestOrderDetails(int DepartmentID)
        {
            List<TestView> orderPatient = new List<TestView>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (DepartmentID == 0)
                {
                    orderPatient = _labsetupRepo.GetTestOrderlist(DepartmentID, HospitalID);
                }
                else
                {
                    orderPatient = _labsetupRepo.GetTestOrderlistByDepartment(DepartmentID, HospitalID);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpPost("UpdateTestOrderMapping")]
        public void UpdateTestOrderMapping([FromBody] TestOrderMappingArray testOrderMappingArray)
        {
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (testOrderMappingArray.testOrderMappings.Count() > 0)
                {
                    for (int i = 0; i < testOrderMappingArray.testOrderMappings.Count(); i++)
                    {
                        int Testid = testOrderMappingArray.testOrderMappings[i].TestID;
                        int TestOrder = testOrderMappingArray.testOrderMappings[i].TestOrder;
                        int dtlResult = _labsetupRepo.UpdateTestOrderMapping(Testid, TestOrder);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
        }
        [HttpGet("UpdateTestOrder")]
        public JsonResult UpdateTestOrder(int Testid, int TestOrder)
        {
            List<TestView> orderPatient = new List<TestView>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                orderPatient = _labsetupRepo.GetTestOrderlistDtl(Testid, TestOrder, HospitalID);
                if (orderPatient.Count == 0)
                {
                    int dtlResult = _labsetupRepo.UpdateTestOrderMapping(Testid, TestOrder);
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(orderPatient);
        }
        [HttpGet("UpdateTestOrdernullvalue")]
        public JsonResult UpdateTestOrdernullvalue(int Testid, int TestOrder)
        {
            int dtlResult = 9;
            try
            {
                dtlResult = _labsetupRepo.UpdateTestOrderMapping(Testid, TestOrder);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(dtlResult);
        }

        [HttpGet("GetAllTestOrderBySearch")]
        public JsonResult GetAllTestOrderBySearch(string SearchTerm)
        {
            List<TestView> lstPatient = new List<TestView>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (!string.IsNullOrWhiteSpace(SearchTerm))
                    lstPatient = _labsetupRepo.GetAllTestOrderBySearch(HospitalID, SearchTerm);
                else
                    lstPatient = _labsetupRepo.GetAllTestOrderByHospital(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstPatient);
        }

        #endregion

        #region Common Investigation
        [HttpGet("GetAllCommonInvestigationMaster")]
        public JsonResult GetAllCommonInvestigationMaster()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<CommonHISTest> lstResult = new List<CommonHISTest>();
            try
            {
                // List<CommonHISTest> lstCommonHISInvestigation = _labsetupRepo.GetAllCommonHISInvestigation();
                lstResult = _labsetupRepo.GetAllCommonHISInvestigation();
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpPost("AddCommonHISInvestigation")]
        public JsonResult AddCommonHISInvestigation([FromBody] CommonHISTest[] commonHISTests)
        {
            string Result = "SaveResult";
            List<TestParameter> lstTestDetails = new List<TestParameter>();
            List<ReferenceValueMappings> lstReferenceValue = new List<ReferenceValueMappings>();
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                TimezoneUtility timezoneUtility = new TimezoneUtility();
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                if (commonHISTests.Length > 0)
                {
                    for (int count = 0; count < commonHISTests.Length; count++)
                    {
                        string Testname = commonHISTests[count].TestName;
                        string TestAliasNames = commonHISTests[count].TestAliasNames;
                        //int TestID = _labsetupRepo.GetTestIdByTestName(Testname, HospitalId);
                        int TestID = _labsetupRepo.GetTestIdByDisplayName(TestAliasNames, HospitalId);
                        if (TestID == 0)
                        {
                            #region Check And Insert Test Components
                            if (commonHISTests[count].TestUom != "" && commonHISTests[count].TestUom != null)
                            {
                                long IsTestUomExists = _labsetupRepo.IsTestUomExists(commonHISTests[count].TestUom, HospitalId);
                                if (IsTestUomExists > 0)
                                {
                                    TestUom testUom = new TestUom()
                                    {
                                        TestUomName = commonHISTests[count].TestUom,
                                        HospitalID = HospitalId,
                                        ISCommon = true
                                    };
                                    _labsetupRepo.CreateNewLisTestUOM(testUom);
                                }
                            }
                            if (commonHISTests[count].Sampletype > 0)
                            {
                                List<SpecimenInfo> specimenInfos = _labsetupRepo.GetSpecimenDetailsById(commonHISTests[count].Sampletype);
                                if (specimenInfos.Count > 0)
                                {
                                    long IsSpecimenNameExists = _labsetupRepo.IsSpecimenNameExists(specimenInfos[0].Lis_Samplename, HospitalId);
                                    if (IsSpecimenNameExists > 0)
                                    {
                                        SpecimenInfo specimenInfo = new SpecimenInfo();
                                        specimenInfo.Lis_Samplename = specimenInfos[0].Lis_Samplename;
                                        specimenInfo.Lis_HospitalID = HospitalId;
                                        specimenInfo.Iscommon = true;
                                        specimenInfo.Lis_Active = true;
                                        commonHISTests[count].Sampletype = _labsetupRepo.CreateNewSpecimen(specimenInfo);
                                    }
                                }
                            }

                            if (commonHISTests[count].ContainerType > 0)
                            {
                                List<TubecontainerInfo> tubecontainerInfos = _labsetupRepo.GetContainerDetailsById(commonHISTests[count].ContainerType);
                                if (tubecontainerInfos.Count > 0)
                                {
                                    long IsTubeContainerExists = _labsetupRepo.IsTubeContainerExists(tubecontainerInfos[0].Lis_Tubename, HospitalId);
                                    if (IsTubeContainerExists > 0)
                                    {
                                        TubecontainerInfo tubecontainerInfo = new TubecontainerInfo()
                                        {
                                            Lis_Tubename = tubecontainerInfos[0].Lis_Tubename,
                                            Lis_HospitalID = HospitalId,
                                            Iscommon = true
                                        };
                                        commonHISTests[count].ContainerType = _labsetupRepo.CreateNewTubeContainer(tubecontainerInfo);
                                    }

                                }
                            }

                            if (commonHISTests[count].Method != "" && commonHISTests[count].Method != null)
                            {
                                long IsMethodExists = _labsetupRepo.IsMethodExists(commonHISTests[count].Method, HospitalId);
                                if (IsMethodExists > 0)
                                {
                                    MethodInfo methodInfo = new MethodInfo()
                                    {
                                        MethodName = commonHISTests[count].Method,
                                        HospitalID = HospitalId,
                                        IsCommon = true
                                    };
                                    _labsetupRepo.CreateNewMethodMaster(methodInfo);
                                }
                            }

                            #endregion

                            CommonHISTest commonHISInvestigation = new CommonHISTest()
                            {
                                TestName = commonHISTests[count].TestName,
                                TestShortCode = commonHISTests[count].TestShortCode,
                                TestAliasNames = commonHISTests[count].TestAliasNames,
                                DeptType = commonHISTests[count].DeptType,
                                Sampletype = commonHISTests[count].Sampletype,
                                ContainerType = commonHISTests[count].ContainerType,
                                TestType = commonHISTests[count].TestType,
                                Format = commonHISTests[count].Format,
                                IsParameter = commonHISTests[count].IsParameter,
                                IsInterface = commonHISTests[count].IsInterface,
                                IsProfile = commonHISTests[count].IsProfile,
                                ProfileID = 0,
                                IsPackage = commonHISTests[count].IsPackage,
                                PackageID = 0,
                                IsCalculated = commonHISTests[count].IsCalculated,
                                TestActive = true,
                                CreateDT = timezoneUtility.Gettimezone(Timezoneid),
                                CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                ServiceId = commonHISTests[count].ServiceId,
                                HospitalID = HospitalId,
                                Gender = commonHISTests[count].Gender,
                                QTY_Enable = true,
                                RATE_Enable = true,
                                Printflag = commonHISTests[count].Printflag,
                                TestProperty = commonHISTests[count].TestProperty,
                                TestUom = commonHISTests[count].TestUom,
                                ContainerColor = commonHISTests[count].ContainerColor,
                                Is_Micro = commonHISTests[count].Is_Micro,
                                Method = commonHISTests[count].Method
                            };
                            long rowaffected = _labsetupRepo.CreateNewTestParameter(commonHISInvestigation);
                            if (rowaffected > 0)
                            {
                                CommonHISTest testparameterrate = new CommonHISTest()
                                {
                                    TestId = rowaffected,
                                    TestRateCommon = 0,
                                    Isactive = true,
                                    CreatedUser = Convert.ToInt64(HttpContext.Session.GetString("Userseqid")),
                                    ServiceId = commonHISTests[count].ServiceId,
                                    HospitalID = HospitalId,
                                    RateCommonCreatDt = timezoneUtility.Gettimezone(Timezoneid)
                                };
                                int rowaffect = _labsetupRepo.CreateNewTestParameterRate(testparameterrate);

                                //lstReferenceValue = _labsetupRepo.GetRefDetailsByTestId(HospitalId, commonHISTests[count].TestId, 1);

                                lstReferenceValue = _labsetupRepo.GetRefDetailsOnlyByTestId(commonHISTests[count].TestId);

                                if (lstReferenceValue.Count > 0)
                                {
                                    for (int r = 0; r < lstReferenceValue.Count; r++)
                                    {
                                        int LIMM_ID = 0;

                                        if (lstReferenceValue[r].LIS_MachineName == null || lstReferenceValue[r].LIS_MachineName == "")
                                        {
                                            LIMM_ID = _labsetupRepo.IsMachineNameExistsByHospitalId("Manual", HospitalId);
                                        }
                                        else
                                        {
                                            LIMM_ID = _labsetupRepo.IsMachineNameExistsByHospitalId(lstReferenceValue[r].LIS_MachineName, HospitalId);
                                            if (LIMM_ID == 0)
                                            {
                                                MachineMaster machineMaster = new MachineMaster();
                                                machineMaster.LIS_MMID = lstReferenceValue[r].LIS_MMID;
                                                machineMaster.LIS_MachineName = lstReferenceValue[r].LIS_MachineName;
                                                machineMaster.LIMM_COMMUNICATIONTYPE = "Unidirection";
                                                machineMaster.LIS_Depttypeid = 1;
                                                machineMaster.LIS_Ismactive = 1;
                                                machineMaster.IsActive = true;
                                                machineMaster.HospitalID = HospitalId;
                                                machineMaster.LIMM_CREATEDDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                                machineMaster.ModifiedDttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                                int MachineValue = _labsetupRepo.InsertNewMachineName(machineMaster);
                                            }
                                        }
                                        if (LIMM_ID > 0)
                                        {
                                            ReferenceValueMappings referenceValueMappings = new ReferenceValueMappings();
                                            referenceValueMappings.IsActive = true;
                                            referenceValueMappings.LIMM_ID = LIMM_ID;
                                            referenceValueMappings.LIR_CREATEDDTTM = DateTime.Now;
                                            referenceValueMappings.LIR_CREATEDBY = HttpContext.Session.GetString("Userseqid");
                                            referenceValueMappings.LIS_TESTID = Convert.ToInt32(rowaffected);
                                            referenceValueMappings.LIS_GENDER = lstReferenceValue[r].LIS_GENDER;
                                            referenceValueMappings.LIR_RESULTVALUE = lstReferenceValue[r].LIR_RESULTVALUE;
                                            referenceValueMappings.Comments = lstReferenceValue[r].Comments;
                                            referenceValueMappings.RefComments = lstReferenceValue[r].RefComments;
                                            referenceValueMappings.LIR_CONDITION1 = lstReferenceValue[r].LIR_CONDITION1;
                                            referenceValueMappings.LIR_VALUE1 = lstReferenceValue[r].LIR_VALUE1;
                                            referenceValueMappings.LIR_AGEVALUE1 = lstReferenceValue[r].LIR_AGEVALUE1;
                                            referenceValueMappings.LIR_LOGIC1 = lstReferenceValue[r].LIR_LOGIC1;
                                            referenceValueMappings.LIR_CONDITION2 = lstReferenceValue[r].LIR_CONDITION2;
                                            referenceValueMappings.LIR_VALUE2 = lstReferenceValue[r].LIR_VALUE2;
                                            referenceValueMappings.LIR_AGEVALUE2 = lstReferenceValue[r].LIR_AGEVALUE2;
                                            referenceValueMappings.LIR_REFFERENCENAME = lstReferenceValue[r].LIR_REFFERENCENAME;
                                            referenceValueMappings.LIR_LocationID = lstReferenceValue[r].LIR_LocationID;
                                            referenceValueMappings.LIR_MINIMUM_VALUE_CONDITION = lstReferenceValue[r].LIR_MINIMUM_VALUE_CONDITION;
                                            referenceValueMappings.LIR_MINIMUM_VALUE = lstReferenceValue[r].LIR_MINIMUM_VALUE;
                                            referenceValueMappings.LIR_MAXIMUM_VALUE_CONDITION = lstReferenceValue[r].LIR_MAXIMUM_VALUE_CONDITION;
                                            referenceValueMappings.LIR_MAXIMUM_VALUE = lstReferenceValue[r].LIR_MAXIMUM_VALUE;
                                            referenceValueMappings.Abnormal_Result_Value_lower = lstReferenceValue[r].Abnormal_Result_Value_lower;
                                            referenceValueMappings.Critical_Result_Value_lower = lstReferenceValue[r].Critical_Result_Value_lower;
                                            referenceValueMappings.Highly_Critical_Result_Value_lower = lstReferenceValue[r].Highly_Critical_Result_Value_lower;
                                            referenceValueMappings.Abnormal_Result_Value = lstReferenceValue[r].Abnormal_Result_Value;
                                            referenceValueMappings.Critical_Result_Value = lstReferenceValue[r].Critical_Result_Value;
                                            referenceValueMappings.Highly_Critical_Result_Value = lstReferenceValue[r].Highly_Critical_Result_Value;
                                            referenceValueMappings.LowerComments = lstReferenceValue[r].LowerComments;
                                            referenceValueMappings.HigherComments = lstReferenceValue[r].HigherComments;
                                            referenceValueMappings.IsLowerComments = lstReferenceValue[r].IsLowerComments;

                                            int retValue = _labsetupRepo.CreateNewReferenceValue(referenceValueMappings, HospitalId);
                                        }

                                    }
                                }

                                List<PickList> pickLists = _labsetupRepo.GetPickListNameDetailsByTestID(commonHISTests[count].HospitalID, commonHISTests[count].TestId);
                                if (pickLists.Count > 0)
                                {
                                    for (int pick = 0; pick < pickLists.Count; pick++)
                                    {
                                        PickList pickList = new PickList()
                                        {
                                            LIS_PICKLIST_NAME = pickLists[pick].LIS_PICKLIST_NAME,
                                            LIS_PICKLIST_CONTENT = pickLists[pick].LIS_PICKLIST_CONTENT,
                                            LIS_PICKLIST_TESTID = rowaffected,
                                            IsActive = true
                                        };
                                        _labsetupRepo.CreateNewPickListDetails(HospitalId, pickList);
                                    }
                                }
                            }
                            if (commonHISTests[count].IsProfile == true)
                            {
                                lstTestDetails = _labsetupRepo.GetProfileTestDetailsById(commonHISTests[count].ProfileID, commonHISTests[count].HospitalID);
                                if (lstTestDetails.Count > 0)
                                {
                                    int ProfileId = _hospitalRepo.GetMaxProfileId(HospitalId) + 1;
                                    _labsetupRepo.UpdateProfileIdInTestID(rowaffected, HospitalId, ProfileId);
                                    for (int i = 0; i < lstTestDetails.Count; i++)
                                    {
                                        Testname = lstTestDetails[i].TestName;
                                        TestAliasNames = lstTestDetails[i].TestAliasNames;
                                        //TestID = _labsetupRepo.GetTestIdByTestName(Testname, HospitalId);
                                        TestID = _labsetupRepo.GetTestIdByDisplayName(TestAliasNames, HospitalId);
                                        if (TestID == 0)
                                        {
                                            List<CommonHISTest> lstCommonHISInvestigation = _labsetupRepo.GetAllCommonHISInvestigationByTestID(lstTestDetails[i].TestId, commonHISTests[count].HospitalID);
                                            if (lstCommonHISInvestigation.Count > 0)
                                            {
                                                #region Check And Insert Test Components
                                                if (lstCommonHISInvestigation[0].TestUom != "" && lstCommonHISInvestigation[0].TestUom != null)
                                                {
                                                    long IsTestUomExistss = _labsetupRepo.IsTestUomExists(lstCommonHISInvestigation[0].TestUom, HospitalId);
                                                    if (IsTestUomExistss > 0)
                                                    {
                                                        TestUom testUom = new TestUom()
                                                        {
                                                            TestUomName = lstCommonHISInvestigation[0].TestUom,
                                                            HospitalID = HospitalId,
                                                            ISCommon = true
                                                        };
                                                        _labsetupRepo.CreateNewLisTestUOM(testUom);
                                                    }
                                                }

                                                if (lstCommonHISInvestigation[0].Sampletype > 0)
                                                {
                                                    List<SpecimenInfo> specimenInfoss = _labsetupRepo.GetSpecimenDetailsById(lstCommonHISInvestigation[0].Sampletype);
                                                    if (specimenInfoss.Count > 0)
                                                    {
                                                        long IsSpecimenNameExistss = _labsetupRepo.IsSpecimenNameExists(specimenInfoss[0].Lis_Samplename, HospitalId);
                                                        if (IsSpecimenNameExistss > 0)
                                                        {
                                                            SpecimenInfo specimenInfo = new SpecimenInfo();
                                                            specimenInfo.Lis_Samplename = specimenInfoss[0].Lis_Samplename;
                                                            specimenInfo.Lis_HospitalID = HospitalId;
                                                            specimenInfo.Iscommon = true;
                                                            specimenInfo.Lis_Active = true;
                                                            commonHISTests[count].Sampletype = _labsetupRepo.CreateNewSpecimen(specimenInfo);
                                                        }
                                                    }
                                                }

                                                if (lstCommonHISInvestigation[0].ContainerType > 0)
                                                {
                                                    List<TubecontainerInfo> tubecontainerInfoss = _labsetupRepo.GetContainerDetailsById(lstCommonHISInvestigation[0].ContainerType);
                                                    if (tubecontainerInfoss.Count > 0)
                                                    {
                                                        long IsTubeContainerExistss = _labsetupRepo.IsTubeContainerExists(tubecontainerInfoss[0].Lis_Tubename, HospitalId);
                                                        if (IsTubeContainerExistss > 0)
                                                        {
                                                            TubecontainerInfo tubecontainerInfo = new TubecontainerInfo()
                                                            {
                                                                Lis_Tubename = tubecontainerInfoss[0].Lis_Tubename,
                                                                Lis_HospitalID = HospitalId,
                                                                Iscommon = true
                                                            };
                                                            commonHISTests[count].ContainerType = _labsetupRepo.CreateNewTubeContainer(tubecontainerInfo);
                                                        }

                                                    }
                                                }

                                                if (lstCommonHISInvestigation[0].Method != "" && lstCommonHISInvestigation[0].Method != null)
                                                {
                                                    long IsMethodExistss = _labsetupRepo.IsMethodExists(lstCommonHISInvestigation[0].Method, HospitalId);
                                                    if (IsMethodExistss > 0)
                                                    {
                                                        MethodInfo methodInfo = new MethodInfo()
                                                        {
                                                            MethodName = lstCommonHISInvestigation[0].Method,
                                                            HospitalID = HospitalId,
                                                            IsCommon = true
                                                        };
                                                        _labsetupRepo.CreateNewMethodMaster(methodInfo);
                                                    }
                                                }

                                                #endregion
                                                CommonHISTest commonHISInvestigations = new CommonHISTest()
                                                {
                                                    TestName = lstCommonHISInvestigation[0].TestName,
                                                    TestShortCode = lstCommonHISInvestigation[0].TestShortCode,
                                                    TestAliasNames = lstCommonHISInvestigation[0].TestAliasNames,
                                                    DeptType = lstCommonHISInvestigation[0].DeptType,
                                                    Sampletype = lstCommonHISInvestigation[0].Sampletype,
                                                    ContainerType = lstCommonHISInvestigation[0].ContainerType,
                                                    TestType = lstCommonHISInvestigation[0].TestType,
                                                    Format = lstCommonHISInvestigation[0].Format,
                                                    IsParameter = lstCommonHISInvestigation[0].IsParameter,
                                                    IsInterface = lstCommonHISInvestigation[0].IsInterface,
                                                    IsProfile = lstCommonHISInvestigation[0].IsProfile,
                                                    ProfileID = 0,
                                                    IsPackage = lstCommonHISInvestigation[0].IsPackage,
                                                    PackageID = 0,
                                                    IsCalculated = lstCommonHISInvestigation[0].IsCalculated,
                                                    TestActive = true,
                                                    CreateDT = timezoneUtility.Gettimezone(Timezoneid),
                                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                    ServiceId = lstCommonHISInvestigation[0].ServiceId,
                                                    HospitalID = HospitalId,
                                                    Gender = lstCommonHISInvestigation[0].Gender,
                                                    QTY_Enable = true,
                                                    RATE_Enable = true,
                                                    Printflag = lstCommonHISInvestigation[0].Printflag,
                                                    TestProperty = lstCommonHISInvestigation[0].TestProperty,
                                                    TestUom = lstCommonHISInvestigation[0].TestUom,
                                                    ContainerColor = lstCommonHISInvestigation[0].ContainerColor,
                                                    Is_Micro = commonHISTests[count].Is_Micro,
                                                    Method = lstCommonHISInvestigation[0].Method
                                                };
                                                rowaffected = _labsetupRepo.CreateNewTestParameter(commonHISInvestigations);
                                                if (rowaffected > 0)
                                                {
                                                    CommonHISTest testparameterrate = new CommonHISTest()
                                                    {
                                                        TestId = rowaffected,
                                                        TestRateCommon = 0,
                                                        Isactive = true,
                                                        CreatedUser = Convert.ToInt64(HttpContext.Session.GetString("Userseqid")),
                                                        ServiceId = lstCommonHISInvestigation[0].ServiceId,
                                                        HospitalID = HospitalId,
                                                        RateCommonCreatDt = timezoneUtility.Gettimezone(Timezoneid)
                                                    };
                                                    int rowaffect = _labsetupRepo.CreateNewTestParameterRate(testparameterrate);

                                                    lstReferenceValue = _labsetupRepo.GetRefDetailsOnlyByTestId(lstTestDetails[i].TestId);

                                                    if (lstReferenceValue.Count > 0)
                                                    {
                                                        for (int r = 0; r < lstReferenceValue.Count; r++)
                                                        {
                                                            int LIMM_ID = 0;

                                                            if (lstReferenceValue[r].LIS_MachineName == null || lstReferenceValue[r].LIS_MachineName == "")
                                                            {
                                                                LIMM_ID = _labsetupRepo.IsMachineNameExistsByHospitalId("Manual", HospitalId);
                                                            }
                                                            else
                                                            {
                                                                LIMM_ID = _labsetupRepo.IsMachineNameExistsByHospitalId(lstReferenceValue[r].LIS_MachineName, HospitalId);
                                                                if (LIMM_ID == 0)
                                                                {
                                                                    MachineMaster machineMaster = new MachineMaster();
                                                                    machineMaster.LIS_MMID = lstReferenceValue[r].LIS_MMID;
                                                                    machineMaster.LIS_MachineName = lstReferenceValue[r].LIS_MachineName;
                                                                    machineMaster.LIMM_COMMUNICATIONTYPE = "Unidirection";
                                                                    machineMaster.LIS_Depttypeid = 1;
                                                                    machineMaster.LIS_Ismactive = 1;
                                                                    machineMaster.IsActive = true;
                                                                    machineMaster.HospitalID = HospitalId;
                                                                    machineMaster.LIMM_CREATEDDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                                                    machineMaster.ModifiedDttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                                                    int MachineValue = _labsetupRepo.InsertNewMachineName(machineMaster);
                                                                }
                                                            }
                                                            if (LIMM_ID > 0)
                                                            {
                                                                ReferenceValueMappings referenceValueMappings = new ReferenceValueMappings();
                                                                referenceValueMappings.IsActive = true;
                                                                referenceValueMappings.LIMM_ID = LIMM_ID;
                                                                referenceValueMappings.LIR_CREATEDDTTM = DateTime.Now;
                                                                referenceValueMappings.LIR_CREATEDBY = HttpContext.Session.GetString("Userseqid");
                                                                referenceValueMappings.LIS_TESTID = Convert.ToInt32(rowaffected);
                                                                referenceValueMappings.LIS_GENDER = lstReferenceValue[r].LIS_GENDER;
                                                                referenceValueMappings.LIR_RESULTVALUE = lstReferenceValue[r].LIR_RESULTVALUE;
                                                                referenceValueMappings.Comments = lstReferenceValue[r].Comments;
                                                                referenceValueMappings.RefComments = lstReferenceValue[r].RefComments;
                                                                referenceValueMappings.LIR_CONDITION1 = lstReferenceValue[r].LIR_CONDITION1;
                                                                referenceValueMappings.LIR_VALUE1 = lstReferenceValue[r].LIR_VALUE1;
                                                                referenceValueMappings.LIR_AGEVALUE1 = lstReferenceValue[r].LIR_AGEVALUE1;
                                                                referenceValueMappings.LIR_LOGIC1 = lstReferenceValue[r].LIR_LOGIC1;
                                                                referenceValueMappings.LIR_CONDITION2 = lstReferenceValue[r].LIR_CONDITION2;
                                                                referenceValueMappings.LIR_VALUE2 = lstReferenceValue[r].LIR_VALUE2;
                                                                referenceValueMappings.LIR_AGEVALUE2 = lstReferenceValue[r].LIR_AGEVALUE2;
                                                                referenceValueMappings.LIR_REFFERENCENAME = lstReferenceValue[r].LIR_REFFERENCENAME;
                                                                referenceValueMappings.LIR_LocationID = lstReferenceValue[r].LIR_LocationID;
                                                                referenceValueMappings.LIR_MINIMUM_VALUE_CONDITION = lstReferenceValue[r].LIR_MINIMUM_VALUE_CONDITION;
                                                                referenceValueMappings.LIR_MINIMUM_VALUE = lstReferenceValue[r].LIR_MINIMUM_VALUE;
                                                                referenceValueMappings.LIR_MAXIMUM_VALUE_CONDITION = lstReferenceValue[r].LIR_MAXIMUM_VALUE_CONDITION;
                                                                referenceValueMappings.LIR_MAXIMUM_VALUE = lstReferenceValue[r].LIR_MAXIMUM_VALUE;
                                                                referenceValueMappings.Abnormal_Result_Value_lower = lstReferenceValue[r].Abnormal_Result_Value_lower;
                                                                referenceValueMappings.Critical_Result_Value_lower = lstReferenceValue[r].Critical_Result_Value_lower;
                                                                referenceValueMappings.Highly_Critical_Result_Value_lower = lstReferenceValue[r].Highly_Critical_Result_Value_lower;
                                                                referenceValueMappings.Abnormal_Result_Value = lstReferenceValue[r].Abnormal_Result_Value;
                                                                referenceValueMappings.Critical_Result_Value = lstReferenceValue[r].Critical_Result_Value;
                                                                referenceValueMappings.Highly_Critical_Result_Value = lstReferenceValue[r].Highly_Critical_Result_Value;
                                                                referenceValueMappings.LowerComments = lstReferenceValue[r].LowerComments;
                                                                referenceValueMappings.HigherComments = lstReferenceValue[r].HigherComments;

                                                                int retValue = _labsetupRepo.CreateNewReferenceValue(referenceValueMappings, HospitalId);
                                                            }

                                                        }
                                                    }

                                                    List<PickList> pickLists = _labsetupRepo.GetPickListNameDetailsByTestID(Convert.ToInt64(lstTestDetails[i].HospitalID), lstTestDetails[i].TestId);
                                                    if (pickLists.Count > 0)
                                                    {
                                                        for (int pick = 0; pick < pickLists.Count; pick++)
                                                        {
                                                            PickList pickList = new PickList()
                                                            {
                                                                LIS_PICKLIST_NAME = pickLists[pick].LIS_PICKLIST_NAME,
                                                                LIS_PICKLIST_CONTENT = pickLists[pick].LIS_PICKLIST_CONTENT,
                                                                LIS_PICKLIST_TESTID = rowaffected,
                                                                IsActive = true
                                                            };
                                                            _labsetupRepo.CreateNewPickListDetails(HospitalId, pickList);
                                                        }
                                                    }
                                                }
                                                TestID = Convert.ToInt32(rowaffected);
                                                List<CalculatedParamater> lstCalcFormula = _labsetupRepo.GetCalcFormulaByTestId_ProfileId(commonHISTests[count].ProfileID, Convert.ToInt32(lstTestDetails[i].TestId), commonHISTests[count].HospitalID);
                                                if (lstCalcFormula.Count > 0)
                                                {
                                                    CalculatedParamater calculatedParamater = new CalculatedParamater()
                                                    {
                                                        Test_id = TestID,
                                                        Formula = lstCalcFormula[0].Formula,
                                                        ProfileID = ProfileId,
                                                        CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                        ModifiedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                        CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                                                        ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                                                        HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid")),
                                                        IsActive = true
                                                    };
                                                    _labsetupRepo.SaveFormulaByTestId(calculatedParamater);
                                                }
                                            }
                                        }
                                        ProfileTest profileTest = new ProfileTest()
                                        {
                                            LIS_ProfileID = ProfileId,
                                            LIS_TestID = Convert.ToInt32(TestID),
                                            LIS_DISPLAYORDER = lstTestDetails[i].LIS_DISPLAYORDER,
                                            LIS_ProfileCreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                            LIS_CreateUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            LIS_TestRatioAmtCommon = 0,
                                            LIS_TestRatioAmtRefDr = 0,
                                            LIS_TestRatioAmtRefLab = 0,
                                            LIS_TestRatioAmtSPL = 0,
                                            LIS_ProfileActiveFrom = timezoneUtility.GetDateBytimezone(Timezoneid),
                                            HospitalID = HospitalId
                                        };
                                        bool IsSuccess = _labsetupRepo.InsertProfileTest(profileTest);

                                    }
                                    _hospitalRepo.UpdateMaxProfileId(ProfileId, HospitalId);
                                }
                            }
                        }
                    }
                }
                else
                {
                    Result = "";
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpPost("CreateNewDraftCommonTest")]
        //Create Lab Test Property by selvendiran 23-09-2021
        public JsonResult CreateNewDraftCommonTest([FromBody] DraftCommonTestInfo draftCommonTest)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    long isCatExists = _labsetupRepo.IsDraftCommonTestExists(draftCommonTest.TestId, HospitalID);
                    if (isCatExists > 0)
                    {
                        draftCommonTest.HospitalID = HospitalID;
                        draftCommonTest.ClinicID = 0;
                        int Result = _labsetupRepo.CreateNewDraftCommonTest(draftCommonTest);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "Test Already Exists";
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpGet("GetCommonDraftTestByHospitalID")]
        public JsonResult GetCommonDraftTestByHospitalID()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DraftCommonTestInfo> lstResult = new List<DraftCommonTestInfo>();
            try
            {
                lstResult = _labsetupRepo.GetCommonDraftTestByHospitalID(HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetDraftCommonTestByHospital")]
        public JsonResult GetDraftCommonTestByHospital(bool IsDrftClear)
        {
            string Result = "SaveResult";
            long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<CommonHISTest> lstResult = new List<CommonHISTest>();
            try
            {
                lstResult = _labsetupRepo.GetDraftCommonTestByHospital(HospitalId);
                if (lstResult.Count > 0)
                {
                    List<TestParameter> lstTestDetails = new List<TestParameter>();
                    List<ReferenceValueMappings> lstReferenceValue = new List<ReferenceValueMappings>();
                    TimezoneUtility timezoneUtility = new TimezoneUtility();
                    string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                    if (Timezoneid == "" || Timezoneid == null)
                        Timezoneid = "India Standard Time";
                    CommonHISTest[] commonHISTests = lstResult.ToArray();
                    if (commonHISTests.Length > 0)
                    {
                        for (int count = 0; count < commonHISTests.Length; count++)
                        {
                            string Testname = commonHISTests[count].TestName;
                            string TestAliasNames = commonHISTests[count].TestAliasNames;
                            //int TestID = _labsetupRepo.GetTestIdByTestName(Testname, HospitalId);
                            int TestID = _labsetupRepo.GetTestIdByDisplayName(TestAliasNames, HospitalId);
                            if (TestID == 0)
                            {
                                #region Check And Insert Test Components
                                if (commonHISTests[count].TestUom != "" && commonHISTests[count].TestUom != null)
                                {
                                    long IsTestUomExists = _labsetupRepo.IsTestUomExists(commonHISTests[count].TestUom, HospitalId);
                                    if (IsTestUomExists > 0)
                                    {
                                        TestUom testUom = new TestUom()
                                        {
                                            TestUomName = commonHISTests[count].TestUom,
                                            HospitalID = HospitalId,
                                            ISCommon = true
                                        };
                                        _labsetupRepo.CreateNewLisTestUOM(testUom);
                                    }
                                }
                                if (commonHISTests[count].Sampletype > 0)
                                {
                                    List<SpecimenInfo> specimenInfos = _labsetupRepo.GetSpecimenDetailsById(commonHISTests[count].Sampletype);
                                    if (specimenInfos.Count > 0)
                                    {
                                        long IsSpecimenNameExists = _labsetupRepo.IsSpecimenNameExists(specimenInfos[0].Lis_Samplename, HospitalId);
                                        if (IsSpecimenNameExists > 0)
                                        {
                                            SpecimenInfo specimenInfo = new SpecimenInfo();
                                            specimenInfo.Lis_Samplename = specimenInfos[0].Lis_Samplename;
                                            specimenInfo.Lis_HospitalID = HospitalId;
                                            specimenInfo.Iscommon = true;
                                            specimenInfo.Lis_Active = true;
                                            commonHISTests[count].Sampletype = _labsetupRepo.CreateNewSpecimen(specimenInfo);
                                        }
                                    }
                                }

                                if (commonHISTests[count].ContainerType > 0)
                                {
                                    List<TubecontainerInfo> tubecontainerInfos = _labsetupRepo.GetContainerDetailsById(commonHISTests[count].ContainerType);
                                    if (tubecontainerInfos.Count > 0)
                                    {
                                        long IsTubeContainerExists = _labsetupRepo.IsTubeContainerExists(tubecontainerInfos[0].Lis_Tubename, HospitalId);
                                        if (IsTubeContainerExists > 0)
                                        {
                                            TubecontainerInfo tubecontainerInfo = new TubecontainerInfo()
                                            {
                                                Lis_Tubename = tubecontainerInfos[0].Lis_Tubename,
                                                Lis_HospitalID = HospitalId,
                                                Iscommon = true
                                            };
                                            commonHISTests[count].ContainerType = _labsetupRepo.CreateNewTubeContainer(tubecontainerInfo);
                                        }

                                    }
                                }

                                if (commonHISTests[count].Method != "" && commonHISTests[count].Method != null)
                                {
                                    long IsMethodExists = _labsetupRepo.IsMethodExists(commonHISTests[count].Method, HospitalId);
                                    if (IsMethodExists > 0)
                                    {
                                        MethodInfo methodInfo = new MethodInfo()
                                        {
                                            MethodName = commonHISTests[count].Method,
                                            HospitalID = HospitalId,
                                            IsCommon = true
                                        };
                                        _labsetupRepo.CreateNewMethodMaster(methodInfo);
                                    }
                                }

                                #endregion

                                CommonHISTest commonHISInvestigation = new CommonHISTest()
                                {
                                    TestName = commonHISTests[count].TestName,
                                    TestShortCode = commonHISTests[count].TestShortCode,
                                    TestAliasNames = commonHISTests[count].TestAliasNames,
                                    DeptType = commonHISTests[count].DeptType,
                                    Sampletype = commonHISTests[count].Sampletype,
                                    ContainerType = commonHISTests[count].ContainerType,
                                    TestType = commonHISTests[count].TestType,
                                    Format = commonHISTests[count].Format,
                                    IsParameter = commonHISTests[count].IsParameter,
                                    IsInterface = commonHISTests[count].IsInterface,
                                    IsProfile = commonHISTests[count].IsProfile,
                                    ProfileID = 0,
                                    IsPackage = commonHISTests[count].IsPackage,
                                    PackageID = 0,
                                    IsCalculated = commonHISTests[count].IsCalculated,
                                    TestActive = true,
                                    CreateDT = timezoneUtility.Gettimezone(Timezoneid),
                                    CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                    ServiceId = commonHISTests[count].ServiceId,
                                    HospitalID = HospitalId,
                                    Gender = commonHISTests[count].Gender,
                                    QTY_Enable = true,
                                    RATE_Enable = true,
                                    Printflag = commonHISTests[count].Printflag,
                                    TestProperty = commonHISTests[count].TestProperty,
                                    TestUom = commonHISTests[count].TestUom,
                                    ContainerColor = commonHISTests[count].ContainerColor,
                                    Is_Micro = commonHISTests[count].Is_Micro,
                                    Method = commonHISTests[count].Method
                                };
                                List<ClinicMaster> lstClinic = _patientRepo.GetClinicByHospitalID(HospitalId);
                                if (lstClinic.Count > 0)
                                    commonHISInvestigation.LabID = lstClinic[0].ClinicID;
                                commonHISInvestigation.SampleRunAt = "In-House";
                                commonHISInvestigation.EffectiveDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                long rowaffected = _labsetupRepo.CreateNewTestParameter(commonHISInvestigation);
                                if (rowaffected > 0)
                                {
                                    CommonHISTest testparameterrate = new CommonHISTest()
                                    {
                                        TestId = rowaffected,
                                        TestRateCommon = commonHISTests[count].TestRateCommon,
                                        Isactive = true,
                                        CreatedUser = Convert.ToInt64(HttpContext.Session.GetString("Userseqid")),
                                        ServiceId = commonHISTests[count].ServiceId,
                                        HospitalID = HospitalId,
                                        RateCommonCreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                        OPRate = commonHISTests[count].TestRateCommon
                                    };
                                    int rowaffect = _labsetupRepo.CreateNewTestParameterRate(testparameterrate);

                                    //lstReferenceValue = _labsetupRepo.GetRefDetailsByTestId(HospitalId, commonHISTests[count].TestId, 1);

                                    lstReferenceValue = _labsetupRepo.GetRefDetailsOnlyByTestId(commonHISTests[count].TestId);

                                    if (lstReferenceValue.Count > 0)
                                    {
                                        for (int r = 0; r < lstReferenceValue.Count; r++)
                                        {
                                            int LIMM_ID = 0;

                                            if (lstReferenceValue[r].LIS_MachineName == null || lstReferenceValue[r].LIS_MachineName == "")
                                            {
                                                LIMM_ID = _labsetupRepo.IsMachineNameExistsByHospitalId("Manual", HospitalId);
                                            }
                                            else
                                            {
                                                LIMM_ID = _labsetupRepo.IsMachineNameExistsByHospitalId(lstReferenceValue[r].LIS_MachineName, HospitalId);
                                                if (LIMM_ID == 0)
                                                {
                                                    MachineMaster machineMaster = new MachineMaster();
                                                    machineMaster.LIS_MMID = lstReferenceValue[r].LIS_MMID;
                                                    machineMaster.LIS_MachineName = lstReferenceValue[r].LIS_MachineName;
                                                    machineMaster.LIMM_COMMUNICATIONTYPE = "Unidirection";
                                                    machineMaster.LIS_Depttypeid = 1;
                                                    machineMaster.LIS_Ismactive = 1;
                                                    machineMaster.IsActive = true;
                                                    machineMaster.HospitalID = HospitalId;
                                                    machineMaster.LIMM_CREATEDDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                                    machineMaster.ModifiedDttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                                    int MachineValue = _labsetupRepo.InsertNewMachineName(machineMaster);
                                                }
                                            }
                                            if (LIMM_ID > 0)
                                            {
                                                ReferenceValueMappings referenceValueMappings = new ReferenceValueMappings();
                                                referenceValueMappings.IsActive = true;
                                                referenceValueMappings.LIMM_ID = LIMM_ID;
                                                referenceValueMappings.LIR_CREATEDDTTM = DateTime.Now;
                                                referenceValueMappings.LIR_CREATEDBY = HttpContext.Session.GetString("Userseqid");
                                                referenceValueMappings.LIS_TESTID = Convert.ToInt32(rowaffected);
                                                referenceValueMappings.LIS_GENDER = lstReferenceValue[r].LIS_GENDER;
                                                referenceValueMappings.LIR_RESULTVALUE = lstReferenceValue[r].LIR_RESULTVALUE;
                                                referenceValueMappings.Comments = lstReferenceValue[r].Comments;
                                                referenceValueMappings.RefComments = lstReferenceValue[r].RefComments;
                                                referenceValueMappings.LIR_CONDITION1 = lstReferenceValue[r].LIR_CONDITION1;
                                                referenceValueMappings.LIR_VALUE1 = lstReferenceValue[r].LIR_VALUE1;
                                                referenceValueMappings.LIR_AGEVALUE1 = lstReferenceValue[r].LIR_AGEVALUE1;
                                                referenceValueMappings.LIR_LOGIC1 = lstReferenceValue[r].LIR_LOGIC1;
                                                referenceValueMappings.LIR_CONDITION2 = lstReferenceValue[r].LIR_CONDITION2;
                                                referenceValueMappings.LIR_VALUE2 = lstReferenceValue[r].LIR_VALUE2;
                                                referenceValueMappings.LIR_AGEVALUE2 = lstReferenceValue[r].LIR_AGEVALUE2;
                                                referenceValueMappings.LIR_REFFERENCENAME = lstReferenceValue[r].LIR_REFFERENCENAME;
                                                referenceValueMappings.LIR_LocationID = lstReferenceValue[r].LIR_LocationID;
                                                referenceValueMappings.LIR_MINIMUM_VALUE_CONDITION = lstReferenceValue[r].LIR_MINIMUM_VALUE_CONDITION;
                                                referenceValueMappings.LIR_MINIMUM_VALUE = lstReferenceValue[r].LIR_MINIMUM_VALUE;
                                                referenceValueMappings.LIR_MAXIMUM_VALUE_CONDITION = lstReferenceValue[r].LIR_MAXIMUM_VALUE_CONDITION;
                                                referenceValueMappings.LIR_MAXIMUM_VALUE = lstReferenceValue[r].LIR_MAXIMUM_VALUE;
                                                referenceValueMappings.Abnormal_Result_Value_lower = lstReferenceValue[r].Abnormal_Result_Value_lower;
                                                referenceValueMappings.Critical_Result_Value_lower = lstReferenceValue[r].Critical_Result_Value_lower;
                                                referenceValueMappings.Highly_Critical_Result_Value_lower = lstReferenceValue[r].Highly_Critical_Result_Value_lower;
                                                referenceValueMappings.Abnormal_Result_Value = lstReferenceValue[r].Abnormal_Result_Value;
                                                referenceValueMappings.Critical_Result_Value = lstReferenceValue[r].Critical_Result_Value;
                                                referenceValueMappings.Highly_Critical_Result_Value = lstReferenceValue[r].Highly_Critical_Result_Value;
                                                referenceValueMappings.LowerComments = lstReferenceValue[r].LowerComments;
                                                referenceValueMappings.HigherComments = lstReferenceValue[r].HigherComments;

                                                int retValue = _labsetupRepo.CreateNewReferenceValue(referenceValueMappings, HospitalId);
                                            }

                                        }
                                    }

                                    List<PickList> pickLists = _labsetupRepo.GetPickListNameDetailsByTestID(commonHISTests[count].HospitalID, commonHISTests[count].TestId);
                                    if (pickLists.Count > 0)
                                    {
                                        for (int pick = 0; pick < pickLists.Count; pick++)
                                        {
                                            PickList pickList = new PickList()
                                            {
                                                LIS_PICKLIST_NAME = pickLists[pick].LIS_PICKLIST_NAME,
                                                LIS_PICKLIST_CONTENT = pickLists[pick].LIS_PICKLIST_CONTENT,
                                                LIS_PICKLIST_TESTID = rowaffected,
                                                IsActive = true
                                            };
                                            _labsetupRepo.CreateNewPickListDetails(HospitalId, pickList);
                                        }
                                    }
                                }
                                if (commonHISTests[count].IsProfile == true)
                                {
                                    lstTestDetails = _labsetupRepo.GetProfileTestDetailsById(commonHISTests[count].ProfileID, commonHISTests[count].HospitalID);
                                    if (lstTestDetails.Count > 0)
                                    {
                                        int ProfileId = _hospitalRepo.GetMaxProfileId(HospitalId) + 1;
                                        _labsetupRepo.UpdateProfileIdInTestID(rowaffected, HospitalId, ProfileId);
                                        for (int i = 0; i < lstTestDetails.Count; i++)
                                        {
                                            Testname = lstTestDetails[i].TestName;
                                            TestAliasNames = lstTestDetails[i].TestAliasNames;
                                            //TestID = _labsetupRepo.GetTestIdByTestName(Testname, HospitalId);
                                            TestID = _labsetupRepo.GetTestIdByDisplayName(TestAliasNames, HospitalId);
                                            if (TestID == 0)
                                            {
                                                List<CommonHISTest> lstCommonHISInvestigation = _labsetupRepo.GetAllCommonHISInvestigationByTestID(lstTestDetails[i].TestId, commonHISTests[count].HospitalID);
                                                if (lstCommonHISInvestigation.Count > 0)
                                                {
                                                    #region Check And Insert Test Components
                                                    if (lstCommonHISInvestigation[0].TestUom != "" && lstCommonHISInvestigation[0].TestUom != null)
                                                    {
                                                        long IsTestUomExistss = _labsetupRepo.IsTestUomExists(lstCommonHISInvestigation[0].TestUom, HospitalId);
                                                        if (IsTestUomExistss > 0)
                                                        {
                                                            TestUom testUom = new TestUom()
                                                            {
                                                                TestUomName = lstCommonHISInvestigation[0].TestUom,
                                                                HospitalID = HospitalId,
                                                                ISCommon = true
                                                            };
                                                            _labsetupRepo.CreateNewLisTestUOM(testUom);
                                                        }
                                                    }

                                                    if (lstCommonHISInvestigation[0].Sampletype > 0)
                                                    {
                                                        List<SpecimenInfo> specimenInfoss = _labsetupRepo.GetSpecimenDetailsById(lstCommonHISInvestigation[0].Sampletype);
                                                        if (specimenInfoss.Count > 0)
                                                        {
                                                            long IsSpecimenNameExistss = _labsetupRepo.IsSpecimenNameExists(specimenInfoss[0].Lis_Samplename, HospitalId);
                                                            if (IsSpecimenNameExistss > 0)
                                                            {
                                                                SpecimenInfo specimenInfo = new SpecimenInfo();
                                                                specimenInfo.Lis_Samplename = specimenInfoss[0].Lis_Samplename;
                                                                specimenInfo.Lis_HospitalID = HospitalId;
                                                                specimenInfo.Iscommon = true;
                                                                specimenInfo.Lis_Active = true;
                                                                commonHISTests[count].Sampletype = _labsetupRepo.CreateNewSpecimen(specimenInfo);
                                                            }
                                                        }
                                                    }

                                                    if (lstCommonHISInvestigation[0].ContainerType > 0)
                                                    {
                                                        List<TubecontainerInfo> tubecontainerInfoss = _labsetupRepo.GetContainerDetailsById(lstCommonHISInvestigation[0].ContainerType);
                                                        if (tubecontainerInfoss.Count > 0)
                                                        {
                                                            long IsTubeContainerExistss = _labsetupRepo.IsTubeContainerExists(tubecontainerInfoss[0].Lis_Tubename, HospitalId);
                                                            if (IsTubeContainerExistss > 0)
                                                            {
                                                                TubecontainerInfo tubecontainerInfo = new TubecontainerInfo()
                                                                {
                                                                    Lis_Tubename = tubecontainerInfoss[0].Lis_Tubename,
                                                                    Lis_HospitalID = HospitalId,
                                                                    Iscommon = true
                                                                };
                                                                commonHISTests[count].ContainerType = _labsetupRepo.CreateNewTubeContainer(tubecontainerInfo);
                                                            }

                                                        }
                                                    }

                                                    if (lstCommonHISInvestigation[0].Method != "" && lstCommonHISInvestigation[0].Method != null)
                                                    {
                                                        long IsMethodExistss = _labsetupRepo.IsMethodExists(lstCommonHISInvestigation[0].Method, HospitalId);
                                                        if (IsMethodExistss > 0)
                                                        {
                                                            MethodInfo methodInfo = new MethodInfo()
                                                            {
                                                                MethodName = lstCommonHISInvestigation[0].Method,
                                                                HospitalID = HospitalId,
                                                                IsCommon = true
                                                            };
                                                            _labsetupRepo.CreateNewMethodMaster(methodInfo);
                                                        }
                                                    }

                                                    #endregion
                                                    CommonHISTest commonHISInvestigations = new CommonHISTest()
                                                    {
                                                        TestName = lstCommonHISInvestigation[0].TestName,
                                                        TestShortCode = lstCommonHISInvestigation[0].TestShortCode,
                                                        TestAliasNames = lstCommonHISInvestigation[0].TestAliasNames,
                                                        DeptType = lstCommonHISInvestigation[0].DeptType,
                                                        Sampletype = lstCommonHISInvestigation[0].Sampletype,
                                                        ContainerType = lstCommonHISInvestigation[0].ContainerType,
                                                        TestType = lstCommonHISInvestigation[0].TestType,
                                                        Format = lstCommonHISInvestigation[0].Format,
                                                        IsParameter = lstCommonHISInvestigation[0].IsParameter,
                                                        IsInterface = lstCommonHISInvestigation[0].IsInterface,
                                                        IsProfile = lstCommonHISInvestigation[0].IsProfile,
                                                        ProfileID = 0,
                                                        IsPackage = lstCommonHISInvestigation[0].IsPackage,
                                                        PackageID = 0,
                                                        IsCalculated = lstCommonHISInvestigation[0].IsCalculated,
                                                        TestActive = true,
                                                        CreateDT = timezoneUtility.Gettimezone(Timezoneid),
                                                        CreatedBy = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                        ServiceId = lstCommonHISInvestigation[0].ServiceId,
                                                        HospitalID = HospitalId,
                                                        Gender = lstCommonHISInvestigation[0].Gender,
                                                        QTY_Enable = true,
                                                        RATE_Enable = true,
                                                        Printflag = lstCommonHISInvestigation[0].Printflag,
                                                        TestProperty = lstCommonHISInvestigation[0].TestProperty,
                                                        TestUom = lstCommonHISInvestigation[0].TestUom,
                                                        ContainerColor = lstCommonHISInvestigation[0].ContainerColor,
                                                        Is_Micro = commonHISTests[count].Is_Micro,
                                                        Method = lstCommonHISInvestigation[0].Method
                                                    };
                                                    rowaffected = _labsetupRepo.CreateNewTestParameter(commonHISInvestigations);
                                                    if (rowaffected > 0)
                                                    {
                                                        CommonHISTest testparameterrate = new CommonHISTest()
                                                        {
                                                            TestId = rowaffected,
                                                            TestRateCommon = 0,
                                                            Isactive = true,
                                                            CreatedUser = Convert.ToInt64(HttpContext.Session.GetString("Userseqid")),
                                                            ServiceId = lstCommonHISInvestigation[0].ServiceId,
                                                            HospitalID = HospitalId,
                                                            RateCommonCreatDt = timezoneUtility.Gettimezone(Timezoneid)
                                                        };
                                                        int rowaffect = _labsetupRepo.CreateNewTestParameterRate(testparameterrate);

                                                        lstReferenceValue = _labsetupRepo.GetRefDetailsOnlyByTestId(lstTestDetails[i].TestId);

                                                        if (lstReferenceValue.Count > 0)
                                                        {
                                                            for (int r = 0; r < lstReferenceValue.Count; r++)
                                                            {
                                                                int LIMM_ID = 0;

                                                                if (lstReferenceValue[r].LIS_MachineName == null || lstReferenceValue[r].LIS_MachineName == "")
                                                                {
                                                                    LIMM_ID = _labsetupRepo.IsMachineNameExistsByHospitalId("Manual", HospitalId);
                                                                }
                                                                else
                                                                {
                                                                    LIMM_ID = _labsetupRepo.IsMachineNameExistsByHospitalId(lstReferenceValue[r].LIS_MachineName, HospitalId);
                                                                    if (LIMM_ID == 0)
                                                                    {
                                                                        MachineMaster machineMaster = new MachineMaster();
                                                                        machineMaster.LIS_MMID = lstReferenceValue[r].LIS_MMID;
                                                                        machineMaster.LIS_MachineName = lstReferenceValue[r].LIS_MachineName;
                                                                        machineMaster.LIMM_COMMUNICATIONTYPE = "Unidirection";
                                                                        machineMaster.LIS_Depttypeid = 1;
                                                                        machineMaster.LIS_Ismactive = 1;
                                                                        machineMaster.IsActive = true;
                                                                        machineMaster.HospitalID = HospitalId;
                                                                        machineMaster.LIMM_CREATEDDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                                                        machineMaster.ModifiedDttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                                                                        int MachineValue = _labsetupRepo.InsertNewMachineName(machineMaster);
                                                                    }
                                                                }
                                                                if (LIMM_ID > 0)
                                                                {
                                                                    ReferenceValueMappings referenceValueMappings = new ReferenceValueMappings();
                                                                    referenceValueMappings.IsActive = true;
                                                                    referenceValueMappings.LIMM_ID = LIMM_ID;
                                                                    referenceValueMappings.LIR_CREATEDDTTM = DateTime.Now;
                                                                    referenceValueMappings.LIR_CREATEDBY = HttpContext.Session.GetString("Userseqid");
                                                                    referenceValueMappings.LIS_TESTID = Convert.ToInt32(rowaffected);
                                                                    referenceValueMappings.LIS_GENDER = lstReferenceValue[r].LIS_GENDER;
                                                                    referenceValueMappings.LIR_RESULTVALUE = lstReferenceValue[r].LIR_RESULTVALUE;
                                                                    referenceValueMappings.Comments = lstReferenceValue[r].Comments;
                                                                    referenceValueMappings.RefComments = lstReferenceValue[r].RefComments;
                                                                    referenceValueMappings.LIR_CONDITION1 = lstReferenceValue[r].LIR_CONDITION1;
                                                                    referenceValueMappings.LIR_VALUE1 = lstReferenceValue[r].LIR_VALUE1;
                                                                    referenceValueMappings.LIR_AGEVALUE1 = lstReferenceValue[r].LIR_AGEVALUE1;
                                                                    referenceValueMappings.LIR_LOGIC1 = lstReferenceValue[r].LIR_LOGIC1;
                                                                    referenceValueMappings.LIR_CONDITION2 = lstReferenceValue[r].LIR_CONDITION2;
                                                                    referenceValueMappings.LIR_VALUE2 = lstReferenceValue[r].LIR_VALUE2;
                                                                    referenceValueMappings.LIR_AGEVALUE2 = lstReferenceValue[r].LIR_AGEVALUE2;
                                                                    referenceValueMappings.LIR_REFFERENCENAME = lstReferenceValue[r].LIR_REFFERENCENAME;
                                                                    referenceValueMappings.LIR_LocationID = lstReferenceValue[r].LIR_LocationID;
                                                                    referenceValueMappings.LIR_MINIMUM_VALUE_CONDITION = lstReferenceValue[r].LIR_MINIMUM_VALUE_CONDITION;
                                                                    referenceValueMappings.LIR_MINIMUM_VALUE = lstReferenceValue[r].LIR_MINIMUM_VALUE;
                                                                    referenceValueMappings.LIR_MAXIMUM_VALUE_CONDITION = lstReferenceValue[r].LIR_MAXIMUM_VALUE_CONDITION;
                                                                    referenceValueMappings.LIR_MAXIMUM_VALUE = lstReferenceValue[r].LIR_MAXIMUM_VALUE;
                                                                    referenceValueMappings.Abnormal_Result_Value_lower = lstReferenceValue[r].Abnormal_Result_Value_lower;
                                                                    referenceValueMappings.Critical_Result_Value_lower = lstReferenceValue[r].Critical_Result_Value_lower;
                                                                    referenceValueMappings.Highly_Critical_Result_Value_lower = lstReferenceValue[r].Highly_Critical_Result_Value_lower;
                                                                    referenceValueMappings.Abnormal_Result_Value = lstReferenceValue[r].Abnormal_Result_Value;
                                                                    referenceValueMappings.Critical_Result_Value = lstReferenceValue[r].Critical_Result_Value;
                                                                    referenceValueMappings.Highly_Critical_Result_Value = lstReferenceValue[r].Highly_Critical_Result_Value;
                                                                    referenceValueMappings.LowerComments = lstReferenceValue[r].LowerComments;
                                                                    referenceValueMappings.HigherComments = lstReferenceValue[r].HigherComments;

                                                                    int retValue = _labsetupRepo.CreateNewReferenceValue(referenceValueMappings, HospitalId);
                                                                }

                                                            }
                                                        }

                                                        List<PickList> pickLists = _labsetupRepo.GetPickListNameDetailsByTestID(Convert.ToInt64(lstTestDetails[i].HospitalID), lstTestDetails[i].TestId);
                                                        if (pickLists.Count > 0)
                                                        {
                                                            for (int pick = 0; pick < pickLists.Count; pick++)
                                                            {
                                                                PickList pickList = new PickList()
                                                                {
                                                                    LIS_PICKLIST_NAME = pickLists[pick].LIS_PICKLIST_NAME,
                                                                    LIS_PICKLIST_CONTENT = pickLists[pick].LIS_PICKLIST_CONTENT,
                                                                    LIS_PICKLIST_TESTID = rowaffected,
                                                                    IsActive = true
                                                                };
                                                                _labsetupRepo.CreateNewPickListDetails(HospitalId, pickList);
                                                            }
                                                        }
                                                    }
                                                    TestID = Convert.ToInt32(rowaffected);
                                                    List<CalculatedParamater> lstCalcFormula = _labsetupRepo.GetCalcFormulaByTestId_ProfileId(commonHISTests[count].ProfileID, Convert.ToInt32(lstTestDetails[i].TestId), commonHISTests[count].HospitalID);
                                                    if (lstCalcFormula.Count > 0)
                                                    {
                                                        CalculatedParamater calculatedParamater = new CalculatedParamater()
                                                        {
                                                            Test_id = TestID,
                                                            Formula = lstCalcFormula[0].Formula,
                                                            ProfileID = ProfileId,
                                                            CreatedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                            ModifiedUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                            CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                                                            ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid),
                                                            HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid")),
                                                            IsActive = true
                                                        };
                                                        _labsetupRepo.SaveFormulaByTestId(calculatedParamater);
                                                    }
                                                }
                                            }
                                            ProfileTest profileTest = new ProfileTest()
                                            {
                                                LIS_ProfileID = ProfileId,
                                                LIS_TestID = Convert.ToInt32(TestID),
                                                LIS_DISPLAYORDER = lstTestDetails[i].LIS_DISPLAYORDER,
                                                LIS_ProfileCreatDt = timezoneUtility.Gettimezone(Timezoneid),
                                                LIS_CreateUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                                LIS_TestRatioAmtCommon = 0,
                                                LIS_TestRatioAmtRefDr = 0,
                                                LIS_TestRatioAmtRefLab = 0,
                                                LIS_TestRatioAmtSPL = 0,
                                                LIS_ProfileActiveFrom = timezoneUtility.GetDateBytimezone(Timezoneid),
                                                HospitalID = HospitalId
                                            };
                                            bool IsSuccess = _labsetupRepo.InsertProfileTest(profileTest);

                                        }
                                        _hospitalRepo.UpdateMaxProfileId(ProfileId, HospitalId);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        Result = "";
                    }
                    if (IsDrftClear)
                        _labsetupRepo.DeleteDrftCommonTestByHospital(HospitalId);
                    Result = "Save Success";
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                Result = "Logical Erorr";
            }
            return Json(Result);
        }
        [HttpGet("GetDraftCommonTestByHospitalSearch")]
        public JsonResult GetDraftCommonTestByHospitalSearch(string SearchTearm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<CommonHISTest> lstResult = new List<CommonHISTest>();
            try
            {
                lstResult = _labsetupRepo.GetDraftCommonTestByHospitalSearch(SearchTearm);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        #endregion

        #region Package
        [HttpGet("GetPackageListByHospitalId")]
        public JsonResult GetPackageListByHospitalId(string Search)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<ServicePackage> lstResult = new List<ServicePackage>();
            try
            {
                if (Search == null)
                {
                    Search = "";
                }
                lstResult = _labsetupRepo.GetPackageListByHospitalId(HospitalID, Search);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetPackageTestDetailsById")]
        public JsonResult GetPackageTestDetailsById(int PackageId)
        {
            List<TestParameter> lstTestDetails = new List<TestParameter>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstTestDetails = _labsetupRepo.GetPackageTestDetailsById(PackageId, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstTestDetails);
        }
        [HttpGet("GetPackTestDetailsById")]
        public JsonResult GetPackTestDetailsById(int PackageId, int TestId)
        {
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPackTestDetailsById(PackageId, TestId, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetPackageAmt")]
        public JsonResult GetPackageAmt(long PackageId)
        {
            List<ServicePackage> lstResult = new List<ServicePackage>();
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _labsetupRepo.GetPackageAmountByHospitalId(HospitalID, PackageId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("SavePackage")]
        public JsonResult SavePackage([FromBody] PackageTest[] packageTests)
        {
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            string Timezoneid = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                if (packageTests.Length > 0)
                {
                    int PackageID = packageTests[0].LIS_PackageID;
                    decimal PackageAmt = packageTests[0].IPRate;
                    string DiscountType = packageTests[0].PackageDiscountType;
                    decimal DiscountAmt = packageTests[0].PackageDiscountAmt;
                    decimal AdjustedAmt = packageTests[0].PackageAdjustedAmt;
                    decimal PackageTotAmt = packageTests[0].PackageTotalAmt;

                    string OPDiscountType = packageTests[0].OPPackageDiscountType;
                    decimal OPDiscountAmt = packageTests[0].OPPackageDiscountAmt;
                    decimal OPAdjustedAmt = packageTests[0].OPPackageAdjustedAmt;
                    decimal OPPackageTotAmt = packageTests[0].OPPackageTotalAmt;
                    bool UpdateAmt = _labsetupRepo.UpdatePackageAmt(PackageID, HospitalID, PackageAmt, DiscountType,
                        DiscountAmt, AdjustedAmt, PackageTotAmt, OPPackageTotAmt, OPDiscountType, OPDiscountAmt, OPAdjustedAmt);
                    bool IsPackageExists = _labsetupRepo.IsPackageIdExistsInPackageTest(PackageID, HospitalID);
                    if (IsPackageExists)
                    {
                        bool IsDelete = _labsetupRepo.DeletePackageTestById(PackageID, HospitalID);
                    }
                    for (int i = 0; i < packageTests.Length; i++)
                    {
                        PackageTest packageTest = new PackageTest()
                        {
                            LIS_PackageID = packageTests[i].LIS_PackageID,
                            LIS_TestID = packageTests[i].LIS_TestID,
                            LIS_DISPLAYORDER = packageTests[i].LIS_DISPLAYORDER,
                            LIS_PackageCreatDt = timezoneUtility.Gettimezone(Timezoneid),
                            LIS_CreateUser = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                            LIS_TestRatioAmtCommon = 0,
                            LIS_TestRatioAmtRefDr = 0,
                            LIS_TestRatioAmtRefLab = 0,
                            LIS_TestRatioAmtSPL = 0,
                            LIS_ProfileActiveFrom = timezoneUtility.GetDateBytimezone(Timezoneid),
                            HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"))
                        };
                        bool IsSuccess = _labsetupRepo.InsertPackageTest(packageTest);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json("Success");
        }
        #endregion
        #region BedMaster
        [HttpPost("CreateNewWardMaster")]
        //Create Service Category by selvendiran 02-09-2021
        public JsonResult CreateNewWardMaster([FromBody] WardMasterInfo wardMasterInfo)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicId = logins[0].ClinicID;
                if (HospitalID > 0)
                {
                    long isCatExists = _bedMasterRepo.IsWardNameExists(wardMasterInfo.HIS_M_BEDWardName, HospitalID, ClinicId);
                    if (isCatExists > 0)
                    {
                        wardMasterInfo.HospitalID = HospitalID;
                        wardMasterInfo.HIS_M_ISWARDactive = true;
                        wardMasterInfo.HIS_BED_CREATEDBY = HttpContext.Session.GetString("Userseqid");
                        wardMasterInfo.HIS_BED_CREATEDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        wardMasterInfo.HIS_BED_MODIFIEDBY = HttpContext.Session.GetString("Userseqid");
                        wardMasterInfo.HIS_BED_MODIFIEDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        wardMasterInfo.ClinicID = ClinicId;
                        int Result = _bedMasterRepo.CreateNewWardMaster(wardMasterInfo);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "Ward Name Already Exists";
                    }

                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpGet("GetAllWardNamneByHospital")]
        public JsonResult GetAllWardNamneByHospital()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<WardMasterInfo> lstResult = new List<WardMasterInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicId = logins[0].ClinicID;
            try
            {
                lstResult = _bedMasterRepo.GetAllWardNamneByHospital(HospitalID, ClinicId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("CreateNewBedCategory")]
        public JsonResult CreateNewBedCategory([FromBody] BedCategoryMasterInfo bedCategoryMaster)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicId = logins[0].ClinicID;
                if (HospitalID > 0)
                {
                    long isCatExists = _bedMasterRepo.IsBedCategoryExists(bedCategoryMaster.HIS_M_BedCategoryName, HospitalID, ClinicId);
                    if (isCatExists > 0)
                    {
                        bedCategoryMaster.HospitalID = HospitalID;
                        bedCategoryMaster.HIS_M_isCategoryActive = true;
                        bedCategoryMaster.HIS_BED_CREATEDBY = HttpContext.Session.GetString("Userseqid");
                        bedCategoryMaster.HIS_BED_CREATEDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        bedCategoryMaster.HIS_BED_MODIFIEDBY = HttpContext.Session.GetString("Userseqid");
                        bedCategoryMaster.HIS_BED_MODIFIEDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        bedCategoryMaster.ClinicID = ClinicId;
                        int Result = _bedMasterRepo.CreateNewBedCategory(bedCategoryMaster);
                        if (Result > 0)
                            Status = "Save Success";
                        else
                            Status = "Error";
                    }
                    else
                    {
                        Status = "Bed Category Name Already Exists";
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpGet("GetAllBedCategoryByHospital")]
        public JsonResult GetAllBedCategoryByHospital()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<BedCategoryMasterInfo> lstResult = new List<BedCategoryMasterInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicId = logins[0].ClinicID;
            try
            {
                lstResult = _bedMasterRepo.GetAllBedCategoryByHospital(HospitalID, ClinicId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetBedCategoryRateByID")]
        public JsonResult GetBedCategoryRateByID(int CategoryID)
        {
            long Result = 0;
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                Result = _bedMasterRepo.GetBedCategoryRateByID(CategoryID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(Result);
        }
        [HttpPost("CreateNewBedMaster")]
        public JsonResult CreateNewBedMaster([FromBody] BedMasterInfo bedMasterInfo)
        {
            string Status = "";
            try
            {

                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
                long ClinicId = logins[0].ClinicID;
                long BedCount = _bedMasterRepo.GetActiveBedCount(HospitalID,ClinicId);
                if (BedCount < bedMasterInfo.NoOfBed)
                {
                    if (HospitalID > 0)
                    {
                        long isCatExists = _bedMasterRepo.IsBedNameExists(bedMasterInfo.HIS_M_BEDDESC, HospitalID, ClinicId);
                        if (isCatExists > 0)
                        {
                            bedMasterInfo.HospitalID = HospitalID;
                            bedMasterInfo.HIS_BED_CREATEDBY = HttpContext.Session.GetString("Userseqid");
                            bedMasterInfo.HIS_BED_CREATEDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            bedMasterInfo.HIS_BED_MODIFIEDBY = HttpContext.Session.GetString("Userseqid");
                            bedMasterInfo.HIS_BED_MODIFIEDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            bedMasterInfo.ClinicID = ClinicId;
                            int Result = _bedMasterRepo.CreateNewBedMaster(bedMasterInfo);
                            if (Result > 0)
                                Status = "Save Success";
                            else
                                Status = "Error";
                        }
                        else
                        {
                            Status = "Bed Name Already Exists";
                        }
                    }
                }
                else
                {
                    Status = "Dear Customer, you have license for " + bedMasterInfo.NoOfBed + " beds only. Please contact "+ BusinessResource.Entity_Support_Email +" for assistance. Thank You.";
                }

            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpGet("GetBedMasterByHospitalID")]
        public JsonResult GetBedMasterByHospitalID()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<BedInfo> lstResult = new List<BedInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicId = logins[0].ClinicID;
            try
            {
                lstResult = _bedMasterRepo.GetBedMasterByHospitalID(HospitalID, ClinicId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("BedNameFreeSearch")]
        public JsonResult BedNameFreeSearch(string SearchTearm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicId = logins[0].ClinicID;
            List<string> lstResult = new List<string>();
            try
            {
                lstResult = _bedMasterRepo.BedNameFreeSearch(SearchTearm, HospitalID,ClinicId);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
        [HttpPost("UpdateBedMasterByID")]
        public JsonResult UpdateBedMasterByID([FromBody] BedMasterInfo bedMasterInfo)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    bedMasterInfo.HospitalID = HospitalID;
                    bedMasterInfo.HIS_BED_CREATEDBY = HttpContext.Session.GetString("Userseqid");
                    bedMasterInfo.HIS_BED_CREATEDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    bedMasterInfo.HIS_BED_MODIFIEDBY = HttpContext.Session.GetString("Userseqid");
                    bedMasterInfo.HIS_BED_MODIFIEDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    int Result = _bedMasterRepo.UpdateBedMasterByID(bedMasterInfo);
                    if (Result > 0)
                        Status = "Save Success";
                    else
                        Status = "Error";
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        [HttpGet("GetBedMasterBySearch")]
        public JsonResult GetBedMasterBySearch(string SearchTearm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<BedInfo> lstResult = new List<BedInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long ClinicId = logins[0].ClinicID;
            try
            {
                if (!string.IsNullOrEmpty(SearchTearm))
                    lstResult = _bedMasterRepo.GetBedMasterBySearch(HospitalID, SearchTearm,ClinicId);
                else
                    lstResult = _bedMasterRepo.GetBedMasterByHospitalID(HospitalID, ClinicId);

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("UpdateBedCategory")]
        public JsonResult UpdateBedCategory([FromBody] BedCategoryMasterInfo bedCategoryMaster)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (HospitalID > 0)
                {
                    bedCategoryMaster.HospitalID = HospitalID;
                    bedCategoryMaster.HIS_M_isCategoryActive = true;
                    bedCategoryMaster.HIS_BED_CREATEDBY = HttpContext.Session.GetString("Userseqid");
                    bedCategoryMaster.HIS_BED_CREATEDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    bedCategoryMaster.HIS_BED_MODIFIEDBY = HttpContext.Session.GetString("Userseqid");
                    bedCategoryMaster.HIS_BED_MODIFIEDTTM = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    int Result = _bedMasterRepo.UpdateBedCategory(bedCategoryMaster);
                    if (Result > 0)
                        Status = "Save Success";
                    else
                        Status = "Error";
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        #endregion
        #region RateSetup
        [HttpGet("RateServiceFreeSearch")]
        public JsonResult RateServiceFreeSearch(string SearchTearm)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                lstResult = _labsetupRepo.RateServiceFreeSearch(SearchTearm, HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllServiceRateByHospitalID")]
        public JsonResult GetAllServiceRateByHospitalID()
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                lstResult = _labsetupRepo.GetAllServiceRateByHospitalID(HospitalID);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
        [HttpGet("GetAllServiceRateByTestId")]
        public JsonResult GetAllServiceRateByTestId(int TestId)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestView> lstResult = new List<TestView>();
            try
            {
                lstResult = _labsetupRepo.GetAllServiceRateByTestId(HospitalID, TestId);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
        [HttpPost("SaveRateSetup")]
        public JsonResult SaveRateSetup([FromBody] RateSetupInfo rateSetupInfo)
        {
            string Status = "";
            try
            {
                long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                if (rateSetupInfo.ServiceType == "OP")
                {
                    int Count = _labsetupRepo.UpdateOPRateSetupByTestId(rateSetupInfo);
                    if (Count > 0)
                        Status = "Save Success";
                    if (rateSetupInfo.RefRate > 0)
                    {
                        Count = _labsetupRepo.UpdateRefDoctorByTestId(rateSetupInfo.TestId);
                    }
                    if (rateSetupInfo.PrefomingRate > 0)
                    {
                        Count = _labsetupRepo.UpdateIsDoctorOnlyByTestId(rateSetupInfo.TestId);
                    }
                }
                else
                {
                    int Count = _labsetupRepo.UpdateIPRateSetupByTestId(rateSetupInfo);
                    if (Count > 0)
                    {
                        if (Count > 0)
                            Status = "Save Success";
                        if (rateSetupInfo.RefRate > 0)
                        {
                            Count = _labsetupRepo.UpdateRefDoctorByTestId(rateSetupInfo.TestId);
                        }
                        if (rateSetupInfo.PrefomingRate > 0)
                        {
                            Count = _labsetupRepo.UpdateIsDoctorOnlyByTestId(rateSetupInfo.TestId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(Status);
        }
        #endregion
        #region Microbiology
        //[HttpGet("MicrobiologyTestNameFreeSearch")]
        //public JsonResult MicrobiologyTestNameFreeSearch(string Search)
        //{
        //    long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
        //    List<TestView> lstResult = new List<TestView>();
        //    try
        //    {
        //        if (!string.IsNullOrWhiteSpace(Search))
        //        {
        //            lstResult = _labsetupRepo.MicrobiologyTestNameFreeSearch(Search,HospitalID);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        _errorlog.WriteErrorLog(ex.ToString());
        //    }
        //    return Json(lstResult);
        //}
        #endregion
        [HttpGet("SearchTestServiceByDepartment")]
        public JsonResult SearchTestServiceByDepartment(string SearchTearm, string Department)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<TestParameter> lstResult = new List<TestParameter>();
            try
            {
                lstResult = _labsetupRepo.GetAllTestListByDeparment(HospitalID, Department,SearchTearm);
            }
            catch (Exception ex)
            {
                string ErrorMsg = ex.ToString();
            }
            return Json(lstResult);
        }
    }
}
