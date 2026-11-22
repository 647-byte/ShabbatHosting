using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class ProfileType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool ForHost { get; set; }
        public bool ForGuest { get; set; }
        public bool IsFamily { get; set; }
        public List<User> Users { get; set; } = new();

    }
}
