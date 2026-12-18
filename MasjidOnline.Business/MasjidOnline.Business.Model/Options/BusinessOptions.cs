namespace MasjidOnline.Business.Model.Options;

public class BusinessOptions
{
    /// <summary>
    /// PaymentExpire
    /// </summary>
    /// <remarks>in days</remarks>
    public double PaymentExpire { get; set; } = 7;

    public required string RootUserEmailAddress { get; set; }

    public required string RootPersonName { get; set; }

    public UriOptions Uri { get; set; } = new();

    /// <summary>
    /// VerificationExpire
    /// </summary>
    /// <remarks>in minutes</remarks>
    public double VerificationExpire { get; set; } = 16;
}
