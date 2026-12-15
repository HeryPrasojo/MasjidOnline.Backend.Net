using MasjidOnline.Data.Interface.Repository.Chat;

namespace MasjidOnline.Data.Interface.Databases;

public interface IChatDatabase : IDatabase
{
    IChatSettingRepository ChatSetting { get; }
}
