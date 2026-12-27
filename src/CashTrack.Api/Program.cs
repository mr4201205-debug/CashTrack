using CashTrack.Api.Extensions;
using CashTrack.Infrastructure;
using System.Text.Json.Serialization;
using CashTrack.Api.ErrorHandling;
using CashTrack.Api.Filters;
using CashTrack.Api.Services;
using CashTrack.Api.Validators;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services
    .AddControllers(options => options.Filters.Add<FluentValidationFilter>())
    .AddJsonOptions(options =>
        // Enums travel as text ("Gas"). Numbers are rejected.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHealthChecks(); //background engine for healthchecks

// Clean JSON error responses, with domain errors mapped to 400.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();

// Finds every validator class in the Api project and registers it.
builder.Services.AddValidatorsFromAssemblyContaining<CreateCardRequestValidator>();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException(
        "Connection string 'Default' is not configured. Set it with dotnet user-secrets.");
builder.Services.AddInfrastructure(connectionString);

builder.Services.AddCashTrackIdentity();

// Scoped: one instance per HTTP request, sharing that request's DbContext.
builder.Services.AddScoped<ICardService, CardService>();
builder.Services.AddScoped<IBudgetService, BudgetService>();
builder.Services.AddSingleton(TimeProvider.System);   // the real clock; tests supply a fake one
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

builder.Services.AddScoped<ISummaryService, SummaryService>();

// Background jobs run inside the API process for now (Temporary; later move to worker but might cost money on Azure).
builder.Services.AddCashTrackJobs(
    enabled: builder.Configuration.GetValue("Jobs:Enabled", true),
    interval: TimeSpan.FromMinutes(builder.Configuration.GetValue("Jobs:IntervalMinutes", 60)));


var app = builder.Build();

app.UseExceptionHandler();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();   // GET /health returns "Healthy"

app.Run();

//Program.cs is internal...this line lets the integration tests use it.
public partial class Program { }
