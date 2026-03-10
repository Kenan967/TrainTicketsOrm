using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainTicketsOrm.TrainPack
{
    public class Train
    {
        public int TrainId { get; set; }
        public string? TrainName { get; set; }
        public int Capacity { get; set; }
    }

}
