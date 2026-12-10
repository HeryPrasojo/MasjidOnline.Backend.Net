using System.Threading.Tasks;
using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.Definition;
using MasjidOnline.Entity.Email;

namespace MasjidOnline.Data.Initializer;

public abstract class EmailInitializer(IEmailDefinition _emailDefinition)
{
    public async Task InitializeDatabaseAsync(IData data)
    {
        var settingTableExists = await _emailDefinition.CheckTableExistsAsync(nameof(EmailSetting));

        if (!settingTableExists)
        {
            await CreateTableEmailSettingAsync();
            await CreateTableEmailAsync();

            var emailSetting = new EmailSetting
            {
                Id = EmailSettingId.DatabaseVersion,
                Description = nameof(EmailSettingId.DatabaseVersion),
                Value = "1",
            };

            await data.Email.EmailSetting.AddAndSaveAsync(emailSetting);
        }
    }

    protected abstract Task CreateTableEmailSettingAsync();
    protected abstract Task CreateTableEmailAsync();
}
