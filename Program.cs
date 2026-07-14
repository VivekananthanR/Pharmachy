using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.Emr_manager;
using chc_pharma_API.IService.IClinic_manager;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IDoctor_manager;
using chc_pharma_API.IService.IHome_manager;
using chc_pharma_API.IService.ILab_test;
using chc_pharma_API.IService.IOrder_manager;
using chc_pharma_API.IService.IStandard_api;
using chc_pharma_API.IService.IToken;
using chc_pharma_API.IService.IUser_manager;
using chc_pharma_API.Service.Clinic_manager;
using chc_pharma_API.Service.Common_manager;
using chc_pharma_API.Service.Consultation_manager;
using chc_pharma_API.Service.Dapper;
using chc_pharma_API.Service.Doctor_manager;
using chc_pharma_API.Service.Emr_manager;
using chc_pharma_API.Service.Exception_handler;
using chc_pharma_API.Service.Home_manager;
using chc_pharma_API.Service.LabTest;
using chc_pharma_API.Service.Order_manager;
using chc_pharma_API.Service.Standard_api;
using chc_pharma_API.Service.Token;
using chc_pharma_API.Service.User_manager;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpContextAccessor();

#region Cros policy
builder.Services.AddCors(op =>
{
    op.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
    });
});
#endregion

#region Authentication 
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(0), // no buffertime after expiry
        ValidAudience = builder.Configuration["Token:Audience"],
        ValidIssuer = builder.Configuration["Token:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Token:Key"]))
    };
});

#endregion

#region Service
builder.Services.AddScoped<IDapperSqlService, DapperSql>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IConsultationService, ConsultationService>();
builder.Services.AddScoped<IPhysiotheraphyService, PhysiotheraphyService>();
builder.Services.AddScoped<IDiagnosticsService, DiagnosticsService>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddScoped<IStandardService, StandardService>();
builder.Services.AddScoped<IEmrMedicalService, EmrMedicalService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IGeocodingService, GeocodingService>();
builder.Services.AddScoped<IQikberrychatService, QikberrychatService>();
builder.Services.AddScoped<IDeviceTokenService, DeviceTokenService>();
builder.Services.AddScoped<IFirebaseNotificationService, FirebaseNotificationService>();
builder.Services.AddScoped<ICallsService, CallsService>();
builder.Services.AddScoped<IHelperService, HelperService>();
builder.Services.AddScoped<ILabTestService, LabTestService>();
builder.Services.AddScoped<IReminderService, ReminderService>();
#endregion

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<StandardTokenResDTO>();
builder.Services.AddHttpClient();
builder.Services.AddHostedService<StandardTokenService>();
builder.Services.AddHostedService<BackgroundSchedulerService>();

#region Logging Functions
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration).CreateLogger();
//builder.Host.UseSerilog();
#endregion

#region Increase file upload size 2gb
// Increase the Multipart Body Length Limit for form uploads (to 2gb in this case)
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 2147483600; // 2gb (adjust as needed)
});

// Configure Kestrel for self-hosted apps (optional but recommended)
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 2147483600; // 2gb
});

// Optionally configure IIS server options for IIS-hosted apps
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 2147483600; // 2gb
});
#endregion


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");
app.UseMiddleware<CustomErrorHandlingMiddleware>();
app.UseMiddleware<TokenValidationMiddleware>();
app.UseDefaultFiles();

app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), @"Resources")),
    RequestPath = new PathString("/Resources")
});


app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

try
{
    app.Run();

}
finally
{
    Log.CloseAndFlush();  // Ensure Serilog is properly disposed
}