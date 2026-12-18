namespace MasjidOnline.Business.Model.Options;

public class UriOptions
{
    public string UserPasswordEmail { get; set; } = "/upe?c=";
    public string UserRegisterEmail { get; set; } = "/vre?c=";
    public string WebOrigin { get; set; } = "https://dev.masjidonline.org";
}
