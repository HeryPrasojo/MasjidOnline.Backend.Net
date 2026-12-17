using MasjidOnline.Data.Interface.Repository.Event;

namespace MasjidOnline.Data.Interface.Databases;

public interface IEventDatabase : IDatabase
{
    IExceptionRepository Exception { get; }
    ISchedulerRepository Scheduler { get; }
    IEventSettingRepository EventSetting { get; }
    IUserLoginRepository UserLogin { get; }
}
