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
    }

    protected abstract Task CreateTableChatSettingAsync();
    protected abstract Task CreateTableChatAsync();
    protected abstract Task CreateTableChatMessageAsync();
    protected abstract Task CreateTableChatReceiptAsync();
    protected abstract Task CreateTableChatUserAsync();
}
