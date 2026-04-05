using System;
using PersonRegistry.Application.DTOs;
using PersonRegistry.Application.Validators;
using PersonRegistry.Domain.Entities;
using PersonRegistry.Domain.Interfaces;

namespace PersonRegistry.Application.Services
{
    public class PersonService
    {
        private readonly IPersonRepository _personRepository;
        private readonly PersonValidator _validator;

        public PersonService(IPersonRepository personRepository, PersonValidator validator)
        {
            _personRepository = personRepository;
            _validator = validator;
        }

        public ValidationResult Register(PersonRegistrationDto dto)
        {
            var validationResult = _validator.Validate(dto);

            if (!validationResult.IsValid)
                return validationResult;

            if (_personRepository.ExistsByDocumentId(dto.DocumentId))
            {
                validationResult.AddError($"Ya existe una persona registrada con el documento '{dto.DocumentId}'.");
                return validationResult;
            }

            var person = BuildPerson(dto);
            _personRepository.Register(person);

            return validationResult;
        }

        private Person BuildPerson(PersonRegistrationDto dto)
        {
            var person = new Person(dto.DocumentId, dto.FirstNames, dto.LastNames, dto.DateOfBirth);

            foreach (var number in dto.PhoneNumbers)
                person.AddPhoneNumber(new PhoneNumber(number));

            foreach (var email in dto.EmailAddresses)
                person.AddEmailAddress(new EmailAddress(email));

            foreach (var address in dto.PhysicalAddresses)
                person.AddPhysicalAddress(new PhysicalAddress(
                    address.AddressLine,
                    address.City,
                    address.State,
                    address.Country));

            return person;
        }
    }
}
