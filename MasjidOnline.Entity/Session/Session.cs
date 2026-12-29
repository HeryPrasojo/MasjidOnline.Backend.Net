using System;
using MasjidOnline.Entity.User;

namespace MasjidOnline.Entity.Session;

public class Session
{
    public required int Id { get; set; }

    public byte[] Code { get; set; } = default!;


    // hack low move to new SessionData

    public DateTime DateTime { get; set; }

    public int UserId { get; set; }

    public ApplicationCulture ApplicationCulture { get; set; }

    public byte[]? IdentityPublicKey { get; set; }
    public byte[]? SigningPublicKey { get; set; }
}
