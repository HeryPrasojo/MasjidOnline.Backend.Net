using MasjidOnline.Data.Interface.Repository.Chat;

namespace MasjidOnline.Data.Interface.Databases;

public interface IChatDatabase : IDatabase
{
    IChatRepository Chat { get; }
    IChatMessageRepository ChatMessage { get; }
    IChatReceiptRepository ChatReceipt { get; }
    IChatSettingRepository ChatSetting { get; }
    IChatUserRepository ChatUser { get; }
    IE2EIdentityKeyRepository E2EIdentityKey { get; }
    IE2ESignedPreKeyRepository E2ESignedPreKey { get; }
    IE2EOneTimePreKeyRepository E2EOneTimePreKey { get; }
}
