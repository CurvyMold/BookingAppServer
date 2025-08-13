using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql;
using BookingApp.Shared;
using System.Security.Cryptography.X509Certificates;

namespace BookingApp.Server.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Business> Businesses { get; set; }
        public DbSet<BusinessPics> BusinessPics { get; set; }
        public DbSet<Calendar> Calendars { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<BusinessOpenTime> BusinessOpenTimes { get; set; }




        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
                
        }
       
    }

}
