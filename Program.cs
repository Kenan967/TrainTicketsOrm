using TrainTicketsOrm.TrainPack;
using System;
using System.Linq;
namespace TrainTicketsOrm
{
    public class Program
    {
        static void Main()
        {
            using (var db = new TrainDbContext())
            {
                var cities = db.Cities.ToList();

                foreach (var city in cities)
                {
                    Console.WriteLine(city.CityName);
                }
            }
            using (var db = new TrainDbContext())
            {
                Ticket ticket = new Ticket()
                {
                    TravelId = 1,
                    PassengerName = "Elvin Ceferquliyev",
                    SeatNumber = 12,
                    Price = 25
                };

                db.Tickets.Add(ticket);
                db.SaveChanges();
            }
        }
    }

}
