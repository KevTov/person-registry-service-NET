using System;
using System.Collections.Generic;

namespace PersonRegistry.Application.DTOs
{
    public class PersonRegistrationDto
    {
        public string DocumentId { get; set; }
        public string FirstNames { get; set; }
        public string LastNames { get; set; }
        public DateTime DateOfBirth { get; set; }
        public List<string> PhoneNumbers { get; set; }
        public List<string> EmailAddresses { get; set; }
        public List<PhysicalAddressDto> PhysicalAddresses { get; set; }

        public PersonRegistrationDto()
        {
            PhoneNumbers = new List<string>();
            EmailAddresses = new List<string>();
            PhysicalAddresses = new List<PhysicalAddressDto>();
        }
    }
}
