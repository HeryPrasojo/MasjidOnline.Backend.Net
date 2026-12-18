namespace MasjidOnline.Business.Model.User;

public class UserOptions
{
    public required string RootEmailAddress { get; set; }

    public required string RootPersonName { get; set; }

    /// <summary>
    /// VerificationExpire
    /// </summary>
    /// <remarks>in minutes</remarks>
    public double VerificationExpire { get; set; } = 16;
}
