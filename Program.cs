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
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseExceptionHandler();
app.MapControllers();

app.Run();
