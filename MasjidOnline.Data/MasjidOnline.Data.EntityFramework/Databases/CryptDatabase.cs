using MasjidOnline.Data.EntityFramework.Repository.Crypt;
using MasjidOnline.Data.Interface.Databases;
using MasjidOnline.Data.Interface.Repository.Crypt;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Databases;

public class CryptDatabase(DbContext _dbContext) : Database(_dbContext), ICryptDatabase
{
    private IE2EIdentityKeyRepository? _e2eIdentityKeyRepository;
    private IE2ESignedPreKeyRepository? _e2eSignedPreKeyRepository;
    private IE2EOneTimePreKeyRepository? _e2eOneTimePreKeyRepository;
    private ICryptSettingRepository? _cryptSettingRepository;

    public ICryptSettingRepository CryptSetting => _cryptSettingRepository ??= new CryptSettingRepository(_dbContext);
    public IE2EIdentityKeyRepository E2EIdentityKey => _e2eIdentityKeyRepository ??= new E2EIdentityKeyRepository(_dbContext);
    public IE2ESignedPreKeyRepository E2ESignedPreKey => _e2eSignedPreKeyRepository ??= new E2ESignedPreKeyRepository(_dbContext);
    public IE2EOneTimePreKeyRepository E2EOneTimePreKey => _e2eOneTimePreKeyRepository ??= new E2EOneTimePreKeyRepository(_dbContext);
}
