namespace MasjidOnline.Entity.Session;

public class SignedPreKey
{
    public required int Id { get; set; }
    public required int SessionId { get; set; }
    public required int ClientKeyId { get; set; }
    public required byte[] PublicKey { get; set; }
    public required byte[] Signature { get; set; }
}
