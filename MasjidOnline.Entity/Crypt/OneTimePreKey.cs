namespace MasjidOnline.Entity.Crypt;

public class OneTimePreKey
{
    public required int Id { get; set; }
    public required int UserId { get; set; }
    public required string KeyId { get; set; }
    public required string PublicKey { get; set; }
}
