using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Chat;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Chat;

public class ChatRepository(DbContext _dbContext) : IChatRepository
{
    private readonly DbSet<Entity.Chat.Chat> _dbSet = _dbContext.Set<Entity.Chat.Chat>();

    public async Task AddAsync(Entity.Chat.Chat chat)
    {
        await _dbSet.AddAsync(chat);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}
