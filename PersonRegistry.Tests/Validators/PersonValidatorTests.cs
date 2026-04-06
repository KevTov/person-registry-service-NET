using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PersonRegistry.Application.DTOs;
using PersonRegistry.Application.Validators;

namespace PersonRegistry.Tests.Validators
{
    [TestClass]
    public class PersonValidatorTests
    {
        private PersonValidator _validator;

        [TestInitialize]
        public void Setup()
        {
            _validator = new PersonValidator();
        }

        [TestMethod]
        public void Validate_WithValidData_ReturnsValidResult()
        {
            var dto = BuildValidDto();

            var result = _validator.Validate(dto);

            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void Validate_WithEmptyDocumentId_ReturnsError()
        {
            var dto = BuildValidDto();
            dto.DocumentId = "";

            var result = _validator.Validate(dto);

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.Errors as System.Collections.ICollection,
                "El documento de identidad es obligatorio.");
        }

        [TestMethod]
        public void Validate_WithNonAlphanumericDocumentId_ReturnsError()
        {
            var dto = BuildValidDto();
            dto.DocumentId = "CC-123 456";

            var result = _validator.Validate(dto);

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.Errors as System.Collections.ICollection,
                "El documento de identidad solo acepta caracteres alfanuméricos.");
        }

        [TestMethod]
        public void Validate_WithNumericFirstNames_ReturnsError()
        {
            var dto = BuildValidDto();
            dto.FirstNames = "Carlos123";

            var result = _validator.Validate(dto);

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.Errors as System.Collections.ICollection,
                "Los nombres solo aceptan letras del alfabeto latino.");
        }

        [TestMethod]
        public void Validate_WithFutureDateOfBirth_ReturnsError()
        {
            var dto = BuildValidDto();
            dto.DateOfBirth = DateTime.UtcNow.AddDays(1);

            var result = _validator.Validate(dto);

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.Errors as System.Collections.ICollection,
                "La fecha de nacimiento no puede ser una fecha futura.");
        }

        [TestMethod]
        public void Validate_WithMoreThanTwoPhoneNumbers_ReturnsError()
        {
            var dto = BuildValidDto();
            dto.PhoneNumbers = new List<string> { "111", "222", "333" };

            var result = _validator.Validate(dto);

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.Errors as System.Collections.ICollection,
                "No se pueden registrar más de 2 números telefónicos.");
        }

        [TestMethod]
        public void Validate_WithMoreThanTwoEmails_ReturnsError()
        {
            var dto = BuildValidDto();
            dto.EmailAddresses = new List<string>
            {
                "a@a.com", "b@b.com", "c@c.com"
            };

            var result = _validator.Validate(dto);

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.Errors as System.Collections.ICollection,
                "No se pueden registrar más de 2 correos electrónicos.");
        }

        [TestMethod]
        public void Validate_WithInvalidEmailFormat_ReturnsError()
        {
            var dto = BuildValidDto();
            dto.EmailAddresses = new List<string> { "correo-invalido" };

            var result = _validator.Validate(dto);

            Assert.IsFalse(result.IsValid);
        }

        [TestMethod]
        public void Validate_WithNoEmailAndNoPhysicalAddress_ReturnsError()
        {
            var dto = BuildValidDto();
            dto.EmailAddresses = new List<string>();
            dto.PhysicalAddresses = new List<PhysicalAddressDto>();

            var result = _validator.Validate(dto);

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.Errors as System.Collections.ICollection,
                "Debe registrarse al menos un correo electrónico o una dirección física.");
        }

        [TestMethod]
        public void Validate_WithOnlyPhysicalAddress_ReturnsValidResult()
        {
            var dto = BuildValidDto();
            dto.EmailAddresses = new List<string>();
            dto.PhysicalAddresses = new List<PhysicalAddressDto>
            {
                new PhysicalAddressDto { AddressLine = "Calle 100 # 15-20", City = "Bogotá" }
            };

            var result = _validator.Validate(dto);

            Assert.IsTrue(result.IsValid);
        }

        [TestMethod]
        public void Validate_WithLatinAccentedNames_ReturnsValidResult()
        {
            var dto = BuildValidDto();
            dto.FirstNames = "María José";
            dto.LastNames = "Muñoz Peñaranda";

            var result = _validator.Validate(dto);

            Assert.IsTrue(result.IsValid);
        }

        private PersonRegistrationDto BuildValidDto()
        {
            return new PersonRegistrationDto
            {
                DocumentId = "CC12345678",
                FirstNames = "Carlos Andrés",
                LastNames = "Rodríguez Peña",
                DateOfBirth = new DateTime(1990, 5, 15),
                PhoneNumbers = new List<string> { "3001234567" },
                EmailAddresses = new List<string> { "carlos@email.com" },
                PhysicalAddresses = new List<PhysicalAddressDto>()
            };
        }
    }
}
