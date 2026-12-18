namespace MasjidOnline.Business.Model.User;

public class UserOptions
{
    public string PasswordEmailUrl { get; set; } = "/upe?c=";

    public string RegisterEmailUrl { get; set; } = "/vre?c=";

    public required string RootEmailAddress { get; set; }

    public required string RootPersonName { get; set; }

    /// <summary>
    /// VerificationExpire
    /// </summary>
    /// <remarks>in minutes</remarks>
    public double VerificationExpire { get; set; } = 16;
}
