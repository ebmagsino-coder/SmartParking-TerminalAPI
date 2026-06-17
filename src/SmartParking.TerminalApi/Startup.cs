using FluentValidation;
using SmartParking.TerminalApi.Data;
using SmartParking.TerminalApi.Data.Repositories;
using SmartParking.TerminalApi.Services;
using SmartParking.TerminalApi.Validators;
using SmartParking.TerminalApi.Models.Requests;

namespace SmartParking.TerminalApi;

public static class Startup
{
    public static WebApplication ConfigureApp(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // AWS Lambda hosting
        builder.Services.AddAWSLambdaHosting(LambdaEventSource.RestApi);

        // Database connection factory
        var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
            ?? builder.Configuration.GetConnectionString("SmartParking")
            ?? throw new InvalidOperationException("DB_CONNECTION_STRING environment variable is not set.");

        builder.Services.AddSingleton<IDbConnectionFactory>(new DbConnectionFactory(connectionString));

        // Repositories
        builder.Services.AddScoped<ICardRepository, CardRepository>();
        builder.Services.AddScoped<ISessionRepository, SessionRepository>();
        builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
        builder.Services.AddScoped<IRateRepository, RateRepository>();
        builder.Services.AddScoped<IAuditRepository, AuditRepository>();

        // Services
        builder.Services.AddScoped<ICardValidator, CardValidator>();
        builder.Services.AddScoped<IFeeCalculator, FeeCalculator>();
        builder.Services.AddScoped<IParkingService, ParkingService>();

        // FluentValidation
        builder.Services.AddValidatorsFromAssemblyContaining<EntryRequestValidator>();

        // JSON serialization options
        builder.Services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        });

        var app = builder.Build();
        return app;
    }
}
