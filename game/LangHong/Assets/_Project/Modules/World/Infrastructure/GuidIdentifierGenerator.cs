using System;
using LangHong.Foundation.ApplicationAbstractions;

namespace LangHong.World.Infrastructure
{
    public sealed class GuidIdentifierGenerator : IIdentifierGenerator
    {
        public string NewId()
        {
            return Guid.NewGuid().ToString("N");
        }
    }
}
