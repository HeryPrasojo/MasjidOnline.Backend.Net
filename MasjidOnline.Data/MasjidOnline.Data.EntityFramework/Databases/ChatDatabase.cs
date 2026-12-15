using MasjidOnline.Data.EntityFramework.Repository.Chat;
using MasjidOnline.Data.Interface.Databases;
using MasjidOnline.Data.Interface.Repository.Chat;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Databases;

public class ChatDatabase(DbContext _dbContext) : Database(_dbContext), IChatDatabase
{
    private IChatSettingRepository? _chatSettingRepository;

    public IChatSettingRepository ChatSetting => _chatSettingRepository ??= new ChatSettingRepository(_dbContext);
}
