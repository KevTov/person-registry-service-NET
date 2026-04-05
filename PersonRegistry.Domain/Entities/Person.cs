using System;
using System.Collections.Generic;

namespace PersonRegistry.Domain.Entities
{
    public class Person
    {
        private readonly List<PhoneNumber> _phoneNumbers;
        private readonly List<EmailAddress> _emailAddresses;
        private readonly List<PhysicalAddress> _physicalAddresses;

        public int PersonId { get; private set; }
        public string DocumentId { get; private set; }
        public string FirstNames { get; private set; }
        public string LastNames { get; private set; }
        public DateTime DateOfBirth { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public IReadOnlyList<PhoneNumber> PhoneNumbers => _phoneNumbers.AsReadOnly();
        public IReadOnlyList<EmailAddress> EmailAddresses => _emailAddresses.AsReadOnly();
        public IReadOnlyList<PhysicalAddress> PhysicalAddresses => _physicalAddresses.AsReadOnly();

        public Person(string documentId, string firstNames, string lastNames, DateTime dateOfBirth)
        {
            DocumentId = documentId;
            FirstNames = firstNames;
            LastNames = lastNames;
            DateOfBirth = dateOfBirth;
            CreatedAt = DateTime.UtcNow;

            _phoneNumbers = new List<PhoneNumber>();
            _emailAddresses = new List<EmailAddress>();
            _physicalAddresses = new List<PhysicalAddress>();
        }

        public Person(int personId, string documentId, string firstNames, string lastNames,
            DateTime dateOfBirth, DateTime createdAt)
        {
            PersonId = personId;
            DocumentId = documentId;
            FirstNames = firstNames;
            LastNames = lastNames;
            DateOfBirth = dateOfBirth;
            CreatedAt = createdAt;

            _phoneNumbers = new List<PhoneNumber>();
            _emailAddresses = new List<EmailAddress>();
            _physicalAddresses = new List<PhysicalAddress>();
        }

        public void AddPhoneNumber(PhoneNumber phoneNumber)
        {
            _phoneNumbers.Add(phoneNumber);
        }

        public void AddEmailAddress(EmailAddress emailAddress)
        {
            _emailAddresses.Add(emailAddress);
        }

        public void AddPhysicalAddress(PhysicalAddress physicalAddress)
        {
            _physicalAddresses.Add(physicalAddress);
        }
    }
}
