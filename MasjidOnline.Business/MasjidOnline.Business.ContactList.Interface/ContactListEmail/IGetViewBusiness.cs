using System.Threading.Tasks;
using MasjidOnline.Business.Model.ContactList.ContactListEmail;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.ContactList.Interface.ContactListEmail;

public interface IGetViewBusiness
{
    Task<Response<ViewResponse>> GetAsync(Model.Session.Session session, IData data, ViewRequest? viewRequest);
}
