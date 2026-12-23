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
        await data.Crypt.E2EIdentityKey.UpsertAsync(new E2EIdentityKey
        {
            UserId = session.UserId,
            X25519PublicKey = request.X25519PublicKey,
            Ed25519PublicKey = request.Ed25519PublicKey,
        });

        await data.Crypt.E2ESignedPreKey.UpsertAsync(new E2ESignedPreKey
        {
            Id = request.SignedPreKey.Id,
            UserId = session.UserId,
            PublicKey = request.SignedPreKey.PublicKey,
            Signature = request.SignedPreKey.Signature,
        });

        var preKeys = new List<E2EOneTimePreKey>();
        foreach (var preKey in request.OneTimePreKeys)
        {
            preKeys.Add(new E2EOneTimePreKey
            {
                Id = preKey.Id,
                UserId = session.UserId,
                KeyId = preKey.KeyId,
                PublicKey = preKey.PublicKey,
            });
        }

        if (preKeys.Count > 0)
            await data.Crypt.E2EOneTimePreKey.AddAsync(preKeys);

        return new Response { ResultCode = ResponseResultCode.Success };
    }

}
