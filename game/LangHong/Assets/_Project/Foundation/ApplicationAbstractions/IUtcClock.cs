using System;

namespace LangHong.Foundation.ApplicationAbstractions
{
    public interface IUtcClock
    {
        DateTimeOffset UtcNow { get; }
    }
}
