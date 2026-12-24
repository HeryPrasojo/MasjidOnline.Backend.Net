using MasjidOnline.Data.EntityFramework.Repository.Session;
using MasjidOnline.Data.Interface.Databases;
using MasjidOnline.Data.Interface.Repository.Session;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Databases;

public class SessionDatabase(DbContext _dbContext) : Database(_dbContext), ISessionDatabase
{
    private ISessionSettingRepository? _sessionSettingRepository;

    private IOneTimePreKeyRepository? _oneTimePreKeyRepository;

    private ISessionRepository? _sessionRepository;

    private ISignedPreKeyRepository? _signedPreKeyRepository;


    public ISessionSettingRepository SessionSetting => _sessionSettingRepository ??= new SessionSettingRepository(_dbContext);

    public IOneTimePreKeyRepository OneTimePreKey => _oneTimePreKeyRepository ??= new OneTimePreKeyRepository(_dbContext);

    public ISessionRepository Session => _sessionRepository ??= new SessionRepository(_dbContext);

    public ISignedPreKeyRepository SignedPreKey => _signedPreKeyRepository ??= new SignedPreKeyRepository(_dbContext);
}
