using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UPS_Tracking.Model;

namespace UPS_Tracking.IDataContext
{
    public interface IPickupRepo
    {
        Task<List<CallPickupModel>> getTodaysCalendar(string day);

        Task<int> CreateRegularPickups();

        Task<bool> CreateRegularPickups(CallPickupModel model);

        Task<List<CallPickupModel>> getInActiveClients();

        Task<int> updatePMSClientStatus(List<CallPickupModel> model);
    }
}
