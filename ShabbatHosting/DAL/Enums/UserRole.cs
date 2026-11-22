using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Enums
{
    public enum UserRole:byte
    {
        Host = 1,
        Guest = 2,
        Admin = 3
    }
}
