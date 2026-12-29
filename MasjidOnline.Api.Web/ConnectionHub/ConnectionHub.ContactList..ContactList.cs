using System.Threading.Tasks;
using MasjidOnline.Business.Model.ContactList.ContactList;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub
{
    public async Task<Response> ContactListContactListAdd(IData _data, AddRequest? addRequest)
    {
        return await _business.ContactList.ContactList.Add.AddAsync(Session, _data, addRequest);
    }

    public async Task<Response> ContactListContactListDelete(IData _data, DeleteRequest? deleteRequest)
    {
        return await _business.ContactList.ContactList.Delete.DeleteAsync(Session, _data, deleteRequest);
    }

    public async Task<Response> ContactListContactListSave(IData _data, SaveRequest? saveRequest)
    {
        return await _business.ContactList.ContactList.Save.SaveAsync(Session, _data, saveRequest);
    }

    public async Task<Response<TableResponse<TableResponseRecord>>> ContactListContactListTable(
        IData _data,
        TableRequest? tableRequest)
    {
        return await _business.ContactList.ContactList.GetTable.GetAsync(Session, _data, tableRequest);
    }

    public async Task<Response<ViewResponse>> ContactListContactListView(
        IData _data,
        ViewRequest? viewRequest)
    {
        return await _business.ContactList.ContactList.GetView.GetAsync(Session, _data, viewRequest);
    }
}
