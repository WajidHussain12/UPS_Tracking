using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UPS_Tracking.Handler;

namespace UPS_Tracking.Model
{
    public class UPSTrackingResponseModel
    {
        public TrackResponse TrackResponse { get; set; }
    }
    public class ResponseStatus
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }

    public class TransactionReference
    {
        public string CustomerContext { get; set; }
    }

    public class Response
    {
        public ResponseStatus ResponseStatus { get; set; }
        public TransactionReference TransactionReference { get; set; }
    }

    public class InquiryNumber
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public string Value { get; set; }
    }

    public class Type
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }

    public class Address
    {
        [JsonProperty("AddressLine")]
        [JsonConverter(typeof(SingleOrArrayConverter<string>))]
        public List<string> AddressLine { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }
        public string StateProvinceCode { get; set; }
    }

    public class ShipmentAddress
    {
        public Type Type { get; set; }
        public Address Address { get; set; }
    }

    public class UnitOfMeasurement
    {
        public string Code { get; set; }
    }

    public class ShipmentWeight
    {
        public UnitOfMeasurement UnitOfMeasurement { get; set; }
        public string Weight { get; set; }
    }

    public class Service
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }

    public class ReferenceNumber
    {
        public string Code { get; set; }
        public string Value { get; set; }
    }

    public class ActivityLocation
    {
        public Address Address { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string SignedForByName { get; set; }
    }

    public class Status
    {
        public string Type { get; set; }
        public string Description { get; set; }
        public string Code { get; set; }
    }

    public class Activity
    {
        public ActivityLocation ActivityLocation { get; set; }
        public Status Status { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
    }

    public class PackageWeight
    {
        public UnitOfMeasurement UnitOfMeasurement { get; set; }
        public string Weight { get; set; }
    }

    public class Package
    {
        public string TrackingNumber { get; set; }
        [JsonProperty("Activity")]
        [JsonConverter(typeof(SingleOrArrayConverter<Activity>))]
        public List<Activity> Activity { get; set; }
        public PackageWeight PackageWeight { get; set; }
        public List<ReferenceNumber> ReferenceNumber { get; set; }
    }

    public class Shipment
    {
        public InquiryNumber InquiryNumber { get; set; }
        public string ShipperNumber { get; set; }
        [JsonProperty("ShipmentAddress")]
        [JsonConverter(typeof(SingleOrArrayConverter<ShipmentAddress>))]
        public List<ShipmentAddress> ShipmentAddress { get; set; }
        public ShipmentWeight ShipmentWeight { get; set; }
        public Service Service { get; set; }
        public List<ReferenceNumber> ReferenceNumber { get; set; }
        public string PickupDate { get; set; }
        [JsonProperty("Package")]
        [JsonConverter(typeof(SingleOrArrayConverter<Package>))]
        public List<Package> Package { get; set; }
    }

    public class TrackResponse
    {
        public Response Response { get; set; }
        public Shipment Shipment { get; set; }
    }
}
