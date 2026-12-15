using System;
using System.Threading.Tasks;
using MasjidOnline.Data.EntityFramework.DataContext;
using MasjidOnline.Data.Interface.Definition;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.SqLite.Initializer;

public class ChatInitializer(
    ChatDataContext _chatDataContext,
    IChatDefinition _chatDefinition) : MasjidOnline.Data.Initializer.ChatInitializer(_chatDefinition)
{
    protected override async Task CreateTableChatSettingAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE ChatSetting
            (
                Id INTEGER PRIMARY KEY,
                Description TEXT NOT NULL COLLATE NOCASE,
                Value TEXT NOT NULL COLLATE NOCASE
            )";

        await _chatDataContext.Database.ExecuteSqlAsync(sql);
    }
}
