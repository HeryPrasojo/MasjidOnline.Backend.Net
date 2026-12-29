using System.Collections.Generic;

namespace MasjidOnline.Business.Model.Session.Sessions;

public class GetPublicKeyRequest
{
    public IEnumerable<int>? SessionIds { get; set; }
}
