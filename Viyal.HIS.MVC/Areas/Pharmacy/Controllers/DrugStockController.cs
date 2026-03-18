using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BizLayer.Interface;
using Emr_web.Common;
using Microsoft.AspNetCore.Mvc;
using Syncfusion.EJ2.Navigations;
using BizLayer.Utilities;

namespace Emr_web.Areas.Pharmacy.Controllers
{
    [Area("Pharmacy")]
    public class DrugStockController : Controller
    {
        private IDBConnection _IDBConnection;
        private IErrorlog _errorlog;
        private IConfiguration _configuration;
        private readonly IOrderRepo _orderRepo;
        private readonly IHospitalRepo _hospitalRepo;

        public DrugStockController(IDBConnection iDBConnection, IErrorlog errorlog, IConfiguration configuration, IOrderRepo orderRepo,
           IHospitalRepo hospitalRepo)
        {
            _IDBConnection = iDBConnection;
            _errorlog = errorlog;
            _configuration = configuration;
            _orderRepo = orderRepo;
            _hospitalRepo = hospitalRepo;
        }
        public IActionResult DrugStock()
        {
            return View();
        }
        //public IActionResult StockAdjustment()
        //{
            
        //        var myComplexObject = HttpContext.Session.GetObjectFromJsonList<MenuItem>("MenuList");
        //        ViewBag.mainMenuItems = myComplexObject;
        //        var myComplexObjectaccount = HttpContext.Session.GetObjectFromJsonList<MenuItem>("AccountList");
        //        ViewBag.AccountMenuItems = myComplexObjectaccount;
            

        //    // Perform some logic (e.g., fetching data, etc.)
        //    return View(); // This will look for Views/StockAdjustment/StockAdjustment.cshtml
        //}

        //// This action corresponds to the StockAdjustmentHistory view
        //public IActionResult StockAdjustmentHistory()
        //{
        //    // Perform some logic for the history page
        //    //return View(); // This will look for Views/StockAdjustment/StockAdjustmentHistory.cshtml
        //    return View("~/Areas/Pharmacy/Views/StockAdjustment/StockAdjustmentHistory.cshtml");
        //}
    }
}