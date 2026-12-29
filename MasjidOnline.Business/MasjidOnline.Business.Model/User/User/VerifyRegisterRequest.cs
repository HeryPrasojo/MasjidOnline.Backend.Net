using System.Collections.Generic;
using MasjidOnline.Business.Model.Event.Event;

namespace MasjidOnline.Business.Model.User.User;

public class VerifyRegisterRequest
{
    public string? CaptchaToken { get; set; }
    public string? RegisterCode { get; set; }
    public ContactType? ContactType { get; set; }
    public string? Contact { get; set; }
    public string? Name { get; set; }
    public string? Password { get; set; }
    public string? Password2 { get; set; }
    public bool? IsAcceptAgreement { get; set; }

    public string? UserAgent { get; set; }

    public UserLoginClient? Client { get; set; }

    public double? LocationLatitude { get; set; }
    public double? LocationLongitude { get; set; }
    public double? LocationPrecision { get; set; }
    public double? LocationAltitude { get; set; }
    public double? LocationAltitudePrecision { get; set; }

    public string? IpAddress { get; set; }

    public string? IdentityPublicKey { get; set; }
    public string? SigningPublicKey { get; set; }

    public int? SignedPreKeyId { get; set; }
    public string? SignedPreKeyPublicKey { get; set; }
    public string? SignedPreKeySignature { get; set; }
    public IEnumerable<VerifyRegisterRequestOneTimePreKey>? OneTimePreKeys { get; set; }
}

public class VerifyRegisterRequestOneTimePreKey
{
    public int? Id { get; set; }
    public string? PublicKey { get; set; }
}
