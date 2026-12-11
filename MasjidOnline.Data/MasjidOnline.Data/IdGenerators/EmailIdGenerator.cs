using System.Threading;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface;
using MasjidOnline.Data.Interface.IdGenerator;

namespace MasjidOnline.Data.IdGenerators;

public class EmailIdGenerator : IEmailIdGenerator
{
    private int _emailId;

    public async Task InitializeAsync(IData data)
    {
        _emailId = await data.Email.Email.GetMaxIdAsync();
    }

    public int EmailId => Interlocked.Increment(ref _emailId);
}
