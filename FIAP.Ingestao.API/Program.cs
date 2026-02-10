using FIAP.Ingestao.Application.Events;
using FIAP.Ingestao.Application.Interfaces;
using FIAP.Ingestao.Application.Services;
using FIAP.Ingestao.Domain.Interfaces;
using FIAP.Ingestao.Infrastructure.Data;
using FIAP.Ingestao.Infrastructure.Messaging;
using FIAP.Ingestao.Infrastructure.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "FIAP Ingestao API",
        Version = "v1",
        Description = "Microserviço de Ingestão de Dados de Sensores"
    });

    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Name = "X-API-KEY",
        Description = "API Key para autenticação"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? Environment.GetEnvironmentVariable("SQLSERVER_CONNECTION_STRING")
    ?? "Server=localhost;Database=FIAPIngestao;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True";

builder.Services.AddDbContext<IngestaoDbContext>(options =>
{
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.MigrationsAssembly("FIAP.Ingestao.Infrastructure");
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
        sqlOptions.CommandTimeout(30);
    });

    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
});

// MassTransit + RabbitMQ
var rabbitHost = builder.Configuration["RabbitMQ:Host"]
    ?? Environment.GetEnvironmentVariable("RABBITMQ_HOST")
    ?? "localhost";

var rabbitUsername = builder.Configuration["RabbitMQ:Username"]
    ?? Environment.GetEnvironmentVariable("RABBITMQ_USERNAME")
    ?? "guest";

var rabbitPassword = builder.Configuration["RabbitMQ:Password"]
    ?? Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD")
    ?? "guest";

builder.Services.AddMassTransit(x =>
{
    x.SetKebabCaseEndpointNameFormatter();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(rabbitHost, "/", h =>
        {
            h.Username(rabbitUsername);
            h.Password(rabbitPassword);
        });

        cfg.Message<SensorReadingCreatedEvent>(e =>
        {
            e.SetEntityName("sensor-readings");
        });

        cfg.Publish<SensorReadingCreatedEvent>(p =>
        {
            p.ExchangeType = "topic";
        });

        cfg.UseMessageRetry(r =>
        {
            r.Interval(3, TimeSpan.FromSeconds(5));
        });

        cfg.ConfigureJsonSerializerOptions(options =>
        {
            options.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            return options;
        });

        cfg.ConfigureEndpoints(context);
    });
});

// Repositories
builder.Services.AddScoped<ISensorReadingRepository, SensorReadingRepository>();

// Services
builder.Services.AddScoped<ISensorReadingService, SensorReadingService>();

// Messaging
builder.Services.AddScoped<IEventPublisher, MassTransitEventPublisher>();

// Health Checks
builder.Services.AddHealthChecks()
    .AddSqlServer(connectionString, name: "sqlserver", tags: ["database", "sqlserver"]);

var app = builder.Build();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "FIAP Ingestao API v1");
    });
}

// Middleware
app.UseRouting();
app.MapControllers();
app.MapHealthChecks("/healthz");

// Apply migrations in development
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<IngestaoDbContext>();
    await db.Database.MigrateAsync();
}

app.Run();

public partial class Program { }
