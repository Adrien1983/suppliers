using System.Text;
using System.Text.Json.Serialization;
using Suppliers.API.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Suppliers.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Suppliers.API.Services;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Suppliers.API.Repositories;
using Suppliers.API.Repositories.User;
using Suppliers.API.Repositories.License;
using Suppliers.API.Repositories.Bill;
using Suppliers.API.Repositories.Payment;
using Suppliers.API.Repositories.PurchaseOrder;
using FluentValidation.AspNetCore;
using Suppliers.API.Behaviors;
using Suppliers.API.Features.Licenses.Commands.AddLicense;
using Suppliers.API.Features.Users.Commands.RegisterUser;
using Suppliers.API.Features.Users.Queries.GetToken;
using Suppliers.API.Features.Licenses.Commands.UpdateLicense;
using Suppliers.API.Repositories.AcumaticaSetting;
using Suppliers.API.Repositories.AcumaticaSupplierAddressData;
using Suppliers.API.Repositories.AcumaticaSupplierData;
using Suppliers.API.Repositories.PurchaseOrderDetail;
using Suppliers.API.Repositories.BillDetail;
using Microsoft.IdentityModel.JsonWebTokens;
using Suppliers.API.Features.AcumaticaSettings.Commands.AddAcumaticaSetting;
using Suppliers.API.Features.AcumaticaSettings.Commands.UpdateAcumaticaSetting;
using Quartz;
using Suppliers.API.Jobs;
using Suppliers.API.Features.Users.Commands.UpdateUser;
using Suppliers.API.Repositories.Reception;
using Suppliers.API.Repositories.Setting;


var builder = WebApplication.CreateBuilder(args);

// Add CORS policy only for development
builder.Services.AddCors(options => 
{ 
    options.AddPolicy("AllowAllOrigins", builder => 
    { 
        builder.AllowAnyOrigin() 
            .AllowAnyMethod() 
            .AllowAnyHeader();
    }); 
});

//Add fluent validation
builder.Services.AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<RegisterUserCommandValidator>());
builder.Services.AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<UpdateUserCommandValidator>());
builder.Services.AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<CreateLicenseCommandValidator>());
builder.Services.AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<UpdateLicenseCommandValidator>());

// Add MediatR to the dependency injection container  
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(CreateLicenseCommandHandler).Assembly));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(UpdateLicenseCommandHandler).Assembly));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(RegisterUserCommandHandler).Assembly));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(UpdateUserCommandHandler).Assembly));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(GetTokenQueryHandler).Assembly));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(UpdateAcumaticaSettingCommandHandler).Assembly));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(CreateAcumaticaSettingCommandHandler).Assembly));

//Fluent validation
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "Suppliers.API", Version = "v1" });
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});

builder.Services.AddProblemDetails();
builder.Services.AddApiVersioning();
builder.Services.AddRouting(options => options.LowercaseUrls = true);

// Add EF Core DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register our Services dependency
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<ISupplierSyncService, SupplierSyncService>();
builder.Services.AddScoped<IPurchaseOrderSyncService, PurchaseOrderSyncService>();
builder.Services.AddScoped<IPurchaseOrderDetailSyncService, PurchaseOrderDetailSyncService>();
builder.Services.AddScoped<IBillSyncService, BillSyncService>();
builder.Services.AddScoped<IBillDetailSyncService, BillDetailSyncService>();
builder.Services.AddScoped<IPaymentSyncService, PaymentSyncService>();
builder.Services.AddScoped<IReceptionSyncService, ReceptionSyncService>();
builder.Services.AddScoped<IXmlCfdiParsingService, XmlCfdiParsingService>();
builder.Services.AddScoped<ICfdiValidationService, CfdiValidationService>();
builder.Services.AddHttpClient<ISatValidationService, SatValidationService>();

//Repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILicenseRepository, LicenseRepository>();
builder.Services.AddScoped<IBillRepository, BillRepository>();
builder.Services.AddScoped<IBillDetailRepository, BillDetailRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IReceptionRepository, ReceptionRepository>();
builder.Services.AddScoped<IPurchaseOrderRepository, PurchaseOrderRepository>();
builder.Services.AddScoped<IPurchaseOrderDetailRepository, PurchaseOrderDetailRepository>();
builder.Services.AddScoped<IAcumaticaSettingRepository, AcumaticaSettingRepository>();
builder.Services.AddScoped<ISettingRepository, SettingRepository>();
builder.Services.AddScoped<IAcumaticaSupplierAddressDataRepository, AcumaticaSupplierAddressDataRepository>();
builder.Services.AddScoped<IAcumaticaSupplierDataRepository, AcumaticaSupplierDataRepository>();
builder.Services.AddScoped<IAcumaticaSyncLogRepository, AcumaticaSyncLogRepository>();


// Support string to enum conversions
builder.Services.AddControllers().AddJsonOptions(opt =>
{
    opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});


// Specify identity requirements
// Must be added before .AddAuthentication otherwise a 404 is thrown on authorized endpoints
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
        options.Password.RequireDigit = false;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

//JWT settings
var validIssuer = builder.Configuration.GetValue<string>("JwtTokenSettings:ValidIssuer");
var validAudience = builder.Configuration.GetValue<string>("JwtTokenSettings:ValidAudience");
var symmetricSecurityKey = builder.Configuration.GetValue<string>("JwtTokenSettings:SymmetricSecurityKey");

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.IncludeErrorDetails = true;
        options.TokenValidationParameters = new TokenValidationParameters()
        {
            ClockSkew = TimeSpan.Zero,
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = validIssuer,
            ValidAudience = validAudience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(symmetricSecurityKey)
            ),
        };
    });

// Add Quartz.NET services
builder.Services.AddQuartz(q =>
{
    q.UseMicrosoftDependencyInjectionJobFactory();

    // Create a job key
    var jobKey = new JobKey("AcumaticaSyncJob");

    // Register the job with the job key
    q.AddJob<AcumaticaSyncJob>(opts => opts.WithIdentity(jobKey));

    // Create a trigger for the job
    q.AddTrigger(opts => opts
        .ForJob(jobKey)
        .WithIdentity("AcumaticaSyncJob-trigger")
        .WithSimpleSchedule(x => x
            .WithIntervalInMinutes(builder.Configuration.GetValue<int>("Acumatica:SyncIntervalMinutes"))
            .RepeatForever()));
});

builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);


// Build the app
var app = builder.Build();

// Configure the HTTP request pipeline

Console.WriteLine($"Current Environment: {app.Environment.EnvironmentName}");

var enableSwagger = builder.Configuration.GetValue<bool>("Swagger:Enable");

if (enableSwagger || app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//Middleware for handling global exceptions
app.UseMiddleware<Suppliers.API.Middleware.ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

//app.UseStaticFiles(); // Ensure this line is present to serve static files

app.UseStatusCodePages();

// Enable CORS (only for development)
app.UseCors("AllowAllOrigins");

// Not let Microsoft Identity to override claim names
JsonWebTokenHandler.DefaultInboundClaimTypeMap.Clear();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();