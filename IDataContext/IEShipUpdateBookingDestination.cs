using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UPS_Tracking.Model;

namespace UPS_Tracking.IDataContext
{
    public interface IEShipUpdateBookingDestination
    {
        Task<List<EShipCNDestinationModel>> getCNWithDestination();
        Task<int> updateDestinationOnBooking(EShipCNDestinationModel model);

        Task<List<BankBooking>> GetEShipBooking();

        Task<bool> Add_BankBooking(List<BankBooking> b);

        Task<bool> UpdateEShipBookingFlag(List<BankBooking> b);

        Task<List<Courier>> GetEShipCouriers();

        Task<int> SyncEShipCourierSequence(Courier c);

        Task<int> update_eship_transFlag(List<BankBooking> b);

        Task<List<ShipperEmails>> getShipperEmails();

        Task<List<BankBooking>> getDataForEmails();
        Task<int> markEmailSent(List<BankBooking> cNs);

        Task<int> logFailureEmails(BankBooking model);

        Task<List<BankBooking>> getBillingDataForEmails();
    }
}
