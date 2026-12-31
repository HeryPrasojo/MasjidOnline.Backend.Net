using System;
using System.Threading.Tasks;
using MasjidOnline.Business.Model;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Business.User.Interface.User;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.User.User;

public sealed class LogoutBusiness : ILogoutBusiness
{
    public async Task<Response> LogoutAsync(Model.Session.Session session, IData _data)
    {
        session.UserId = Constant.UserId.Anonymous;

        var oneTimePreKeyIds = await _data.Session.OneTimePreKey.GetIdsAsync(session.Id);

        var signedPreKeyIds = await _data.Session.SignedPreKey.GetIdsAsync(session.Id);


        await _data.Session.BeginTransactionAsync();

        _data.Session.OneTimePreKey.Remove(oneTimePreKeyIds);

        _data.Session.SignedPreKey.Remove(signedPreKeyIds);

        await _data.Session.Session.SetForLogoutAsync(session.Id, session.UserId, DateTime.UtcNow);

        await _data.Session.CommitTransactionAsync();

        return new Response
        {
            ResultCode = ResponseResultCode.Success,
        };
    }
}
