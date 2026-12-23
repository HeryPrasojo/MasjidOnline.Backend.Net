using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Business.Model.Session;
using MasjidOnline.Data.Interface;
using MasjidOnline.Entity.Crypt;
using Microsoft.AspNetCore.Mvc;

namespace MasjidOnline.Api.Web.WebApplicationExtension.Endpoint;

internal static class E2EEndpoint
{
    internal static async Task<Response> UploadAsync(
        IData data,
        Session session,
        [FromBody] UploadRequest request)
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

    internal static async Task<Response<BundleResponse?>> FetchAsync(
        IData data,
        [FromBody] FetchRequest request)
    {
        var identity = await data.Crypt.E2EIdentityKey.GetAsync(request.UserId);
        var signedPreKey = await data.Crypt.E2ESignedPreKey.GetLatestAsync(request.UserId);

        if (identity == null || signedPreKey == null)
        {
            return new Response<BundleResponse?>
            {
                ResultCode = ResponseResultCode.DataMismatch,
            };
        }

        var oneTimePreKey = await data.Crypt.E2EOneTimePreKey.TakeAsync(request.UserId);

        return new Response<BundleResponse?>
        {
            ResultCode = ResponseResultCode.Success,
            Data = new BundleResponse
            {
                IdentityX25519PublicKey = identity.X25519PublicKey,
                IdentityEd25519PublicKey = identity.Ed25519PublicKey,
                SignedPreKeyId = signedPreKey.Id,
                SignedPreKeyPublicKey = signedPreKey.PublicKey,
                SignedPreKeySignature = signedPreKey.Signature,
                OneTimePreKey = oneTimePreKey == null ? null : new OneTimePreKeyResponse
                {
                    Id = oneTimePreKey.Id,
                    KeyId = oneTimePreKey.KeyId,
                    PublicKey = oneTimePreKey.PublicKey,
                },
            },
        };
    }

    public class UploadRequest
    {
        public required string X25519PublicKey { get; set; }
        public required string Ed25519PublicKey { get; set; }
        public required SignedPreKeyRequest SignedPreKey { get; set; }
        public required List<OneTimePreKeyRequest> OneTimePreKeys { get; set; }
    }

    public class SignedPreKeyRequest
    {
        public required int Id { get; set; }
        public required string PublicKey { get; set; }
        public required string Signature { get; set; }
    }

    public class OneTimePreKeyRequest
    {
        public required int Id { get; set; }
        public required string KeyId { get; set; }
        public required string PublicKey { get; set; }
    }

    public class FetchRequest
    {
        public required int UserId { get; set; }
    }

    public class BundleResponse
    {
        public required string IdentityX25519PublicKey { get; set; }
        public required string IdentityEd25519PublicKey { get; set; }
        public required int SignedPreKeyId { get; set; }
        public required string SignedPreKeyPublicKey { get; set; }
        public required string SignedPreKeySignature { get; set; }
        public OneTimePreKeyResponse? OneTimePreKey { get; set; }
    }

    public class OneTimePreKeyResponse
    {
        public required int Id { get; set; }
        public required string KeyId { get; set; }
        public required string PublicKey { get; set; }
    }
}
