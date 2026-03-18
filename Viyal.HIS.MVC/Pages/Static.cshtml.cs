using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using Viyal.HIS.DataAccess.Context.Entities.WhatsApp;
using Microsoft.EntityFrameworkCore;
using Viyal.HIS.DataAccess.Context.SQL;
using Viyal.HIS.DataAccess.Context.DataSource;

using Viyal.HIS.Core.Services.Knockdok.Order;

using Viyal.HIS.Core.Constants;
using Viyal.HIS.Core.Services.Knockdok.IPAdmissions.Interface;
using Viyal.HIS.Core.Services.Knockdok.Order.Interface;
using Emr_web.Models;
using Windows.UI;
using BizLayer.Interface;
using BizLayer.Domain;



namespace Viyal.HIS.MVC.Pages
{
    public class StaticModel : PageModel
    {
        private readonly IEmrSqlDataSource _dataSource;
        private readonly IOrderService _orderService;

        private readonly IIPAdmissionService _IPAdmissionService;
        private readonly IIPOrderService _IPOrderService;

        


        public string Body = "No Content";
        public StaticModel(IEmrSqlDataSource dataSource, IOrderService orderService, IIPOrderService IPOrderService, IIPAdmissionService IPAdmissionService)
          
        {
            _dataSource = dataSource;
            _orderService = orderService;
            _IPOrderService = IPOrderService;
            _IPAdmissionService = IPAdmissionService;

            
        }
        public async Task<IActionResult> OnGetAsync(int templateId, Guid id)
        {

            List<HospitalMaster> lstHospital = new List<HospitalMaster>();

            var param = await _dataSource.WhatsAppParameter.Where(p => p.TemplateKeyId == templateId && p.RowGuid == id).Include(p => p.TemplateKey).FirstOrDefaultAsync();

            ////orderreprint working correctly 
            //if (param?.TemplateKey?.Key == "order") //Constants.WhatsApp.Templates.Order
            //{
            //    var hospitalId = await _dataSource.OrderHeader.Where(p => p.OrderId == param.ForeignKey).Select(p => p.HospitalId).FirstOrDefaultAsync();

            //    if (hospitalId != null && param?.ForeignKey != null)
            //        Body = _orderService.GetOrderReprint(param.ForeignKey ?? 0, hospitalId ?? 0);
            //}





            if (param?.TemplateKey?.Key == "order") //Constants.WhatsApp.Templates.Order
            {
                var hospitalId = await _dataSource.OrderHeader.Where(p => p.OrderId == param.ForeignKey).Select(p => p.HospitalId).FirstOrDefaultAsync();
                var ClinicID = await _dataSource.OrderHeader.Where(p => p.OrderId == param.ForeignKey).Select(p => p.ClinicId).FirstOrDefaultAsync();
                if (hospitalId != null && param?.ForeignKey != null)
                    Body = _orderService.GetOrderReprint(param.ForeignKey ?? 0, hospitalId ?? 0, ClinicID ?? 0);


            }

            else if (param?.TemplateKey?.Key == "IPAdmission") //Constants.WhatsApp.Templates.IPAdmission

            {

                //var template = await _dataSource.WhatsAppTemplate.Where(p => p.TemplateKey.Key == Constants.WhatsApp.Templates.IPAdmission && p.HospitalId == HospitalID && p.ClinicId == ClinicID).FirstOrDefaultAsync();


                // var hospitalId = await _dataSource.IPPatAdmissionMain.Where(p => p.HIS_Pat_AdmissionID == param.ForeignKey).Select(p => p.HospitalId).FirstOrDefaultAsync();
                //var ClinicID = await _dataSource.IPPatAdmissionMain.Where(p => p.HIS_Pat_AdmissionID == param.HospitalId).Select(p => p.ClinicId).FirstOrDefaultAsync();


                var hospitalId = await _dataSource.WhatsAppParameter.Where(p => p.ForeignKey == param.ForeignKey).Select(p => p.HospitalId).FirstOrDefaultAsync();

                var ClinicID = await _dataSource.WhatsAppParameter.Where(p => p.ForeignKey == param.ForeignKey).Select(p => p.ClinicId).FirstOrDefaultAsync();

                if (hospitalId != null && param?.ForeignKey != null)
                    Body = _IPAdmissionService.GetPrintAdmissionDetailsByAdmissionId(param.ForeignKey ?? 0, hospitalId ?? 0, ClinicID ?? 0);

            }


            //Working iporderprint static page add clinic id
            else if (param?.TemplateKey?.Key == "IPOrder") //Constants.WhatsApp.Templates.Order
            {
                var hospitalId = await _dataSource.OrderHeader.Where(p => p.OrderId == param.ForeignKey).Select(p => p.HospitalId).FirstOrDefaultAsync();
                var ClinicID = await _dataSource.OrderHeader.Where(p => p.OrderId == param.ForeignKey).Select(p => p.ClinicId).FirstOrDefaultAsync();
                if (hospitalId != null && param?.ForeignKey != null)
                    Body = _IPOrderService.GetIPOrderReprint(param.ForeignKey ?? 0, hospitalId ?? 0, ClinicID ?? 0);



            }



            ////Working iporderprint static page
            //else if (param?.TemplateKey?.Key == "IPOrder") //Constants.WhatsApp.Templates.Order
            //{
            //    var hospitalId = await _dataSource.OrderHeader.Where(p => p.OrderId == param.ForeignKey).Select(p => p.HospitalId).FirstOrDefaultAsync();

            //    if (hospitalId != null && param?.ForeignKey != null)
            //        Body = _IPOrderService.GetIPOrderReprint(param.ForeignKey ?? 0, hospitalId ?? 0);
            //}



            return Page();
        }
    }
}


