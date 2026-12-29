namespace MasjidOnline.Data.Interface.ViewModel.Session.Session;

public class ForGetPublicKey
{
    public required int SessionId { get; set; }
    public byte[]? IdentityPublicKey { get; set; }
    public byte[]? SigningPublicKey { get; set; }
}
