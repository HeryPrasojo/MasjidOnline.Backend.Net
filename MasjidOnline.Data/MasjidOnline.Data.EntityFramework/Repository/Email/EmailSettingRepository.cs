using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Email;
using MasjidOnline.Entity.Email;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Email;

public class EmailSettingRepository(DbContext _dbContext) : IEmailSettingRepository
{
    private readonly DbSet<EmailSetting> _dbSet = _dbContext.Set<EmailSetting>();

    public async Task AddAndSaveAsync(EmailSetting emailSetting)
    {
        await _dbSet.AddAsync(emailSetting);
        await _dbContext.SaveChangesAsync();
    }
}
