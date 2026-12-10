using System;
using System.Threading.Tasks;
using MasjidOnline.Data.EntityFramework.DataContext;
using MasjidOnline.Data.Interface.Definition;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.SqLite.Initializer;

public class EmailInitializer(
    EmailDataContext _emailDataContext,
    IEmailDefinition _emailDefinition) : MasjidOnline.Data.Initializer.EmailInitializer(_emailDefinition)
{
    protected override async Task CreateTableEmailSettingAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE EmailSetting
            (
                Id INTEGER PRIMARY KEY,
                Description TEXT NOT NULL COLLATE NOCASE,
                Value TEXT NOT NULL COLLATE NOCASE
            )";

        await _emailDataContext.Database.ExecuteSqlAsync(sql);
    }

    protected override async Task CreateTableEmailAsync()
    {
        FormattableString sql = @$"
            CREATE TABLE Email
            (
                Id INTEGER PRIMARY KEY,
                Address TEXT NOT NULL COLLATE NOCASE,
                Verified INTEGER NOT NULL
            )";

        await _emailDataContext.Database.ExecuteSqlAsync(sql);

        sql = $@"CREATE UNIQUE INDEX Address ON Email (Address)";

        await _emailDataContext.Database.ExecuteSqlAsync(sql);
    }
}
