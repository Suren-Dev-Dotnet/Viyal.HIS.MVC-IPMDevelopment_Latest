using DinkToPdf;
using DinkToPdf.Contracts;
using Emr_web.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Viyal.HIS.Communication.Mail.Model;
using Viyal.HIS.MVC.Models.Configuration;

namespace Viyal.HIS.MVC;

public static partial class Extenstions
{
    internal static void AddConfigurations(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<SmtpConfiguration>(builder.Configuration.GetSection(SmtpConfiguration.SectionName));
        builder.Services.Configure<AzureAd>(builder.Configuration.GetSection(AzureAd.Section));
        builder.Services.Configure<PowerBIConfig>(builder.Configuration.GetSection(PowerBIConfig.Section));

    }

    internal static void AddApiServices(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<CookiePolicyOptions>(options =>
        {
            options.MinimumSameSitePolicy = SameSiteMode.None;
        });


        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = "AlliedJeenah",
                ValidAudience = "AlliedJeenah",
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ThisisalliedonenineSecretKey")),

            };
        });

        builder.Services.AddSingleton<IFileProvider>(new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")));


        builder.Services.AddSession(options =>
        {
            options.Cookie.Name = ".AdventureWorks.Session";
            options.IdleTimeout = TimeSpan.FromHours(24);
        });

        builder.Services.AddMvc();
        builder.Services.AddRazorPages();

        builder.Services.AddDataProtection();


        var architectureFolder = (IntPtr.Size == 8) ? "64 bit" : "32 bit";
        var wkHtmlToPdfPath = Path.Combine(builder.Environment.ContentRootPath, $"wkhtmltox\\v0.12.4\\{architectureFolder}\\libwkhtmltox.dll");
        CustomAssemblyLoadContext context = new();
        context.LoadUnmanagedLibrary(wkHtmlToPdfPath);

        builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));
    }

    internal static void AddSwagger(this WebApplicationBuilder builder)
    {
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(options =>
         {
             options.SwaggerDoc("v1", new OpenApiInfo
             {
                 Version = "v1",
                 Title = "ToDo API",
                 Description = "An ASP.NET Core Web API for managing ToDo items",
                 TermsOfService = new Uri("https://example.com/terms"),
                 Contact = new OpenApiContact
                 {
                     Name = "Example Contact",
                     Url = new Uri("https://example.com/contact")
                 },
                 License = new OpenApiLicense
                 {
                     Name = "Example License",
                     Url = new Uri("https://example.com/license")
                 }
             });
         });
    }

}
