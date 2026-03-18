using BizLayer.Interface;
using BizLayer.Utilities;
using Microsoft.AspNetCore.Mvc;
using PharmacyBizLayer.Domain;
using PharmacyBizLayer.Interface;

namespace Viyal.HIS.MVC.Controllers.Print.Pharmacy
{
    [Route("/print/pharmacy/[controller]")]
    public class DispenseController : Controller
    {
        private readonly IErrorlog _errorlog;
        private readonly ICashBillRepo _cashBillRepo;
        private readonly IClientMasterRepo _clientMasterRepo;
        private readonly IPurchaseOrderRepo _purchaseOrderRepo;

        public DispenseController(IErrorlog errorlog, ICashBillRepo cashBillRepo, IClientMasterRepo clientMasterRepo, IPurchaseOrderRepo purchaseOrderRepo)
        {
            _errorlog = errorlog;
            _cashBillRepo = cashBillRepo;
            _clientMasterRepo = clientMasterRepo;
            _purchaseOrderRepo = purchaseOrderRepo;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Bill(long billNumber)
        {
            List<BillHeader> billHeaders = new List<BillHeader>();
            List<CashBillDeatilsInfo> cashBillDeatilsInfos = new List<CashBillDeatilsInfo>();
            List<ClientDeatilsInfo> lstClient = new List<ClientDeatilsInfo>();
            List<StoreNameInfo> lstWarehouse = new List<StoreNameInfo>();
            long HospitalId = 0;
            long WarehouseId = 0;
            string StoreName = "";
            try
            {
                HospitalId = Convert.ToInt64(HttpContext.Session.GetString("Hospitalid"));
                billHeaders = _cashBillRepo.GetCashBillHeaderByBillNo(billNumber);
                string userName = Encrypt_Decrypt.Decrypt(billHeaders[0].UserName.ToString());
                billHeaders[0].UserName = userName;
                cashBillDeatilsInfos = _cashBillRepo.GetCashBillDeatilsByBillNo(billNumber);
                cashBillDeatilsInfos = cashBillDeatilsInfos.GroupBy(c => new { c.PH_CUR_DRUGBRANDNAME, c.PH_CSHDTL_DRUGBATCHNO }).Select(c => c.First()).ToList();
                decimal AmountSum = cashBillDeatilsInfos.Sum(p => p.PH_CSHDTL_DRUG_AMTEACH * p.PH_CSHDTL_DRUG_QTY);
                decimal DisAmountSum = cashBillDeatilsInfos.Sum(p => p.DiscountPrecenatge * p.PH_CSHDTL_DRUG_QTY);
                billHeaders[0].PH_CSH_CONCESSION = AmountSum - DisAmountSum;
                if (billHeaders.Count > 0)
                {
                    StoreName = billHeaders[0].StoreName;
                    lstWarehouse = _clientMasterRepo.GetWarehouseDetailsByName(StoreName, HospitalId);
                    if (lstWarehouse.Count > 0)
                    {
                        WarehouseId = lstWarehouse[0].HIS_PH_STOREMASTER;
                        lstClient = _purchaseOrderRepo.GetClientDetailsByWarehouseId(WarehouseId, HospitalId);
                    }
                }
            }
            catch (Exception ex)
            {
                _errorlog.WriteErrorLog(ex.ToString());
            }
            Json(new { PrintHeader = billHeaders, PrintDeatils = cashBillDeatilsInfos, ClientDetails = lstClient });


            ViewBag.BillNumber = billNumber;
            ViewBag.Header = billHeaders;
            ViewBag.Body = cashBillDeatilsInfos;
            ViewBag.HeaderDetails = lstClient;

            return View("views/print/pharmacy/bill.cshtml");
        }
    }
}
