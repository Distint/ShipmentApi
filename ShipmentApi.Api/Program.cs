using ShipmentApi.Application.Interfaces;
using ShipmentApi.Application.Services;
using ShipmentApi.Infrastructure.DependencyInjection;
using ShipmentApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Filters;
using ShipmentApi.Api.Swagger;
using ShipmentApi.Api.Middleware;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

//MVC controllers with JSON configuration
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(allowIntegerValues: false)
        );
    });

//Swagger / OpenAPI setup
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations();
    c.ExampleFilters();
});
builder.Services.AddSwaggerExamplesFromAssemblyOf<ShipmentCreateDtoExample>();

//Standard API problem details responses
builder.Services.AddProblemDetails();

//Limits per client IP to 100 requests per minute
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("default", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            }));
});

//Application + infrastructure dependency registration
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<IShipmentService, ShipmentService>();

//Global exception handler
builder.Services.AddTransient<ExceptionHandlingMiddleware>();

var app = builder.Build();

//Apply EF Core migrations at startup (intended for local/dev environments)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseRateLimiter();

app.MapControllers();

app.Run();

//Required for integration testing with WebApplicationFactory
public partial class Program { }
