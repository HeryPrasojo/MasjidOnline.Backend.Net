using System.Threading.Tasks;
using MasjidOnline.Business.Model.ContactList.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Business.ContactList.Interface.ContactList;

public interface IGetTableBusiness
{
    Task<Response<TableResponse<TableResponseRecord>>> GetAsync(Business.Model.Session.Session session, IData data, TableRequest? tableRequest);
}
