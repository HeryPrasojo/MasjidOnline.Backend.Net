namespace MasjidOnline.Entity.Chat;

public class E2EIdentityKey
{
    public required int UserId { get; set; }
    public required string X25519PublicKey { get; set; }
    public required string Ed25519PublicKey { get; set; }
}
