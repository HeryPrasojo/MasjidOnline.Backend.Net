namespace MasjidOnline.Entity.Session;

public class SignedPreKey
{
    public required int Id { get; set; }
    public int SessionId { get; set; }
    public int ClientKeyId { get; set; }
    public byte[] PublicKey { get; set; } = default!;
    public byte[] Signature { get; set; } = default!;
}
