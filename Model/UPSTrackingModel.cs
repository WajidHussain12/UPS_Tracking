using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UPS_Tracking.Model
{
    public class UPSTrackingModel
    {
        //public TrackResponse trackResponse { get; set; }
    }
    //public class DeliveryDate
    //{
    //    public string type { get; set; }
    //    public string date { get; set; }
    //}

    //public class Address
    //{
    //    public string city { get; set; }
    //    public string stateProvince { get; set; }
    //    public string postalCode { get; set; }
    //    public string country { get; set; }
    //}

    //public class Location
    //{
    //    public Address address { get; set; }
    //}

    //public class Status
    //{
    //    public string type { get; set; }
    //    public string description { get; set; }
    //    public string code { get; set; }
    //}

    //public class Activity
    //{
    //    public Location location { get; set; }
    //    public Status status { get; set; }
    //    public string date { get; set; }
    //    public string time { get; set; }
    //}

    //public class Package
    //{
    //    public string trackingNumber { get; set; }
    //    public List<DeliveryDate> deliveryDate { get; set; }
    //    public List<Activity> activity { get; set; }
    //}

    //public class Shipment
    //{
    //    public List<Package> package { get; set; }
    //}

    //public class TrackResponse
    //{
    //    public List<Shipment> shipment { get; set; }
    //}


    public class ManifestingModel
    {
        public string status_code { get; set; }
        public string HAWBNo { get; set; }
        public string ShortHAWB { get; set; }
        public string MAWB { get; set; }
        public string AgentHAW_No { get; set; }
        public string AgentCode { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
    }
}
