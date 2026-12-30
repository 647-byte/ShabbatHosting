using Common.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public User User { get; set; }
        public NotificationType Type {  get; set; }
        public string Message { get; set; }
        public int? RequestId { get; set; }
        [DeleteBehavior(DeleteBehavior.Restrict)]
        public Request? Request { get; set; }
        public bool IsRead { get; set; }
        public DateTime? EmailSentAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
