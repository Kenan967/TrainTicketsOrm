using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainTicketsOrm.TrainPack
{
    public class WaitPoint
    {
        public int WaitPointId { get; set; }
        public int TravelId { get; set; }
        public int CityId { get; set; }
        public int WaitMinutes { get; set; }
    }

}
