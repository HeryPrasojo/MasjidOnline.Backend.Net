using System;
using System.Threading.Tasks;
using MasjidOnline.Business.Session.Interface;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.Session;

public sealed class SessionExtendExpireBusiness : ISessionExtendExpireBusiness
{
    public async Task ExtendAsync(IData _data, Model.Session.Session session)
    {
        await _data.Session.Session.SetDateTimeAsync(session.Id, DateTime.UtcNow);
    }
}
