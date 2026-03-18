using BizLayer.Domain;
using BizLayer.Interface;
using BizLayer.Utilities;
using Emr_web.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;
using System.Data;
using System.Globalization;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Emr_web.Controllers.PharmaApi
{
    [Produces("application/json")]
    [Route("Pharma/Dispense")]
    public class DispenseController : Controller
    {
        private readonly IDBConnection _IDBConnection;
        private readonly IErrorlog _errorlog;
        private readonly IDrugFreeSearchRepo _drugFreeSearchRepo;
        private readonly ICashBillRepo _cashBillRepo;
        private readonly IBillHoldRepo _billHoldRepo;
        private readonly IPurchaseOrderRepo _purchaseOrderRepo;
        private readonly IClientMasterRepo _clientMasterRepo;
        private readonly ICurrentStockRepo _currentStockRepo;
        private ICityRepo _cityRepo;
        private IStateRepo _stateRepo;
        private ICountryRepo _CountryRepo;
        private readonly IOrderRepo _orderRepo;
        private readonly IHospitalRepo _hospitalRepo;
        private readonly INewInvoiceRepo _newInvoiceRepo;
        private readonly ISalesReturnRepo _salesReturnRepo;
        public DispenseController(IDBConnection iDBConnection, IErrorlog errorlog, IDrugFreeSearchRepo drugFreeSearchRepo,
            ICashBillRepo cashBillRepo, IBillHoldRepo billHoldRepo, IPurchaseOrderRepo purchaseOrderRepo, IClientMasterRepo clientMasterRepo, ICurrentStockRepo currentStockRepo,
           ICityRepo cityRepo, IStateRepo stateRepo, ICountryRepo countryRepo, IOrderRepo orderRepo, IHospitalRepo hospitalRepo, INewInvoiceRepo newInvoiceRepo, ISalesReturnRepo salesReturnRepo)
        {
            _IDBConnection = iDBConnection;
            _errorlog = errorlog;
            _drugFreeSearchRepo = drugFreeSearchRepo;
            _cashBillRepo = cashBillRepo;
            _billHoldRepo = billHoldRepo;
            _purchaseOrderRepo = purchaseOrderRepo;
            _clientMasterRepo = clientMasterRepo;
            _currentStockRepo = currentStockRepo;
            _cityRepo = cityRepo;
            _stateRepo = stateRepo;
            _CountryRepo = countryRepo;
            _orderRepo = orderRepo;
            _hospitalRepo = hospitalRepo;
            _newInvoiceRepo = newInvoiceRepo;
            _salesReturnRepo = salesReturnRepo;
        }
        [HttpGet("GetDrugSearchByFreeText")]
        public JsonResult GetDrugSearchByFreeText(string SearchTearm, string StoreName, bool isSalesRetrun)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            if (!string.IsNullOrWhiteSpace(SearchTearm))
            {
                var EmptySearch = SearchTearm.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < EmptySearch.Length; i++)
                {
                    if (i == 0)
                    {
                        SearchTearm = EmptySearch[0];
                    }
                    if (i == 1)
                    {
                        SearchTearm = EmptySearch[1];
                    }
                }
            }
            try
            {
                if (!isSalesRetrun)
                    lstResult = _drugFreeSearchRepo.GetDrugSearchByFreeText(SearchTearm, HospitalID, StoreName);
                else
                    lstResult = _drugFreeSearchRepo.GetDrugReturnSearchByFreeText(SearchTearm, HospitalID, StoreName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }



        //Ticket no 425 

        [HttpGet("GetStockTransferSearchByFreeText")]
        public JsonResult GetStockTransferSearchByFreeText(string SearchTearm, string StoreName, bool isSalesRetrun)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DrugFreeSearch> lstResult = new List<DrugFreeSearch>();
            if (!string.IsNullOrWhiteSpace(SearchTearm))
            {
                var EmptySearch = SearchTearm.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < EmptySearch.Length; i++)
                {
                    if (i == 0)
                    {
                        SearchTearm = EmptySearch[0];
                    }
                    if (i == 1)
                    {
                        SearchTearm = EmptySearch[1];
                    }
                }
            }
            try
            {
                if (!isSalesRetrun)
                    lstResult = _drugFreeSearchRepo.GetStockTransferSearchByFreeText(SearchTearm, HospitalID, StoreName);
                else
                    lstResult = _drugFreeSearchRepo.GetDrugReturnSearchByFreeText(SearchTearm, HospitalID, StoreName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }




        [HttpGet("GetCurrentStockByDrugCode")]
        public JsonResult GetCurrentStockByDrugCode(int DrugCode, string StoreName, string GstType, bool isSalesRetrun)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                if (!isSalesRetrun)
                    lstResult = _drugFreeSearchRepo.GetCurrentStockByDrugCode(DrugCode, HospitalID, StoreName, GstType);
                else
                    lstResult = _drugFreeSearchRepo.GetReturnCurrentStockByDrugCode(DrugCode, HospitalID, StoreName, GstType);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetCurrentStockByDrugCodeAndBatch")]
        public JsonResult GetCurrentStockByDrugCodeAndBatch(int DrugCode, string StoreName, string Batch, string GstType, bool isSalesRetrun)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DrugInfo> lstResult = new List<DrugInfo>();
            try
            {
                if (!isSalesRetrun)
                    lstResult = _drugFreeSearchRepo.GetCurrentStockByDrugCodeAndBatch(DrugCode, HospitalID, StoreName, Batch, GstType);
                else
                    lstResult = _drugFreeSearchRepo.GetReturnCurrentStockByDrugCodeAndBatch(DrugCode, HospitalID, StoreName, Batch, GstType);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("GetPatientIDByFreeSearch")]
        public JsonResult GetPatientIDByFreeSearch(string FreeSearch)
        {
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<string> lstResult = new List<string>();
            try
            {
                bool IsConnectedHIS = logins[0].IsConnectedHIS;
                if (IsConnectedHIS)
                    lstResult = _drugFreeSearchRepo.GetPatientIDByFreeSearch(FreeSearch);
                else
                    lstResult = _drugFreeSearchRepo.GetPatientIDBySearchTeram(FreeSearch, HospitalID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());           
            }
            return Json(lstResult);
        }

        [HttpGet("GetPatDeatilsByPatID")]
        public JsonResult GetPatDeatilsByPatID(string PatientID, string PatType, string IPOPtype, string HISCompanyName)
        {
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            List<PatientInfo> lstResult = new List<PatientInfo>();
            long HospitalID = 0;
            long ClinicID = 0;
                try
                {
                string Userid = HttpContext.Session.GetString("Userseqid");

                HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                    ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                    bool IsConnectedHIS = logins[0].IsConnectedHIS;
                    if (IsConnectedHIS)
                        lstResult = _drugFreeSearchRepo.GetPatDeatilsByPatID(PatientID);
                    else
                    {
                    if (PatType == "false" && (HISCompanyName == "" || HISCompanyName == "null"))
                    {
                        lstResult = _drugFreeSearchRepo.GetIPPatientDetailsByPatID(PatientID,HospitalID,ClinicID);
                        var results = lstResult.First();

                        _errorlog.WriteErrorLogforPharmacy($"Patient details ----Patient ID for that Patient {results.Lis_Patient_Id} , Patientname : {results.Lis_PatFirstName}, Clinic ID for Current user  {ClinicID},Clinic ID for that patient {results.ClinicID},User id :{Userid}, PatientType : {results.LIS_Pattype} , IsCompanyPatient:{results.HIS_IsCompany} ");
                    }
                    if (PatType == "IP" || PatType == "true")
                        {
                            lstResult = _drugFreeSearchRepo.GetIPPatientDetailsByPatID(PatientID,HospitalID,ClinicID);
                       var results = lstResult.First();

                        _errorlog.WriteErrorLogforPharmacy($"Patient details ----Patient ID for that Patient {results.Lis_Patient_Id} , Patientname : {results.Lis_PatFirstName}, Clinic ID for Current user  {ClinicID},Clinic ID for that patient {results.ClinicID},User id :{Userid}, PatientType : {results.LIS_Pattype} , IsCompanyPatient:{results.HIS_IsCompany} ");

                        }
                        else
                        {
                            lstResult = _drugFreeSearchRepo.GetNonHISPatinetDeatilsByPatID(PatientID,HospitalID, ClinicID);
                        var results = lstResult.First();

                        if (lstResult.Count == 0)
                            {
                                lstResult = _drugFreeSearchRepo.GetIPPatientDetailsByPatID(PatientID, HospitalID,ClinicID);
                            _errorlog.WriteErrorLogforPharmacy($"Patient details----Patient ID for that Patient {results.Lis_Patient_Id} , Patientname : {results.Lis_PatFirstName}, Clinic ID for Current user   {ClinicID},Clinic ID for that patient {results.ClinicID},User id :{Userid}, PatientType : {results.LIS_Pattype} , IsCompanyPatient:{results.HIS_IsCompany}");

                            }
                        results = lstResult.First();

                        _errorlog.WriteErrorLogforPharmacy($"Patient details----Patient ID for that Patient {results.Lis_Patient_Id}, Patientname : {results.Lis_PatFirstName}, Clinic ID for Current user  {ClinicID},Clinic ID for that patient {results.ClinicID} ,User id :{Userid}, PatientType : {results.LIS_Pattype} , IsCompanyPatient:{results.HIS_IsCompany}");

                        }
                    }
                    if (lstResult.Count > 0) { lstResult[0].ClinicID = ClinicID; }
                }
                catch (Exception ex)
                {
                    _errorlog.WriteErrorLog(ex.ToString());
                    _errorlog.WriteErrorLogforPharmacy(ex.ToString());
                }
                 return Json(lstResult);
        }

        [HttpPost("BillSave")]
        public JsonResult BillSave([FromBody] DispanseInfo dispanseInfo)
        {
            List<PatientInfo> lstResult = new List<PatientInfo>();
            List<PatientInfo> lstResults = new List<PatientInfo>();
            List<BillHeader> billHeaders = new List<BillHeader>();
            List<CashBillDeatilsInfo> cashBillDeatilsInfos = new List<CashBillDeatilsInfo>();
            List<ClientDeatilsInfo> lstClient = new List<ClientDeatilsInfo>();
            List<StoreNameInfo> lstWarehouse = new List<StoreNameInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            List<PatientInfo> lstIPPatient = new List<PatientInfo>();
            long WarehouseId = 0;
            int HIS_Pat_AdmissionID = 0;
            int HIS_AdmitBedID = 0;
            int HIS_CurrentBedID = 0;
            bool retValue = true;
            string ProcessKey = "PHBYSOP";
            string stockMovementProcessKey = "PHBYORD";
            string ErrorDrug = "";
            List<DrugInfo> Validation = CheckStockBeforSave(dispanseInfo.DrugInfos, dispanseInfo.StoreName);
            long IPOrderID = 0;
            string IPPatOrderID = "";
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            string Userid = HttpContext.Session.GetString("Userseqid");
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
     
            lstResult = _drugFreeSearchRepo.GetNonHISPatinetDeatilsByPatID(dispanseInfo.PatinetID, HospitalID, ClinicID);
            lstResults = _drugFreeSearchRepo.GetIPPatientDetailsByPatID(dispanseInfo.PatinetID, HospitalID,ClinicID);
            if(lstResult.Count>0)
            {
                var lstpatients = lstResult.FirstOrDefault();
                _errorlog.WriteErrorLogforPharmacy($"After Bill submiting the patient details--Patient ID for that Patient {dispanseInfo.PatinetID},Patientname : {dispanseInfo.Lis_PatFirstName}, Clinic ID for current login user  {ClinicID},User id :{Userid},Clinic ID for Patient {lstpatients.ClinicID},Current Hospital ID {HospitalID} , PatientType : {dispanseInfo.Lis_Pattype} , IsCompanyPatient:{dispanseInfo.PH_CSH_Company}, Store Name :{dispanseInfo.StoreName}");

            }
            
            else if(lstResults.Count>0)
            {
                var lstpatients = lstResults.FirstOrDefault();

                _errorlog.WriteErrorLogforPharmacy($"After Bill submiting the patient details--Patient ID for that Patient {dispanseInfo.PatinetID},Patientname : {dispanseInfo.Lis_PatFirstName}, Clinic ID for current login user  {ClinicID},User id :{Userid},Clinic ID for Patient {lstpatients.ClinicID},Current Hospital ID {HospitalID} , PatientType : {dispanseInfo.Lis_Pattype} , IsCompanyPatient:{dispanseInfo.PH_CSH_Company}, Store Name :{dispanseInfo.StoreName}");

            }
            else
            {
                _errorlog.WriteErrorLogforPharmacy($"After Bill submiting the patient details--Patient ID for that Patient {dispanseInfo.PatinetID}, Patientname : {dispanseInfo.Lis_PatFirstName}, Clinic ID for current login user  {ClinicID},User id :{Userid},Current Hospital ID {HospitalID} , PatientType : {dispanseInfo.Lis_Pattype} , IsCompanyPatient:{dispanseInfo.PH_CSH_Company}, Store Name :{dispanseInfo.StoreName}");

            }

            if(lstResult.Count>0)
            {

                if (dispanseInfo.Lis_Pattype == "OP" && lstResult[0].LIS_Pattype == "0")
                {
                    // Logic for when Lis_Pattype is "OP" and lstResult[0].LIS_Pattype is "0"
                }
               
                else
                {
                    // Logic for all other cases
                    _errorlog.WriteErrorLogforPharmacy("The data is mismatch in patient details.");
                }



            }
            if (lstResults.Count > 0)
            {
               
                if (dispanseInfo.Lis_Pattype == "IP" && lstResults[0].LIS_Pattype == "1")
                {
                }
                else 
                {
                    _errorlog.WriteErrorLogforPharmacy("The data is mismatch in patient details.");

                }

            }




            try
            {
                if (Validation.Count == 0)
                {
                    if (dispanseInfo.Lis_Pattype == "IP" && dispanseInfo.PaymentMode != "Self Payment")
                    {
                        ProcessKey = "PHBYIPCL";
                        stockMovementProcessKey = "PHBYIPCL";
                    }
                    //if (dispanseInfo.Lis_Pattype == "IP" && dispanseInfo.PaymentMode == "IP Payment")
                    //{

                    //}
                     HospitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                 
                    TimezoneUtility timezoneUtility = new TimezoneUtility();
                    string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                    if (Timezoneid == "" || Timezoneid == null)
                        Timezoneid = "India Standard Time";

                    //Raffi Create for steps //26/08/2021
                    #region Raffi for inserting isfree to true for free dispense 
                    bool isfree = false;
                    string Group = "";
                    if (dispanseInfo.PatinetID == dispanseInfo.Lis_PatFirstName)
                    {
                        isfree = true;
                        Group = dispanseInfo.PatinetID;
                    }
                    #endregion
                    #region Abdullah for Inserting Intent 
                    bool intent = false;
                    if (dispanseInfo.Lis_Pattype == "Intent")
                    {
                        Group = "Intent";
                        intent = true;
                    }
                    #endregion

                    bool IsConnectedHIS = logins[0].IsConnectedHIS;

                    decimal ReceiveAmt = dispanseInfo.CashReceivedAmt + dispanseInfo.CreditCardAmt + dispanseInfo.DebitCardAmt + dispanseInfo.ThroughBankAmt + dispanseInfo.ChequeAmt;
                    int hospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                    if (hospitalId == 0)
                    {
                        retValue = false;
                        return Json(new { retValue = retValue });
                    }

                    lstWarehouse = _clientMasterRepo.GetWarehouseDetailsByName(dispanseInfo.StoreName, HospitalID);
                    if (lstWarehouse.Count > 0)
                    {
                        WarehouseId = lstWarehouse[0].HIS_PH_STOREMASTER;
                        lstClient = _purchaseOrderRepo.GetWarehouseDeatilsByStoreName(dispanseInfo.StoreName,HospitalID);
                    }
                    decimal AmountWihoutRoundOff = 0;

                    if (lstClient.Count > 0)
                    {
                        //bool IsBillRoundOff = lstClient[0].BillRoundOff;
                        //if (!IsBillRoundOff)
                        //{
                        //    //if(dispanseInfo.TotalAmount > dispanseInfo.NetTotlaAmount)
                        //    //{
                        //    //AmountWihoutRoundOff = dispanseInfo.NetTotlaAmount + dispanseInfo.Roundoff;
                        //    //}
                        //    //else
                        //    //{
                        //    //    AmountWihoutRoundOff = dispanseInfo.NetTotlaAmount - dispanseInfo.Roundoff;
                        //    //}
                        //    dispanseInfo.NetTotlaAmount = dispanseInfo.Amount + dispanseInfo.Tax;
                        //    dispanseInfo.Roundoff = 0;
                        //}
                        //else if (dispanseInfo.PaymentMode == "Self Payment")
                        if (dispanseInfo.PaymentMode == "Self Payment" && dispanseInfo.Isroundoff==true)
                        {
                            dispanseInfo.NetTotlaAmount = dispanseInfo.Amount + dispanseInfo.Tax - dispanseInfo.Roundoff;
                        }
                        else if (dispanseInfo.PaymentMode == "Self Payment" && dispanseInfo.Isroundoff == false)
                        {
                            dispanseInfo.NetTotlaAmount = dispanseInfo.Amount + dispanseInfo.Tax;
                            dispanseInfo.Roundoff = 0;

                        }
                        else if (dispanseInfo.PaymentMode == "IP Payment" || dispanseInfo.PaymentMode == "Company Payment")
                        {
                            dispanseInfo.NetTotlaAmount = dispanseInfo.Amount + dispanseInfo.Tax;
                            dispanseInfo.Roundoff = 0;
                            //AmountWihoutRoundOff = dispanseInfo.NetTotlaAmount + dispanseInfo.Roundoff;
                            //dispanseInfo.NetTotlaAmount = AmountWihoutRoundOff;
                        }
                    }
                    else
                    {
                        if (dispanseInfo.PaymentMode == "IP Payment" || dispanseInfo.PaymentMode == "Company Payment")
                        {
                            AmountWihoutRoundOff = dispanseInfo.NetTotlaAmount + dispanseInfo.Roundoff;
                            dispanseInfo.NetTotlaAmount = AmountWihoutRoundOff;
                            dispanseInfo.Roundoff = 0;
                        }
                    }
                    if (ReceiveAmt == 0)
                        dispanseInfo.PendingtoPay = dispanseInfo.NetTotlaAmount;
                    CashBillPatInfo cashBillPatInfo = new CashBillPatInfo()
                    {
                        BillNo = _cashBillRepo.GetCashBillNo(),
                        BillDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        //ProcessKey = "PHBYSOP",
                        ProcessKey = ProcessKey,
                        FinYear = "20-21",
                        Paymentmode = dispanseInfo.PaymentMode,
                        PatientID = dispanseInfo.PatinetID,
                        PatientType = dispanseInfo.Lis_Pattype == "" ? dispanseInfo.PatType : dispanseInfo.Lis_Pattype,                       
                        PatientName = dispanseInfo.Lis_PatFirstName,
                        PatSaluation = "Mr",
                        PatSex = dispanseInfo.Lis_Sex,
                        PhoneNumber = dispanseInfo.Mobile,
                        NetAmount = dispanseInfo.NetTotlaAmount,
                        Roundoff = dispanseInfo.Roundoff,
                        TaxAmount = dispanseInfo.Tax,
                        consession = dispanseInfo.Consession,
                        TotalAmount = dispanseInfo.Amount,
                        CashRecivedAmont = dispanseInfo.CashReceivedAmt + dispanseInfo.CreditCardAmt + dispanseInfo.DebitCardAmt + dispanseInfo.ThroughBankAmt + dispanseInfo.ChequeAmt,
                        CardRecivedAmount = dispanseInfo.CreditCardAmt + dispanseInfo.DebitCardAmt + dispanseInfo.ThroughBankAmt + dispanseInfo.ChequeAmt,
                        pendingtoPay = dispanseInfo.PendingtoPay,
                        CashAdvanceAdjusted = 0,
                        CashAdvanceVoucherNo = 0,
                        CurrentPendingAmount = dispanseInfo.PendingtoPay,
                        IsActive = true,
                        CreatedUser = HttpContext.Session.GetString("Userseqid"),
                        PRECRIPTIONID = "",
                        RefoundAmount = 0,
                        CurrentRefoundAmount = 0,
                        StroeRoom = dispanseInfo.StoreName,
                        PatPhone = dispanseInfo.HIS_PHONE,
                        Grandroundtotal = dispanseInfo.CashReceivedAmt,
                        Patage = dispanseInfo.Lis_AgeYear,
                        RefDoctor = dispanseInfo.LIS_RefDRNAME,
                        GroupName = Group,  // Changed By Raffi for Free dispense
                        isFree = isfree,    // Changed By Raffi for Free dispense
                        IsIntent = intent,    // Changed By Abdullah for  dispense
                        Relation = dispanseInfo.HIS_RELATION,
                        TidNumber = "",
                        Staffcode = "",
                        CompanyName = "",
                        IsClaim = false,
                        Department = "",
                        isResponse = false,
                        orderid = "",
                        claimip = "",
                        tempprocesskey = "",
                        Chequeno = "",
                        Bankname = "",
                        Chequedate = "",
                        Urnno = "",
                        fournum = "",
                        DiscountType = dispanseInfo.DiscountType,
                        DiscountRate = dispanseInfo.DiscountRate,
                        CashAmt = dispanseInfo.CashReceivedAmt,
                        CreditCardAmt = dispanseInfo.CreditCardAmt,
                        DebitCardAmt = dispanseInfo.DebitCardAmt,
                        ThroughBankAmt = dispanseInfo.ThroughBankAmt,
                        ChequeAmt = dispanseInfo.ChequeAmt,
                        CreditCardNumber = dispanseInfo.CreditCardNumber,
                        DebitCardNumber = dispanseInfo.DebitCardNumber,
                        BankRefNum = dispanseInfo.BankRefNum,
                        HospitalID = hospitalId,
                        StoreName = dispanseInfo.StoreName,
                        IsCompanyBill = dispanseInfo.IsCompanyBill,
                        PH_CSH_CompanyId = dispanseInfo.PH_CSH_CompanyId,
                        PH_CSH_Company = dispanseInfo.PH_CSH_Company,
                        PH_CSH_StaffCode = dispanseInfo.PH_CSH_StaffCode,
                        PH_CSH_Department = dispanseInfo.PH_CSH_Department,
                        PH_CSH_IsResponse = dispanseInfo.PH_CSH_IsResponse,
                        PatinetAge = dispanseInfo.Lis_AgeYear,
                        IsInsuranceBill = dispanseInfo.IsInsuranceBill,
                        InsuranceId = dispanseInfo.InsuranceId,
                        InsuranceName = dispanseInfo.InsuranceName,
                        ClinicID=ClinicID,
                        Isroundoff = dispanseInfo.Isroundoff
                    };
                    long isBillExits = _cashBillRepo.IsPharmacyBillExists(cashBillPatInfo.BillNo);
                    if (isBillExits > 0)
                        cashBillPatInfo.BillNo++;
                    int CashBillHeader = _cashBillRepo.CreateNewCashBillHeader(cashBillPatInfo);
                    if (CashBillHeader > 0)
                    {
                        List<CashBillDeatilsInfo> cashBillDetailList = new List<CashBillDeatilsInfo>();
                        for (int count = 0; count < dispanseInfo.DrugInfos.Count; count++)
                        {
                            DateTime ExDate = DateTime.Now;
                            DateTime RunningExpiryDate = GetDataformat(dispanseInfo.DrugInfos[count].ExpiryDt, ExDate);
                            CashBillDeatilsInfo cashBillDeatilsInfo = new CashBillDeatilsInfo()
                            {
                                PH_CSHDTL_BILLNO = cashBillPatInfo.BillNo,
                                PH_CSHDTL_DRUGCODE = dispanseInfo.DrugInfos[count].PH_CUR_DRUGCODE,
                                PH_CSHDTL_DRUG_QTY = dispanseInfo.DrugInfos[count].Qty,
                                PH_CSHDTL_DRUGBATCHNO = dispanseInfo.DrugInfos[count].PH_CUR_STOCK_BATCHNO,
                                PH_CSHDTL_DRUGEXPIRYDT = RunningExpiryDate.ToString("yyyy-MM-dd"),
                                PH_CSHDTL_DRUG_AMTEACH = dispanseInfo.DrugInfos[count].PH_CUR_STOCK_BILLINGPRICE,
                                PH_CSHDTL_DRUG_ROWTOTALAMT = dispanseInfo.DrugInfos[count].Amount,
                                PH_CSHDTL_DRUG_CONCESSION_AMT = 0,
                                PH_CSHDTL_DRUG_TAXPERCENT = dispanseInfo.DrugInfos[count].PH_ITEM_DRUG_VAT,
                                PHCSHDTL_DRUG_TAXVALUE = dispanseInfo.DrugInfos[count].Tax,
                                PH_CSHDTL_DRUG_NETTAMT = dispanseInfo.DrugInfos[count].TotalAmount,
                                PH_CSHDTL_DRUG_ISACTIVE = true,
                                PH_CSHDTL_DRUGSTOCK_BEFOREDISPENSE = dispanseInfo.DrugInfos[count].PH_CUR_STOCK,
                                DiscountPrecenatge = dispanseInfo.DrugInfos[count].DiscountPre
                            };
                            cashBillDeatilsInfo.PH_CSHDTL_TRANSID = _cashBillRepo.CreateNewCashBillDetails(cashBillDeatilsInfo);
                            cashBillDetailList.Add(cashBillDeatilsInfo);
                        }
                        int updateConfig = _cashBillRepo.UpdateBillConfig(cashBillPatInfo.BillNo);
                        _errorlog.WriteErrorLogforPharmacy($"After Bill submiting the patient details--Patient ID for that Patient {dispanseInfo.PatinetID},Bill No : {cashBillPatInfo.BillNo}, Patientname : {dispanseInfo.Lis_PatFirstName}, Clinic ID for current login user  {ClinicID},User id :{Userid},Current Hospital ID {HospitalID} , PatientType : {dispanseInfo.Lis_Pattype} , IsCompanyPatient:{dispanseInfo.PH_CSH_Company}, Store Name :{dispanseInfo.StoreName}");
                        for (int count = 0; count < dispanseInfo.DrugInfos.Count; count++)
                        {
                            string storeName = dispanseInfo.StoreName;
                            string Batch = dispanseInfo.DrugInfos[count].PH_CUR_STOCK_BATCHNO;
                            int DrugCode = dispanseInfo.DrugInfos[count].PH_CUR_DRUGCODE;
                            List<CurrentStockTimeStamp> currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, DrugCode, storeName);
                            if (currentStockTimes.Count > 0)
                            {
                                byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                                currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, DrugCode, storeName, LastTimeStamp);
                                if (currentStockTimes.Count > 0)
                                {
                                }
                                else
                                {
                                    currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, DrugCode, storeName);
                                }
                                int Qty = dispanseInfo.DrugInfos[count].Qty;
                                int CurrentStock = 0;
                                if (currentStockTimes[0].PH_CUR_STOCK >= Qty)
                                    CurrentStock = currentStockTimes[0].PH_CUR_STOCK - Qty;
                                string Remarks = "Dispense";
                                string Reference = cashBillPatInfo.BillNo.ToString();
                                int StockUpdate = _cashBillRepo.UpdateCurrentStockMinus(CurrentStock, storeName, Batch, DrugCode, Remarks, Reference);
                                DateTime ExDate = DateTime.Now;
                                DateTime RunningExpiryDate = GetDataformat(dispanseInfo.DrugInfos[count].ExpiryDt, ExDate);
                                StockMovement stockMovement = new StockMovement
                                {
                                    PH_RUN_PROCESSIDKEY = stockMovementProcessKey,
                                    PH_RUN_STORENAME = storeName,
                                    PH_RUN_DRUGCODE = DrugCode,
                                    PH_RUN_STOCK_TRANSACTVALUE = Qty,
                                    PH_RUN_STOCK_AFTERTRANSACT = CurrentStock,
                                    PH_RUN_STOCK_LEFTOUTINBATCH = currentStockTimes[0].PH_CUR_STOCK,
                                    PH_RUN_BATCHNO = Batch,
                                    PH_RUN_EXPIRYDT = RunningExpiryDate.ToString("yyyy-MM-dd"),
                                    PH_RUN_DOC_HDRNO = 1,
                                    PH_RUN_DOC_DTLNO = 1,
                                    PH_RUN_PROCESSDATE = DateTime.Now.ToString("yyyy-MM-dd"),
                                    PH_RUN_FINYEAR = "20-21",
                                    PH_RUN_TRANSACT_ISACTIVE = true,
                                    PH_RUN_CREATEDUSER = HttpContext.Session.GetString("Userseqid"),
                                    PH_RUN_CREATEDDTTIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                };
                                int StockMovementUpdate = _cashBillRepo.InsertStockMovement(stockMovement);
                            }
                        }

                        if (IsConnectedHIS)
                        {
                            if (dispanseInfo.Lis_Pattype == "IP" && dispanseInfo.PaymentMode != "Self Payment")
                            {
                                int HIS_IP_OrderID = _cashBillRepo.GetMaxIPOrderId_Config();
                                List<HIS_Pat_AdmissionMain> hIS_Pat_AdmissionMain = new List<HIS_Pat_AdmissionMain>();
                                hIS_Pat_AdmissionMain = _cashBillRepo.GetIPDetailsByPatientID(dispanseInfo.PatinetID);

                                if (hIS_Pat_AdmissionMain.Count > 0)
                                {
                                    HIS_Pat_AdmissionID = hIS_Pat_AdmissionMain[0].HIS_Pat_AdmissionID;
                                    HIS_AdmitBedID = hIS_Pat_AdmissionMain[0].HIS_AdmitBedID;
                                    HIS_CurrentBedID = hIS_Pat_AdmissionMain[0].HIS_CurrentBedID;
                                }
                                HIS_IP_ORDER hIS_IP_ORDER = new HIS_IP_ORDER()
                                {
                                    HIS_IP_ORDERID = HIS_IP_OrderID,
                                    HIS_IP_ORDERStartDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                    HIS_IP_OrderPatID = dispanseInfo.PatinetID,
                                    HIS_IP_ADMISSIONID = HIS_Pat_AdmissionID,
                                    HIS_IP_ORDERTYPE = "1",
                                    HIS_IP_OrderDt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                    HIS_IP_ORDER_PayFlag = false,
                                    HIS_IP_FirstAdmitBedID = HIS_AdmitBedID,
                                    HIS_IP_CurrentBedID = HIS_CurrentBedID,
                                    HIS_IP_OrdersClosed_Status = false,
                                    HIS_IP_OrderCreateDttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                    HIS_IP_OrderIsActive = true,
                                    HIS_IP_LocationId = "1",
                                    HIS_IP_Order_DocID = "0",
                                    PH_Bill_no = cashBillPatInfo.BillNo
                                };
                                int OrderID = _cashBillRepo.CreateNewHIS_IP_Order(hIS_IP_ORDER);
                                if (OrderID > 0)
                                {
                                    int UpdatedOrderID = HIS_IP_OrderID + 1;
                                    _cashBillRepo.UpdateIPOrder_Config(UpdatedOrderID);
                                    int HIS_IP_ORDER_TestID = _cashBillRepo.GetTestId_PHARM();

                                    if (dispanseInfo.DrugInfos.Count > 0)
                                    {
                                        decimal TotalBillAmount = dispanseInfo.DrugInfos.Sum(x => x.TotalAmount);

                                        HIS_IP_ORDERDTL hIS_IP_ORDERDTL = new HIS_IP_ORDERDTL()
                                        {
                                            HIS_IP_PatAdmissionID = HIS_Pat_AdmissionID,
                                            HIS_IP_ORDERID = HIS_IP_OrderID,
                                            HIS_IP_BedID_whileOrder = HIS_CurrentBedID,
                                            HIS_IP_ORDER_TestID = HIS_IP_ORDER_TestID,
                                            HIS_IP_Order_Trans_Dt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                            HIS_IP_ORDER_isStat = false,
                                            HIS_IP_OrdQty = 1,
                                            HIS_IP_OrdPrice = TotalBillAmount,
                                            HIS_IP_Ord_RowTotal = TotalBillAmount,
                                            HIS_IP_ORDER_CancelFlag = false,
                                            HIS_IP_LocationId = "1",
                                            HIS_IP_Order_DocID = 0,
                                            HIS_IP_OrderCreatedUserCode = 1,
                                            HIS_IP_OrderCreatedDttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                            ISPACKAGE = false
                                        };
                                        _cashBillRepo.CreateNewHIS_IP_OrderDtl(hIS_IP_ORDERDTL);
                                    }

                                    //for (int count = 0; count < dispanseInfo.DrugInfos.Count; count++)
                                    //{
                                    //HIS_IP_ORDERDTL hIS_IP_ORDERDTL = new HIS_IP_ORDERDTL()
                                    //{
                                    //    HIS_IP_PatAdmissionID = HIS_Pat_AdmissionID,
                                    //    HIS_IP_ORDERID = HIS_IP_OrderID,
                                    //    HIS_IP_BedID_whileOrder = HIS_CurrentBedID,
                                    //    HIS_IP_ORDER_TestID = HIS_IP_ORDER_TestID,
                                    //    HIS_IP_Order_Trans_Dt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                    //    HIS_IP_ORDER_isStat = false,
                                    //    HIS_IP_OrdQty = dispanseInfo.DrugInfos[count].Qty,
                                    //    HIS_IP_OrdPrice = dispanseInfo.DrugInfos[count].PH_CUR_STOCK_BILLINGPRICE,
                                    //    HIS_IP_Ord_RowTotal = dispanseInfo.DrugInfos[count].TotalAmount,
                                    //    HIS_IP_ORDER_CancelFlag = false,
                                    //    HIS_IP_LocationId = "1",
                                    //    HIS_IP_Order_DocID = 0,
                                    //    HIS_IP_OrderCreatedUserCode = 1,
                                    //    HIS_IP_OrderCreatedDttime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                    //    ISPACKAGE = false
                                    //};

                                    //}

                                }
                            }
                        }
                        else
                        {
                            if (dispanseInfo.Lis_Pattype == "IP" && dispanseInfo.PaymentMode == "IP Payment")
                            {
                                lstIPPatient = _drugFreeSearchRepo.GetIPPatientDetailsByPatID(dispanseInfo.PatinetID, HospitalID, ClinicID);
                                HospitalMaster MaxIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalID);

                                IPOrderID = MaxIDHospital.MaxIPOrderID + 1;
                                if (MaxIDHospital.IPOrderPrefix == "" || MaxIDHospital.IPOrderPrefix == null)
                                    MaxIDHospital.IPOrderPrefix = "IP";

                                IPPatOrderID = MaxIDHospital.IPOrderPrefix + IPOrderID.ToString();

                                IPOrderHeader iPOrderHeader = new IPOrderHeader()
                                {
                                    HIS_IP_ORDERStartDate = timezoneUtility.Gettimezone(Timezoneid),
                                    HIS_IP_PatOrderID = IPPatOrderID,
                                    HIS_IP_OrderPatID = dispanseInfo.PatinetID,
                                    HIS_IP_ADMISSIONID = Convert.ToInt32(lstIPPatient[0].AdmitID),
                                    HIS_IP_ORDERTYPE = "",
                                    HIS_IP_OrderDt = timezoneUtility.Gettimezone(Timezoneid),
                                    HIS_IP_ORDER_PayFlag = false,
                                    HIS_IP_FirstAdmitBedID = Convert.ToInt32(lstIPPatient[0].BedID),
                                    HIS_IP_CurrentBedID = Convert.ToInt32(lstIPPatient[0].BedID),
                                    HIS_IP_OrderIsActive = true,
                                    PH_Grand_total = dispanseInfo.NetTotlaAmount,
                                    HospitalID = HospitalID,
                                    PH_Bill_no = cashBillPatInfo.BillNo
                                };

                                List<IPOrderHeader> IsIPOrderIDExists = _orderRepo.IsIPPatOrderIDExist(IPPatOrderID, HospitalID);
                                if (IsIPOrderIDExists.Count > 0)
                                {
                                    MaxIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalID);
                                    if (MaxIDHospital.IPOrderPrefix == "" || MaxIDHospital.IPOrderPrefix == null)
                                        MaxIDHospital.IPOrderPrefix = "IP";

                                    IPOrderID = MaxIDHospital.MaxIPOrderID + 1;
                                    iPOrderHeader.HIS_IP_PatOrderID = MaxIDHospital.IPOrderPrefix + IPOrderID.ToString();
                                }

                                bool isIPOrderSuccess = _orderRepo.CreateNewIPOrder(iPOrderHeader);

                                if (isIPOrderSuccess)
                                {
                                    _hospitalRepo.UpdateMaxOrderIDByHospital(IPOrderID, HospitalID, "IPOrderID");
                                    long IP_Pharmacy_TestID = _cashBillRepo.GetPHARM_TestIDByHospitalId(HospitalID);

                                    foreach (var detail in cashBillDetailList)
                                    {
                                        IPOrderDtl iPOrderDtl = new IPOrderDtl()
                                        {
                                            HIS_IP_PatAdmissionID = Convert.ToInt32(lstIPPatient[0].AdmitID),
                                            HIS_IP_ORDERID = iPOrderHeader.HIS_IP_ORDERID,
                                            HIS_IP_PatOrderID = iPOrderHeader.HIS_IP_PatOrderID,
                                            HIS_IP_BedID_whileOrder = 0,
                                            HIS_IP_ORDER_TestID = IP_Pharmacy_TestID,
                                            HIS_IP_Order_Trans_Dt = timezoneUtility.Gettimezone(Timezoneid),
                                            HIS_IP_ORDER_isStat = false,
                                            HIS_IP_OrdQty = detail.PH_CSHDTL_DRUG_QTY,
                                            HIS_IP_OrdPrice = detail.PH_CSHDTL_DRUG_AMTEACH,
                                            HIS_IP_Ord_RowTotal = detail.PH_CSHDTL_DRUG_NETTAMT,
                                            HIS_IP_ORDER_CancelFlag = false,
                                            HIS_IP_OrderCreatedUserCode = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            HIS_IP_OrderCreatedDttime = timezoneUtility.Gettimezone(Timezoneid),
                                            ISPACKAGE = false,
                                            UPDATE_USER = timezoneUtility.Gettimezone(Timezoneid),
                                            UPDATE_DATETIME = timezoneUtility.Gettimezone(Timezoneid),
                                            HIS_OP_Orderid = 0,
                                            HIS_IP_Order_DocID = 0,
                                            PharmacyDetailId = detail.PH_CSHDTL_TRANSID
                                        };

                                        int result = _orderRepo.CreateNewIP_OrderDtl(iPOrderDtl);
                                    }
                                }
                            }
                            else if (dispanseInfo.Lis_Pattype == "IP" &&
                                (dispanseInfo.PaymentMode == "Company Payment" || dispanseInfo.PaymentMode == "Insurance Payment"))
                            {
                                lstIPPatient = _drugFreeSearchRepo.GetIPPatientDetailsByPatID(dispanseInfo.PatinetID, HospitalID, ClinicID);
                                HospitalMaster MaxIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalID);

                                IPOrderID = MaxIDHospital.MaxIPOrderID + 1;
                                if (MaxIDHospital.IPOrderPrefix == "" || MaxIDHospital.IPOrderPrefix == null)
                                    MaxIDHospital.IPOrderPrefix = "IP";

                                IPPatOrderID = MaxIDHospital.IPOrderPrefix + IPOrderID.ToString();

                                IPOrderHeader iPOrderHeader = new IPOrderHeader()
                                {
                                    HIS_IP_ORDERStartDate = timezoneUtility.Gettimezone(Timezoneid),
                                    HIS_IP_PatOrderID = IPPatOrderID,
                                    HIS_IP_OrderPatID = dispanseInfo.PatinetID,
                                    HIS_IP_ADMISSIONID = Convert.ToInt32(lstIPPatient[0].AdmitID),
                                    HIS_IP_ORDERTYPE = "",
                                    HIS_IP_OrderDt = timezoneUtility.Gettimezone(Timezoneid),
                                    HIS_IP_ORDER_PayFlag = false,
                                    HIS_IP_FirstAdmitBedID = Convert.ToInt32(lstIPPatient[0].BedID),
                                    HIS_IP_CurrentBedID = Convert.ToInt32(lstIPPatient[0].BedID),
                                    HIS_IP_OrderIsActive = true,
                                    PH_Grand_total = dispanseInfo.NetTotlaAmount,
                                    HospitalID = HospitalID,
                                    PH_Bill_no = cashBillPatInfo.BillNo
                                };

                                List<IPOrderHeader> IsIPOrderIDExists = _orderRepo.IsIPPatOrderIDExist(IPPatOrderID, HospitalID);
                                if (IsIPOrderIDExists.Count > 0)
                                {
                                    MaxIDHospital = _hospitalRepo.GetMaxIDByHospital(HospitalID);
                                    if (MaxIDHospital.IPOrderPrefix == "" || MaxIDHospital.IPOrderPrefix == null)
                                        MaxIDHospital.IPOrderPrefix = "IP";

                                    IPOrderID = MaxIDHospital.MaxIPOrderID + 1;
                                    iPOrderHeader.HIS_IP_PatOrderID = MaxIDHospital.IPOrderPrefix + IPOrderID.ToString();
                                }

                                bool isIPOrderSuccess = _orderRepo.CreateNewIPOrder(iPOrderHeader);

                                if (isIPOrderSuccess)
                                {
                                    _hospitalRepo.UpdateMaxOrderIDByHospital(IPOrderID, HospitalID, "IPOrderID");
                                    long IP_Pharmacy_TestID = _cashBillRepo.GetPHARM_TestIDByHospitalId(HospitalID);

                                    bool IsCompany = false;
                                    long CompanyID = 0;
                                    bool IsInsurance = false;
                                    int InsuranceID = 0;
                                    List<AdmissionInfo> lstAdmitDetails =
                                        _orderRepo.GetAdmissionInfoByAdmitID(lstIPPatient[0].AdmitID, HospitalID);

                                    if (lstAdmitDetails.Count > 0)
                                    {
                                        if (lstAdmitDetails[0].HIS_IsCompany)
                                        {
                                            IsCompany = true;
                                            CompanyID = lstAdmitDetails[0].HIS_CompanyID;
                                        }
                                        else if (lstAdmitDetails[0].HIS_Insuranceactive)
                                        {
                                            IsInsurance = true;
                                            InsuranceID = lstAdmitDetails[0].HIS_InsuranceCompanyID;
                                        }
                                    }

                                    foreach (var detail in cashBillDetailList)
                                    {
                                        IPOrderDtl iPOrderDtl = new IPOrderDtl()
                                        {
                                            HIS_IP_PatAdmissionID = Convert.ToInt32(lstIPPatient[0].AdmitID),
                                            HIS_IP_ORDERID = iPOrderHeader.HIS_IP_ORDERID,
                                            HIS_IP_PatOrderID = iPOrderHeader.HIS_IP_PatOrderID,
                                            HIS_IP_BedID_whileOrder = 0,
                                            HIS_IP_ORDER_TestID = IP_Pharmacy_TestID,
                                            HIS_IP_Order_Trans_Dt = timezoneUtility.Gettimezone(Timezoneid),
                                            HIS_IP_ORDER_isStat = false,
                                            HIS_IP_OrdQty = detail.PH_CSHDTL_DRUG_QTY,
                                            HIS_IP_OrdPrice = detail.PH_CSHDTL_DRUG_AMTEACH,
                                            HIS_IP_Ord_RowTotal = detail.PH_CSHDTL_DRUG_NETTAMT,
                                            HIS_IP_ORDER_CancelFlag = false,
                                            HIS_IP_OrderCreatedUserCode = Convert.ToInt32(HttpContext.Session.GetString("Userseqid")),
                                            HIS_IP_OrderCreatedDttime = timezoneUtility.Gettimezone(Timezoneid),
                                            ISPACKAGE = false,
                                            UPDATE_USER = timezoneUtility.Gettimezone(Timezoneid),
                                            UPDATE_DATETIME = timezoneUtility.Gettimezone(Timezoneid),
                                            HIS_OP_Orderid = 0,
                                            HIS_IP_Order_DocID = 0,
                                            IsCompany = IsCompany,
                                            CompanyID = CompanyID,
                                            IsInsurance = IsInsurance,
                                            InsuranceID = InsuranceID,
                                            PharmacyDetailId = detail.PH_CSHDTL_TRANSID
                                        };

                                        int result = _orderRepo.CreateNewIP_OrderDtl(iPOrderDtl);
                                    }
                                }
                            }
                        }

                        billHeaders = _cashBillRepo.GetCashBillHeaderByBillNo(cashBillPatInfo.BillNo);
                        string userName = Encrypt_Decrypt.Decrypt(billHeaders[0].UserName.ToString());
                        billHeaders[0].UserName = userName;
                        cashBillDeatilsInfos = _cashBillRepo.GetCashBillDeatilsByBillNo(cashBillPatInfo.BillNo);
                        cashBillDeatilsInfos = cashBillDeatilsInfos.GroupBy(c => new { c.PH_CUR_DRUGBRANDNAME, c.PH_CSHDTL_DRUGBATCHNO }).Select(c => c.First()).ToList();
                        decimal AmountSum = cashBillDeatilsInfos.Sum(p => p.PH_CSHDTL_DRUG_AMTEACH * p.PH_CSHDTL_DRUG_QTY);
                        decimal DisAmountSum = cashBillDeatilsInfos.Sum(p => p.DiscountPrecenatge * p.PH_CSHDTL_DRUG_QTY);
                        billHeaders[0].PH_CSH_CONCESSION = AmountSum - DisAmountSum;
                        if (dispanseInfo.HoldBillId > 0)
                        {
                            int result = _billHoldRepo.DeleteHoldBillHeader(dispanseInfo.HoldBillId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                _errorlog.WriteErrorLogforPharmacy(ex.ToString());
                _errorlog.WriteErrorLogforPharmacy($"Clinic ID for current user in Exception: {ClinicID} {dispanseInfo.Lis_Pattype}");

                string ErrorMsg = ex.ToString();
            }
            return Json(new { PrintHeader = billHeaders, PrintDeatils = cashBillDeatilsInfos, ClientDetails = lstClient, ErrorList = Validation });
        }
        private List<DrugInfo> CheckStockBeforSave(List<DrugInfo> DrugInfos, string StorName)
        {
            List<DrugInfo> ErrorList = new List<DrugInfo>();
            try
            {
                if (DrugInfos.Count > 0)
                {
                    for (int count = 0; count < DrugInfos.Count; count++)
                    {
                        string storeName = StorName;
                        string Batch = DrugInfos[count].PH_CUR_STOCK_BATCHNO;
                        int DrugCode = DrugInfos[count].PH_CUR_DRUGCODE;
                        List<CurrentStockTimeStamp> currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, DrugCode, storeName);
                        if (currentStockTimes.Count > 0)
                        {
                            int Qty = DrugInfos[count].Qty;
                            int currentstock = currentStockTimes[0].PH_CUR_STOCK;
                            if (Qty <= currentstock)
                            {

                            }
                            else
                            {
                                DrugInfo drugInfo = new DrugInfo()
                                {
                                    PH_CUR_DRUGBRANDNAME = DrugInfos[count].PH_CUR_DRUGBRANDNAME,
                                    PH_CUR_STOCK_BATCHNO = DrugInfos[count].PH_CUR_STOCK_BATCHNO,
                                    PH_CUR_STOCK = currentStockTimes[0].PH_CUR_STOCK,
                                    PH_CUR_DRUGCODE = DrugInfos[count].PH_CUR_DRUGCODE

                                };
                                ErrorList.Add(drugInfo);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return ErrorList;
        }
        [HttpGet("GetBillReprint")]
        public JsonResult GetBillReprint(long BillNo)
        {
            List<BillHeader> billHeaders = new List<BillHeader>();
            List<SalesInfo> lstResult = new List<SalesInfo>();
            List<CashBillDeatilsInfo> cashBillDeatilsInfos = new List<CashBillDeatilsInfo>();
            List<ClientDeatilsInfo> lstClient = new List<ClientDeatilsInfo>();
            List<StoreNameInfo> lstWarehouse = new List<StoreNameInfo>();
            long HospitalId = 0;
            long WarehouseId = 0;
            string StoreName = "";
            try
            {
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                string Userid = HttpContext.Session.GetString("Userseqid");
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                billHeaders = _cashBillRepo.GetCashBillHeaderByBillNo(BillNo);
                string userName = Encrypt_Decrypt.Decrypt(billHeaders[0].UserName.ToString());
                billHeaders[0].UserName = userName;
                cashBillDeatilsInfos = _cashBillRepo.GetCashBillDeatilsByBillNo(BillNo);
                lstResult = _cashBillRepo.GetSalesReturnDtlforPrintByBillNo(BillNo, HospitalId);
                cashBillDeatilsInfos = cashBillDeatilsInfos.GroupBy(c => new { c.PH_CUR_DRUGBRANDNAME, c.PH_CSHDTL_DRUGBATCHNO }).Select(c => c.First()).ToList();
                decimal AmountSum = cashBillDeatilsInfos.Sum(p => p.PH_CSHDTL_DRUG_AMTEACH * p.PH_CSHDTL_DRUG_QTY);
                decimal DisAmountSum = cashBillDeatilsInfos.Sum(p => p.DiscountPrecenatge * p.PH_CSHDTL_DRUG_QTY);
                billHeaders[0].PH_CSH_CONCESSION = AmountSum - DisAmountSum;
                if(billHeaders.Count>0)
                {
                    _errorlog.WriteErrorLogforPharmacy($" Bill Reprint patient details--Patient ID for that Patient {billHeaders[0].PH_CSH_PATID},Bill No :{billHeaders[0].PH_CSH_BILLNO},Patientname : {billHeaders[0].PH_CSH_PATNAME}, Clinic ID for current login user  {ClinicID},User id :{Userid},Clinic ID for Patient {billHeaders[0].ClinicID},Current Hospital ID {HospitalId} , PatientType : {billHeaders[0].PH_CSH_PATTYPE} , IsCompanyPatient:{billHeaders[0].PH_CSH_Company}, Store Name :{billHeaders[0].StoreName}");

                }

                if (billHeaders.Count > 0)
                {
                    StoreName = billHeaders[0].StoreName;
                    lstWarehouse = _clientMasterRepo.GetWarehouseDetailsByName(StoreName, HospitalId);
                    if (lstWarehouse.Count > 0)
                    {
                        WarehouseId = lstWarehouse[0].HIS_PH_STOREMASTER;
                        lstClient = _purchaseOrderRepo.GetWarehouseDeatilsByStoreName(StoreName, HospitalId);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                _errorlog.WriteErrorLogforPharmacy(ex.ToString());
            }
            return Json(new { PrintHeader = billHeaders, PrintDeatils = cashBillDeatilsInfos, ClientDetails = lstClient, ReturnDetails=lstResult });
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
        [HttpGet("GetLast100BillHeader")]
        public JsonResult GetLast100BillHeader(string StoreName)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            try
            {
                long HosPitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _cashBillRepo.GetLast100BillHeader(HosPitalID, StoreName, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetBillCancel")]
        public JsonResult GetBillCancel(long BillNo)
        {
            List<BillHeader> billHeaders = new List<BillHeader>();
            List<CashBillDeatilsInfo> cashBillDeatilsInfos = new List<CashBillDeatilsInfo>();
            try
            {
                billHeaders = _cashBillRepo.GetCashBillHeaderByBillNo(BillNo);
                if (billHeaders.Count > 0)
                {
                    cashBillDeatilsInfos = _cashBillRepo.GetCashBillDeatilsByBillNo(BillNo);
                    if (cashBillDeatilsInfos.Count > 0)
                    {
                        cashBillDeatilsInfos = cashBillDeatilsInfos.GroupBy(c => new { c.PH_CUR_DRUGBRANDNAME, c.PH_CSHDTL_DRUGBATCHNO }).Select(c => c.First()).ToList();
                        for (int count = 0; count < cashBillDeatilsInfos.Count; count++)
                        {
                            string Batch = cashBillDeatilsInfos[count].PH_CSHDTL_DRUGBATCHNO;
                            int Qty = Convert.ToInt32(cashBillDeatilsInfos[count].PH_CSHDTL_DRUG_QTY);
                            string ProcessKey = billHeaders[0].PH_CSH_PROCESSKEY;
                            string ExpiryDate = cashBillDeatilsInfos[count].ExpiryDt;
                            string StoreName = billHeaders[0].StoreName;
                            int DrugCode = Convert.ToInt32(cashBillDeatilsInfos[count].PH_CSHDTL_DRUGCODE);
                            List<CurrentStockTimeStamp> currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, DrugCode, StoreName);
                            byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                            currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, DrugCode, StoreName, LastTimeStamp);
                            if (currentStockTimes.Count > 0)
                            {
                            }
                            else
                            {
                                currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, DrugCode, StoreName);
                            }
                            int CurrentStock = currentStockTimes[0].PH_CUR_STOCK + Qty;
                            string Remarks = "BillCancel";
                            string Reference = BillNo.ToString();
                            int StockUpdate = _cashBillRepo.UpdateCurrentStockMinus(CurrentStock, StoreName, Batch, DrugCode, Remarks, Reference);
                            DateTime ExDate = DateTime.Now;
                            DateTime RunningExpiryDate = GetDataformat(ExpiryDate, ExDate);
                            StockMovement stockMovement = new StockMovement
                            {
                                PH_RUN_PROCESSIDKEY = ProcessKey,
                                PH_RUN_STORENAME = StoreName,
                                PH_RUN_DRUGCODE = DrugCode,
                                PH_RUN_STOCK_TRANSACTVALUE = Qty,
                                PH_RUN_STOCK_AFTERTRANSACT = CurrentStock,
                                PH_RUN_STOCK_LEFTOUTINBATCH = currentStockTimes[0].PH_CUR_STOCK,
                                PH_RUN_BATCHNO = Batch,
                                PH_RUN_EXPIRYDT = RunningExpiryDate.ToString("yyyy-MM-dd"),
                                PH_RUN_DOC_HDRNO = 1,
                                PH_RUN_DOC_DTLNO = 1,
                                PH_RUN_PROCESSDATE = DateTime.Now.ToString("yyyy-MM-dd"),
                                PH_RUN_FINYEAR = "20-21",
                                PH_RUN_TRANSACT_ISACTIVE = true,
                                PH_RUN_CREATEDUSER = HttpContext.Session.GetString("Userseqid"),
                                PH_RUN_CREATEDDTTIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            };
                            int StockMovementUpdate = _cashBillRepo.InsertStockMovement(stockMovement);
                        }
                        int BillHeaderCancel = _cashBillRepo.UpdateBillCancel(BillNo);
                        int BillDeatilsCancel = _cashBillRepo.UpdateBillDeatilsCancel(BillNo);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { PrintHeader = billHeaders, PrintDeatils = cashBillDeatilsInfos });
        }
        [HttpGet("GetCashBillHeaderByBillNo")]
        public JsonResult GetCashBillHeaderByBillNo(long BillNumber)
        {
            List<BillHeader> billHeaders = new List<BillHeader>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            try
            {
                billHeaders = _cashBillRepo.GetCashBillHeaderByBillNo(BillNumber);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(billHeaders);
        }

        [HttpGet("GetCashBillBySearch")]
        public JsonResult GetCashBillBySearch(string Search)
        {
            List<BillHeader> billHeaders = new List<BillHeader>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            try
            {
                billHeaders = _cashBillRepo.GetCashBillBySearch(Search,ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(billHeaders);
        }
        [HttpGet("GetSearchPatDeatils")]
        public JsonResult GetSearchPatDeatils()
        {
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            List<PatientInfo> lstResult = new List<PatientInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            string Search = "";
            try
            {
                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                string Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";
                bool IsConnectedHIS = logins[0].IsConnectedHIS;

                if (IsConnectedHIS)
                    lstResult = _drugFreeSearchRepo.GetSearchPatDeatils();
                else
                {
                    lstResult = _drugFreeSearchRepo.GetNonConnectedHISPatDeatils(Fromdate, Todate, HospitalID);
                    lstResult.AddRange(_drugFreeSearchRepo.GetIPPatientDetails(HospitalID, Search));

                    //var lst = lstResult.OrderByDescending(a => a.LIS_VisitDate);
                    //lstResult = lst.ToList<PatientInfo>();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetSearchPatDeatilsBySearchTearm")]
        public JsonResult GetSearchPatDeatilsBySearchTearm(string Search, string PatientType)
        {
            List<PatientInfo> lstResult = new List<PatientInfo>();
            List<Login> logins = HttpContext.Session.GetObjectFromJsonList<Login>("LoginDetails");
            TimezoneUtility timezoneUtility = new TimezoneUtility();
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            try
            {
                //DateTime frmdattm = DateTime.ParseExact(FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                //DateTime todatm = DateTime.ParseExact(ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                //string frmdat = frmdattm.ToString("yyyy-MM-dd");
                //string todat = todatm.ToString("yyyy-MM-dd");

                string Timezoneid = HttpContext.Session.GetString("TimezoneID");
                if (Timezoneid == "" || Timezoneid == null)
                    Timezoneid = "India Standard Time";
                string Fromdate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "00:00:00";
                string Todate = timezoneUtility.GetDateBytimezone(Timezoneid) + " " + "23:59:59";

                if (Search == null)
                {
                    Search = "";
                }
                //string FromTime = "00:00:00:000";
                //string Totime = "23:59:59:000";

                //string FromDateTime = frmdat + " " + FromTime;
                //string ToDateTime = todat + " " + Totime;


                bool IsConnectedHIS = logins[0].IsConnectedHIS;

                if (IsConnectedHIS)
                    lstResult = _drugFreeSearchRepo.GetSearchPatDeatilsBySearchTearm(Search, PatientType);
                else
                {
                    if (PatientType == "All")
                    {
                        lstResult = _drugFreeSearchRepo.GetIPPatientDetails(HospitalID, Search);
                        lstResult.AddRange(_drugFreeSearchRepo.GetNonConnectedHISPatDeatilsBySearch(Fromdate, Todate, HospitalID, Search, PatientType));
                    }
                    else
                    {
                        lstResult = _drugFreeSearchRepo.GetNonConnectedHISPatDeatilsBySearch(Fromdate, Todate, HospitalID, Search, PatientType);
                        lstResult.AddRange(_drugFreeSearchRepo.GetIPPatientDetails(HospitalID, Search));
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpPost("BillHoldSave")]
        public JsonResult BillHoldSave([FromBody] DispanseInfo dispanseInfo)
        {
            long HeaderSeqID = 0;
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            try
            {
                BillHoldHeaderInfo billHoldHeaderInfo = new BillHoldHeaderInfo()
                {
                    PatientID = dispanseInfo.PatinetID,
                    Name = dispanseInfo.Lis_PatFirstName,
                    Gender = dispanseInfo.Lis_Sex,
                    Doctor = dispanseInfo.LIS_RefDRNAME,
                    Realtion = dispanseInfo.HIS_RELATION,
                    MobileNo = dispanseInfo.HIS_PHONE,
                    HospitalID = HttpContext.Session.GetString("Hospitalid").ToString(),
                    CreatedUser = HttpContext.Session.GetString("Userseqid"),
                    StoreName = dispanseInfo.StoreName,
                    IsIntent = dispanseInfo.IsIntent,
                    HoldNumber = Common.CommonSetting.generateStudyID(),
                    Age = dispanseInfo.Lis_AgeYear + "Y " + dispanseInfo.Lis_AgeMonth + "M " + dispanseInfo.Lis_AgeDays + "D",
                    CreateDatetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    ClinicID=ClinicID
                };
                HeaderSeqID = _billHoldRepo.CreateNewBillHoldHeader(billHoldHeaderInfo);
                if (HeaderSeqID > 0)
                {
                    for (int count = 0; count < dispanseInfo.DrugInfos.Count; count++)
                    {
                        BillHoldDeatilsInfo billHoldDeatilsInfo = new BillHoldDeatilsInfo()
                        {
                            HoldSeqID = HeaderSeqID,
                            DrugCode = dispanseInfo.DrugInfos[count].PH_CUR_DRUGCODE,
                            Batch = dispanseInfo.DrugInfos[count].PH_CUR_STOCK_BATCHNO,
                            Qty = dispanseInfo.DrugInfos[count].Qty,
                           DiscountPre = dispanseInfo.DrugInfos[count].DiscountPre // SR_DEV --- issue 3 ticket No 497
                        };
                        long Result = _billHoldRepo.CreateNewBillHoldDeatils(billHoldDeatilsInfo);          
                        _errorlog.WriteErrorLogforPharmacy($"Bill Hold save----Patient ID for that Patient {billHoldHeaderInfo.PatientID}, Vist ID {billHoldHeaderInfo.HoldNumber} , Patientname : {billHoldHeaderInfo.Name}, Clinic ID for that patient  {billHoldHeaderInfo.ClinicID},Clinic ID for Current User {ClinicID}, Hospital ID : {billHoldHeaderInfo.HospitalID} , PatientType : {billHoldHeaderInfo.HIS_PatType} ,Created datetime : {billHoldHeaderInfo.CreateDatetime},Created user  : {billHoldHeaderInfo.CreatedUser}, StoreName : {billHoldHeaderInfo.StoreName},");
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                _errorlog.WriteErrorLogforPharmacy(ex.ToString());
            }
            return Json(HeaderSeqID);
        }

        [HttpGet("GetHoldBillHeader")]
        public JsonResult GetHoldBillHeader(string StoreName)
        {
            List<BillHoldHeaderInfo> lstResult = new List<BillHoldHeaderInfo>();
            string Search = "";
            try
            {
                long HosPitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstResult = _billHoldRepo.GetHoldBillHeader(HosPitalID, StoreName, ClinicID);                
                var results = lstResult.First();
                _errorlog.WriteErrorLogforPharmacy($" opening Bill Hold----Patient ID for that Patient {results.PatientID}, Vist ID {results.HoldNumber} , Patientname : {results.Name}, Clinic ID for that patient  {results.ClinicID},Clinic ID for Current User{ClinicID}, Hospital ID : {results.HospitalID} , PatientType : {results.HIS_PatType} ,Created datetime : {results.CreateDatetime},created user : {results.CreatedUser},");

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                _errorlog.WriteErrorLogforPharmacy(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("GetHoldBillDetailsBySeqID")]
        public JsonResult GetHoldBillDetailsBySeqID(long SeqID)
        {
            List<BillHoldDeatilsInfo> billDEatilsInfo = new List<BillHoldDeatilsInfo>();
            try
            {
                billDEatilsInfo = _billHoldRepo.GetHoldBillDetailsBySeqID(SeqID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(billDEatilsInfo);
        }

        [HttpPost("CreateStorePinDeatils")]
        public int CreateStorePinDeatils(string StoreName, long StoreCode)
        {
            List<DispensePin> lstResult = new List<DispensePin>();
            int Result = 0;
            int UserId = 0;
            long seqId = 0;


            try
            {
                long userSeqid = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                lstResult = _cashBillRepo.GetStorePinDeatilsByUserId(userSeqid);

                //lstResult = _cashBillRepo.GetStorePinDeatils();
                //for (int i = 0; i < lstResult.Count(); i++)
                //{
                //if (userSeqid == lstResult[i].UserSeqId)
                //{
                //}

                //}
                //if (Result != 1)

                if (lstResult.Count > 0)
                {
                    Result = _cashBillRepo.UpdateStorePinDeatils(userSeqid, StoreName, StoreCode);
                }
                else
                {
                    Result = _cashBillRepo.CreateStorePinDeatils(userSeqid, StoreName, StoreCode);
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
        [HttpGet("GetStorePinDeatilsByUserId")]
        public List<DispensePin> GetStorePinDeatilsByUserId()
        {
            List<DispensePin> lstResult = new List<DispensePin>();
            try
            {

                long userSeqid = Convert.ToInt64(HttpContext.Session.GetString("Userseqid"));
                lstResult = _cashBillRepo.GetStorePinDeatilsByUserId(userSeqid);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;


        }
        [HttpGet("GetPatDeatilsBySearch")]
        public JsonResult GetPatDeatilsBySearch(string Search, string StoreName)
        {
            List<PatientDeatils> PatientDetails = new List<PatientDeatils>();
            try
            {
                long HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                PatientDetails = _cashBillRepo.GetPatDeatilsBySearch(Search, StoreName, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(PatientDetails);
        }
        [HttpGet("GetDispenseBillBySearch")]
        public List<BillHeader> GetDispenseBillBySearch(string BillNo)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
                lstResult = _cashBillRepo.GetDispenseBillBySearch(HospitalId, BillNo,ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetTreatmentHeaderByPatientID")]
        public List<PatTreatmentHeader> GetTreatmentHeaderByPatientID(string PatientID)
        {
            List<PatTreatmentHeader> lstResult = new List<PatTreatmentHeader>();
            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _drugFreeSearchRepo.GetTreatmentHeaderByPatientID(PatientID, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetPatientDrugDeatilsBySeqID")]
        public List<PatientDrugDeatils> GetPatientDrugDeatilsBySeqID(long PHSeqID)
        {
            List<PatientDrugDeatils> lstResult = new List<PatientDrugDeatils>();
            try
            {
                lstResult = _drugFreeSearchRepo.GetPatientDrugDeatilsBySeqID(PHSeqID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("DrugCalculation")]
        public JsonResult DrugCalculation(int Qty, int DrugCode, string StoreName, string Batch, decimal DisPre, decimal GST, decimal DisTotal, bool Intent, decimal Cost)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DrugCalculation> lstResult = new List<DrugCalculation>();
            try
            {
                lstResult = _drugFreeSearchRepo.DrugCalculation(Qty, DrugCode, HospitalID, StoreName, Batch, Intent);
                if (DisPre >= 0)
                {
                    if (GST > 0)
                    {
                        decimal DiscountTotal = Math.Round(lstResult[0].BillingCost * DisPre / 100, 2);
                        decimal BillCost = Math.Round(lstResult[0].BillingCost - DiscountTotal, 2);
                        decimal NewBilling = Math.Round(Qty * BillCost, 2);
                        decimal Tax = Math.Round(NewBilling * GST / 100, 2);
                        decimal Total = Math.Round(NewBilling + Tax, 2);
                        decimal DiscountAmt = Math.Round(lstResult[0].TotalAmt - Total, 2);
                        DisTotal = DisTotal + DiscountAmt;
                        lstResult[0].NewBilling = NewBilling;
                        lstResult[0].Tax = Tax;
                        lstResult[0].TotalAmt = Total;
                        lstResult[0].DiscountPrize = BillCost;
                        lstResult[0].DisTotalAmount = DisTotal;
                    }
                    else
                    {
                        decimal DiscountTotal = Math.Round(Cost * DisPre / 100, 2);
                        decimal BillCost = Math.Round(Cost - DiscountTotal, 2);
                        decimal NewBilling = Math.Round(Qty * BillCost, 2);
                        decimal Total = Math.Round(NewBilling + 0, 2);
                        decimal DiscountAmt = Math.Round(lstResult[0].TotalAmt - Total, 2);
                        DisTotal = DisTotal + DiscountAmt;
                        lstResult[0].NewBilling = NewBilling;
                        lstResult[0].Tax = 0;
                        lstResult[0].TotalAmt = Total;
                        lstResult[0].DiscountPrize = BillCost;
                        lstResult[0].DisTotalAmount = DisTotal;
                    }
                }

                else
                {
                    decimal BillCost = lstResult[0].NewBilling;
                    decimal Tax = Math.Round(BillCost * GST / 100, 2);
                    decimal Total = Math.Round(BillCost + Tax, 2);
                    lstResult[0].Tax = Tax;
                    lstResult[0].TotalAmt = Total;
                }


            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("DeletDrugCalculation")]
        public JsonResult DeletDrugCalculation(int Qty, int DrugCode, string StoreName, string Batch, decimal DisPre, decimal GST, decimal DisTotal, bool Intent, decimal Cost)
        {
            long HospitalID = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
            List<DrugCalculation> lstResult = new List<DrugCalculation>();
            try
            {
                lstResult = _drugFreeSearchRepo.DrugCalculation(Qty, DrugCode, HospitalID, StoreName, Batch, Intent);
                if (DisPre >= 0)
                {
                    if (GST > 0)
                    {
                        decimal DiscountTotal = Math.Round(lstResult[0].BillingCost * DisPre / 100, 2);
                        decimal BillCost = Math.Round(lstResult[0].BillingCost - DiscountTotal, 2);
                        decimal NewBilling = Math.Round(Qty * BillCost, 2);
                        decimal Tax = Math.Round(NewBilling * GST / 100, 2);
                        decimal Total = Math.Round(NewBilling + Tax, 2);
                        decimal DiscountAmt = Math.Round(lstResult[0].TotalAmt - Total, 2);
                        if (DisTotal > 0)
                            DisTotal -= DiscountAmt;
                        lstResult[0].NewBilling = NewBilling;
                        lstResult[0].Tax = Tax;
                        lstResult[0].TotalAmt = Total;
                        lstResult[0].DiscountPrize = BillCost;
                        lstResult[0].DisTotalAmount = DisTotal;
                        lstResult[0].BillingCost = BillCost;
                    }
                    else
                    {
                        decimal DiscountTotal = Math.Round(Cost * DisPre / 100, 2);
                        decimal BillCost = Math.Round(Cost - DiscountTotal, 2);
                        decimal NewBilling = Math.Round(Qty * BillCost, 2);
                        decimal Total = Math.Round(NewBilling + 0, 2);
                        decimal DiscountAmt = Math.Round(lstResult[0].TotalAmt - Total, 2);
                        DisTotal = DisTotal + DiscountAmt;
                        lstResult[0].NewBilling = NewBilling;
                        lstResult[0].Tax = 0;
                        lstResult[0].TotalAmt = Total;
                        lstResult[0].DiscountPrize = BillCost;
                        lstResult[0].DisTotalAmount = DisTotal;
                    }

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetBillHoldDeatilsBySeqID")]
        public JsonResult GetBillHoldDeatilsBySeqID(long SeqID, decimal DiscountPre, string StoreName)
        {
            List<BillHoldInfo> lstResult = new List<BillHoldInfo>();
            decimal Discount = 0;
            try
            {
                long HosPitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _drugFreeSearchRepo.GetBillHoldDeatilsBySeqID(SeqID, DiscountPre, StoreName, HosPitalID);
                if (lstResult.Count > 0)
                {
                    decimal NetTotal = lstResult.Sum(x => x.RowTotalAmt);
                    Discount = lstResult.Sum(x => x.DicountRowTatal);
                    Discount = NetTotal - Discount;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(new { DrugDeatils = lstResult, DiscAmt = Discount });
        }

        #region Habib
        [HttpGet("DeleteHoldBillHeader")]
        public bool DeleteHoldBillHeader(long SeqID)
        {
            try
            {
                //Habib To Delete Hold Bill
                int result = _billHoldRepo.DeleteHoldBillHeader(SeqID);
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
        #endregion

        #region ABdullah
        [HttpGet("GetDispnesePurchaseExpiry")]
        public string GetDispnesePurchaseExpiry(long WareHouse)
        {
            //Abdullah Created For PurchaseExpiry Check
            string retValue = "";
            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                retValue = _cashBillRepo.GetDispnesePurchaseExpiry(HospitalId, WareHouse);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        [HttpGet("GetNoDueDetailsByHospitalId")]
        public List<ClientWarehouseMapping> GetNoDueDetailsByHospitalId(long WareHouse)
        {
            List<ClientWarehouseMapping> lstResult = new List<ClientWarehouseMapping>();
            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _cashBillRepo.GetNoDueDetailsByHospitalId(HospitalId, WareHouse);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        #endregion
        #region Selvendiran
        [HttpGet("GetDispenseBillBySearchAllCondtion")]
        public List<BillHeader> GetDispenseBillBySearchAllCondtion(string SearchTearm)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _cashBillRepo.GetDispenseBillBySearchAllCondtion(HospitalId, SearchTearm, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetHoldBillHeaderSearch")]
        public JsonResult GetHoldBillHeaderSearch(string StoreName, string SearchTearm)
        {
            List<BillHoldHeaderInfo> lstResult = new List<BillHoldHeaderInfo>();
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            try
            {
                if (SearchTearm == null)
                {
                    SearchTearm = "";
                }
                long HosPitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _billHoldRepo.GetHoldBillHeaderSearch(HosPitalID, StoreName, ClinicID, SearchTearm);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetExpiredDrugByStore")]
        public List<CurrentStockInfo> GetExpiredDrugByStore(string StoreName)
        {
            List<CurrentStockInfo> lstResult = new List<CurrentStockInfo>();
            try
            {
                int HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _currentStockRepo.GetExpiredDrugByStore(StoreName, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("GetLast100CanceledBills")]
        public JsonResult GetLast100CanceledBills(string StoreName)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {
                long HosPitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _cashBillRepo.GetLast100CanceledBills(HosPitalID, StoreName);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }

        [HttpGet("GetLast100CanceledBillsByDate")]
        public JsonResult GetLast100CanceledBillsByDate(string StoreName, string FromDt, string ToDt)
        {
            DateTime frmdattm = DateTime.ParseExact(FromDt, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime todatm = DateTime.ParseExact(ToDt, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            string frmdat = frmdattm.ToString("yyyy-MM-dd 00:00:00");
            string todat = todatm.ToString("yyyy-MM-dd 23:59:59");
            List<BillHeader> lstResult = new List<BillHeader>();

            try
            {
                long HosPitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt32(HttpContext.Session.GetString("Clinicid"));
                lstResult = _cashBillRepo.GetLast100CanceledBillsByDate(HosPitalID, StoreName, frmdat, todat, ClinicID);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(lstResult);
        }
        [HttpGet("GetOtcDetailsBywareHouse")]
        public List<PatientDeatils> GetOtcDetailsBywareHouse(string StoreName)
        {
            List<PatientDeatils> lstResult = new List<PatientDeatils>();
            try

            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _cashBillRepo.GetOtcDetailsBywareHouse(StoreName, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetOtcDetailsByBillNo")]
        public List<PatientDeatils> GetOtcDetailsByBillNo(long BillNo)
        {
            List<PatientDeatils> lstResult = new List<PatientDeatils>();
            try

            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _cashBillRepo.GetOtcDetailsByBillNo(BillNo, HospitalId);
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;


        }

        [HttpGet("GetMaxBillNoForOTC")]
        public long GetMaxBillNoForOTC()
        {
            long retValue = 0;
            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                long ClinicID = Convert.ToInt32(HttpContext.Session.GetString("Clinicid"));
                retValue = _cashBillRepo.GetMaxBillNoForOTC(HospitalId);
                var results = retValue;
                _errorlog.WriteErrorLogforPharmacy($"OTC Patient bill No :{results}, Hospital ID :{HospitalId}, Clinic ID for that Patient {ClinicID}");

            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
                _errorlog.WriteErrorLogforPharmacy(ex.ToString());
            }
            return retValue;


        }
        [HttpGet("GetCancelBillDeatilsByBillNo")]
        public JsonResult GetCancelBillDeatilsByBillNo(long BillNo)
        {

            List<CashBillDeatilsInfo> cashBillDeatilsInfos = new List<CashBillDeatilsInfo>();
            try
            {
                cashBillDeatilsInfos = _cashBillRepo.GetCashBillDeatilsByBillNo(BillNo);
                if (cashBillDeatilsInfos.Count > 0)
                {
                    cashBillDeatilsInfos = cashBillDeatilsInfos.GroupBy(c => new { c.PH_CUR_DRUGBRANDNAME, c.PH_CSHDTL_DRUGBATCHNO }).Select(c => c.First()).ToList();
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Json(cashBillDeatilsInfos);
        }
        [HttpGet("GetReprintDetailsByDate")]
        public List<BillHeader> GetReprintDetailsByDate(string BillNo, string BillSearch,
            string FromDate, string ToDate, string StoreName, int pageIndex, int pageSize)
        {
            List<BillHeader> lstResult = new List<BillHeader>();

            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            try
            {
                if (BillNo == null)
                {
                    BillNo = "";
                }
                if (BillSearch == null)
                {
                    BillSearch = "";
                }
                DateTime frmdattm = DateTime.ParseExact(FromDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                DateTime todatm = DateTime.ParseExact(ToDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                string frmdat = frmdattm.ToString("yyyy-MM-dd");
                string todat = todatm.ToString("yyyy-MM-dd");
                string FromTime = "00:00:00:000";
                string Totime = "23:59:59:000";

                string fromDateTime = frmdat + " " + FromTime;
                string toDateTime = todat + " " + Totime;

                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));


                int i;


                lstResult = _cashBillRepo.GetReprintDetailsByDate(HospitalId, BillNo, BillSearch, fromDateTime, toDateTime, StoreName, pageIndex, pageSize, out i, ClinicID);
                if (lstResult.Count > 0)
                {
                    lstResult[0].CurrentIndex = pageIndex;
                    double pageCount = (double)((decimal)i / Convert.ToDecimal(pageSize));
                    lstResult[0].TotalPageCount = (int)Math.Ceiling(pageCount);
                    lstResult[0].TotalRecordCount = i;
                }
            }

            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;


        }
        [HttpGet("GetOtcEditPatDetails")]
        public List<BillHeader> GetOtcEditPatDetails(long BillNo)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {

                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _cashBillRepo.GetOtcEditPatDetails(HospitalId, BillNo);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpPost("UpdateOtcPatDetails")]
        public long UpdateOtcPatDetails([FromBody] BillHeader billHeader)
        {
            long retValue = 0;
            try
            {

                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                retValue = _cashBillRepo.UpdateOtcPatDetails(HospitalId, billHeader);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        [HttpPost("CreateIntentDetails")]
        public long CreateIntentDetails([FromBody] IntentDetails intentDetails)
        {
            List<CityMaster> cityResult = new List<CityMaster>();
            List<CountryMaster> countryResult = new List<CountryMaster>();
            List<StateMaster> stateResult = new List<StateMaster>();

            TimezoneUtility timezoneUtility = new TimezoneUtility();
            string Timezoneid = HttpContext.Session.GetString("TimezoneID");
            if (Timezoneid == "" || Timezoneid == null)
                Timezoneid = "India Standard Time";

            string CityName = "";
            string CountryName = "";
            bool Isactive = false;
            long retValue = 0;
            try
            {
                if (intentDetails.PH_IntentCountry != "")
                {
                    CountryName = intentDetails.PH_IntentCountry;
                    countryResult = _CountryRepo.GetCountryByName(CountryName);
                }
                if (countryResult.Count() > 0)
                {
                    intentDetails.PH_IntentCountryId = countryResult[0].CountrySeqId;
                }

                if (countryResult.Count() == 0 && intentDetails.PH_IntentCountryId == 0 && intentDetails.PH_IntentCountry != "")
                {

                    CountryMaster countryMaster = new CountryMaster();
                    countryMaster.CountryName = intentDetails.PH_IntentCountry.Trim().ToUpper();
                    countryMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    countryMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    countryMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
                    countryMaster.Isactive = Isactive = true;
                    retValue = _CountryRepo.CreateNewCountry(countryMaster);
                    intentDetails.PH_IntentCountryId = retValue;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            try
            {
                if (intentDetails.PH_IntentState != "")
                {
                    string StateName = intentDetails.PH_IntentState;
                    stateResult = _stateRepo.GetStateByName(StateName);

                }
                if (stateResult.Count() > 0)
                {
                    intentDetails.PH_IntentStateId = stateResult[0].StateSeqID;
                }

                if (stateResult.Count() == 0 && intentDetails.PH_IntentStateId == 0 && intentDetails.PH_IntentState != "")
                {
                    StateMaster stateMaster = new StateMaster();
                    stateMaster.StateName = intentDetails.PH_IntentState.Trim().ToUpper();
                    stateMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    stateMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
                    stateMaster.Isactive = Isactive = true;
                    retValue = _stateRepo.CreateNewState(stateMaster);
                    intentDetails.PH_IntentStateId = retValue;

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            try
            {
                if (intentDetails.PH_IntentCity != "")
                {
                    CityName = intentDetails.PH_IntentCity;
                    cityResult = _cityRepo.GetCityByName(CityName);


                }
                if (cityResult.Count() > 0)
                {
                    intentDetails.PH_IntentCityId = cityResult[0].CitySeqID;
                }

                if (cityResult.Count() == 0 && intentDetails.PH_IntentCityId == 0 && intentDetails.PH_IntentCity != "")
                {
                    CityMaster cityMaster = new CityMaster();
                    cityMaster.CityName = intentDetails.PH_IntentCity.Trim().ToUpper();
                    cityMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    cityMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    cityMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
                    cityMaster.Isactive = Isactive = true;
                    retValue = _cityRepo.CreateNewCity(cityMaster);
                    intentDetails.PH_IntentCityId = retValue;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            try
            {
                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                retValue = _cashBillRepo.CreateIntentDetails(intentDetails, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }

        [HttpGet("GetIntentDetailsByHospitalId")]
        public List<IntentDetails> GetIntentDetailsByHospitalId()
        {
            List<IntentDetails> lstResult = new List<IntentDetails>();
            try
            {

                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _cashBillRepo.GetIntentDetailsByHospitalId(HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }

        [HttpGet("GetIntentDetailsBySeqId")]
        public List<IntentDetails> GetIntentDetailsBySeqId(long SeqId)
        {
            List<IntentDetails> lstResult = new List<IntentDetails>();
            try
            {

                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _cashBillRepo.GetIntentDetailsBySeqId(SeqId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpPost("UpdateIntentDetails")]
        public long UpdateIntentDetails([FromBody] IntentDetails intentDetails)
        {
            List<CityMaster> cityResult = new List<CityMaster>();
            List<CountryMaster> countryResult = new List<CountryMaster>();
            List<StateMaster> stateResult = new List<StateMaster>();

            TimezoneUtility timezoneUtility = new TimezoneUtility();
            string Timezoneid = HttpContext.Session.GetString("TimezoneID");
            if (Timezoneid == "" || Timezoneid == null)
                Timezoneid = "India Standard Time";

            string CityName = "";
            string CountryName = "";
            bool Isactive = false;
            long retValue = 0;
            try
            {
                if (intentDetails.PH_IntentCountry != "")
                {
                    CountryName = intentDetails.PH_IntentCountry;
                    countryResult = _CountryRepo.GetCountryByName(CountryName);
                }
                if (countryResult.Count() > 0)
                {
                    intentDetails.PH_IntentCountryId = countryResult[0].CountrySeqId;
                }

                if (countryResult.Count() == 0 && intentDetails.PH_IntentCountryId == 0 && intentDetails.PH_IntentCountry != "")
                {

                    CountryMaster countryMaster = new CountryMaster();
                    countryMaster.CountryName = intentDetails.PH_IntentCountry.Trim().ToUpper();
                    countryMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    countryMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    countryMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
                    countryMaster.Isactive = Isactive = true;
                    retValue = _CountryRepo.CreateNewCountry(countryMaster);
                    intentDetails.PH_IntentCountryId = retValue;
                }

            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            try
            {
                if (intentDetails.PH_IntentState != "")
                {
                    string StateName = intentDetails.PH_IntentState;
                    stateResult = _stateRepo.GetStateByName(StateName);

                }
                if (stateResult.Count() > 0)
                {
                    intentDetails.PH_IntentStateId = stateResult[0].StateSeqID;
                }

                if (stateResult.Count() == 0 && intentDetails.PH_IntentStateId == 0 && intentDetails.PH_IntentState != "")
                {
                    StateMaster stateMaster = new StateMaster();
                    stateMaster.StateName = intentDetails.PH_IntentState.Trim().ToUpper();
                    stateMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    stateMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
                    stateMaster.Isactive = Isactive = true;
                    retValue = _stateRepo.CreateNewState(stateMaster);
                    intentDetails.PH_IntentStateId = retValue;

                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            try
            {
                if (intentDetails.PH_IntentCity != "")
                {
                    CityName = intentDetails.PH_IntentCity;
                    cityResult = _cityRepo.GetCityByName(CityName);


                }
                if (cityResult.Count() > 0)
                {
                    intentDetails.PH_IntentCityId = cityResult[0].CitySeqID;
                }

                if (cityResult.Count() == 0 && intentDetails.PH_IntentCityId == 0 && intentDetails.PH_IntentCity != "")
                {
                    CityMaster cityMaster = new CityMaster();
                    cityMaster.CityName = intentDetails.PH_IntentCity.Trim().ToUpper();
                    cityMaster.CreatedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    cityMaster.ModifiedDatetime = timezoneUtility.Gettimezone(Timezoneid);
                    cityMaster.CreatedUser = HttpContext.Session.GetString("Userseqid");
                    cityMaster.Isactive = Isactive = true;
                    retValue = _cityRepo.CreateNewCity(cityMaster);
                    intentDetails.PH_IntentCityId = retValue;
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }

            try
            {
                retValue = _cashBillRepo.UpdateIntentDetails(intentDetails);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return retValue;
        }
        [HttpGet("GetIntentGroupSearch")]
        public List<IntentDetails> GetIntentGroupSearch(string Search)
        {
            List<IntentDetails> lstResult = new List<IntentDetails>();
            try
            {

                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _cashBillRepo.GetIntentGroupSearch(Search, HospitalId);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpPost("RetrunBillSave")]
        public JsonResult RetrunBillSave([FromBody] DispanseInfo dispanseInfo)
        {
            string Result = "";
            List<ReturnBillHeader> listRetHeader = new List<ReturnBillHeader>();
            List<ReturnBillDeatils> listRetDtls = new List<ReturnBillDeatils>();
            DateTime ExDate = DateTime.Now;
            long ClinicID = Convert.ToInt64(HttpContext.Session.GetString("Clinicid"));
            for (int count = 0; count < dispanseInfo.DrugInfos.Count; count++)
            {
                string storeName = dispanseInfo.StoreName;
                string Batch = dispanseInfo.DrugInfos[count].PH_CUR_STOCK_BATCHNO;
                int DrugCode = dispanseInfo.DrugInfos[count].PH_CUR_DRUGCODE;
                List<CurrentStockTimeStamp> currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, DrugCode, storeName);
                if (currentStockTimes.Count > 0)
                {
                    byte[] LastTimeStamp = currentStockTimes[0].LastTimeStamp;
                    currentStockTimes = _cashBillRepo.GetTimeStampByTimeStamp(Batch, DrugCode, storeName, LastTimeStamp);
                    if (currentStockTimes.Count > 0)
                    {
                    }
                    else
                    {
                        currentStockTimes = _cashBillRepo.GetTimeStampByBatch(Batch, DrugCode, storeName);
                    }
                    int Qty = dispanseInfo.DrugInfos[count].Qty;
                    int CurrentStock = currentStockTimes[0].PH_CUR_STOCK + Qty;
                    string Remarks = "Sales Return";
                    string Reference = dispanseInfo.RetrurntBill.ToString();
                    int StockUpdate = _cashBillRepo.UpdateCurrentStockMinus(CurrentStock, storeName, Batch, DrugCode, Remarks, Reference);

                    DateTime RunningExpiryDate = GetDataformat(dispanseInfo.DrugInfos[count].ExpiryDt, ExDate);

                }
                else
                {
                    long CurrentStockID = _newInvoiceRepo.GetCurrentStockSeqID();
                    ExDate = DateTime.Now;
                    DateTime RunningExpiryDate = GetDataformat(dispanseInfo.DrugInfos[count].ExpiryDt, ExDate);
                    CurrentStockInfo currentStockInfo = new CurrentStockInfo
                    {
                        PH_CUR_SEQID = (int)CurrentStockID,
                        PH_CUR_DRUGCODE = dispanseInfo.DrugInfos[count].PH_CUR_DRUGCODE,
                        PH_CUR_STOCK_BATCHNO = dispanseInfo.DrugInfos[count].PH_CUR_STOCK_BATCHNO,
                        PH_CUR_OLDDRUGCODE = "",
                        PH_CUR_DRUGBRANDNAME = dispanseInfo.DrugInfos[count].PH_CUR_DRUGBRANDNAME,
                        PH_CUR_OPSEQID = 0,
                        PH_CUR_STOCK = dispanseInfo.DrugInfos[count].Qty,
                        PH_CUR_STOCKUOM = "",
                        PH_CUR_STOCK_INLOCK = 0,
                        PH_CUR_STOCK_EXPIRYDT = RunningExpiryDate.ToString("yyyy-MM-dd HH:mm:ss"),
                        PH_CUR_STOCK_PURCHCOST = dispanseInfo.DrugInfos[count].PH_CUR_STOCK_PURCHCOST,
                        PH_CUR_STOCK_BILLINGPRICE = dispanseInfo.DrugInfos[count].PH_CUR_STOCK_BILLINGPRICE,
                        PH_CUR_STOCKISZERO = false,
                        PH_CUR_STOCK_STORENAME = storeName,
                        PH_CUR_LAST_PROCESSKEY = "Invoice",
                        PH_CUR_LAST_TRANSID = "",
                        PH_CUR_isROWACTIVE = true,
                        PH_CUR_LAST_TRANSDTTIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        remarks = "Sales Return",
                        HospitalID = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid")),
                        Reference = dispanseInfo.RetrurntBill.ToString()
                    };
                    long CurrentsockInsert = _newInvoiceRepo.CreateNewStock(currentStockInfo);
                }
            }
            SalesInfo salesInfo = new SalesInfo
            {
                PH_RET_BILLDT = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                PH_RET_PATID = dispanseInfo.PatinetID,
                PH_RET_PATNAME = dispanseInfo.Lis_PatFirstName,
                PH_RET_PHONE = dispanseInfo.HIS_PHONE,
                PH_RET_NETTAMOUNT = dispanseInfo.NetTotlaAmount,
                PH_RET_ROUNDOFF = dispanseInfo.Roundoff,
                PH_RET_TAXAMOUNT = dispanseInfo.Tax,
                PH_RET_CONCESSION = dispanseInfo.Consession,
                PH_RET_TOTAMOUNT = dispanseInfo.Amount,
                PH_RET_FINYEAR = "21-22",
                PH_RET_CASHRECIVEDAMT = dispanseInfo.CashReceivedAmt,
                PH_RET_ADVANCEADJUSTED = 0,
                PH_RET_ADVANCEVOUCHERNO = 0,
                PH_RET_ISactive = true,
                PH_RET_CreateDUser = HttpContext.Session.GetString("Userseqid"),
                PH_RET_REFUNDAMT = 0,
                PH_RET_CURREFUNDAMT = 0,
                PH_REF_DOCTOR = dispanseInfo.LIS_RefDRNAME,
                PH_RET_CURRENTPENDING_AMOUNT = 0,
                PH_RET_CCARDRECIEVEDAMT = 0,
                PH_RET_PENDINGTOPAY = 0,
                PH_CSH_BILLNO = dispanseInfo.RetrurntBill,
                PH_CSH_BILLDT = DateTime.Now.ToString("yyyy-MM-dd"),
                StoreName = dispanseInfo.StoreName,
                ClinicID=ClinicID
            };
            long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
            long RetHeaderID = _salesReturnRepo.CreateSalesReturnHDR(salesInfo, HospitalId);
            if (RetHeaderID > 0)
            {
                for (int count = 0; count < dispanseInfo.DrugInfos.Count; count++)
                {
                    ExDate = DateTime.Now;
                    DateTime RunningExpiryDate = GetDataformat(dispanseInfo.DrugInfos[count].ExpiryDt, ExDate);
                    salesInfo.PH_RET_BILLNO = RetHeaderID;
                    salesInfo.PH_RETDTL_DRUGCODE = dispanseInfo.DrugInfos[count].PH_CUR_DRUGCODE;
                    salesInfo.PH_RETDTL_DRUG_QTY = dispanseInfo.DrugInfos[count].Qty;
                    salesInfo.PH_RETDTL_DRUGBATCHNO = dispanseInfo.DrugInfos[count].PH_CUR_STOCK_BATCHNO;
                    salesInfo.PH_RETDTL_DRUGEXPIRYDT = RunningExpiryDate.ToString("yyyy-MM-dd");
                    salesInfo.PH_RETDTL_DRUG_AMTEACH = dispanseInfo.DrugInfos[count].PH_CUR_STOCK_BILLINGPRICE;
                    salesInfo.PH_RETDTL_DRUG_ROWTOTALAMT = dispanseInfo.DrugInfos[count].Amount;
                    salesInfo.PH_RETDTL_DRUG_CONCESSION_AMT = 0;
                    salesInfo.PH_RETDTL_DRUG_TAXPERCENT = dispanseInfo.DrugInfos[count].PH_ITEM_DRUG_VAT;
                    salesInfo.PH_RET_TAXAMOUNT = dispanseInfo.DrugInfos[count].Tax;
                    salesInfo.PH_RET_NETTAMOUNT = dispanseInfo.DrugInfos[count].TotalAmount;
                    salesInfo.PH_RETDTL_DRUGSTOCK_BEFOREDISPENSE = dispanseInfo.DrugInfos[count].PH_CUR_STOCK;
                    salesInfo.DiscountPrecenatge = dispanseInfo.DrugInfos[count].DiscountPre;
                    long retDtlResult = _salesReturnRepo.CreateSalesReturnDTL(salesInfo);
                }
                listRetHeader = _salesReturnRepo.GetRetBillHeaderByBillNo(RetHeaderID, HospitalId);
                listRetDtls = _salesReturnRepo.GetReturnDtlByBillNo(RetHeaderID, HospitalId);
            }
            return Json(new { PrintHeader = listRetHeader, PrintDeatils = listRetDtls });
        }
        [HttpGet("GetEditPatientDetailsByBillNo")]
        public List<BillHeader> GetEditPatientDetailsByBillNo(long BillNo)
        {
            List<BillHeader> lstResult = new List<BillHeader>();
            try
            {

                long HospitalId = Convert.ToInt32(HttpContext.Session.GetString("Hospitalid"));
                lstResult = _cashBillRepo.GetEditPatientDetailsByBillNo(HospitalId, BillNo);
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return lstResult;
        }
        [HttpGet("UpdateCompanyByBillNo")]
        public string UpdateCompanyByBillNo(int BillNo, int CompanyID, string CompanyName)
        {
            string Result = "";
            try
            {
                int Count = _cashBillRepo.UpdateCompanyByBillNo(BillNo, CompanyID, CompanyName);
                if (Count > 0)
                    Result = "Save Success";
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            return Result;
        }
    }
    #endregion

}

