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
    }
}
