using MasjidOnline.Business.Interface;
using MasjidOnline.Business.Model.Payment;
using MasjidOnline.Business.Session;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MasjidOnline.Business;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PaymentOptions>(configuration.GetSection("Business").GetSection("Payment"));

        services.AddSingleton<IBusiness, Business>();

        services.AddSessionBusiness();

        return services;
    }
}
