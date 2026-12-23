using System.Threading.Tasks;
using MasjidOnline.Business.Crypt.Interface.EndToEnd;
using MasjidOnline.Business.Model.Crypt.EndToEnd;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.Crypt.EndToEnd;

public sealed class GetBundleBusiness : IGetBundleBusiness
{
    public async Task<Response<GetBundleResponse?>> GetAsync(IData data, GetBundleRequest request)
    {
        var identity = await data.Crypt.E2EIdentityKey.GetAsync(request.UserId);
        var signedPreKey = await data.Crypt.E2ESignedPreKey.GetLatestAsync(request.UserId);

        if (identity == null || signedPreKey == null)
            return new Response<GetBundleResponse?> { ResultCode = ResponseResultCode.DataMismatch };

        var oneTimePreKey = await data.Crypt.E2EOneTimePreKey.TakeAsync(request.UserId);

        return new Response<GetBundleResponse?>
        {
            ResultCode = ResponseResultCode.Success,
            Data = new GetBundleResponse
            {
                IdentityX25519PublicKey = identity.X25519PublicKey,
                IdentityEd25519PublicKey = identity.Ed25519PublicKey,
                SignedPreKeyId = signedPreKey.Id,
                SignedPreKeyPublicKey = signedPreKey.PublicKey,
                SignedPreKeySignature = signedPreKey.Signature,
                OneTimePreKey = new GetBundleResponseOneTimePreKey
                {
                    Id = oneTimePreKey.Id,
                    KeyId = oneTimePreKey.KeyId,
                    PublicKey = oneTimePreKey.PublicKey,
                },
            },
        };
    }
}
