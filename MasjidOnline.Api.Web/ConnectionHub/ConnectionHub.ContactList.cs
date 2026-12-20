using System.Threading.Tasks;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub
{
    public async Task<Response> ContactListContactListAdd(IData _data, Business.Model.ContactList.AddRequest? addRequest)
    {
        return await _business.ContactList.ContactList.Add.AddAsync(Session, _data, addRequest);
    }

    public async Task<Response> ContactListContactListDelete(IData _data, Business.Model.ContactList.DeleteRequest? deleteRequest)
    {
        return await _business.ContactList.ContactList.Delete.DeleteAsync(Session, _data, deleteRequest);
    }

    public async Task<Response> ContactListContactListSave(IData _data, Business.Model.ContactList.SaveRequest? saveRequest)
    {
        return await _business.ContactList.ContactList.Save.SaveAsync(Session, _data, saveRequest);
    }

    public async Task<Response<TableResponse<Business.Model.ContactList.TableResponseRecord>>> ContactListContactListTable(
        IData _data,
        Business.Model.ContactList.TableRequest? tableRequest)
    {
        return await _business.ContactList.ContactList.GetTable.GetAsync(Session, _data, tableRequest);
    }

    public async Task<Response<Business.Model.ContactList.ViewResponse>> ContactListContactListView(
        IData _data,
        Business.Model.ContactList.ViewRequest? viewRequest)
    {
        return await _business.ContactList.ContactList.GetView.GetAsync(Session, _data, viewRequest);
    }
    public async Task<Response> ContactListEmailAdd(
        IData _data,
        Business.Model.ContactListEmail.AddRequest? addRequest)
    {
        return await _business.ContactList.Email.Add.AddAsync(Session, _data, addRequest);
    }
}
