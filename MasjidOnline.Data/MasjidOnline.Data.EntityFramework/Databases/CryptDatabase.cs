using MasjidOnline.Data.EntityFramework.Repository.Crypt;
using MasjidOnline.Data.Interface.Databases;
using MasjidOnline.Data.Interface.Repository.Crypt;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Databases;

public class CryptDatabase(DbContext _dbContext) : Database(_dbContext), ICryptDatabase
{
    private IIdentityKeyRepository? _eidentityKeyRepository;
    private ISignedPreKeyRepository? _signedPreKeyRepository;
    private IOneTimePreKeyRepository? _oneTimePreKeyRepository;
    private ICryptSettingRepository? _cryptSettingRepository;

    public ICryptSettingRepository CryptSetting => _cryptSettingRepository ??= new CryptSettingRepository(_dbContext);
    public IIdentityKeyRepository IdentityKey => _eidentityKeyRepository ??= new IdentityKeyRepository(_dbContext);
    public ISignedPreKeyRepository SignedPreKey => _signedPreKeyRepository ??= new SignedPreKeyRepository(_dbContext);
    public IOneTimePreKeyRepository OneTimePreKey => _oneTimePreKeyRepository ??= new OneTimePreKeyRepository(_dbContext);
}
