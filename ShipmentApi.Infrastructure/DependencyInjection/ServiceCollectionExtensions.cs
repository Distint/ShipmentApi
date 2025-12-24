using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShipmentApi.Application.Interfaces;
using ShipmentApi.Infrastructure.Data;
using ShipmentApi.Infrastructure.Repositories;

namespace ShipmentApi.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
  public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
  {
    var connString = config.GetConnectionString("DefaultConnection");

    services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(connString));

    services.AddScoped<IShipmentRepository, ShipmentRepository>();

    return services;
  }
}
