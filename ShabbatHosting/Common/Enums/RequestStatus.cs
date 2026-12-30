using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enums
{
    public enum RequestStatus: byte
    {
        Open = 1,
        Pending = 2,
        Invited = 3,
        Approved = 4,
        Rejected = 5,
        Cancelled = 6,
        Closed = 7
    }
}
