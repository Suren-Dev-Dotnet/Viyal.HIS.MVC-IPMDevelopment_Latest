using Viyal.HIS.MVC;
using Viyal.HIS.MVC.Extensions;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddLocalization(options => options.ResourcesPath = string.Empty);

//Add new ticket no 525 whatsapp
builder.AddDbContext();
builder.Services.AddServices();

//builder.AddApiServices();
builder.AddServices();
builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();
// Add services to the container.
builder.Services.ConfigureOrigins(builder.Configuration);
builder.Services.AddControllersWithViews().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

builder.AddConfigurations();
builder.AddSwagger();
var app = builder.Build();

var supportedCultures = new[] { "en-US" };
var localizationOptions = new RequestLocalizationOptions().SetDefaultCulture("en-US").AddSupportedCultures(supportedCultures);
localizationOptions.ApplyCurrentCultureToResponseHeaders = true;

//19.4.0.41 - Version
Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("NTYwODA4QDMxMzkyZTM0MmUzMGdtcUFGSHpkMDVhQ2RiYUJ3bEx2ejRLTDhjdDBJTEQycGEwbnBuNVpGVjg9;NTYwODA5QDMxMzkyZTM0MmUzMGY1bEx0NzdrUWVBb1lzTklXeWZJR3d1Y0ZncVRlN2NJYkgrV0ZkeXBsMVU9;NTYwODEwQDMxMzkyZTM0MmUzMEx0U3BVdU9XRmtyc24wSnBVTWhyKzFDWFFvSzBqclhzQk1PbWVlVFZNVVE9;NTYwODExQDMxMzkyZTM0MmUzMEpWZkNZNVFkZzRadHlGMGNGb2o1ZUxGY0NpQUt1L3V5cldobEVZSnJIVkE9;NTYwODEyQDMxMzkyZTM0MmUzMEZBT0E1VkZjVzhCQ0FXY0paNklYRzNkbUlDbEJFSkM4cFNxYllVSDhRUWM9;NTYwODEzQDMxMzkyZTM0MmUzMEdMSG9yRG9yejFXSEVVMFZOWnNNSlBseW0yR3lzbTAxZk5JSFYwNmx3NGc9;NTYwODE0QDMxMzkyZTM0MmUzMFk0Yk8zUEE3RGRYdkcyUkxpVkRjN2FTT0ZzUFM0WC9EVjRXMFNsU1ZRYUk9;NTYwODE1QDMxMzkyZTM0MmUzMG1pVHZhWlg2WmpiZEFDMmd1aTR3NGJsT09DTXFBVldaVGZvYmJjdDNDYzg9;NTYwODE2QDMxMzkyZTM0MmUzMFdrNE9qSXRMTVJUc0JNVmlvWVVoUk5mRGhCOGpKbGJQNkJUQWVDaUhHek09;NTYwODE3QDMxMzkyZTM0MmUzMGdJa3VvdDhlTjJqeUlMcC9Ya0d0V2lVWi8ydDVhVERpbm5zaWhQQzd1NzA9;NTYwODE4QDMxMzkyZTM0MmUzME9HdmJOQjcyZWZLQjdDcHdOdjRwdEt5RHpLMElENjF6RnFmV1M4dktINGM9");


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{

    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        // options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        //options.RoutePrefix = string.Empty;
    });
}

app.UseSession();
app.UseRequestLocalization(localizationOptions);
app.UseCookiePolicy();
app.UseCors(ConfigureOrgin.PolicyAllowed);
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseFileServer();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.MapRazorPages();
/*app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
*/

app.UseEndpoints(endpoints =>
{
    endpoints.MapAreaControllerRoute(
    name: "Pharmacy",
    areaName: "Pharmacy",
    pattern: "Pharmacy/{controller=SupplierMaster}/{action=Supplier}/{id?}");

    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Login}/{action=Login}/{id?}");
});

app.Run();
