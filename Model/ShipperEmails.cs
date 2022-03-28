using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPS_Tracking.Model
{
    public class ShipperEmails
    {
        public int id { get; set; }
        public string email { get; set; }
        public int client_id { get; set; }
        public int station_id { get; set; }

        public string shipper_name { get; set; }
    }
}
