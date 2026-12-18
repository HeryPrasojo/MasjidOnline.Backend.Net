using System;
using MasjidOnline.Business.Interface;
using MasjidOnline.Business.Model.Options;
using MasjidOnline.Business.Model.Payment;
using MasjidOnline.Business.Model.User;
using MasjidOnline.Business.Session;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MasjidOnline.Business;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration configuration)
    {
        var businessSection = configuration.GetSection("Business")
            ?? throw new ApplicationException("Get Business section fail");

        services.Configure<BusinessOptions>(businessSection);

        services.Configure<PaymentOptions>(businessSection.GetSection("Payment"));
        services.Configure<UserOptions>(businessSection.GetSection("User"));

        services.AddSingleton<IBusiness, Business>();

        services.AddSessionBusiness();

        return services;
    }
}
