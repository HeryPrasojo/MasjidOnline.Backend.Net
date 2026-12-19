using System;

namespace MasjidOnline.Entity.Donation;

public class Donation
{
    public required int Id { get; set; }

    public DonationType Type { get; set; }

    public int? TypeId { get; set; }

    public DateTime DateTime { get; set; }

    public int UserId { get; set; }

    public string MunfiqName { get; set; } = default!;

    public decimal Amount { get; set; }

    public int PaymentId { get; set; }

    public required DonationStatus Status { get; set; }
}

