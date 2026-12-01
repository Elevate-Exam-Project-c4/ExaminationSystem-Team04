using exam_system.Persistence.Context;
using exam_system.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using exam_system.Features.Diplomas;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile(
    "appsettings.json",
    optional: false,
    reloadOnChange: true
);

builder.Services.AddControllers();
// Enable these registrations when the real authentication scheme is ready.
builder.Services.AddAuthentication("Unconfigured")
    .AddScheme<AuthenticationSchemeOptions, UnconfiguredAuthenticationHandler>("Unconfigured", _ => { });
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Add MediatR and FluentValidation services
builder.Services.AddMediatR(Assembly.GetExecutingAssembly());
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
builder.Services.AddPersistenceServices();
builder.Services.AddScoped<exam_system.Features.Diplomas.AdminBrowseDiplomasOrchestrator>();
builder.Services.AddScoped<exam_system.Features.Diplomas.AdminGetDiplomaDetailOrchestrator>();
builder.Services.AddScoped<exam_system.Features.Diplomas.AdminCreateDiplomaOrchestrator>();
builder.Services.AddScoped<exam_system.Features.Diplomas.AdminUpdateDiplomaOrchestrator>();
builder.Services.AddScoped<exam_system.Features.Diplomas.AdminDeleteDiplomaOrchestrator>();
builder.Services.AddScoped<exam_system.Features.Diplomas.BrowseDiplomasOrchestrator>();
builder.Services.AddScoped<exam_system.Features.Diplomas.GetDiplomaDetailOrchestrator>();
builder.Services.AddScoped<exam_system.Features.Diplomas.GetDiplomaQuizzesOrchestrator>();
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

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
