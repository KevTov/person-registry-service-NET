using System;

namespace PersonRegistry.Domain.Entities
{
    public class PhoneNumber
    {
        public int PhoneNumberId { get; private set; }
        public int PersonId { get; private set; }
        public string Number { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public PhoneNumber(string number)
        {
            Number = number;
            CreatedAt = DateTime.UtcNow;
        }

        public PhoneNumber(int phoneNumberId, int personId, string number, DateTime createdAt)
        {
            PhoneNumberId = phoneNumberId;
            PersonId = personId;
            Number = number;
            CreatedAt = createdAt;
        }
    }
}
