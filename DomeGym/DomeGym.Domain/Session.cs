using System;
using System.Collections.Generic;
using System.Text;

namespace DomeGym.Domain
{
    public class Session
    {
        private readonly Guid _id;
        
        private readonly Guid _trainerId;
        private readonly List<Guid> _participantIds;
    }
}
