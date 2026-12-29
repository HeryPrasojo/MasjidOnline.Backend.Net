using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using MasjidOnline.Business.Session.Interface;
using MasjidOnline.Data.Interface;
using MasjidOnline.Library.Exceptions;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.Session;

public sealed class SessionAuthenticationBusiness(IService _service) : ISessionAuthenticationBusiness
{
    public async Task AuthenticateAsync(
        Model.Session.Session session,
        IData _data,
        string? codeBase64,
        [CallerArgumentExpression(nameof(codeBase64))] string? codeBase64Expression = default)
    {
        if (codeBase64 == default) return;


        byte[] requestSessionIdBytes;
        try
        {
            requestSessionIdBytes = _service.FieldValidator.ValidateRequiredBase64(codeBase64, 128, codeBase64Expression);
        }
        catch (Exception)
        {
            return;
        }


        var decryptedRquestSessionIdBytes = _service.Encryption256kService.Decrypt(requestSessionIdBytes);

        if (decryptedRquestSessionIdBytes == default) return;


        var sessionEntity = await _data.Session.Session.GetForAuthenticateAsync(decryptedRquestSessionIdBytes);

        if (sessionEntity == default) throw new SessionExpireException();


        session.Id = sessionEntity.Id;
        session.UserId = sessionEntity.UserId;
        session.CultureInfo = Mapper.Mapper.Session.UserPreferenceApplicationCulture[sessionEntity.ApplicationCulture];

        await _data.Session.Session.SetForAuthenticateAsync(session.Id, DateTime.UtcNow);
    }
}