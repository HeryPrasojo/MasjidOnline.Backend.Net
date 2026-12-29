namespace MasjidOnline.Data.Interface.ViewModel.Session.SignedPreKey;

public class ForGetPublicKey
{
    public required int SessionId { get; set; }
    public required int ClientKeyId { get; set; }
    public required byte[] PublicKey { get; set; }
    public required byte[] Signature { get; set; }
}
