using MasjidOnline.Data.Interface.Repository.Chat;

namespace MasjidOnline.Data.Interface.Databases;

public interface IChatDatabase : IDatabase
{
    IChatRepository Chat { get; }
    IChatMessageRepository ChatMessage { get; }
    IChatReceiptRepository ChatReceipt { get; }
    IChatSettingRepository ChatSetting { get; }
    IChatUserRepository ChatUser { get; }
}
