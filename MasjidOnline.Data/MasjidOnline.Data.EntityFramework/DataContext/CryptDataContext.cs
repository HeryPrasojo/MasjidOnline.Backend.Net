using MasjidOnline.Entity.Crypt;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.DataContext;

public class CryptDataContext(DbContextOptions _dbContextOptions) : DbContext(_dbContextOptions)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<CryptSetting>();
        modelBuilder.Entity<IdentityKey>();
        modelBuilder.Entity<SignedPreKey>();
        modelBuilder.Entity<OneTimePreKey>();
    }
}
