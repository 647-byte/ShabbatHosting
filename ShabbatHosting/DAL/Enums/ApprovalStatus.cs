using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enums
{
    public enum ApprovalStatus: byte
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }
}
