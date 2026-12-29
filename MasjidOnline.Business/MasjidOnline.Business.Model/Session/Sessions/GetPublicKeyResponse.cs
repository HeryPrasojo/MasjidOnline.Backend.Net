namespace MasjidOnline.Business.Model.Session.Sessions;

public class GetPublicKeyResponse
{
    public required int SessionId { get; set; }

    public required byte[]? IdentityPublicKey { get; set; }
    public required byte[]? SigningPublicKey { get; set; }

    public required int? SignedPreKeyId { get; set; }
    public required byte[]? SignedPreKeyPublicKey { get; set; }
    public required byte[]? SignedPreKeySignature { get; set; }

    public required int? OneTimePreKeyId { get; set; }
    public required byte[]? OneTimePreKeyPublicKey { get; set; }
}
