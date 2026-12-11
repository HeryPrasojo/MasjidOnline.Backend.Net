using System;
using MasjidOnline.Entity.User;

namespace MasjidOnline.Entity.Verification;

public class VerificationCode
{
    public required int Id { get; set; }

    public byte[] Code { get; set; } = default!;

    public int UserId { get; set; }

    public DateTime DateTime { get; set; }

    public VerificationCodeType Type { get; set; }

    public ContactType ContactType { get; set; }

    public int ContactId { get; set; }


    public DateTime? UseDateTime { get; set; }
}
