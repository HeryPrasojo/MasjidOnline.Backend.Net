using MasjidOnline.Data.Interface.Repository.Email;

namespace MasjidOnline.Data.Interface.Databases;

public interface IEmailDatabase : IDatabase
{
    IEmailRepository Email { get; }
    IEmailSettingRepository EmailSetting { get; }
}
