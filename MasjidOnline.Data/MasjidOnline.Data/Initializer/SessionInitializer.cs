using System.Threading.Tasks;
using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.Definition;
using MasjidOnline.Entity.Session;

namespace MasjidOnline.Data.Initializer;

public abstract class SessionInitializer(ISessionsDefinition _sessionDefinition)
{
    public async Task InitializeDatabaseAsync(IData data)
    {
        var settingTableExists = await _sessionDefinition.CheckTableExistsAsync(nameof(SessionSetting));

        if (!settingTableExists)
        {
            await CreateTableSessionSettingAsync();

            await CreateTableOneTimePreKeyAsync();
            await CreateTableSessionAsync();
            await CreateTableSignedPreKeyAsync();


            var sessionSetting = new SessionSetting
            {
                Id = SessionSettingId.DatabaseVersion,
                Description = nameof(SessionSettingId.DatabaseVersion),
                Value = "1",
            };

            await data.Session.SessionSetting.AddAndSaveAsync(sessionSetting);
        }
    }


    protected abstract Task CreateTableSessionSettingAsync();

    protected abstract Task CreateTableOneTimePreKeyAsync();
    protected abstract Task CreateTableSessionAsync();
    protected abstract Task CreateTableSignedPreKeyAsync();
}
