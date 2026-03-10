using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainTicketsOrm.TrainPack
{
    using Microsoft.EntityFrameworkCore;

    public class TrainDbContext : DbContext
    {
        public DbSet<City> Cities { get; set; }
        public DbSet<Train> Trains { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Travel> Travels { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<WaitPoint> WaitPoints { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.;Database=TrainTicketDb;Trusted_Connection=True;");
        }
    }

}
