using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Chat;
using MasjidOnline.Entity.Chat;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Chat;

public class ChatMessageRepository(DbContext _dbContext) : IChatMessageRepository
{
    private readonly DbSet<ChatMessage> _dbSet = _dbContext.Set<ChatMessage>();

    public async Task AddAsync(ChatMessage chatMessage)
    {
        await _dbSet.AddAsync(chatMessage);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}
