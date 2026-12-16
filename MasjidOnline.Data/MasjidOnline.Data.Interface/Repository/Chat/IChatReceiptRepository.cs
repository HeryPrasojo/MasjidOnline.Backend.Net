using System.Threading.Tasks;
using MasjidOnline.Entity.Chat;

namespace MasjidOnline.Data.Interface.Repository.Chat;

public interface IChatReceiptRepository
{
    Task AddAsync(ChatReceipt chatReceipt);
    Task<int> GetMaxIdAsync();
}
