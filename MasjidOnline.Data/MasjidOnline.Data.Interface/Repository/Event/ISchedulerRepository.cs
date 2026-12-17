using System;
using System.Threading.Tasks;
using MasjidOnline.Entity.Event;

namespace MasjidOnline.Data.Interface.Repository.Event;

public interface ISchedulerRepository
{
    Task AddAndSaveAsync(Scheduler scheduler);
    Task<int> GetMaxIdAsync();
    Task SetFinishDateTimeAndSaveAsync(int id, DateTime finishDateTime);
}
