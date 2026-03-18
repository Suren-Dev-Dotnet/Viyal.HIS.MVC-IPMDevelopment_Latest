//namespace Viyal.HIS.MVC.Controllers
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Viyal.HIS.DataAccess.Context.DataSource;
using Viyal.HIS.DataAccess.Context.Entities.WhatsApp;
using Viyal.HIS.DataAccess.Context.SQL;

using Viyal.HIS.Resource;
using Viyal.HIS.Core;
using Viyal.HIS.DataAccess.Context;
//using Viyal.HIS.DataAccess.Entities.WhatsApp;



//namespace Viyal.Knockdok.POC.Controllers
namespace Viyal.HIS.MVC.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LinkController : ControllerBase
    {
        private readonly IEmrSqlDataSource _dataSource;
        public LinkController(IEmrSqlDataSource appDataSource)
        {
            _dataSource = appDataSource;
        }

        private async Task<WhatsAppParameterEntity> Create(WhatsAppParameterEntity parameter)
        {
            await _dataSource.WhatsAppParameter.AddAsync(parameter);
            await _dataSource.SaveChangesAsync();
            return parameter;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int? templateId, long key)
        {
            var entity = await _dataSource.WhatsAppParameter.Where(p => p.TemplateKeyId == templateId && p.ForeignKey == key)
            .FirstOrDefaultAsync() ?? await Create(new WhatsAppParameterEntity
            {
                TemplateKeyId = templateId,
                ForeignKey = key,
            });

            //var template = await _appDbContext.WhatsAppTemplateHeader.Where(p => p.Id == templateId).FirstOrDefaultAsync();

            return new JsonResult(new { Id = entity.RowGuid, Path = "/StaticView" });
        }

        [HttpGet("whatsapp")]
        public async Task<IActionResult> LinkToWhatsApp(int? templateId, long key)
        {
            var entity = await _dataSource.WhatsAppParameter.Where(p => p.TemplateKeyId == templateId && p.ForeignKey == key)
            .FirstOrDefaultAsync() ?? await Create(new WhatsAppParameterEntity
            {
                TemplateKeyId = templateId,
                ForeignKey = key,
            });

            if ((await _dataSource.WhatsAppTemplateHeader.FirstOrDefaultAsync(p => p.Id == templateId))?.Key == "Order")
            {
                var order = await _dataSource.OrderHeader.Where(p => p.OrderId == entity.ForeignKey).FirstOrDefaultAsync();

                var template = await _dataSource.WhatsAppTemplate.FirstOrDefaultAsync(p => p.TemplateKeyId == templateId && p.HospitalId == (order!.HospitalId ?? 0) && p.ClinicId == (order.ClinicId ?? 0));

                var fmtString = template == null ? BusinessResource.template_order_bill : (template.FormatString ?? string.Empty);

                return new JsonResult(new
                {
                    Phone = "918110864268",
                    Message = string.Format(fmtString,
                    "Ramakrishnan",
                    "Number ***",
                    $"Hospital {order?.HospitalId}",
                    $"https://localhost:7029/static?templateId={templateId}&id={entity.RowGuid} | https://viyaltech.com/static?templateId={templateId}&id={entity.RowGuid}")
                });
            }

            return new JsonResult(new
            {
                Phone = "918110864268",
                Message = "ERROR"
            });
        }
    }
}
