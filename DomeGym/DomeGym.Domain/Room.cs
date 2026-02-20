using System;
using System.Collections.Generic;
using System.Text;

namespace DomeGym.Domain
{
    public class Room
    {
        private readonly Guid _id;
        private readonly List<Guid> _sessionIds;
    }
}
