using System;
using System.Text.RegularExpressions;
using PersonRegistry.Application.DTOs;

namespace PersonRegistry.Application.Validators
{
    public class PersonValidator
    {
        private const int MaxContactItemsPerType = 2;
        private const string LatinAlphabetPattern = @"^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ\s]+$";
        private const string AlphanumericPattern = @"^[a-zA-Z0-9]+$";
        private const string EmailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        public ValidationResult Validate(PersonRegistrationDto dto)
        {
            var result = new ValidationResult();

            ValidateRequiredFields(dto, result);
            ValidateFieldFormats(dto, result);
            ValidateContactInfo(dto, result);

            return result;
        }

        private void ValidateRequiredFields(PersonRegistrationDto dto, ValidationResult result)
        {
            if (string.IsNullOrWhiteSpace(dto.DocumentId))
                result.AddError("El documento de identidad es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.FirstNames))
                result.AddError("Los nombres son obligatorios.");

            if (string.IsNullOrWhiteSpace(dto.LastNames))
                result.AddError("Los apellidos son obligatorios.");

            if (dto.DateOfBirth == default(DateTime))
                result.AddError("La fecha de nacimiento es obligatoria.");

            if (dto.DateOfBirth >= DateTime.UtcNow.Date)
                result.AddError("La fecha de nacimiento no puede ser una fecha futura.");
        }

        private void ValidateFieldFormats(PersonRegistrationDto dto, ValidationResult result)
        {
            if (!string.IsNullOrWhiteSpace(dto.DocumentId) &&
                !Regex.IsMatch(dto.DocumentId, AlphanumericPattern))
                result.AddError("El documento de identidad solo acepta caracteres alfanuméricos.");

            if (!string.IsNullOrWhiteSpace(dto.FirstNames) &&
                !Regex.IsMatch(dto.FirstNames, LatinAlphabetPattern))
                result.AddError("Los nombres solo aceptan letras del alfabeto.");

            if (!string.IsNullOrWhiteSpace(dto.LastNames) &&
                !Regex.IsMatch(dto.LastNames, LatinAlphabetPattern))
                result.AddError("Los apellidos solo aceptan letras del alfabeto.");
        }

        private void ValidateContactInfo(PersonRegistrationDto dto, ValidationResult result)
        {
            ValidatePhoneNumbers(dto, result);
            ValidateEmailAddresses(dto, result);
            ValidatePhysicalAddresses(dto, result);
            ValidateAtLeastOneContactExists(dto, result);
        }

        private void ValidatePhoneNumbers(PersonRegistrationDto dto, ValidationResult result)
        {
            if (dto.PhoneNumbers == null) return;

            if (dto.PhoneNumbers.Count > MaxContactItemsPerType)
                result.AddError($"No se pueden registrar más de {MaxContactItemsPerType} números telefónicos.");

            foreach (var number in dto.PhoneNumbers)
            {
                if (string.IsNullOrWhiteSpace(number))
                    result.AddError("Un número telefónico no puede estar vacío.");
            }
        }

        private void ValidateEmailAddresses(PersonRegistrationDto dto, ValidationResult result)
        {
            if (dto.EmailAddresses == null) return;

            if (dto.EmailAddresses.Count > MaxContactItemsPerType)
                result.AddError($"No se pueden registrar más de {MaxContactItemsPerType} correos electrónicos.");

            foreach (var email in dto.EmailAddresses)
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    result.AddError("Un correo electrónico no puede estar vacío.");
                    continue;
                }

                if (!Regex.IsMatch(email, EmailPattern))
                    result.AddError($"El correo '{email}' no tiene un formato válido.");
            }
        }

        private void ValidatePhysicalAddresses(PersonRegistrationDto dto, ValidationResult result)
        {
            if (dto.PhysicalAddresses == null) return;

            if (dto.PhysicalAddresses.Count > MaxContactItemsPerType)
                result.AddError($"No se pueden registrar más de {MaxContactItemsPerType} direcciones.");

            foreach (var address in dto.PhysicalAddresses)
            {
                if (address == null || string.IsNullOrWhiteSpace(address.AddressLine))
                    result.AddError("La dirección física no puede estar vacía.");
            }
        }

        private void ValidateAtLeastOneContactExists(PersonRegistrationDto dto, ValidationResult result)
        {
            bool hasEmail = dto.EmailAddresses != null && dto.EmailAddresses.Count > 0;
            bool hasPhysicalAddress = dto.PhysicalAddresses != null && dto.PhysicalAddresses.Count > 0;

            if (!hasEmail && !hasPhysicalAddress)
                result.AddError("Debe registrarse al menos un correo electrónico o una dirección. ");
        }
    }
}
