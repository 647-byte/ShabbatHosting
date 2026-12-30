using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enums
{
    public enum RequestSource: byte
    {
        Direct = 1,
        Algorithm = 2,
        HostInvite = 3
    }
}
