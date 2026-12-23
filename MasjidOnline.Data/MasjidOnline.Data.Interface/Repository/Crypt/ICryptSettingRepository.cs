using System.Threading.Tasks;
using MasjidOnline.Entity.Crypt;

namespace MasjidOnline.Data.Interface.Repository.Crypt;

public interface ICryptSettingRepository
{
    Task AddAndSaveAsync(CryptSetting cryptSetting);
}
