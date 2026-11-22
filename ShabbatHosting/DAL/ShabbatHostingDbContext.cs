using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class ShabbatHostingDbContext:DbContext
    {
        public DbSet<City> Cities { get; set; }
        public DbSet<Feedback> Feedback { get; set; }
        public DbSet<Language> Languages { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Occasion> Occasions { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<ProfileType> ProfileTypes { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserLanguage> UserLanguages { get; set; }
        public DbSet<UserPreferredProfileType> UserPreferredProfileTypes { get; set; }
        public ShabbatHostingDbContext(DbContextOptions options): base(options) { }

    }
}
