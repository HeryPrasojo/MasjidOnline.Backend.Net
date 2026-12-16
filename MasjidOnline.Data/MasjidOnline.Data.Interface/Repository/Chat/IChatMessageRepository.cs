using System.Threading.Tasks;
using MasjidOnline.Entity.Chat;

namespace MasjidOnline.Data.Interface.Repository.Chat;

public interface IChatMessageRepository
{
    Task AddAsync(ChatMessage chatMessage);
    Task<int> GetMaxIdAsync();
}
