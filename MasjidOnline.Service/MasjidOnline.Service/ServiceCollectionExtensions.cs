using MasjidOnline.Service.Captcha.Interface;
using MasjidOnline.Service.Captcha.ReCaptcha;
using MasjidOnline.Service.Cryptography.Interface.Model;
using MasjidOnline.Service.Interface;
using MasjidOnline.Service.Mail.Interface.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MasjidOnline.Service;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddService(this IServiceCollection services, IConfiguration configuration)
    {
        var serviceSection = configuration.GetSection("Service");

        services.Configure<CryptographyOptions>(serviceSection.GetSection("Cryptography"));
        services.Configure<MailOptions>(serviceSection.GetSection("Mail"));
        services.Configure<GoogleOptions>(serviceSection.GetSection("Google"));

        services.AddHttpClient(Constant.HttpClientName);

        services.AddSingleton<IService, Service>();

        return services;
    }
}
