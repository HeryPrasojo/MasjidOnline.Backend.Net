namespace MasjidOnline.Business.Model.Options;

public class BusinessOptions
{
    public UriOptions Uri { get; set; } = new();

    /// <summary>
    /// VerificationExpire
    /// </summary>
    /// <remarks>in minutes</remarks>
    public double VerificationExpire { get; set; } = 16;
}
