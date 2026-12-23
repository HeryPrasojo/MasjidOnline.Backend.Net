using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Business.Crypt.Interface.EndToEnd;
using MasjidOnline.Business.Model.Crypt.EndToEnd;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Business.Model.Session;
using MasjidOnline.Data.Interface;
using MasjidOnline.Entity.Crypt;

namespace MasjidOnline.Business.Crypt.EndToEnd;

public sealed class UploadBundleBusiness : IUploadBundleBusiness
{
    public async Task<Response> UploadAsync(IData data, Session session, UploadBundleRequest request)
    {
        await data.Crypt.IdentityKey.UpsertAsync(new IdentityKey
        {
            UserId = session.UserId,
            X25519PublicKey = request.X25519PublicKey,
            Ed25519PublicKey = request.Ed25519PublicKey,
        });

        await data.Crypt.SignedPreKey.UpsertAsync(new SignedPreKey
        {
            Id = request.SignedPreKey.Id,
            UserId = session.UserId,
            PublicKey = request.SignedPreKey.PublicKey,
            Signature = request.SignedPreKey.Signature,
        });

        var preKeys = new List<OneTimePreKey>();
        foreach (var preKey in request.OneTimePreKeys)
        {
            preKeys.Add(new OneTimePreKey
            {
                Id = preKey.Id,
                UserId = session.UserId,
                KeyId = preKey.KeyId,
                PublicKey = preKey.PublicKey,
            });
        }

        if (preKeys.Count > 0)
            await data.Crypt.OneTimePreKey.AddAsync(preKeys);

        return new Response { ResultCode = ResponseResultCode.Success };
    }

}
