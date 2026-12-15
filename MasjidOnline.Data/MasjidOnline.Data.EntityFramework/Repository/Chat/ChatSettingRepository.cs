using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Chat;
using MasjidOnline.Entity.Chat;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Chat;

public class ChatSettingRepository(DbContext _dbContext) : IChatSettingRepository
{
    private readonly DbSet<ChatSetting> _dbSet = _dbContext.Set<ChatSetting>();

    public async Task AddAndSaveAsync(ChatSetting chatSetting)
    {
        await _dbSet.AddAsync(chatSetting);
        await _dbContext.SaveChangesAsync();
    }
}
