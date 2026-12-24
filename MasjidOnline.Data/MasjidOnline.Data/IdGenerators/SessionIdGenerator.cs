using System.Threading;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.IdGenerator;

namespace MasjidOnline.Data.IdGenerators;

public class SessionIdGenerator() : ISessionIdGenerator
{
    private int _oneTimePreKeyId;
    private int _sessionId;
    private int _signedPreKeyId;

    public async Task InitializeAsync(IData _data)
    {
        _oneTimePreKeyId = await _data.Session.OneTimePreKey.GetMaxIdAsync();
        _sessionId = await _data.Session.Session.GetMaxIdAsync();
        _signedPreKeyId = await _data.Session.SignedPreKey.GetMaxIdAsync();
    }


    public int OneTimePreKeyId => Interlocked.Increment(ref _oneTimePreKeyId);

    public int SessionId => Interlocked.Increment(ref _sessionId);

    public int SignedPreKeyId => Interlocked.Increment(ref _signedPreKeyId);
}
