using System.Threading.Tasks;
using ChatEntity = MasjidOnline.Entity.Chat.Chat;

namespace MasjidOnline.Data.Interface.Repository.Chat;

public interface IChatRepository
{
    Task AddAsync(ChatEntity chat);
    Task<int> GetMaxIdAsync();
}
