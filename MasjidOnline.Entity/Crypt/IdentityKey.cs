using System.ComponentModel.DataAnnotations;

namespace MasjidOnline.Entity.Crypt;

public class IdentityKey
{
    [Key]
    public required int UserId { get; set; }
    public required string X25519PublicKey { get; set; }
    public required string Ed25519PublicKey { get; set; }
}
