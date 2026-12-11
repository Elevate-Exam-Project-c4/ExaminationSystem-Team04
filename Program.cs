using exam_system.Common.ImplementationServices;
using exam_system.Common.ImplementsHelperMethods;
using exam_system.Common.Interfaces.SendOTPInterfaces;
using exam_system.Common.Settings;
using exam_system.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Common.Behaviors;
using exam_system.Common.Exceptions;
using exam_system.Persistence;
using exam_system.Persistence.Context;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using exam_system.Features.Diplomas;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using exam_system.Features.Shared;
using Hangfire;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Interfaces;
using exam_system.Features.Attempts.AutomaticSubmissionAndRecovery.Services;


var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile(
    "appsettings.json",
    optional: false,
    reloadOnChange: true
);

builder.Services.AddControllers();
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    var defaultInvalidModelStateResponseFactory = options.InvalidModelStateResponseFactory;
    options.InvalidModelStateResponseFactory = context =>
    {
        var path = context.HttpContext.Request.Path;
        if (!path.StartsWithSegments("/api/diplomas") && !path.StartsWithSegments("/api/admin/diplomas"))
            return defaultInvalidModelStateResponseFactory(context);

        var errors = context.ModelState.Where(pair => pair.Value?.Errors.Count > 0)
            .ToDictionary(pair => pair.Key, pair => pair.Value!.Errors
                .Select(error => string.IsNullOrWhiteSpace(error.ErrorMessage) ? "Invalid value." : error.ErrorMessage)
                .ToArray());
        return new BadRequestObjectResult(new EndpointResponse<object>
        {
            StatusCode = StatusCodes.Status400BadRequest,
            ErrorCode = ErrorCode.ValidationError,
            Errors = errors
        });
    };
});
// The development-only scheme must be explicitly enabled and is never registered outside Development.
if (builder.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>("EnableDevelopmentStudentAuth"))
{
    builder.Services.AddAuthentication("DevelopmentStudent")
        .AddScheme<AuthenticationSchemeOptions, DevelopmentStudentAuthenticationHandler>("DevelopmentStudent", _ => { });
}
else
{
    builder.Services.AddAuthentication("Unconfigured")
        .AddScheme<AuthenticationSchemeOptions, UnconfiguredAuthenticationHandler>("Unconfigured", _ => { });
}
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Add MediatR and FluentValidation services
builder.Services.AddMediatR(Assembly.GetExecutingAssembly());
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddPersistenceServices();
builder.Services.AddScoped<CreateQuestionOrchestrator>();
builder.Services.AddScoped<GetQuestionsOrchestrator>();
builder.Services.AddScoped<GetQuestionByIdOrchestrator>();
builder.Services.AddScoped<DeleteQuestionOrchestrator>();
builder.Services.AddScoped<UpdateQuestionOrchestrator>();
// Add your other services and configurations here
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


builder.Services.AddHangfire(config =>
{
    config.UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection"));

});
builder.Services.AddHangfireServer();
builder.Services.AddScoped<IAttemptJobScheduler, HangFireAttemptJobScheduler>();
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

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("verify-email", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var scheduler = scope.ServiceProvider
        .GetRequiredService<IAttemptJobScheduler>();

    scheduler.ScheduleReccuringExpiredAttemptsSubmit();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseHangfireDashboard("/hangfire");

}


app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.UseExceptionHandler();
app.MapControllers();

app.Run();
