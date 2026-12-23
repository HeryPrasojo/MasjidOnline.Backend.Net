using System.Collections.Generic;

namespace MasjidOnline.Business.Model.Crypt.EndToEnd;

public class UploadBundleRequest
{
    public required string X25519PublicKey { get; set; }
    public required string Ed25519PublicKey { get; set; }
    public required UploadBundleRequestSignedPreKey SignedPreKey { get; set; }
    public required IEnumerable<UploadBundleRequestOneTimePreKey> OneTimePreKeys { get; set; }
}

public class UploadBundleRequestSignedPreKey
{
    public required int Id { get; set; }
    public required string PublicKey { get; set; }
    public required string Signature { get; set; }
}

public class UploadBundleRequestOneTimePreKey
{
    public required int Id { get; set; }
    public required string KeyId { get; set; }
    public required string PublicKey { get; set; }
}
