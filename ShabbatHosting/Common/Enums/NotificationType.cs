using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enums
{
    public enum NotificationType: byte
    {
        NewRequest = 1,
        NewInvite = 2,
        Approved = 3,
        Rejected = 4,
        Cancelled = 5,
        Closed = 6,
        NewMatch = 7,
        RegistrationDecision = 8
    }
}
