using AccountManagementService.Clients;
using AccountManagementService.Middleware;
using AccountManagementService.Repositories;
using AccountManagementService.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Account Management API",
        Version = "v1"
    });
});
builder.Services.AddHealthChecks();
builder.Services.AddSingleton<IAccountRepository, InMemoryAccountRepository>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddHttpClient<ICustomerValidationClient, CustomerValidationClient>(client =>
{
    var baseUrl = builder.Configuration["CustomerService:BaseUrl"];
    if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var customerServiceUri))
    {
        throw new InvalidOperationException("CustomerService:BaseUrl must be an absolute URL.");
    }

    client.BaseAddress = customerServiceUri;
    client.Timeout = TimeSpan.FromSeconds(5);
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
