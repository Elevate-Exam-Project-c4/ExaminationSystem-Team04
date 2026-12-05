using exam_system.Common.Behaviors;
using exam_system.Common.ImplementationServices;
using exam_system.Common.ImplementsHelperMethods;
using exam_system.Common.Interfaces.SendOTPInterfaces;
using exam_system.Common.Middleware;
using exam_system.Common.Settings;
using exam_system.Domain.Entities.Identity;
using exam_system.Persistence;
using exam_system.Persistence.Context;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using exam_system.Common.Behaviors;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile(
    "appsettings.json",
    optional: false,
    reloadOnChange: true
);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Add MediatR and FluentValidation services
builder.Services.AddMediatR(Assembly.GetExecutingAssembly());
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddPersistenceServices();

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));

// Add your other services and configurations here
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddIdentityCore<ApplicationUser>(options =>
                {
                    options.Password.RequiredLength = 12;
                    options.Password.RequireDigit = false;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequiredUniqueChars = 1;
                    options.User.RequireUniqueEmail = true;
                })
                .AddRoles<IdentityRole<Guid>>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

// Bind EmailSettings with application configuration
builder.Services
    .AddOptions<EmailSetting>()
    .Bind(builder.Configuration.GetSection("EmailSettings"))
    .Validate(
        settings =>
            !string.IsNullOrWhiteSpace(settings.SmtpServer) &&
            settings.Port > 0 &&
            !string.IsNullOrWhiteSpace(settings.SenderName) &&
            !string.IsNullOrWhiteSpace(settings.SenderEmail) &&
            !string.IsNullOrWhiteSpace(settings.UserName) &&
            !string.IsNullOrWhiteSpace(settings.AppPassword),
        "Email settings are missing or invalid."
    )
    .ValidateOnStart();

builder.Services.AddScoped<IEmailService, EmailService>();
// Bind OtpSettings with application configuration
builder.Services.Configure<OtpSettings>(
    builder.Configuration.GetSection("OtpSettings")
);
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddDataProtection();

var app = builder.Build();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
