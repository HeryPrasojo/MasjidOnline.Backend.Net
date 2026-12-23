using System.Threading.Tasks;
using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.Definition;
using MasjidOnline.Entity.Crypt;

namespace MasjidOnline.Data.Initializer;

public abstract class CryptInitializer(ICryptDefinition _cryptDefinition)
{
    public async Task InitializeDatabaseAsync(IData data)
    {
        var settingTableExists = await _cryptDefinition.CheckTableExistsAsync(nameof(CryptSetting));

        if (!settingTableExists)
        {
            await CreateTableCryptSettingAsync();
            await CreateTableE2EIdentityKeyAsync();
            await CreateTableE2EOneTimePreKeyAsync();
            await CreateTableE2ESignedPreKeyAsync();

            var cryptSetting = new CryptSetting
            {
                Id = CryptSettingId.DatabaseVersion,
                Description = nameof(CryptSettingId.DatabaseVersion),
                Value = "1",
            };

            await data.Crypt.CryptSetting.AddAndSaveAsync(cryptSetting);
        }
    }

    protected abstract Task CreateTableE2EIdentityKeyAsync();
    protected abstract Task CreateTableCryptSettingAsync();
    protected abstract Task CreateTableE2EOneTimePreKeyAsync();
    protected abstract Task CreateTableE2ESignedPreKeyAsync();
}
