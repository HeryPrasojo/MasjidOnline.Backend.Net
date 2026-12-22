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

    protected override async Task CreateTableChatAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE Chat
            (
                Id INTEGER PRIMARY KEY,
                Type INTEGER NOT NULL
            )";

        await _chatDataContext.Database.ExecuteSqlAsync(sql);
    }

    protected override async Task CreateTableChatMessageAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE ChatMessage
            (
                Id INTEGER PRIMARY KEY,
                ChatId INTEGER NOT NULL,
                DateTime TEXT NOT NULL,
                UserId INTEGER NOT NULL,
                Text TEXT
            )";

        await _chatDataContext.Database.ExecuteSqlAsync(sql);
    }

    protected override async Task CreateTableChatReceiptAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE ChatReceipt
            (
                Id INTEGER PRIMARY KEY,
                ChatMessageId INTEGER NOT NULL,
                UserId INTEGER NOT NULL,
                ReceiveDateTime TEXT NOT NULL,
                ReadDateTime TEXT
            )";

        await _chatDataContext.Database.ExecuteSqlAsync(sql);
    }

    protected override async Task CreateTableChatUserAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE ChatUser
            (
                Id INTEGER PRIMARY KEY,
                ChatId INTEGER NOT NULL,
                UserId INTEGER NOT NULL
            )";

        await _chatDataContext.Database.ExecuteSqlAsync(sql);
    }

    protected override async Task CreateTableE2EIdentityKeyAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE E2EIdentityKey
            (
                UserId INTEGER PRIMARY KEY,
                X25519PublicKey TEXT NOT NULL,
                Ed25519PublicKey TEXT NOT NULL
            )";

        await _chatDataContext.Database.ExecuteSqlAsync(sql);
    }

    protected override async Task CreateTableE2ESignedPreKeyAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE E2ESignedPreKey
            (
                UserId INTEGER NOT NULL,
                Id INTEGER NOT NULL,
                PublicKey TEXT NOT NULL,
                Signature TEXT NOT NULL,
                PRIMARY KEY (UserId, Id)
            )";

        await _chatDataContext.Database.ExecuteSqlAsync(sql);
    }

    protected override async Task CreateTableE2EOneTimePreKeyAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE E2EOneTimePreKey
            (
                UserId INTEGER NOT NULL,
                Id INTEGER NOT NULL,
                KeyId TEXT NOT NULL,
                PublicKey TEXT NOT NULL,
                PRIMARY KEY (UserId, Id)
            )";

        await _chatDataContext.Database.ExecuteSqlAsync(sql);
    }
}
