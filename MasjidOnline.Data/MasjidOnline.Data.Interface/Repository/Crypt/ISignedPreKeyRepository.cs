using System.Threading.Tasks;
using MasjidOnline.Entity.Crypt;

namespace MasjidOnline.Data.Interface.Repository.Crypt;

public interface ISignedPreKeyRepository
{
    Task<SignedPreKey?> GetLatestAsync(int userId);
    Task UpsertAsync(SignedPreKey signedPreKey);
}
