using System;
using MasjidOnline.Entity.Transaction;

namespace MasjidOnline.Entity.Payment;

public class Payment
{
    public required int Id { get; set; }

    public TransactionType TransactionType { get; set; }

    public PaymentType Type { get; set; }

    public DateTime DateTime { get; set; }

    public required PaymentStatus Status { get; set; }

    public string? ManualNotes { get; set; }
}
