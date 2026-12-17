using System.Threading;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.IdGenerator;

namespace MasjidOnline.Data.IdGenerators;

public class EventIdGenerator : IEventIdGenerator
{
    private int _exceptionId;
    private int _schedulerId;
    private int _userLoginId;

    public async Task InitializeAsync(IData data)
    {
        _exceptionId = await data.Event.Exception.GetMaxIdAsync();
        _schedulerId = await data.Event.Scheduler.GetMaxIdAsync();
        _userLoginId = await data.Event.UserLogin.GetMaxIdAsync();
    }

    public int ExceptionId => Interlocked.Increment(ref _exceptionId);

    public int SchedulerId => Interlocked.Increment(ref _schedulerId);

    public int UserLoginId => Interlocked.Increment(ref _userLoginId);
}
