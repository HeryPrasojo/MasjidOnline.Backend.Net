using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Business.Model.Session.Sessions;
using MasjidOnline.Business.Session.Interface;
using MasjidOnline.Data.Interface;
using MasjidOnline.Service.Interface;

namespace MasjidOnline.Business.Session;

public class SessionGetPublicKeyBusiness(IService _service) : ISessionGetPublicKeyBusiness
{
    public async Task<IEnumerable<GetPublicKeyResponse>> GetAsync(IData _data, Model.Session.Session session, GetPublicKeyRequest? getPublicKeyRequest)
    {
        getPublicKeyRequest = _service.FieldValidator.ValidateRequired(getPublicKeyRequest);
        getPublicKeyRequest.SessionIds = _service.FieldValidator.ValidateRequired(getPublicKeyRequest.SessionIds);


        await _data.Transaction.BeginAsync(_data.Session);

        var sessions = await _data.Session.Session.GetForGetPublicKeyAsync(getPublicKeyRequest.SessionIds);

        var signedPreKeys = await _data.Session.SignedPreKey.GetForGetPublicKeyAsync(getPublicKeyRequest.SessionIds);

        var oneTimePreKeys = await _data.Session.OneTimePreKey.GetForGetPublicKeyAsync(getPublicKeyRequest.SessionIds);

        var getPublicKeyResponse = getPublicKeyRequest.SessionIds.Select(i =>
        {
            var session = sessions.FirstOrDefault(e => e.SessionId == i);

            var signedPreKey = signedPreKeys.FirstOrDefault(e => e.SessionId == i);

            var oneTimePreKey = oneTimePreKeys.FirstOrDefault(e => e.SessionId == i);

            return new GetPublicKeyResponse
            {
                SessionId = i,

                IdentityPublicKey = session?.IdentityPublicKey,
                SigningPublicKey = session?.SigningPublicKey,

                SignedPreKeyId = signedPreKey?.ClientKeyId,
                SignedPreKeyPublicKey = signedPreKey?.PublicKey,
                SignedPreKeySignature = signedPreKey?.Signature,

                OneTimePreKeyId = oneTimePreKey?.ClientKeyId,
                OneTimePreKeyPublicKey = oneTimePreKey?.PublicKey,
            };
        });


        var oneTimePrekeyIds = oneTimePreKeys.Select(e => e.Id);

        _data.Session.OneTimePreKey.Remove(oneTimePrekeyIds);

        await _data.Transaction.CommitAsync();

        return getPublicKeyResponse;
    }
}
