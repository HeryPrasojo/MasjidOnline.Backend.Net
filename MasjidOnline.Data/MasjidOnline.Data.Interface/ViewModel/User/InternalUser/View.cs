using System;
using MasjidOnline.Entity.User;

namespace MasjidOnline.Data.Interface.ViewModel.User.InternalUser;

public class View
{
    public required DateTime DateTime { get; set; }

    public required int UserId { get; set; }

    public required InternalUserStatus Status { get; set; }

    public required string? Description { get; set; }

    public required int AddUserId { get; set; }

    public required DateTime? UpdateDateTime { get; set; }

    public required int? UpdateUserId { get; set; }
}
