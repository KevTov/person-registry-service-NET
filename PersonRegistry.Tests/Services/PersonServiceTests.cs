using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using PersonRegistry.Application.DTOs;
using PersonRegistry.Application.Services;
using PersonRegistry.Application.Validators;
using PersonRegistry.Domain.Entities;
using PersonRegistry.Domain.Interfaces;

namespace PersonRegistry.Tests.Services
{
    [TestClass]
    public class PersonServiceTests
    {
        private Mock<IPersonRepository> _repositoryMock;
        private PersonValidator _validator;
        private PersonService _personService;

        [TestInitialize]
        public void Setup()
        {
            _repositoryMock = new Mock<IPersonRepository>();
            _validator = new PersonValidator();
            _personService = new PersonService(_repositoryMock.Object, _validator);
        }

        [TestMethod]
        public void Register_WithValidData_CallsRepositoryRegister()
        {
            var dto = BuildValidDto();
            _repositoryMock.Setup(r => r.ExistsByDocumentId(dto.DocumentId)).Returns(false);

            var result = _personService.Register(dto);

            Assert.IsTrue(result.IsValid);
            _repositoryMock.Verify(r => r.Register(It.IsAny<Person>()), Times.Once);
        }

        [TestMethod]
        public void Register_WithDuplicateDocumentId_ReturnsError()
        {
            var dto = BuildValidDto();
            _repositoryMock.Setup(r => r.ExistsByDocumentId(dto.DocumentId)).Returns(true);

            var result = _personService.Register(dto);

            Assert.IsFalse(result.IsValid);
            _repositoryMock.Verify(r => r.Register(It.IsAny<Person>()), Times.Never);
            CollectionAssert.Contains(result.Errors as System.Collections.ICollection,
                $"Ya existe una persona registrada con el documento '{dto.DocumentId}'.");
        }

        [TestMethod]
        public void Register_WithInvalidData_DoesNotCallRepository()
        {
            var dto = BuildValidDto();
            dto.DocumentId = "";

            var result = _personService.Register(dto);

            Assert.IsFalse(result.IsValid);
            _repositoryMock.Verify(r => r.ExistsByDocumentId(It.IsAny<string>()), Times.Never);
            _repositoryMock.Verify(r => r.Register(It.IsAny<Person>()), Times.Never);
        }

        [TestMethod]
        public void Register_WithValidData_DoesNotCallRegisterWhenDocumentExists()
        {
            var dto = BuildValidDto();
            _repositoryMock.Setup(r => r.ExistsByDocumentId(dto.DocumentId)).Returns(true);

            _personService.Register(dto);

            _repositoryMock.Verify(r => r.Register(It.IsAny<Person>()), Times.Never);
        }

        [TestMethod]
        public void Register_WithMultipleValidationErrors_ReturnsAllErrors()
        {
            var dto = new PersonRegistrationDto
            {
                DocumentId = "",
                FirstNames = "",
                LastNames = "",
                DateOfBirth = default,
                EmailAddresses = new List<string>(),
                PhysicalAddresses = new List<PhysicalAddressDto>()
            };

            var result = _personService.Register(dto);

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Count > 1);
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
