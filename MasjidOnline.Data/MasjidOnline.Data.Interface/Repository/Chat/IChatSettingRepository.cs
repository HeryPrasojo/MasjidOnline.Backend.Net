using System.Threading.Tasks;
using MasjidOnline.Entity.Chat;

namespace MasjidOnline.Data.Interface.Repository.Chat;

public interface IChatSettingRepository
{
    Task AddAndSaveAsync(ChatSetting chatSetting);
}
