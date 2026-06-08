using Hangfire;
using Hangfire.SqlServer;
using HangFireJobsExamples.Data;
using HangFireJobsExamples.Models;
using HangFireJobsExamples.Repositories;
using HangFireJobsExamples.Repositories.Interfaces;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("SqlServer")
    ?? throw new InvalidOperationException("Connection string 'SqlServer' não encontrada.");

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Dapper / ADO.NET
builder.Services.AddScoped<IDbConnection>(_ => new SqlConnection(connectionString));

// Repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddHangfire(config =>
{
    config
        .UseSimpleAssemblyNameTypeSerializer()
        .UseRecommendedSerializerSettings()
        .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
        {
            CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
            SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
            QueuePollInterval = TimeSpan.Zero,
            UseRecommendedIsolationLevel = true,
            DisableGlobalLocks = true
        });
});

builder.Services.AddHangfireServer();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();

app.UseHangfireDashboard("/hangfire");

app.MapGet("/", () => Results.Ok(new
{
    message = "HangFireJobsExamples rodando",
    swagger = "/swagger",
    hangfire = "/hangfire"
}));


app.MapPost("/usuarios/agendar", ([FromBody] User user) =>
{
    var jobId = BackgroundJob.Schedule<IUserRepository>(
        repository => repository.UserInsert(user.Name, user.Email),
        TimeSpan.FromMinutes(1)
    );

    return Results.Ok(new
    {
        message = "Usuário agendado para inserção daqui a 1 minuto!",
        jobId,
        user.Name,
        user.Email
    });
});

app.Run();