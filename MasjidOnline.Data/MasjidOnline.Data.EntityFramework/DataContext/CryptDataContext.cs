using MasjidOnline.Entity.Crypt;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.DataContext;

public class CryptDataContext(DbContextOptions _dbContextOptions) : DbContext(_dbContextOptions)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<CryptSetting>();
        modelBuilder.Entity<E2EIdentityKey>();
        modelBuilder.Entity<E2ESignedPreKey>();
        modelBuilder.Entity<E2EOneTimePreKey>();
    }
}
