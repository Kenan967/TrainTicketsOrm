using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainTicketsOrm.TrainPack
{
    public class Travel
    {
        public int TravelId { get; set; }
        public int FromCityId { get; set; }
        public int ToCityId { get; set; }
        public int TrainId { get; set; }
        public int DriverId { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
    }

}
