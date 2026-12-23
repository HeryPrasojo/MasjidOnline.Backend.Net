using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Crypt;
using MasjidOnline.Entity.Crypt;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Crypt;

public class CryptSettingRepository(DbContext _dbContext) : ICryptSettingRepository
{
    private readonly DbSet<CryptSetting> _dbSet = _dbContext.Set<CryptSetting>();

    public async Task AddAndSaveAsync(CryptSetting cryptSetting)
    {
        await _dbSet.AddAsync(cryptSetting);
        await _dbContext.SaveChangesAsync();
    }
}
