using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Chat;
using MasjidOnline.Entity.Chat;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Chat;

public class ChatReceiptRepository(DbContext _dbContext) : IChatReceiptRepository
{
    private readonly DbSet<ChatReceipt> _dbSet = _dbContext.Set<ChatReceipt>();

    public async Task AddAsync(ChatReceipt chatReceipt)
    {
        await _dbSet.AddAsync(chatReceipt);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}
