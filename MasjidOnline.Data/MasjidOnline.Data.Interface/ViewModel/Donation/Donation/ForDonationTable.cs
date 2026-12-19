using MasjidOnline.Entity.Payment;

namespace MasjidOnline.Data.Interface.ViewModel.Donation.Donation;

public class ForDonationTable
{
    public required int Id { get; set; }

    public required PaymentType Type { get; set; }
}
