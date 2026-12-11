using System.Threading.Tasks;

namespace MasjidOnline.Data.Interface.IdGenerator;

public interface IEmailIdGenerator
{
    int EmailId { get; }
    Task InitializeAsync(IData data);
}
