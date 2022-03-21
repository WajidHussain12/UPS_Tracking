using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPS_Tracking.Model
{
    public class ReplicationTableModel
    {
        public int id { get; set; }
        public int table_id { get; set; }
        public string table_code { get; set; }
        public string server_name { get; set; }
        public int total_records { get; set; }
        public int difference { get; set; }
        public string color { get; set; }
    }
}
