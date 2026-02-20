using System;
using System.Collections.Generic;
using System.Text;

namespace DomeGym.Domain
{
    public class Subscription
    {
        private readonly Guid _id;
        private readonly List<Guid> _gymIds;
    }
}
