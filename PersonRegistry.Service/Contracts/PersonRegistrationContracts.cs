using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace PersonRegistry.Service.Contracts
{
    [DataContract]
    public class PersonRegistrationRequest
    {
        [DataMember]
        public string DocumentId { get; set; }

        [DataMember]
        public string FirstNames { get; set; }

        [DataMember]
        public string LastNames { get; set; }

        [DataMember]
        public DateTime DateOfBirth { get; set; }

        [DataMember]
        public List<string> PhoneNumbers { get; set; }

        [DataMember]
        public List<string> EmailAddresses { get; set; }

        [DataMember]
        public List<PhysicalAddressRequest> PhysicalAddresses { get; set; }
    }

    [DataContract]
    public class PhysicalAddressRequest
    {
        [DataMember]
        public string AddressLine { get; set; }

        [DataMember]
        public string City { get; set; }

        [DataMember]
        public string State { get; set; }

        [DataMember]
        public string Country { get; set; }
    }

    [DataContract]
    public class PersonRegistrationResponse
    {
        [DataMember]
        public bool Success { get; set; }

        [DataMember]
        public string Message { get; set; }
    }
}
