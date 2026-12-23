namespace MasjidOnline.Entity.Crypt;

public class E2EOneTimePreKey
{
    public required int Id { get; set; }
    public required int UserId { get; set; }
    public required string KeyId { get; set; }
    public required string PublicKey { get; set; }
}
