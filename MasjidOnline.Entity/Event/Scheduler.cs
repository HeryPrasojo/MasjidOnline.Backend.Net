using System;

namespace MasjidOnline.Entity.Event;

public class Scheduler
{
    public required int Id { get; set; }

    public required DateTime DateTime { get; set; }

    public required SchedulerType Type { get; set; }

    public required DateTime StartDateTime { get; set; }

    public DateTime? StartedDateTime { get; set; }
    public DateTime? FinishedDateTime { get; set; }
}
