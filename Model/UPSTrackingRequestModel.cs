using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPS_Tracking.Model
{
    public class UPSTrackingRequestModel
    {
        public UPSSecurity UPSSecurity { get; set; }
        public TrackRequest TrackRequest { get; set; }
    }
    public class UsernameToken
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class ServiceAccessToken
    {
        public string AccessLicenseNumber { get; set; }
    }

    public class UPSSecurity
    {
        public UsernameToken UsernameToken { get; set; }
        public ServiceAccessToken ServiceAccessToken { get; set; }
    }

    public class TrackRequest
    {
        public Request Request { get; set; }
        public string InquiryNumber { get; set; }
    }

    public class Request
    {
        public string RequestOption { get; set; }
        public TransactionReference TransactionReference { get; set; }
    }

    //public class TransactionReference
    //{
    //    public string CustomerContext { get; set; }
    //}
}
