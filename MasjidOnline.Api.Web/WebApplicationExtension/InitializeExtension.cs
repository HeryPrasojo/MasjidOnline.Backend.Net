using System;
using System.Threading.Tasks;
using MasjidOnline.Business.Interface;
using MasjidOnline.Business.Model.Payment;
using MasjidOnline.Data.Interface;
using MasjidOnline.Library.Extensions;
using MasjidOnline.Service.Interface;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MasjidOnline.Api.Web.WebApplicationExtension;

internal static class InitializeExtension
{
    internal static async Task<WebApplication> InitializeAsync(this WebApplication webApplication)
    {
        using var serviceScope = webApplication.Services.CreateScope();

        var data = serviceScope.ServiceProvider.GetServiceOrThrow<IData>();
        var dataInitializer = serviceScope.ServiceProvider.GetServiceOrThrow<IDataInitializer>();
        var service = serviceScope.ServiceProvider.GetServiceOrThrow<IService>();
        var business = serviceScope.ServiceProvider.GetServiceOrThrow<IBusiness>();

        var businessSection = webApplication.Configuration.GetSection("Business")
            ?? throw new ApplicationException($"Get Business section fail");

        var paymentOptions = businessSection.GetSection("Payment").Get<PaymentOptions>()
            ?? throw new ApplicationException($"Get {nameof(PaymentOptions)} fail");

        await dataInitializer.InitializeAsync(data);

        await data.IdGenerator.InitializeAsync(data);

        service.Initialize([paymentOptions.FileDirectory]);

        await business.InitializeAsync(data);

        return webApplication;
    }
}

