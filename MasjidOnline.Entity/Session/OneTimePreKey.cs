namespace MasjidOnline.Entity.Session;

public class OneTimePreKey
{
    public required int Id { get; set; }
    public int SessionId { get; set; }
    public int ClientKeyId { get; set; }
    public byte[] PublicKey { get; set; } = default!;
}
