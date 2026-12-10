using System.Threading.Tasks;
using MasjidOnline.Entity.Email;

namespace MasjidOnline.Data.Interface.Repository.Email;

public interface IEmailSettingRepository
{
    Task AddAndSaveAsync(EmailSetting emailSetting);
}
