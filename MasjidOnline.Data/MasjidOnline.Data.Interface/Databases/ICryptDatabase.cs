using MasjidOnline.Data.Interface.Repository.Crypt;

namespace MasjidOnline.Data.Interface.Databases;

public interface ICryptDatabase : IDatabase
{
    ICryptSettingRepository CryptSetting { get; }
    IIdentityKeyRepository IdentityKey { get; }
    ISignedPreKeyRepository SignedPreKey { get; }
    IOneTimePreKeyRepository OneTimePreKey { get; }
}
