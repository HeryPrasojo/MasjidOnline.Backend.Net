using System;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Event;
using MasjidOnline.Entity.Event;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Event;

public class SchedulerRepository(DbContext _dbContext) : ISchedulerRepository
{
    private readonly DbSet<Scheduler> _dbSet = _dbContext.Set<Scheduler>();

    public async Task AddAndSaveAsync(Scheduler scheduler)
    {
        await _dbSet.AddAsync(scheduler);

        await _dbContext.SaveChangesAsync();

        // todo clear change tracker after save changes
        _dbContext.ChangeTracker.Clear();
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }

    public async Task SetFinishDateTimeAndSaveAsync(int id, DateTime finishDateTime)
    {
        var scheduler = new Scheduler
        {
            Id = id,
            FinishDateTime = finishDateTime,
        };

        _dbSet.Attach(scheduler)
            .Property(e => e.FinishDateTime).IsModified = true;


        await _dbContext.SaveChangesAsync();
    }
}
