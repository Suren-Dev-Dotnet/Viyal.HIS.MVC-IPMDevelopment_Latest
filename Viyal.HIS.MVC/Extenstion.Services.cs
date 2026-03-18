using BizLayer.Interface;
using BizLayer.Repo;
using BizLayer.Utilities;
using DinkToPdf;
using DinkToPdf.Contracts;
using PharmacyBizLayer.Interface;
using PharmacyBizLayer.Repo;
using Viyal.HIS.Communication.Mail.Services;
using Viyal.HIS.DataAccess.DataServices.DataSource;
using Viyal.HIS.DataAccess.DataServices.SQL;
using Viyal.HIS.MVC.Services.PowerBi;

namespace Viyal.HIS.MVC;

public static partial class Extenstions
{
    internal static void AddServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IDBConnection, DatabaseConnection>();
        builder.Services.AddScoped<IHISDBconnection, HISDbConnection>();
        builder.Services.AddScoped<IPHDBConnection, PHDBConnection>();
        builder.Services.AddScoped<IMDBConnection, MDBConnection>();
        builder.Services.AddScoped<IPatientRepo, PatientRepo>();
        builder.Services.AddScoped<IHISPatientRepo, HISPatintRepo>();
        builder.Services.AddScoped<IHospitalRepo, HospitalRepo>();
        builder.Services.AddScoped<IClinicRepo, ClinicRepo>();
        builder.Services.AddScoped<ILoginRepo, LoginRepo>();
        builder.Services.AddScoped<IRegisterRepo, RegisterRepo>();
        builder.Services.AddScoped<IUserRoleRepo, UserRoleRepo>();
        builder.Services.AddScoped<IMainMenuRepo, MainMenuRepo>();
        builder.Services.AddScoped<ISubMenuRepo, SubMenuRepo>();
        builder.Services.AddScoped<IVitlasRepo, VitalsRepo>();
        builder.Services.AddScoped<ISymptonRepo, SymptonRepo>();
        builder.Services.AddScoped<IEmrRepo, EmrRepo>();
        builder.Services.AddScoped<IErrorlog, Errorlog>();
        builder.Services.AddScoped<IInvestRepo, InvestRepo>();
        builder.Services.AddScoped<IInvestigationRepo, InvestigationRepo>();
        builder.Services.AddScoped<IDiagnosisRepo, DiagnosisRepo>();
        builder.Services.AddScoped<ISettingRepo, SettingRepo>();
        builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>();
        builder.Services.AddScoped<IDoctorRepo, DoctorRepo>();
        builder.Services.AddScoped<ICountryRepo, CountryRepo>();
        builder.Services.AddScoped<IStateRepo, StateRepo>();
        builder.Services.AddScoped<ICityRepo, CityRepo>();
        builder.Services.AddScoped<IPatientDocmentsRepo, PatientDocmentsRepo>();
        builder.Services.AddScoped<ILicenceRepo, LicenceRepo>();
        builder.Services.AddScoped<IDrugRepo, DrugMasterRepo>();
        builder.Services.AddScoped<IHolidayRepo, HolidayRepo>();
        builder.Services.AddScoped<IFunctionalRepo, FunctionalStatusRepo>();
        builder.Services.AddScoped<IServiceRepo, ServiceRepo>();
        builder.Services.AddScoped<IPatientDashboardRepo, PatientDashboardRepo>();
        builder.Services.AddScoped<IMediviewRepo, MediviewRepo>();
        builder.Services.AddScoped<ICalenderRepo, CalenderRepo>();
        builder.Services.AddScoped<IMobileUserRepo, MobileUserRepo>();
        builder.Services.AddScoped<IPatientAppointmentRepo, PatientAppointmentRepo>();
        builder.Services.AddScoped<IOrderRepo, OrderRepo>();
        builder.Services.AddScoped<IDrugFreeSearchRepo, DrugFreeSearchRepo>();
        builder.Services.AddScoped<ICashBillRepo, CashBillRepo>();
        builder.Services.AddScoped<IBillHoldRepo, BillHoldRepo>();
        builder.Services.AddScoped<IDrugMastersRepo, DrugMastersRepo>();
        builder.Services.AddScoped<IPurchaseRepo, PurchaseRepo>();
        builder.Services.AddScoped<INewInvoiceRepo, InvoiceRepo>();
        builder.Services.AddScoped<IStockTransferRepo, StockTransferRepo>();
        builder.Services.AddScoped<ISupplierMasterRepo, SupplierMasterRepo>();
        builder.Services.AddScoped<ISalesReturnRepo, SalesReturnRepo>();
        builder.Services.AddScoped<IPurchaseOrderRepo, PurchaseOrderRepo>();
        builder.Services.AddScoped<IDCPurchaseRepo, DCPurchaseRepo>();
        builder.Services.AddScoped<IInvoiceReportRepo, InvoiceReportRepo>();
        builder.Services.AddScoped<ICurrentStockRepo, CurrentStockRepo>();
        builder.Services.AddScoped<IFreeDispenseRepo, FreeDispenseRepo>();
        builder.Services.AddScoped<IAccountPostingRepo, AccountPostingRepo>();
        builder.Services.AddScoped<IOpeningStockRepo, OpeningStockRepo>();
        builder.Services.AddScoped<IMedicineCostingRepo, MedicineCostingRepo>();
        builder.Services.AddScoped<ISalesTaxRepo, SalesTaxRepo>();
        builder.Services.AddScoped<ICollectionReportRepo, CollectionReportRepo>();
        builder.Services.AddScoped<IStockLedgerRepo, StockLedgerRepo>();
        builder.Services.AddScoped<IClientMasterRepo, ClientMasterRepo>();
        builder.Services.AddScoped<IExpiryReportRepo, ExpiryReportRepo>();
        builder.Services.AddScoped<IInstrumentDIRepo, InstrumentDIRepo>();
        builder.Services.AddScoped<ISurgicalInstrumentRepo, SurgicalInstrumentRepo>();
        builder.Services.AddScoped<IDCEditRepo, DCEditRepo>();
        builder.Services.AddScoped<IInvoiceSummaryRepo, InvoiceSummaryRepo>();
        builder.Services.AddScoped<IOPCollectionRepo, OPCollectionRepo>();
        builder.Services.AddScoped<IDueCollectionRepo, DueCollectionRepo>();
        builder.Services.AddScoped<IIPStatmentRepo, IPStamentReport>();
        builder.Services.AddScoped<ILabsetupRepo, LabsetupRepo>();
        builder.Services.AddScoped<IWorkflowRepo, WorkflowRepo>();
        builder.Services.AddScoped<IBedMasterRepo, BedMasterRepo>();
        builder.Services.AddScoped<IAdvanceRepo, AdvanceRepo>();
        builder.Services.AddScoped<IIPOrderCancelRepo, IPOrderCancelRepo>();
        builder.Services.AddScoped<IIPAdmissionRepo, IPAdmissionRepo>();
        builder.Services.AddScoped<IIPDischargeRepo, IPDischargeRepo>();
        builder.Services.AddScoped<IFinalBillRepo, FinalBillRepo>();
        builder.Services.AddScoped<ICorporateMasterRepo, CorporateMasterRepo>();
        builder.Services.AddScoped<ICorporateInvoiceRepo, CorporateInvoiceRepo>();
        builder.Services.AddScoped<IDashBoardRepo, DashBoardRepo>();
        builder.Services.AddScoped<IGroupRepo, GroupRepo>();
        builder.Services.AddScoped<IDoctorPaymentRepo, DoctorPaymentRepo>();
        builder.Services.AddScoped<IHISAccountPostingRepo, HISAccountPostingRepo>();
        builder.Services.AddScoped<IMedicalExaminationRepo, MedicalExaminationRepo>();
        builder.Services.AddScoped<IControlPanelRepo, ControlPanelRepo>();
        builder.Services.AddScoped<IPrescriptionReportRepo, PrescriptionReportRepo>();
        //builder.Services.AddSingleton<IConfiguration>(Configuration);
        builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        builder.Services.AddScoped<IProfitMarginRepo, ProfitMarginRepo>();
        builder.Services.AddScoped<IEVitalRxRepo, EVitalRxRepo>();
        builder.Services.AddScoped<IEmailService, EMailService>();
        builder.Services.AddScoped<IPowerBiRepo, PowerBiRepo>();
        builder.Services.AddScoped<IHospitalIprangeDataService, HospitalIprangeDataService>();
        builder.Services.AddScoped<IHISEMR_MCContext, HISEMR_MCContext>();
        builder.Services.AddScoped<IPackageRepo, PackageRepo>();

        builder.Services.AddScoped(typeof(AadService)).AddScoped(typeof(PbiEmbedService));


        // var architectureFolder = (IntPtr.Size == 8) ? "64 bit" : "32 bit";
        //var wkHtmlToPdfPath = Path.Combine(_webHostEnvironment.ContentRootPath, $"wkhtmltox\\v0.12.4\\{architectureFolder}\\libwkhtmltox.dll");
        // CustomAssemblyLoadContext context = new CustomAssemblyLoadContext();
        //context.LoadUnmanagedLibrary(wkHtmlToPdfPath);
        builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

    }
}
