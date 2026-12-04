using exam_system.Common.Behaviors;
using exam_system.Features.Quizzes.AdminConfigureQuizQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminManageQuestions.Orchestrators;
using exam_system.Features.Quizzes.AdminQuizPublishCheck.Orchestrators;
using exam_system.Persistence;
using exam_system.Persistence.Context;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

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
builder.Services.AddPersistenceServices();
builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));
//orchestration->question management
builder.Services.AddScoped<CreateQuestionOrchestrator>();
builder.Services.AddScoped<GetQuestionsOrchestrator>();
builder.Services.AddScoped<GetQuestionByIdOrchestrator>();
builder.Services.AddScoped<DeleteQuestionOrchestrator>();
builder.Services.AddScoped<UpdateQuestionOrchestrator>();
//orchestration->quiz configuration
builder.Services.AddScoped<ConfigureQuizQuestionsOrchestrator>();
//orchestration->quiz publish check
builder.Services.AddScoped<GetQuizReadinessOrchestrator>();
// Add your other services and configurations here
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
