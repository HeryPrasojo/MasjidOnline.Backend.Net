using MasjidOnline.Business.Authorization.Interface;
using MasjidOnline.Business.Donation.Donation;
using MasjidOnline.Business.Donation.Interface;
using MasjidOnline.Business.Donation.Interface.Donation;
using MasjidOnline.Business.Model.Options;
using Microsoft.Extensions.Options;

namespace MasjidOnline.Business.Donation;

public sealed class DonationDonationBusiness(
    IAuthorizationBusiness _authorizationBusiness,
    Service.Interface.IService _service,
    IOptionsMonitor<BusinessOptions> _optionsMonitor
    ) : IDonationDonationBusiness
{
    public IAddBusiness Add { get; } = new AddBusiness(_authorizationBusiness, _service, _optionsMonitor);
    public IApproveFailBusiness ApproveFail { get; } = new ApproveFailBusiness(_authorizationBusiness, _service);
    public IApproveSuccessBusiness ApproveSuccess { get; } = new ApproveSuccessBusiness(_authorizationBusiness, _service);
    public IGetRecommendationNoteBusiness GetRecommendationNote { get; } = new GetRecommendationNoteBusiness(_service);
    public IGetTableBusiness GetTable { get; } = new GetTableBusiness(_service);
    public IGetViewBusiness GetView { get; } = new GetViewBusiness(_service);
    public IRequestFailBusiness RequestFail { get; } = new RequestFailBusiness(_authorizationBusiness, _service);
    public IRequestSuccessBusiness RequestSuccess { get; } = new RequestSuccessBusiness(_authorizationBusiness, _service);
    public IRejectFailBusiness RejectFail { get; } = new RejectFailBusiness(_authorizationBusiness, _service);
    public IRejectSuccessBusiness RejectSuccess { get; } = new RejectSuccessBusiness(_authorizationBusiness, _service);
}



