using Delivery.Application.Interfaces;
using Delivery.Application.Services;
using Delivery.Core.Interfaces;
using Delivery.Infrastructure.Data;
using Delivery.Infrastructure.Repositories;
using Delivery.Web.Errors;
using Delivery.Web.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Delivery.Web.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddValidators(
        this IServiceCollection services
        )
    {
        services
            .AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();

        services.AddScoped<OrderNumberValidator>();

        return services;
    }

    public static IServiceCollection AddExceptionHandling(
    this IServiceCollection services)
    {
        services
            .AddExceptionHandler<GlobalExceptionHandler>()
            .AddProblemDetails();

        return services;
    }


    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
        )
    {
        services.AddDatabase(configuration);
        services.AddScoped<IOrderRepository, OrderRepository>();
         
        return services;
    }

    public static IServiceCollection AddServices(
    this IServiceCollection services
    )
    {
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }


    private static IServiceCollection AddDatabase(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString)
        );

        return services;
    }
}
