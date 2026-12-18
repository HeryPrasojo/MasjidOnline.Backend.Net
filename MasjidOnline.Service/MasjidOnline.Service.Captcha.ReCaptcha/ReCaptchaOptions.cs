namespace MasjidOnline.Service.Captcha.ReCaptcha;

public class ReCaptchaOptions
{
    public string ActionPrefix { get; set; } = "D_";
    public string AssessmentsUri { get; set; } = default!;
    public string SecretKey { get; set; } = default!;
}
