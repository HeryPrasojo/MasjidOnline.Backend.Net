namespace MasjidOnline.Service.Mail.Interface.Model;

public class MailOptions
{
    public string DefaultFromAddress { get; set; } = "system.development@development.masjidonline.org";
    public string DefaultFromName { get; set; } = "Development MasjidOnline System";

    public string SmtpHost { get; set; } = "localhost";
    public int SmtpPort { get; set; } = 587;
    public string SmtpUserName { get; set; } = "system";
    public required string SmtpUserPassword { get; set; }
}
