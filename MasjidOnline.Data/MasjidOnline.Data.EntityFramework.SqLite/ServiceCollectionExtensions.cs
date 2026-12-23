using System;
using MasjidOnline.Data.EntityFramework.DataContext;
using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.ViewModel.Option;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MasjidOnline.Data.EntityFramework.SqLite;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSqLiteEntityFrameworkData(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionStrings = configuration.GetSection("ConnectionStrings")
            .Get<ConnectionStrings>() ?? throw new ApplicationException($"Get {nameof(ConnectionStrings)} fail");

        services.AddDbContextPool<AccountancyDataContext>(
            b => b.UseSqlite(connectionStrings.Accountancy)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<EmailDataContext>(
            b => b.UseSqlite(connectionStrings.Email)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<ApprovalDataContext>(
            b => b.UseSqlite(connectionStrings.Approval)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<AuditDataContext>(
            b => b.UseSqlite(connectionStrings.Audit)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<AuthorizationDataContext>(
            b => b.UseSqlite(connectionStrings.Authorization)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<ChatDataContext>(
            b => b.UseSqlite(connectionStrings.Chat)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<CaptchaDataContext>(
            b => b.UseSqlite(connectionStrings.Captcha)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<CryptDataContext>(
            b => b.UseSqlite(connectionStrings.Crypt)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<ContactListDataContext>(
            b => b.UseSqlite(connectionStrings.ContactList)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<EventDataContext>(
            b => b.UseSqlite(connectionStrings.Event)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<DonationDataContext>(
            b => b.UseSqlite(connectionStrings.Donation)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<PaymentDataContext>(
            b => b.UseSqlite(connectionStrings.Payment)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<PersonDataContext>(
            b => b.UseSqlite(connectionStrings.Person)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<SessionDataContext>(
            b => b.UseSqlite(connectionStrings.Session)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<UserDataContext>(
            b => b.UseSqlite(connectionStrings.User)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddDbContextPool<VerificationDataContext>(
            b => b.UseSqlite(connectionStrings.Verification)
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            poolSize: 2);

        services.AddScoped<IDataInitializer, DataInitializer>();

        return services;
    }
}


