using System.Threading.Tasks;
using MasjidOnline.Business.Model.ContactList.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.ContactList.Interface.ContactList;

public interface IAddBusiness
{
    Task<Response> AddAsync(Model.Session.Session session, IData data, AddRequest? addRequest);
}
