using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Chat;
using ChatEntity = MasjidOnline.Entity.Chat.Chat;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Chat;

public class ChatRepository(DbContext _dbContext) : IChatRepository
{
    private readonly DbSet<ChatEntity> _dbSet = _dbContext.Set<ChatEntity>();

    public async Task AddAsync(ChatEntity chat)
    {
        await _dbSet.AddAsync(chat);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}
