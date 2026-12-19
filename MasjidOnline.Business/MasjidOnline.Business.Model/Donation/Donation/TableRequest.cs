using System.Collections.Generic;

namespace MasjidOnline.Business.Model.Donation.Donation;

public class TableRequest
{
    public IEnumerable<DonationStatus>? Statuses { get; set; }
    public int? Page { get; set; }
}


