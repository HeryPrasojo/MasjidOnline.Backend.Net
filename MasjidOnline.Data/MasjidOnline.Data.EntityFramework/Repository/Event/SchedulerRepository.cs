using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Event;
using MasjidOnline.Entity.Event;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Event;

public class SchedulerRepository(DbContext _dbContext) : ISchedulerRepository
{
    private readonly DbSet<Scheduler> _dbSet = _dbContext.Set<Scheduler>();

    public async Task AddAsync(Scheduler scheduler)
    {
        await _dbSet.AddAsync(scheduler);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}
