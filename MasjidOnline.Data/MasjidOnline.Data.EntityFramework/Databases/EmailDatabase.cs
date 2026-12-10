using MasjidOnline.Data.EntityFramework.Repository.Email;
using MasjidOnline.Data.Interface.Databases;
using MasjidOnline.Data.Interface.Repository.Email;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Databases;

public class EmailDatabase(DbContext _dbContext) : Database(_dbContext), IEmailDatabase
{
    private IEmailRepository? _emailRepository;
    private IEmailSettingRepository? _emailSettingRepository;

    public IEmailRepository Email => _emailRepository ??= new EmailRepository(_dbContext);
    public IEmailSettingRepository EmailSetting => _emailSettingRepository ??= new EmailSettingRepository(_dbContext);
}
