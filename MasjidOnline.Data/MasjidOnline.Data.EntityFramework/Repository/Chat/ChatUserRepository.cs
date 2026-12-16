using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Chat;
using MasjidOnline.Entity.Chat;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Chat;

public class ChatUserRepository(DbContext _dbContext) : IChatUserRepository
{
    private readonly DbSet<ChatUser> _dbSet = _dbContext.Set<ChatUser>();

    public async Task AddAsync(ChatUser chatUser)
    {
        await _dbSet.AddAsync(chatUser);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}
