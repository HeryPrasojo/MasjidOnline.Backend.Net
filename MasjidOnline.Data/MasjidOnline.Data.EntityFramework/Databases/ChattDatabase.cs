using MasjidOnline.Data.EntityFramework.Repository.Chat;
using MasjidOnline.Data.Interface.Databases;
using MasjidOnline.Data.Interface.Repository.Chat;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Databases;

public class ChatDatabase(DbContext _dbContext) : Database(_dbContext), IChatDatabase
{
    private IChatRepository? _chatRepository;
    private IChatMessageRepository? _chatMessageRepository;
    private IChatReceiptRepository? _chatReceiptRepository;
    private IChatSettingRepository? _chatSettingRepository;
    private IChatUserRepository? _chatUserRepository;

    public IChatRepository Chat => _chatRepository ??= new ChatRepository(_dbContext);
    public IChatMessageRepository ChatMessage => _chatMessageRepository ??= new ChatMessageRepository(_dbContext);
    public IChatReceiptRepository ChatReceipt => _chatReceiptRepository ??= new ChatReceiptRepository(_dbContext);
    public IChatSettingRepository ChatSetting => _chatSettingRepository ??= new ChatSettingRepository(_dbContext);
    public IChatUserRepository ChatUser => _chatUserRepository ??= new ChatUserRepository(_dbContext);
}
