using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainTicketsOrm.TrainPack
{
    public class Ticket
    {
        public int TicketId { get; set; }
        public int TravelId { get; set; }
        public string? PassengerName { get; set; }
        public int SeatNumber { get; set; }
        public decimal Price { get; set; }
    }

}
