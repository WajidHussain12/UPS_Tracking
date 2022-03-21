using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UPS_Tracking.Model;

namespace UPS_Tracking.IDataContext
{
    public interface IReplicationStatusRepo
    {
        Task<int> getCurrentTableRecords(int tableId, string serverName);
        Task<List<ReplicationTableModel>> getTables();
        Task<int> saveStatus(List<ReplicationTableModel> model);
    }
}
