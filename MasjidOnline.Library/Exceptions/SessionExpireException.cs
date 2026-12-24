using System;

namespace MasjidOnline.Library.Exceptions;

public class SessionExpireException : Exception
{
    public SessionExpireException() : base("")
    {
    }
}
