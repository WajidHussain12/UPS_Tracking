using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPS_Tracking.Model
{
    public class ClientCalendar
    {
        public int id { get; set; }
        public int client_p_id { get; set; }
        public string day { get; set; }
        public TimeSpan start_time { get; set; }
        public TimeSpan end_time { get; set; }
    }
}
