using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class Feedback
    {
        public int Id { get; set; }
        public int RequestId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Request Request { get; set; }
        public int AuthorId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public User Author { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
    }
}
