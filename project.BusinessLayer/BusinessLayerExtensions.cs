using project.BusinessLayer.Businesses;
using project.BusinessLayer.Businesses.Abstract;
using project.DataLayer.Configuration;
using project.DataLayer.Repositories.Abstract;
using project.DataLayer.Repositories.Concrete;
using Microsoft.Extensions.DependencyInjection;

namespace project.BusinessLayer;

public static class BusinessLayerExtensions
{
    /// <summary>
    /// ثبت سرویس ها با دیتابیس واقعی (SQL Server).
    /// </summary>
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services,DatabaseOptions databaseOptions)
    {
        ArgumentNullException.ThrowIfNull(databaseOptions);

        if (string.IsNullOrWhiteSpace(databaseOptions.ConnectionString))
            throw new ArgumentException(
                "Connection String تنظیم نشده است.",
                nameof(databaseOptions));

        services.AddSingleton(databaseOptions);

        services.AddScoped<IStudentRepository, DatabaseFirst_StudentRepository>();
        services.AddScoped<ILoginRepository, LoginRepository>();

        services.AddScoped<IStudentBusiness, StudentBusiness>();
        services.AddScoped<IAuthBusiness, AuthBusiness>();

        return services;
    }

    /// <summary>
    /// ثبت سرویس ها با داده ماک (بدون نیاز به بانک اطلاعاتی).
    /// </summary>
    public static IServiceCollection AddBusinessLayerWithMockData(
        this IServiceCollection services)
    {
        services.AddSingleton<IStudentRepository, StudentMockRepository>();
        services.AddScoped<ILoginRepository, LoginRepository>();

        services.AddScoped<IStudentBusiness, StudentBusiness>();
        services.AddScoped<IAuthBusiness, AuthBusiness>();

        return services;
    }
}
