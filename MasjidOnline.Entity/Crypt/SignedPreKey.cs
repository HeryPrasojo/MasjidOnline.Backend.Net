namespace MasjidOnline.Entity.Crypt;

public class SignedPreKey
{
    public required int Id { get; set; }
    public required int UserId { get; set; }
    public required string PublicKey { get; set; }
    public required string Signature { get; set; }
}
