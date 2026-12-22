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
    private IE2EIdentityKeyRepository? _e2eIdentityKeyRepository;
    private IE2ESignedPreKeyRepository? _e2eSignedPreKeyRepository;
    private IE2EOneTimePreKeyRepository? _e2eOneTimePreKeyRepository;

    public IChatRepository Chat => _chatRepository ??= new ChatRepository(_dbContext);
    public IChatMessageRepository ChatMessage => _chatMessageRepository ??= new ChatMessageRepository(_dbContext);
    public IChatReceiptRepository ChatReceipt => _chatReceiptRepository ??= new ChatReceiptRepository(_dbContext);
    public IChatSettingRepository ChatSetting => _chatSettingRepository ??= new ChatSettingRepository(_dbContext);
    public IChatUserRepository ChatUser => _chatUserRepository ??= new ChatUserRepository(_dbContext);
    public IE2EIdentityKeyRepository E2EIdentityKey => _e2eIdentityKeyRepository ??= new E2EIdentityKeyRepository(_dbContext);
    public IE2ESignedPreKeyRepository E2ESignedPreKey => _e2eSignedPreKeyRepository ??= new E2ESignedPreKeyRepository(_dbContext);
    public IE2EOneTimePreKeyRepository E2EOneTimePreKey => _e2eOneTimePreKeyRepository ??= new E2EOneTimePreKeyRepository(_dbContext);
}
