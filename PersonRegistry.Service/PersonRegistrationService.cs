using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using PersonRegistry.Application.DTOs;
using PersonRegistry.Application.Services;
using PersonRegistry.Application.Validators;
using PersonRegistry.Infrastructure.Repositories;
using PersonRegistry.Service.Contracts;
using PersonRegistry.Service.Faults;

namespace PersonRegistry.Service
{
    public class PersonRegistrationService : IPersonRegistrationService
    {
        private readonly PersonService _personService;

        public PersonRegistrationService()
        {
            _personService = new PersonService(
                new SqlPersonRepository(),
                new PersonValidator());
        }

        public PersonRegistrationResponse RegisterPerson(PersonRegistrationRequest request)
        {
            if (request == null)
                throw new FaultException<PersonRegistrationFault>(
                    new PersonRegistrationFault("La solicitud no puede ser nula.", new List<string>()),
                    new FaultReason("Solicitud inválida."));

            var dto = MapRequestToDto(request);
            var result = _personService.Register(dto);

            if (!result.IsValid)
                throw new FaultException<PersonRegistrationFault>(
                    new PersonRegistrationFault("La solicitud contiene errores de validación.", result.Errors.ToList()),
                    new FaultReason("Validación fallida."));

            return new PersonRegistrationResponse
            {
                Success = true,
                Message = "Persona registrada exitosamente."
            };
        }

        private PersonRegistrationDto MapRequestToDto(PersonRegistrationRequest request)
        {
            var dto = new PersonRegistrationDto
            {
                DocumentId = request.DocumentId,
                FirstNames = request.FirstNames,
                LastNames = request.LastNames,
                DateOfBirth = request.DateOfBirth,
                PhoneNumbers = request.PhoneNumbers ?? new List<string>(),
                EmailAddresses = request.EmailAddresses ?? new List<string>()
            };

            if (request.PhysicalAddresses != null)
            {
                foreach (var address in request.PhysicalAddresses)
                {
                    dto.PhysicalAddresses.Add(new PhysicalAddressDto
                    {
                        AddressLine = address.AddressLine,
                        City = address.City,
                        State = address.State,
                        Country = address.Country
                    });
                }
            }

            return dto;
        }
    }
}
