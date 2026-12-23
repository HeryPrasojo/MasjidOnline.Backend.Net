using MasjidOnline.Data.Interface.Repository.Crypt;

namespace MasjidOnline.Data.Interface.Databases;

public interface ICryptDatabase : IDatabase
{
    ICryptSettingRepository CryptSetting { get; }
    IE2EIdentityKeyRepository E2EIdentityKey { get; }
    IE2ESignedPreKeyRepository E2ESignedPreKey { get; }
    IE2EOneTimePreKeyRepository E2EOneTimePreKey { get; }
}
