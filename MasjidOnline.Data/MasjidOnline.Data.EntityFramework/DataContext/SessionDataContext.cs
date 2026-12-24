using MasjidOnline.Entity.Session;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.DataContext;

public class SessionDataContext(DbContextOptions _dbContextOptions) : DbContext(_dbContextOptions)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SessionSetting>();

        modelBuilder.Entity<OneTimePreKey>();
        modelBuilder.Entity<Session>();
        modelBuilder.Entity<SignedPreKey>();

    }
}
