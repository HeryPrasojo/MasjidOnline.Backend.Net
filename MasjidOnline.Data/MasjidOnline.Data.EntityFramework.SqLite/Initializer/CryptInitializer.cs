using System;
using System.Threading.Tasks;
using MasjidOnline.Data.EntityFramework.DataContext;
using MasjidOnline.Data.Interface.Definition;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.SqLite.Initializer;

public class CryptInitializer(
    CryptDataContext _cryptDataContext,
    ICryptDefinition _cryptDefinition) : MasjidOnline.Data.Initializer.CryptInitializer(_cryptDefinition)
{
    protected override async Task CreateTableCryptSettingAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE CryptSetting
            (
                Id INTEGER PRIMARY KEY,
                Description TEXT NOT NULL,
                Value TEXT NOT NULL
            )";

        await _cryptDataContext.Database.ExecuteSqlAsync(sql);
    }

    protected override async Task CreateTableIdentityKeyAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE IdentityKey
            (
                UserId INTEGER PRIMARY KEY,
                X25519PublicKey TEXT NOT NULL,
                Ed25519PublicKey TEXT NOT NULL
            )";

        await _cryptDataContext.Database.ExecuteSqlAsync(sql);
    }

    protected override async Task CreateTableOneTimePreKeyAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE OneTimePreKey
            (
                Id INTEGER PRIMARY KEY,
                UserId INTEGER NOT NULL,
                KeyId TEXT NOT NULL,
                PublicKey TEXT NOT NULL
            )";

        await _cryptDataContext.Database.ExecuteSqlAsync(sql);
    }

    protected override async Task CreateTableSignedPreKeyAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE SignedPreKey
            (
                Id INTEGER PRIMARY KEY,
                UserId INTEGER NOT NULL,
                PublicKey TEXT NOT NULL,
                Signature TEXT NOT NULL
            )";

        await _cryptDataContext.Database.ExecuteSqlAsync(sql);
    }
}
