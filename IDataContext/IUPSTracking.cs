using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UPS_Tracking.Model;

namespace UPS_Tracking.IDataContext
{
    public interface IUPSTracking
    {
        Task<List<ManifestingModel>> getUPSAgentAWB();
        Task<int> setUPSTracking(ManifestingModel model, UPSTrackingModel upsmodel);
        Task<int> setUPSTrack(ManifestingModel model, UPSTrackingResponseModel upsmodel);

        Task<List<BillingAccounts>> getClientsFromBilling();

        Task<int> SyncNewClientsInFinance(List<BillingAccounts> cList);
    }
}
