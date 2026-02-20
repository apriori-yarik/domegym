using System;
using System.Collections.Generic;
using System.Text;

namespace DomeGym.Domain
{
    public class Trainer
    {
        private readonly Guid _id;
        private readonly Guid _userId;
        private readonly List<Guid> _sessionIds;
    }
}
