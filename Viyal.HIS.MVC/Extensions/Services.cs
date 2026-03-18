using Viyal.HIS.Core.Services.Knockdok.IPAdmissions.Interface;
using Viyal.HIS.Core.Services.Knockdok.Order;
using Viyal.HIS.DataAccess.Context.DataSource;
using Viyal.HIS.DataAccess.Context.SQL;
using Viyal.HIS.Core.Services.Knockdok.IPAdmissions;
using Viyal.HIS.Core.Services.Knockdok.Order.Interface;

namespace Viyal.HIS.MVC.Extensions
{
    public static class Services
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IEmrSqlDataSource, EmrDataSource>();
            services.AddScoped<IOrderService, OrderService>();

            services.AddScoped<IIPAdmissionService, IPAdmissionService>();

            services.AddScoped<IIPOrderService, IPOrderService>(); 

            return services;
        }
    }
}