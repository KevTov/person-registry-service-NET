using System;

namespace PersonRegistry.Domain.Entities
{
    public class PhysicalAddress
    {
        public int PhysicalAddressId { get; private set; }
        public int PersonId { get; private set; }
        public string AddressLine { get; private set; }
        public string City { get; private set; }
        public string State { get; private set; }
        public string Country { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public PhysicalAddress(string addressLine, string city, string state, string country)
        {
            AddressLine = addressLine;
            City = city;
            State = state;
            Country = country;
            CreatedAt = DateTime.UtcNow;
        }

        public PhysicalAddress(int physicalAddressId, int personId, string addressLine,
            string city, string state, string country, DateTime createdAt)
        {
            PhysicalAddressId = physicalAddressId;
            PersonId = personId;
            AddressLine = addressLine;
            City = city;
            State = state;
            Country = country;
            CreatedAt = createdAt;
        }
    }
}
