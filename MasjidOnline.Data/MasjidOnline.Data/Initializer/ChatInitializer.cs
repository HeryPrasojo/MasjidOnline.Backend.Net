using System.Threading.Tasks;
using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.Definition;
using MasjidOnline.Entity.Chat;

namespace MasjidOnline.Data.Initializer;

public abstract class ChatInitializer(IChatDefinition _chatDefinition)
{
    public async Task InitializeDatabaseAsync(IData data)
    {
        var settingTableExists = await _chatDefinition.CheckTableExistsAsync(nameof(ChatSetting));

        if (!settingTableExists)
        {
            await CreateTableChatSettingAsync();
            await CreateTableChatAsync();
            await CreateTableChatMessageAsync();
            await CreateTableChatReceiptAsync();
            await CreateTableChatUserAsync();

            var chatSetting = new ChatSetting
            {
                Id = ChatSettingId.DatabaseVersion,
                Description = nameof(ChatSettingId.DatabaseVersion),
                Value = "1",
            };

            await data.Chat.ChatSetting.AddAndSaveAsync(chatSetting);
        }

        if (!await _chatDefinition.CheckTableExistsAsync("E2EIdentityKey"))
            await CreateTableE2EIdentityKeyAsync();

        if (!await _chatDefinition.CheckTableExistsAsync("E2ESignedPreKey"))
            await CreateTableE2ESignedPreKeyAsync();

        if (!await _chatDefinition.CheckTableExistsAsync("E2EOneTimePreKey"))
            await CreateTableE2EOneTimePreKeyAsync();
    }

    protected abstract Task CreateTableChatSettingAsync();
    protected abstract Task CreateTableChatAsync();
    protected abstract Task CreateTableChatMessageAsync();
    protected abstract Task CreateTableChatReceiptAsync();
    protected abstract Task CreateTableChatUserAsync();
    protected abstract Task CreateTableE2EIdentityKeyAsync();
    protected abstract Task CreateTableE2ESignedPreKeyAsync();
    protected abstract Task CreateTableE2EOneTimePreKeyAsync();
}
