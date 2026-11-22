using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    [PrimaryKey(nameof(UserId), nameof(ProfileTypeId))]
    public class UserPreferredProfileType
    {
        public int UserId { get; set; }
        public User User { get; set; }
        public int ProfileTypeId { get; set; }
        public ProfileType ProfileType { get; set; }

    }
}
