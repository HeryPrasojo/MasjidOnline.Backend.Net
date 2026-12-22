using MasjidOnline.Entity.Chat;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.DataContext;

public class ChatDataContext(DbContextOptions _dbContextOptions) : DbContext(_dbContextOptions)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ChatSetting>();
        modelBuilder.Entity<Chat>();
        modelBuilder.Entity<ChatMessage>();
        modelBuilder.Entity<ChatReceipt>();
        modelBuilder.Entity<ChatUser>();
        modelBuilder.Entity<E2EIdentityKey>().HasKey(e => e.UserId);
        modelBuilder.Entity<E2ESignedPreKey>().HasKey(e => new { e.UserId, e.Id });
        modelBuilder.Entity<E2EOneTimePreKey>().HasKey(e => new { e.UserId, e.Id });
    }
}
