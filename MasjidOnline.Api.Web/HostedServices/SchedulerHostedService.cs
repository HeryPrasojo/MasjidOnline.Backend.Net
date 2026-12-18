using System;
using System.Threading;
using System.Threading.Tasks;
using MasjidOnline.Business.Interface;
using MasjidOnline.Data.Interface;
using MasjidOnline.Entity.Event;
using MasjidOnline.Library.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MasjidOnline.Api.Web.HostedServices;

public class SchedulerHostedService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IBusiness _business;

    private readonly Timer _timerHourly;
    private readonly Timer _timerDaily;

    public SchedulerHostedService(IServiceProvider serviceProvider, IBusiness business)
    {
        _serviceProvider = serviceProvider;
        _business = business;


        var utcNow = DateTime.UtcNow;

        var nextHour = utcNow.AddHours(1);
        nextHour = new DateTime(nextHour.Year, nextHour.Month, nextHour.Day, nextHour.Hour, 0, 0);

        _timerHourly = new(TimerCallbackHourly, default, nextHour - utcNow, new TimeSpan(1, 0, 0));


        var nextDay = utcNow.AddDays(1);
        nextDay = new DateTime(nextDay.Year, nextDay.Month, nextDay.Day, 0, 0, 0);
        _timerDaily = new(TimerCallbackDaily, default, nextDay - utcNow, new TimeSpan(1, 0, 0, 0));
    }


    public Task StartAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await _timerHourly.DisposeAsync();
        await _timerDaily.DisposeAsync();
    }


    void TimerCallbackHourly(object? state)
    {
        try
        {
            using var serviceScope = _serviceProvider.CreateScope();

            var _data = serviceScope.ServiceProvider.GetServiceOrThrow<IData>();

            try
            {
                var scheduler = new Scheduler
                {
                    DateTime = DateTime.UtcNow,
                    Id = _data.IdGenerator.Event.SchedulerId,
                    Type = SchedulerType.Hourly,
                };

                _data.Event.Scheduler.AddAndSaveAsync(scheduler)
                    .Wait();



                _data.Event.Scheduler.SetFinishDateTimeAndSaveAsync(scheduler.Id, DateTime.UtcNow)
                    .Wait();
            }
            catch (System.Exception exception)
            {
                _business.Event.Exception.LogAsync(_data, exception)
                    .Wait();
            }
        }
        catch (System.Exception exception)
        {
            Console.WriteLine(exception);
        }
    }

    void TimerCallbackDaily(object? state)
    {
        try
        {
            using var serviceScope = _serviceProvider.CreateScope();

            var _data = serviceScope.ServiceProvider.GetServiceOrThrow<IData>();

            try
            {
                var scheduler = new Scheduler
                {
                    DateTime = DateTime.UtcNow,
                    Id = _data.IdGenerator.Event.SchedulerId,
                    Type = SchedulerType.Daily,
                };

                _data.Event.Scheduler.AddAndSaveAsync(scheduler)
                    .Wait();


                try
                {
                    _business.Session.Expire.ExpireAsync(_data)
                        .Wait();
                }
                catch (System.Exception exception)
                {
                    _business.Event.Exception.LogAsync(_data, exception)
                        .Wait();
                }


                _data.Event.Scheduler.SetFinishDateTimeAndSaveAsync(scheduler.Id, DateTime.UtcNow)
                    .Wait();
            }
            catch (System.Exception exception)
            {
                _business.Event.Exception.LogAsync(_data, exception)
                    .Wait();
            }
        }
        catch (System.Exception exception)
        {
            Console.WriteLine(exception);
        }
    }
}
