namespace MasjidOnline.Business.Model.Crypt.EndToEnd;

public class GetBundleResponse
{
    public required string IdentityX25519PublicKey { get; set; }
    public required string IdentityEd25519PublicKey { get; set; }
    public required int SignedPreKeyId { get; set; }
    public required string SignedPreKeyPublicKey { get; set; }
    public required string SignedPreKeySignature { get; set; }
    public required GetBundleResponseOneTimePreKey OneTimePreKey { get; set; }
}

public class GetBundleResponseOneTimePreKey
{
    public required int Id { get; set; }
    public required string KeyId { get; set; }
    public required string PublicKey { get; set; }
}
