using System.Threading.Tasks;
using MasjidOnline.Business.Model.Responses;
using MasjidOnline.Data.Interface;

namespace MasjidOnline.Api.Web.ConnectionHub;

public partial class ConnectionHub
{
    public async Task<Response> DonationDonationApproveFail(IData _data, Business.Model.Donation.Donation.ApproveFailRequest approveFailRequest)
    {
        return await _business.Donation.Donation.ApproveFail.ApproveAsync(Session, _data, approveFailRequest);
    }

    public async Task<Response> DonationDonationApproveSuccess(IData _data, Business.Model.Donation.Donation.ApproveSuccessRequest approveSuccessRequest)
    {
        return await _business.Donation.Donation.ApproveSuccess.ApproveAsync(Session, _data, approveSuccessRequest);
    }

    public async Task<Response> DonationDonationRejectFail(IData _data, Business.Model.Donation.Donation.RejectFailRequest rejectFailRequest)
    {
        return await _business.Donation.Donation.RejectFail.RejectAsync(Session, _data, rejectFailRequest);
    }

    public async Task<Response> DonationDonationRejectSuccess(IData _data, Business.Model.Donation.Donation.RejectSuccessRequest rejectSuccessRequest)
    {
        return await _business.Donation.Donation.RejectSuccess.RejectAsync(Session, _data, rejectSuccessRequest);
    }

    public async Task<Response> DonationDonationRequestFail(IData _data, Business.Model.Donation.Donation.RequestFailRequest requestFailRequest)
    {
        return await _business.Donation.Donation.RequestFail.RequestAsync(Session, _data, requestFailRequest);
    }

    public async Task<Response> DonationDonationRequestSuccess(IData _data, Business.Model.Donation.Donation.RequestSuccessRequest requestSuccessRequest)
    {
        return await _business.Donation.Donation.RequestSuccess.RequestAsync(Session, _data, requestSuccessRequest);
    }
}
