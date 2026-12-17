using System;

namespace MasjidOnline.Entity.Event;

public class Scheduler
{
    public required int Id { get; set; }

    public DateTime DateTime { get; set; }

    public SchedulerType Type { get; set; }

    public DateTime? FinishDateTime { get; set; }
}
