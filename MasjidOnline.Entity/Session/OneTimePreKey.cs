namespace MasjidOnline.Entity.Session;

public class OneTimePreKey
{
    public required int Id { get; set; }
    public required int SessionId { get; set; }
    public required int ClientKeyId { get; set; }
    public required byte[] PublicKey { get; set; }
}
