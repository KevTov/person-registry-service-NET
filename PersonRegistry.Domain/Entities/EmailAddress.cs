using System;

namespace PersonRegistry.Domain.Entities
{
    public class EmailAddress
    {
        public int EmailAddressId { get; private set; }
        public int PersonId { get; private set; }
        public string Address { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public EmailAddress(string address)
        {
            Address = address;
            CreatedAt = DateTime.UtcNow;
        }

        public EmailAddress(int emailAddressId, int personId, string address, DateTime createdAt)
        {
            EmailAddressId = emailAddressId;
            PersonId = personId;
            Address = address;
            CreatedAt = createdAt;
        }
    }
}
