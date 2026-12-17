using System.Threading.Tasks;
using MasjidOnline.Entity.Event;

namespace MasjidOnline.Data.Interface.Repository.Event;

public interface ISchedulerRepository
{
    Task AddAsync(Scheduler scheduler);
    Task<int> GetMaxIdAsync();
}
