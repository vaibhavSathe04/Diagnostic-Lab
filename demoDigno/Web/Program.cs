using Infra;
using Infra.Database;
using Infra.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Tracing;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(
     opt => {
         opt.IdleTimeout = TimeSpan.FromMinutes(10);
         opt.Cookie.HttpOnly = true;
         opt.Cookie.IsEssential = true;
     }
    );

builder.Services.AddControllersWithViews();
var scon = builder.Configuration.GetConnectionString("scon");
builder.Services.AddDbContextPool<DiagnoDB>(
    p=>p.UseLazyLoadingProxies().UseSqlServer(scon));

builder.Services.AddScoped<IAdminLogin,AdminLoginRepo>();
builder.Services.AddScoped<ICountryRepo, CountryRepo>();
builder.Services.AddScoped<IStateRepo, StateRepo>();
builder.Services.AddScoped<ICityRpo,CityRepo>();
builder.Services.AddScoped<IPaymentModeRepo, PaymentModeRepo>();
builder.Services.AddScoped<ITestGroupRepo, TestGroupRepo>();
builder.Services.AddScoped<IDiagnosticCenterRepo, DiagnosticCenterRepo>();
builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
builder.Services.AddScoped<ITestMethodRepo, TestMethodRepo>();
builder.Services.AddScoped<ITestUnitRepo, TestUnitRepo>();
builder.Services.AddScoped<IDiagnosticCompanyRepo, DiagnosticCompanyRepo>();
builder.Services.AddScoped<IEmployeeLogin, EmployeeLogin>();
builder.Services.AddScoped<IDepartmentRepo, DepartmentRepo>();
builder.Services.AddScoped<ICollectionCenterRepo, CollectionCenterRepo>();
builder.Services.AddScoped<IDoctorRepo, DoctorRepo>();
builder.Services.AddScoped<ITestRepo, TestRepo>();
builder.Services.AddScoped<ITestStandardValueRepo, TestStandardValueRepo>();
builder.Services.AddScoped<IgroupRepo, groupRepo>();
builder.Services.AddScoped<IunitRepo, unitRepo>();
builder.Services.AddScoped<IStaffLogin,StaffLogin>();
builder.Services.AddScoped<IStaffRepo,StaffRepo>();
builder.Services.AddScoped<ITestRequestRepo, TestRequestRepo>();
builder.Services.AddScoped<IPatientRepo, PatientRepo>();
builder.Services.AddScoped<ITestRequestTestsRepo, TestRequestTestsRepo>();
builder.Services.AddScoped<ITestRequestPaymentRepo,  TestRequestPaymentRepo>();
builder.Services.AddScoped<ITestRequestDiscountRepo, TestRequestDiscountRepo>();
builder.Services.AddScoped<ITestReportRepo, TestReportRepo>();
builder.Services.AddScoped<ITestReportDetRepo, TestReportDetRepo>();
builder.Services.AddScoped<IReportsRepo, ReportsRepo>();




var app = builder.Build();
app.UseSession();
app.UseStaticFiles();

app.MapControllerRoute(
  name: "area",
  pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapDefaultControllerRoute();
app.Run();