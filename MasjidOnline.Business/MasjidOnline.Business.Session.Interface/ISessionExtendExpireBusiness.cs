using System.Threading.Tasks;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.Session.Interface;

public interface ISessionExtendExpireBusiness
{
    Task ExtendAsync(IData _data, Model.Session.Session session);
}
