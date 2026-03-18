using Microsoft.EntityFrameworkCore;
using Viyal.HIS.DataAccess.Context.SQL;

namespace Viyal.HIS.MVC.Extensions;

public static class Configuration
{
    public static WebApplicationBuilder AddDbContext(this WebApplicationBuilder builder)
    {
        builder.Services.AddDbContext<EmrDataSource>(o => o.UseSqlServer(builder.Configuration.GetConnectionString(builder.Configuration.GetConnectionString("default")!), b => b.MigrationsAssembly("Viyal.HIS.MVC")));

        return builder;
    }
}
