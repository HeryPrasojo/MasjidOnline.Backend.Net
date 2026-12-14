using System.Threading.Tasks;
using MasjidOnline.Business.Model.ContactListEmail;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.ContactList.Interface.ContactListEmail;

public interface IAddBusiness
{
    Task<Response> AddAsync(Model.Session.Session session, IData data, AddRequest? addRequest);
}
