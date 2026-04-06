# PersonRegistry Service (.NET Framework 4.8 / WCF)

## Tabla de Contenidos

- [Descripcion General](#descripcion-general)
- [Arquitectura del Sistema](#arquitectura-del-sistema)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Capa de Dominio (PersonRegistry.Domain)](#capa-de-dominio-personregistrydomain)
  - [Entidades](#entidades)
  - [Interfaces de Repositorio](#interfaces-de-repositorio)
- [Capa de Aplicacion (PersonRegistry.Application)](#capa-de-aplicacion-personregistryapplication)
  - [DTOs (Data Transfer Objects)](#dtos-data-transfer-objects)
  - [Servicio de Aplicacion](#servicio-de-aplicacion)
  - [Validadores](#validadores)
- [Capa de Infraestructura (PersonRegistry.Infrastructure)](#capa-de-infraestructura-personregistryinfrastructure)
  - [Repositorio SQL](#repositorio-sql)
- [Capa de Servicio WCF (PersonRegistry.Service)](#capa-de-servicio-wcf-personregistryservice)
  - [Contrato de Servicio](#contrato-de-servicio)
  - [Contratos de Datos](#contratos-de-datos)
  - [Faults (Manejo de Errores SOAP)](#faults-manejo-de-errores-soap)
  - [Implementacion del Servicio WCF](#implementacion-del-servicio-wcf)
- [Capa de Pruebas (PersonRegistry.Tests)](#capa-de-pruebas-personregistrytests)
  - [Pruebas del Validador](#pruebas-del-validador)
  - [Pruebas del Servicio de Aplicacion](#pruebas-del-servicio-de-aplicacion)
- [Modelo de Base de Datos](#modelo-de-base-de-datos)
  - [Esquema de Tablas](#esquema-de-tablas)
  - [Script de Creacion de Base de Datos](#script-de-creacion-de-base-de-datos)
- [Reglas de Negocio y Validaciones](#reglas-de-negocio-y-validaciones)
- [Configuracion y Despliegue](#configuracion-y-despliegue)
  - [Requisitos Previos](#requisitos-previos)
  - [Configuracion de la Cadena de Conexion](#configuracion-de-la-cadena-de-conexion)
  - [Configuracion WCF](#configuracion-wcf)
  - [Despliegue en IIS](#despliegue-en-iis)
- [Flujo de Ejecucion](#flujo-de-ejecucion)
- [Ejemplo de Consumo del Servicio](#ejemplo-de-consumo-del-servicio)
- [Dependencias del Proyecto](#dependencias-del-proyecto)
- [Guia de Contribucion](#guia-de-contribucion)

---

## Descripcion General

**PersonRegistry Service** es un servicio WCF (Windows Communication Foundation) desarrollado sobre .NET Framework 4.8, disenado para el registro y gestion de personas en un sistema centralizado. El servicio expone una operacion SOAP para registrar personas junto con su informacion de contacto asociada (numeros telefonicos, correos electronicos y direcciones fisicas).

El sistema implementa una arquitectura en capas (Layered Architecture) siguiendo los principios de Clean Architecture y Domain-Driven Design (DDD), garantizando la separacion de responsabilidades, la testabilidad y la mantenibilidad del codigo.

### Caracteristicas principales

- Registro de personas con validacion exhaustiva de datos de entrada.
- Soporte para multiples tipos de contacto: telefono, correo electronico y direccion fisica.
- Validacion de unicidad de documentos de identidad.
- Manejo estructurado de errores mediante `FaultException<T>` (SOAP Faults).
- Persistencia transaccional en SQL Server mediante ADO.NET puro.
- Cobertura de pruebas unitarias con MSTest y Moq.

---

## Arquitectura del Sistema

El proyecto sigue una **arquitectura en capas** con dependencias unidireccionales de afuera hacia adentro:

```
┌─────────────────────────────────────────────────────────────┐
│                PersonRegistry.Service (WCF)                 │
│         Capa de Presentacion / Punto de Entrada             │
│    Contratos SOAP, Mapeo Request/Response, Fault Handling   │
├─────────────────────────────────────────────────────────────┤
│              PersonRegistry.Application                     │
│                Capa de Aplicacion                           │
│      DTOs, Servicios de Aplicacion, Validadores             │
├─────────────────────────────────────────────────────────────┤
│                PersonRegistry.Domain                        │
│                  Capa de Dominio                            │
│         Entidades, Interfaces de Repositorio                │
├─────────────────────────────────────────────────────────────┤
│             PersonRegistry.Infrastructure                   │
│              Capa de Infraestructura                        │
│      Implementacion de Repositorios (SQL Server)            │
└─────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────┐
│                PersonRegistry.Tests                         │
│               Pruebas Unitarias                             │
│            MSTest + Moq (contra Application)                │
└─────────────────────────────────────────────────────────────┘
```

### Flujo de dependencias entre proyectos

```
PersonRegistry.Service
    ├── PersonRegistry.Application
    │       └── PersonRegistry.Domain
    ├── PersonRegistry.Domain
    └── PersonRegistry.Infrastructure
            └── PersonRegistry.Domain

PersonRegistry.Tests
    ├── PersonRegistry.Application
    └── PersonRegistry.Domain
```

---

## Estructura del Proyecto

```
PersonRegistry.slnx                          # Archivo de solucion (.slnx)
│
├── PersonRegistry.Domain/                   # Capa de Dominio
│   ├── Entities/
│   │   ├── Person.cs                        # Entidad raiz de agregado
│   │   ├── EmailAddress.cs                  # Entidad de correo electronico
│   │   ├── PhoneNumber.cs                   # Entidad de numero telefonico
│   │   └── PhysicalAddress.cs               # Entidad de direccion fisica
│   ├── Interfaces/
│   │   └── IPersonRepository.cs             # Contrato del repositorio
│   ├── Properties/
│   │   └── AssemblyInfo.cs
│   └── PersonRegistry.Domain.csproj
│
├── PersonRegistry.Application/              # Capa de Aplicacion
│   ├── DTOs/
│   │   ├── PersonRegistrationDto.cs         # DTO de registro de persona
│   │   └── PhysicalAddressDto.cs            # DTO de direccion fisica
│   ├── Services/
│   │   └── PersonService.cs                 # Servicio de aplicacion principal
│   ├── Validators/
│   │   ├── PersonValidator.cs               # Validador de reglas de negocio
│   │   └── ValidationResult.cs              # Resultado de validacion
│   ├── Properties/
│   │   └── AssemblyInfo.cs
│   └── PersonRegistry.Application.csproj
│
├── PersonRegistry.Infrastructure/           # Capa de Infraestructura
│   ├── Repositories/
│   │   └── SqlPersonRepository.cs           # Implementacion SQL Server
│   ├── Properties/
│   │   └── AssemblyInfo.cs
│   └── PersonRegistry.Infrastructure.csproj
│
├── PersonRegistry.Service/                  # Capa de Servicio WCF
│   ├── Contracts/
│   │   ├── IPersonRegistrationService.cs    # Contrato del servicio WCF
│   │   └── PersonRegistrationContracts.cs   # DataContracts (Request/Response)
│   ├── Faults/
│   │   └── PersonRegistrationFault.cs       # Fault contract para errores SOAP
│   ├── PersonRegistrationService.cs         # Implementacion del servicio WCF
│   ├── PersonRegistrationService.svc        # Archivo de activacion WCF
│   ├── Web.config                           # Configuracion principal
│   ├── Web.Debug.config                     # Transformacion para Debug
│   ├── Web.Release.config                   # Transformacion para Release
│   ├── Properties/
│   │   └── AssemblyInfo.cs
│   └── PersonRegistry.Service.csproj
│
├── PersonRegistry.Tests/                    # Pruebas Unitarias
│   ├── Services/
│   │   └── PersonServiceTests.cs            # Tests del PersonService
│   ├── Validators/
│   │   └── PersonValidatorTests.cs          # Tests del PersonValidator
│   ├── Properties/
│   │   └── AssemblyInfo.cs
│   ├── packages.config                      # Paquetes NuGet para tests
│   └── PersonRegistry.Tests.csproj
│
└── .gitignore
```

---

## Capa de Dominio (PersonRegistry.Domain)

La capa de dominio contiene las entidades de negocio y las interfaces que definen los contratos de persistencia. No tiene dependencias externas a frameworks de terceros; unicamente referencia ensamblados del BCL de .NET Framework.

### Entidades

#### `Person` (Entidad Raiz de Agregado)

Representa a una persona registrada en el sistema. Actua como la **raiz del agregado** que encapsula la informacion de contacto asociada.

**Namespace:** `PersonRegistry.Domain.Entities`

| Propiedad | Tipo | Acceso | Descripcion |
|---|---|---|---|
| `PersonId` | `int` | `get; private set` | Identificador unico generado por la base de datos (PK). |
| `DocumentId` | `string` | `get; private set` | Documento de identidad de la persona (unico en el sistema). |
| `FirstNames` | `string` | `get; private set` | Nombres de la persona. |
| `LastNames` | `string` | `get; private set` | Apellidos de la persona. |
| `DateOfBirth` | `DateTime` | `get; private set` | Fecha de nacimiento. |
| `CreatedAt` | `DateTime` | `get; private set` | Fecha de creacion del registro (UTC). |
| `PhoneNumbers` | `IReadOnlyList<PhoneNumber>` | `get` | Coleccion de numeros telefonicos (inmutable externamente). |
| `EmailAddresses` | `IReadOnlyList<EmailAddress>` | `get` | Coleccion de correos electronicos (inmutable externamente). |
| `PhysicalAddresses` | `IReadOnlyList<PhysicalAddress>` | `get` | Coleccion de direcciones fisicas (inmutable externamente). |

**Constructores:**

| Firma | Uso |
|---|---|
| `Person(string documentId, string firstNames, string lastNames, DateTime dateOfBirth)` | Creacion de una nueva persona. Asigna `CreatedAt = DateTime.UtcNow`. |
| `Person(int personId, string documentId, string firstNames, string lastNames, DateTime dateOfBirth, DateTime createdAt)` | Rehidratacion desde la base de datos (incluye `PersonId` y `CreatedAt`). |

**Metodos:**

| Metodo | Descripcion |
|---|---|
| `void AddPhoneNumber(PhoneNumber phoneNumber)` | Agrega un numero telefonico a la coleccion interna. |
| `void AddEmailAddress(EmailAddress emailAddress)` | Agrega un correo electronico a la coleccion interna. |
| `void AddPhysicalAddress(PhysicalAddress physicalAddress)` | Agrega una direccion fisica a la coleccion interna. |

**Patrones aplicados:**
- Encapsulacion fuerte: las listas internas son `List<T>` privadas expuestas como `IReadOnlyList<T>` via `.AsReadOnly()`.
- Los setters son `private set`, asegurando inmutabilidad desde fuera de la entidad.

---

#### `PhoneNumber`

Representa un numero telefonico asociado a una persona.

**Namespace:** `PersonRegistry.Domain.Entities`

| Propiedad | Tipo | Acceso | Descripcion |
|---|---|---|---|
| `PhoneNumberId` | `int` | `get; private set` | Identificador unico (PK). |
| `PersonId` | `int` | `get; private set` | FK hacia `Person`. |
| `Number` | `string` | `get; private set` | Numero telefonico. |
| `CreatedAt` | `DateTime` | `get; private set` | Fecha de creacion (UTC). |

**Constructores:**

| Firma | Uso |
|---|---|
| `PhoneNumber(string number)` | Creacion de un nuevo registro. |
| `PhoneNumber(int phoneNumberId, int personId, string number, DateTime createdAt)` | Rehidratacion desde BD. |

---

#### `EmailAddress`

Representa un correo electronico asociado a una persona.

**Namespace:** `PersonRegistry.Domain.Entities`

| Propiedad | Tipo | Acceso | Descripcion |
|---|---|---|---|
| `EmailAddressId` | `int` | `get; private set` | Identificador unico (PK). |
| `PersonId` | `int` | `get; private set` | FK hacia `Person`. |
| `Address` | `string` | `get; private set` | Direccion de correo electronico. |
| `CreatedAt` | `DateTime` | `get; private set` | Fecha de creacion (UTC). |

**Constructores:**

| Firma | Uso |
|---|---|
| `EmailAddress(string address)` | Creacion de un nuevo registro. |
| `EmailAddress(int emailAddressId, int personId, string address, DateTime createdAt)` | Rehidratacion desde BD. |

---

#### `PhysicalAddress`

Representa una direccion fisica asociada a una persona.

**Namespace:** `PersonRegistry.Domain.Entities`

| Propiedad | Tipo | Acceso | Descripcion |
|---|---|---|---|
| `PhysicalAddressId` | `int` | `get; private set` | Identificador unico (PK). |
| `PersonId` | `int` | `get; private set` | FK hacia `Person`. |
| `AddressLine` | `string` | `get; private set` | Linea principal de la direccion. |
| `City` | `string` | `get; private set` | Ciudad. |
| `State` | `string` | `get; private set` | Estado/Departamento/Provincia. |
| `Country` | `string` | `get; private set` | Pais. |
| `CreatedAt` | `DateTime` | `get; private set` | Fecha de creacion (UTC). |

**Constructores:**

| Firma | Uso |
|---|---|
| `PhysicalAddress(string addressLine, string city, string state, string country)` | Creacion de un nuevo registro. |
| `PhysicalAddress(int physicalAddressId, int personId, string addressLine, string city, string state, string country, DateTime createdAt)` | Rehidratacion desde BD. |

---

### Interfaces de Repositorio

#### `IPersonRepository`

Define el contrato de persistencia para la entidad `Person`. Es implementada por `SqlPersonRepository` en la capa de infraestructura.

**Namespace:** `PersonRegistry.Domain.Interfaces`

| Metodo | Retorno | Descripcion |
|---|---|---|
| `ExistsByDocumentId(string documentId)` | `bool` | Verifica si ya existe una persona con el documento de identidad indicado. |
| `Register(Person person)` | `void` | Registra una nueva persona junto con toda su informacion de contacto. |

---

## Capa de Aplicacion (PersonRegistry.Application)

La capa de aplicacion orquesta los casos de uso del sistema. Contiene los DTOs de entrada, la logica de validacion y el servicio de aplicacion que coordina el flujo de registro.

**Dependencias del proyecto:** `PersonRegistry.Domain`

### DTOs (Data Transfer Objects)

#### `PersonRegistrationDto`

DTO principal para transportar los datos de registro de una persona desde la capa de servicio hacia la capa de aplicacion.

**Namespace:** `PersonRegistry.Application.DTOs`

| Propiedad | Tipo | Descripcion |
|---|---|---|
| `DocumentId` | `string` | Documento de identidad. |
| `FirstNames` | `string` | Nombres de la persona. |
| `LastNames` | `string` | Apellidos de la persona. |
| `DateOfBirth` | `DateTime` | Fecha de nacimiento. |
| `PhoneNumbers` | `List<string>` | Lista de numeros telefonicos. |
| `EmailAddresses` | `List<string>` | Lista de correos electronicos. |
| `PhysicalAddresses` | `List<PhysicalAddressDto>` | Lista de direcciones fisicas. |

El constructor inicializa las listas como colecciones vacias para evitar `NullReferenceException`.

---

#### `PhysicalAddressDto`

DTO para transportar la informacion de una direccion fisica.

**Namespace:** `PersonRegistry.Application.DTOs`

| Propiedad | Tipo | Descripcion |
|---|---|---|
| `AddressLine` | `string` | Linea principal de la direccion. |
| `City` | `string` | Ciudad. |
| `State` | `string` | Estado/Departamento. |
| `Country` | `string` | Pais. |

---

### Servicio de Aplicacion

#### `PersonService`

Servicio de aplicacion que orquesta el caso de uso de registro de personas. Coordina la validacion de datos, la verificacion de duplicados y la persistencia.

**Namespace:** `PersonRegistry.Application.Services`

**Dependencias inyectadas (via constructor):**
- `IPersonRepository _personRepository` - Abstraccion del repositorio de personas.
- `PersonValidator _validator` - Validador de reglas de negocio.

**Metodos publicos:**

| Metodo | Retorno | Descripcion |
|---|---|---|
| `Register(PersonRegistrationDto dto)` | `ValidationResult` | Ejecuta el flujo completo de registro de una persona. |

**Flujo de `Register`:**

1. Ejecuta la validacion del DTO mediante `PersonValidator.Validate(dto)`.
2. Si la validacion falla (`!IsValid`), retorna inmediatamente el resultado con los errores.
3. Verifica unicidad del `DocumentId` consultando el repositorio con `ExistsByDocumentId`.
4. Si el documento ya existe, agrega un error al resultado y lo retorna.
5. Construye la entidad `Person` a partir del DTO mediante el metodo privado `BuildPerson`.
6. Invoca `_personRepository.Register(person)` para persistir la entidad.
7. Retorna el resultado de validacion exitoso.

**Metodos privados:**

| Metodo | Retorno | Descripcion |
|---|---|---|
| `BuildPerson(PersonRegistrationDto dto)` | `Person` | Mapea el DTO a la entidad de dominio `Person`, incluyendo sus colecciones de contacto. |

---

### Validadores

#### `PersonValidator`

Clase responsable de aplicar todas las reglas de validacion sobre el DTO de registro. Implementa validaciones de campos requeridos, formatos y restricciones de negocio.

**Namespace:** `PersonRegistry.Application.Validators`

**Constantes:**

| Constante | Valor | Descripcion |
|---|---|---|
| `MaxContactItemsPerType` | `2` | Limite maximo de elementos por tipo de contacto. |
| `LatinAlphabetPattern` | `^[a-zA-ZaeiouAEIOUuUNn\s]+$` | Regex para nombres con caracteres del alfabeto latino (incluye acentos y enie). |
| `AlphanumericPattern` | `^[a-zA-Z0-9]+$` | Regex para validar documentos alfanumericos. |
| `EmailPattern` | `^[^@\s]+@[^@\s]+\.[^@\s]+$` | Regex basica para validacion de correo electronico. |

**Metodo publico:**

| Metodo | Retorno | Descripcion |
|---|---|---|
| `Validate(PersonRegistrationDto dto)` | `ValidationResult` | Ejecuta todas las validaciones y retorna el resultado acumulado. |

**Metodos privados de validacion:**

| Metodo | Validaciones que realiza |
|---|---|
| `ValidateRequiredFields` | - `DocumentId` no puede ser vacio ni nulo. |
|  | - `FirstNames` no puede ser vacio ni nulo. |
|  | - `LastNames` no puede ser vacio ni nulo. |
|  | - `DateOfBirth` no puede ser `default(DateTime)`. |
|  | - `DateOfBirth` no puede ser una fecha futura. |
| `ValidateFieldFormats` | - `DocumentId` debe cumplir el patron alfanumerico. |
|  | - `FirstNames` debe cumplir el patron del alfabeto latino. |
|  | - `LastNames` debe cumplir el patron del alfabeto latino. |
| `ValidateContactInfo` | Orquesta las sub-validaciones de contacto. |
| `ValidatePhoneNumbers` | - Maximo 2 numeros telefonicos. |
|  | - Ningun numero puede estar vacio. |
| `ValidateEmailAddresses` | - Maximo 2 correos electronicos. |
|  | - Ningun correo puede estar vacio. |
|  | - Cada correo debe tener formato valido. |
| `ValidatePhysicalAddresses` | - Maximo 2 direcciones fisicas. |
|  | - La linea de direccion (`AddressLine`) no puede estar vacia. |
| `ValidateAtLeastOneContactExists` | - Debe existir al menos un correo electronico **o** una direccion fisica. |

---

#### `ValidationResult`

Clase que encapsula el resultado de un proceso de validacion, acumulando errores.

**Namespace:** `PersonRegistry.Application.Validators`

| Propiedad | Tipo | Descripcion |
|---|---|---|
| `IsValid` | `bool` | `true` si no hay errores; se evalua como `!_errors.Any()`. |
| `Errors` | `IReadOnlyList<string>` | Lista de errores de validacion (inmutable externamente). |

| Metodo | Descripcion |
|---|---|
| `AddError(string error)` | Agrega un mensaje de error a la lista interna. |

---

## Capa de Infraestructura (PersonRegistry.Infrastructure)

La capa de infraestructura implementa los contratos definidos en la capa de dominio, proporcionando acceso a la base de datos SQL Server mediante ADO.NET puro.

**Dependencias del proyecto:** `PersonRegistry.Domain`

### Repositorio SQL

#### `SqlPersonRepository`

Implementacion concreta de `IPersonRepository` que persiste datos en SQL Server utilizando `System.Data.SqlClient` (ADO.NET).

**Namespace:** `PersonRegistry.Infrastructure.Repositories`

**Cadena de conexion:** Se obtiene desde `ConfigurationManager.ConnectionStrings["PersonRegistryConnection"]` definida en `Web.config`.

**Metodos publicos:**

| Metodo | Descripcion |
|---|---|
| `ExistsByDocumentId(string documentId)` | Ejecuta `SELECT COUNT(1) FROM registry.Persons WHERE DocumentId = @DocumentId` con parametros tipados para prevenir SQL Injection. |
| `Register(Person person)` | Registra la persona y toda su informacion de contacto dentro de una **transaccion explicita**. Si alguna insercion falla, ejecuta `Rollback`. |

**Metodos privados de insercion:**

| Metodo | Tabla destino | Descripcion |
|---|---|---|
| `InsertPerson` | `registry.Persons` | Inserta la persona y retorna el `PersonId` generado via `SCOPE_IDENTITY()`. |
| `InsertPhoneNumbers` | `registry.PhoneNumbers` | Inserta cada numero telefonico asociado al `PersonId`. |
| `InsertEmailAddresses` | `registry.EmailAddresses` | Inserta cada correo electronico asociado al `PersonId`. |
| `InsertPhysicalAddresses` | `registry.PhysicalAddresses` | Inserta cada direccion fisica. Campos `City`, `State` y `Country` aceptan `NULL` via `DBNull.Value`. |

**Caracteristicas de seguridad y robustez:**
- Uso exclusivo de **parametros tipados** (`SqlDbType`) para prevenir SQL Injection.
- Transacciones explicitas con `BEGIN TRANSACTION` / `COMMIT` / `ROLLBACK` para garantizar atomicidad.
- Patron `using` para liberacion determinista de conexiones y comandos.

---

## Capa de Servicio WCF (PersonRegistry.Service)

La capa de servicio expone la funcionalidad del sistema como un servicio WCF (SOAP) hospedado en IIS. Es el punto de entrada HTTP del sistema.

**Dependencias del proyecto:** `PersonRegistry.Application`, `PersonRegistry.Domain`, `PersonRegistry.Infrastructure`

### Contrato de Servicio

#### `IPersonRegistrationService`

Define el contrato WCF del servicio. Decorado con los atributos estandar de WCF.

**Namespace:** `PersonRegistry.Service.Contracts`

```csharp
[ServiceContract]
public interface IPersonRegistrationService
{
    [OperationContract]
    [FaultContract(typeof(PersonRegistrationFault))]
    PersonRegistrationResponse RegisterPerson(PersonRegistrationRequest request);
}
```

| Atributo | Descripcion |
|---|---|
| `[ServiceContract]` | Marca la interfaz como un contrato de servicio WCF. |
| `[OperationContract]` | Expone el metodo como una operacion SOAP invocable por clientes. |
| `[FaultContract(typeof(PersonRegistrationFault))]` | Declara el tipo de fault personalizado para errores estructurados. |

---

### Contratos de Datos

#### `PersonRegistrationRequest`

Contrato de datos SOAP para la solicitud de registro.

**Namespace:** `PersonRegistry.Service.Contracts`

| Propiedad | Tipo | Atributo | Descripcion |
|---|---|---|---|
| `DocumentId` | `string` | `[DataMember]` | Documento de identidad. |
| `FirstNames` | `string` | `[DataMember]` | Nombres. |
| `LastNames` | `string` | `[DataMember]` | Apellidos. |
| `DateOfBirth` | `DateTime` | `[DataMember]` | Fecha de nacimiento. |
| `PhoneNumbers` | `List<string>` | `[DataMember]` | Numeros telefonicos. |
| `EmailAddresses` | `List<string>` | `[DataMember]` | Correos electronicos. |
| `PhysicalAddresses` | `List<PhysicalAddressRequest>` | `[DataMember]` | Direcciones fisicas. |

#### `PhysicalAddressRequest`

| Propiedad | Tipo | Atributo | Descripcion |
|---|---|---|---|
| `AddressLine` | `string` | `[DataMember]` | Linea de direccion. |
| `City` | `string` | `[DataMember]` | Ciudad. |
| `State` | `string` | `[DataMember]` | Estado/Departamento. |
| `Country` | `string` | `[DataMember]` | Pais. |

#### `PersonRegistrationResponse`

| Propiedad | Tipo | Atributo | Descripcion |
|---|---|---|---|
| `Success` | `bool` | `[DataMember]` | Indica si la operacion fue exitosa. |
| `Message` | `string` | `[DataMember]` | Mensaje descriptivo del resultado. |

---

### Faults (Manejo de Errores SOAP)

#### `PersonRegistrationFault`

Contrato de datos para faults SOAP personalizados. Permite transmitir errores de validacion de manera estructurada al cliente.

**Namespace:** `PersonRegistry.Service.Faults`

| Propiedad | Tipo | Descripcion |
|---|---|---|
| `Message` | `string` | Mensaje general del error. |
| `ValidationErrors` | `List<string>` | Lista detallada de errores de validacion. |

---

### Implementacion del Servicio WCF

#### `PersonRegistrationService`

Clase que implementa `IPersonRegistrationService` y actua como el punto de entrada del servicio WCF.

**Namespace:** `PersonRegistry.Service`

**Composicion de dependencias (Constructor):**

```csharp
public PersonRegistrationService()
{
    _personService = new PersonService(
        new SqlPersonRepository(),
        new PersonValidator());
}
```

> **Nota:** Las dependencias se resuelven manualmente en el constructor (Poor Man's DI). En un escenario de produccion mas avanzado, se recomienda integrar un contenedor de IoC como Unity, Autofac o Ninject con `ServiceHostFactory` personalizado.

**Flujo de `RegisterPerson`:**

1. Verifica que el `request` no sea `null`. Si lo es, lanza `FaultException<PersonRegistrationFault>`.
2. Mapea el `PersonRegistrationRequest` a `PersonRegistrationDto` mediante `MapRequestToDto`.
3. Invoca `PersonService.Register(dto)`.
4. Si el resultado contiene errores de validacion, lanza `FaultException<PersonRegistrationFault>` con la lista de errores.
5. Si la operacion es exitosa, retorna un `PersonRegistrationResponse` con `Success = true`.

**Archivo `.svc`:**

```xml
<%@ ServiceHost Language="C#" Debug="true"
    Service="PersonRegistry.Service.PersonRegistrationService"
    CodeBehind="PersonRegistrationService.cs" %>
```

---

## Capa de Pruebas (PersonRegistry.Tests)

El proyecto de pruebas utiliza **MSTest** como framework de testing y **Moq** para la creacion de mocks. Las pruebas estan organizadas por capa y clase bajo prueba.

**Dependencias de testing (NuGet):**

| Paquete | Version | Proposito |
|---|---|---|
| `MSTest.TestFramework` | 2.2.10 | Framework de aserciones y decoradores de test. |
| `MSTest.TestAdapter` | 2.2.10 | Adaptador para ejecucion de tests en Visual Studio. |
| `Microsoft.NET.Test.Sdk` | 17.5.0 | SDK base para test runners. |
| `Moq` | 4.20.72 | Creacion de mocks y stubs. |
| `Castle.Core` | 5.1.1 | Dependencia runtime de Moq (generacion de proxies dinamicos). |
| `Microsoft.CodeCoverage` | 17.5.0 | Cobertura de codigo. |

### Pruebas del Validador

**Clase:** `PersonValidatorTests`  
**Ubicacion:** `PersonRegistry.Tests/Validators/PersonValidatorTests.cs`

| Test | Descripcion | Resultado esperado |
|---|---|---|
| `Validate_WithValidData_ReturnsValidResult` | Datos completamente validos. | `IsValid = true` |
| `Validate_WithEmptyDocumentId_ReturnsError` | `DocumentId` vacio. | Error: "El documento de identidad es obligatorio." |
| `Validate_WithNonAlphanumericDocumentId_ReturnsError` | `DocumentId` con caracteres especiales. | Error: "El documento de identidad solo acepta caracteres alfanumericos." |
| `Validate_WithNumericFirstNames_ReturnsError` | `FirstNames` con numeros. | Error: "Los nombres solo aceptan letras del alfabeto." |
| `Validate_WithFutureDateOfBirth_ReturnsError` | Fecha de nacimiento futura. | Error: "La fecha de nacimiento no puede ser una fecha futura." |
| `Validate_WithMoreThanTwoPhoneNumbers_ReturnsError` | 3 numeros telefonicos. | Error: "No se pueden registrar mas de 2 numeros telefonicos." |
| `Validate_WithMoreThanTwoEmails_ReturnsError` | 3 correos electronicos. | Error: "No se pueden registrar mas de 2 correos electronicos." |
| `Validate_WithInvalidEmailFormat_ReturnsError` | Email sin formato valido. | `IsValid = false` |
| `Validate_WithNoEmailAndNoPhysicalAddress_ReturnsError` | Sin correo ni direccion. | Error: "Debe registrarse al menos un correo electronico o una direccion." |
| `Validate_WithOnlyPhysicalAddress_ReturnsValidResult` | Solo direccion fisica, sin email. | `IsValid = true` |
| `Validate_WithLatinAccentedNames_ReturnsValidResult` | Nombres con acentos y enie. | `IsValid = true` |

### Pruebas del Servicio de Aplicacion

**Clase:** `PersonServiceTests`  
**Ubicacion:** `PersonRegistry.Tests/Services/PersonServiceTests.cs`

| Test | Descripcion | Resultado esperado |
|---|---|---|
| `Register_WithValidData_CallsRepositoryRegister` | Datos validos, documento no existente. | `IsValid = true`, `Register` invocado 1 vez. |
| `Register_WithDuplicateDocumentId_ReturnsError` | Documento ya registrado. | Error de duplicado, `Register` nunca invocado. |
| `Register_WithInvalidData_DoesNotCallRepository` | `DocumentId` vacio. | Validacion falla, repositorio no consultado. |
| `Register_WithValidData_DoesNotCallRegisterWhenDocumentExists` | Documento ya existe. | `Register` nunca invocado. |
| `Register_WithMultipleValidationErrors_ReturnsAllErrors` | Multiples campos vacios/invalidos. | Multiples errores acumulados (`Errors.Count > 1`). |

**Patron de pruebas:** Arrange-Act-Assert (AAA) con `[TestInitialize]` para configuracion comun.

**Datos de prueba:**

```csharp
// Objeto valido usado como base en todos los tests
new PersonRegistrationDto
{
    DocumentId = "CC12345678",
    FirstNames = "Carlos Andres",
    LastNames = "Rodriguez Pena",
    DateOfBirth = new DateTime(1990, 5, 15),
    PhoneNumbers = new List<string> { "3001234567" },
    EmailAddresses = new List<string> { "carlos@email.com" },
    PhysicalAddresses = new List<PhysicalAddressDto>()
};
```

---

## Modelo de Base de Datos

### Esquema de Tablas

Todas las tablas residen bajo el esquema `registry` en una base de datos SQL Server llamada `PersonRegistry`.

```
┌──────────────────────────────┐
│       registry.Persons       │
├──────────────────────────────┤
│ PersonId (PK, IDENTITY)      │
│ DocumentId (NVARCHAR(50))    │  UNIQUE
│ FirstNames (NVARCHAR(150))   │
│ LastNames (NVARCHAR(150))    │
│ DateOfBirth (DATE)           │
│ CreatedAt (DATETIME, DEFAULT)│
└──────────┬───────────────────┘
           │ 1
           │
     ┌─────┼──────────────────┐
     │     │                  │
     ▼ N   ▼ N               ▼ N
┌──────────────┐ ┌────────────────┐ ┌─────────────────────┐
│ registry.    │ │ registry.      │ │ registry.           │
│ PhoneNumbers │ │ EmailAddresses │ │ PhysicalAddresses   │
├──────────────┤ ├────────────────┤ ├─────────────────────┤
│ PhoneNumberId│ │ EmailAddressId │ │ PhysicalAddressId   │
│ (PK,IDENTITY)│ │ (PK,IDENTITY) │ │ (PK,IDENTITY)       │
│ PersonId(FK) │ │ PersonId (FK)  │ │ PersonId (FK)       │
│ Number       │ │ Address        │ │ AddressLine         │
│ (NVARCHAR 20)│ │ (NVARCHAR 255) │ │ (NVARCHAR 500)      │
│ CreatedAt    │ │ CreatedAt      │ │ City (NVARCHAR 100) │
│ (DATETIME)   │ │ (DATETIME)     │ │ State (NVARCHAR 100)│
└──────────────┘ └────────────────┘ │ Country(NVARCHAR100)│
                                    │ CreatedAt(DATETIME) │
                                    └─────────────────────┘
```

### Script de Creacion de Base de Datos

```sql
-- Crear la base de datos
CREATE DATABASE PersonRegistry;
GO

USE PersonRegistry;
GO

-- Crear el esquema
CREATE SCHEMA registry;
GO

-- Tabla de Personas
CREATE TABLE registry.Persons (
    PersonId      INT IDENTITY(1,1) PRIMARY KEY,
    DocumentId    NVARCHAR(50)  NOT NULL UNIQUE,
    FirstNames    NVARCHAR(150) NOT NULL,
    LastNames     NVARCHAR(150) NOT NULL,
    DateOfBirth   DATE          NOT NULL,
    CreatedAt     DATETIME      NOT NULL DEFAULT GETUTCDATE()
);
GO

-- Tabla de Numeros Telefonicos
CREATE TABLE registry.PhoneNumbers (
    PhoneNumberId INT IDENTITY(1,1) PRIMARY KEY,
    PersonId      INT           NOT NULL,
    Number        NVARCHAR(20)  NOT NULL,
    CreatedAt     DATETIME      NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_PhoneNumbers_Persons
        FOREIGN KEY (PersonId) REFERENCES registry.Persons(PersonId)
        ON DELETE CASCADE
);
GO

-- Tabla de Correos Electronicos
CREATE TABLE registry.EmailAddresses (
    EmailAddressId INT IDENTITY(1,1) PRIMARY KEY,
    PersonId       INT            NOT NULL,
    Address        NVARCHAR(255)  NOT NULL,
    CreatedAt      DATETIME       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_EmailAddresses_Persons
        FOREIGN KEY (PersonId) REFERENCES registry.Persons(PersonId)
        ON DELETE CASCADE
);
GO

-- Tabla de Direcciones Fisicas
CREATE TABLE registry.PhysicalAddresses (
    PhysicalAddressId INT IDENTITY(1,1) PRIMARY KEY,
    PersonId          INT            NOT NULL,
    AddressLine       NVARCHAR(500)  NOT NULL,
    City              NVARCHAR(100)  NULL,
    State             NVARCHAR(100)  NULL,
    Country           NVARCHAR(100)  NULL,
    CreatedAt         DATETIME       NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_PhysicalAddresses_Persons
        FOREIGN KEY (PersonId) REFERENCES registry.Persons(PersonId)
        ON DELETE CASCADE
);
GO

-- Indices recomendados
CREATE INDEX IX_PhoneNumbers_PersonId ON registry.PhoneNumbers(PersonId);
CREATE INDEX IX_EmailAddresses_PersonId ON registry.EmailAddresses(PersonId);
CREATE INDEX IX_PhysicalAddresses_PersonId ON registry.PhysicalAddresses(PersonId);
GO
```

---

## Reglas de Negocio y Validaciones

A continuacion se resumen todas las reglas de negocio implementadas en el sistema:

### Campos obligatorios

| Campo | Regla | Mensaje de error |
|---|---|---|
| `DocumentId` | No puede ser vacio ni nulo. | "El documento de identidad es obligatorio." |
| `FirstNames` | No puede ser vacio ni nulo. | "Los nombres son obligatorios." |
| `LastNames` | No puede ser vacio ni nulo. | "Los apellidos son obligatorios." |
| `DateOfBirth` | No puede ser `default(DateTime)`. | "La fecha de nacimiento es obligatoria." |
| `DateOfBirth` | No puede ser una fecha futura. | "La fecha de nacimiento no puede ser una fecha futura." |

### Formato de campos

| Campo | Regla | Mensaje de error |
|---|---|---|
| `DocumentId` | Solo caracteres alfanumericos (`a-zA-Z0-9`). | "El documento de identidad solo acepta caracteres alfanumericos." |
| `FirstNames` | Solo letras del alfabeto latino (incluye tildes y enie). | "Los nombres solo aceptan letras del alfabeto." |
| `LastNames` | Solo letras del alfabeto latino (incluye tildes y enie). | "Los apellidos solo aceptan letras del alfabeto." |

### Restricciones de contacto

| Regla | Mensaje de error |
|---|---|
| Maximo 2 numeros telefonicos. | "No se pueden registrar mas de 2 numeros telefonicos." |
| Ningun numero telefonico puede estar vacio. | "Un numero telefonico no puede estar vacio." |
| Maximo 2 correos electronicos. | "No se pueden registrar mas de 2 correos electronicos." |
| Ningun correo puede estar vacio. | "Un correo electronico no puede estar vacio." |
| Cada correo debe tener formato valido. | "El correo '{email}' no tiene un formato valido." |
| Maximo 2 direcciones fisicas. | "No se pueden registrar mas de 2 direcciones." |
| `AddressLine` de la direccion no puede estar vacia. | "La direccion fisica no puede estar vacia." |
| Debe existir al menos 1 correo electronico **o** 1 direccion fisica. | "Debe registrarse al menos un correo electronico o una direccion." |

### Unicidad

| Regla | Mensaje de error |
|---|---|
| No pueden existir dos personas con el mismo `DocumentId`. | "Ya existe una persona registrada con el documento '{documentId}'." |

---

## Configuracion y Despliegue

### Requisitos Previos

| Componente | Version minima | Descripcion |
|---|---|---|
| .NET Framework | 4.8 | Runtime y SDK de desarrollo. |
| Visual Studio | 2019+ | IDE recomendado (con carga de trabajo ASP.NET y WCF). |
| SQL Server | 2016+ | Motor de base de datos (Express, Standard o Developer). |
| IIS | 10.0 | Servidor web para hospedar el servicio WCF. |
| IIS Express | (incluido en VS) | Servidor de desarrollo local. |

### Configuracion de la Cadena de Conexion

La cadena de conexion se define en `PersonRegistry.Service/Web.config`:

```xml
<connectionStrings>
    <add name="PersonRegistryConnection"
         connectionString="Data Source=localhost;Initial Catalog=PersonRegistry;Integrated Security=True;"
         providerName="System.Data.SqlClient" />
</connectionStrings>
```

| Parametro | Valor por defecto | Descripcion |
|---|---|---|
| `Data Source` | `localhost` | Servidor SQL Server. |
| `Initial Catalog` | `PersonRegistry` | Nombre de la base de datos. |
| `Integrated Security` | `True` | Usa autenticacion Windows. Cambiar a `User ID=...;Password=...` para autenticacion SQL. |

### Configuracion WCF

La configuracion de comportamientos WCF se encuentra en `Web.config`:

```xml
<system.serviceModel>
    <behaviors>
        <serviceBehaviors>
            <behavior>
                <serviceMetadata httpGetEnabled="true" httpsGetEnabled="true"/>
                <serviceDebug includeExceptionDetailInFaults="false"/>
            </behavior>
        </serviceBehaviors>
    </behaviors>
    <protocolMapping>
        <add binding="basicHttpsBinding" scheme="https" />
    </protocolMapping>
    <serviceHostingEnvironment
        aspNetCompatibilityEnabled="true"
        multipleSiteBindingsEnabled="true" />
</system.serviceModel>
```

| Configuracion | Valor | Notas |
|---|---|---|
| `serviceMetadata httpGetEnabled` | `true` | Habilita la publicacion de WSDL via HTTP GET. **Desactivar en produccion** si no se requiere descubrimiento. |
| `serviceDebug includeExceptionDetailInFaults` | `false` | En produccion debe mantenerse en `false`. Cambiar a `true` solo para depuracion local. |
| `basicHttpsBinding` | Esquema `https` | Enlace predeterminado para comunicacion segura. |
| `aspNetCompatibilityEnabled` | `true` | Permite integracion con el pipeline de ASP.NET. |

### Despliegue en IIS

1. **Crear la base de datos:** Ejecutar el script SQL de la seccion [Script de Creacion de Base de Datos](#script-de-creacion-de-base-de-datos).
2. **Compilar la solucion:** `Build > Build Solution` en Visual Studio o `msbuild PersonRegistry.slnx /p:Configuration=Release`.
3. **Publicar el proyecto `PersonRegistry.Service`:** Click derecho sobre el proyecto > `Publish` > Seleccionar perfil de publicacion (File System, Web Deploy, etc.).
4. **Crear un sitio o aplicacion en IIS:**
   - Application Pool: .NET Framework 4.8, Pipeline integrado.
   - Apuntar el directorio fisico a la carpeta publicada.
5. **Configurar la cadena de conexion** en el `Web.config` del sitio desplegado segun el entorno.
6. **Verificar la URL del servicio:** Navegar a `http://<servidor>/PersonRegistrationService.svc` para verificar que el WSDL se genera correctamente.

---

## Flujo de Ejecucion

El siguiente diagrama muestra el flujo completo de una solicitud de registro:

```
  Cliente SOAP
      │
      │  PersonRegistrationRequest (SOAP/XML)
      ▼
┌─────────────────────────────────────────────┐
│  PersonRegistrationService.RegisterPerson() │  ◄── Capa WCF
│  - Valida request != null                   │
│  - MapRequestToDto()                        │
└─────────────┬───────────────────────────────┘
              │ PersonRegistrationDto
              ▼
┌─────────────────────────────────────────────┐
│  PersonService.Register(dto)                │  ◄── Capa Aplicacion
│  - PersonValidator.Validate(dto)            │
│  - repository.ExistsByDocumentId()          │
│  - BuildPerson(dto)                         │
│  - repository.Register(person)              │
└──────┬──────────────┬───────────────────────┘
       │              │
       │ Validacion   │ Persistencia
       ▼              ▼
┌──────────────┐  ┌───────────────────────────┐
│ PersonValid. │  │ SqlPersonRepository       │  ◄── Capa Infraestructura
│ .Validate()  │  │  BEGIN TRANSACTION        │
│              │  │  INSERT Persons           │
│ Retorna      │  │  INSERT PhoneNumbers      │
│ Validation   │  │  INSERT EmailAddresses    │
│ Result       │  │  INSERT PhysicalAddresses │
│              │  │  COMMIT                   │
└──────────────┘  └───────────────────────────┘
                          │
                          ▼
                  ┌───────────────┐
                  │  SQL Server   │
                  │  PersonRegistry│
                  │  (schema:     │
                  │   registry)   │
                  └───────────────┘
```

---

## Ejemplo de Consumo del Servicio

### Desde un cliente .NET (C#)

```csharp
// 1. Agregar referencia de servicio en Visual Studio:
//    Click derecho en References > Add Service Reference
//    URL: http://<servidor>/PersonRegistrationService.svc

using (var client = new PersonRegistrationServiceClient())
{
    var request = new PersonRegistrationRequest
    {
        DocumentId = "CC98765432",
        FirstNames = "Maria Jose",
        LastNames = "Lopez Garcia",
        DateOfBirth = new DateTime(1985, 3, 20),
        PhoneNumbers = new List<string> { "3109876543" },
        EmailAddresses = new List<string> { "maria.jose@correo.com" },
        PhysicalAddresses = new List<PhysicalAddressRequest>
        {
            new PhysicalAddressRequest
            {
                AddressLine = "Carrera 45 # 12-30",
                City = "Bogota",
                State = "Cundinamarca",
                Country = "Colombia"
            }
        }
    };

    try
    {
        var response = client.RegisterPerson(request);
        Console.WriteLine($"Exito: {response.Success} - {response.Message}");
    }
    catch (FaultException<PersonRegistrationFault> ex)
    {
        Console.WriteLine($"Error: {ex.Detail.Message}");
        foreach (var error in ex.Detail.ValidationErrors)
            Console.WriteLine($"  - {error}");
    }
}
```

### Solicitud SOAP (XML crudo)

```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
  <s:Body>
    <RegisterPerson xmlns="http://tempuri.org/">
      <request xmlns:d4p1="http://schemas.datacontract.org/2004/07/PersonRegistry.Service.Contracts"
               xmlns:i="http://www.w3.org/2001/XMLSchema-instance">
        <d4p1:DocumentId>CC98765432</d4p1:DocumentId>
        <d4p1:FirstNames>Maria Jose</d4p1:FirstNames>
        <d4p1:LastNames>Lopez Garcia</d4p1:LastNames>
        <d4p1:DateOfBirth>1985-03-20T00:00:00</d4p1:DateOfBirth>
        <d4p1:PhoneNumbers>
          <d5p1:string xmlns:d5p1="http://schemas.microsoft.com/2003/10/Serialization/Arrays">3109876543</d5p1:string>
        </d4p1:PhoneNumbers>
        <d4p1:EmailAddresses>
          <d5p1:string xmlns:d5p1="http://schemas.microsoft.com/2003/10/Serialization/Arrays">maria.jose@correo.com</d5p1:string>
        </d4p1:EmailAddresses>
        <d4p1:PhysicalAddresses>
          <d4p1:PhysicalAddressRequest>
            <d4p1:AddressLine>Carrera 45 # 12-30</d4p1:AddressLine>
            <d4p1:City>Bogota</d4p1:City>
            <d4p1:State>Cundinamarca</d4p1:State>
            <d4p1:Country>Colombia</d4p1:Country>
          </d4p1:PhysicalAddressRequest>
        </d4p1:PhysicalAddresses>
      </request>
    </RegisterPerson>
  </s:Body>
</s:Envelope>
```

### Respuesta exitosa (SOAP)

```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
  <s:Body>
    <RegisterPersonResponse xmlns="http://tempuri.org/">
      <RegisterPersonResult xmlns:d4p1="http://schemas.datacontract.org/2004/07/PersonRegistry.Service.Contracts"
                            xmlns:i="http://www.w3.org/2001/XMLSchema-instance">
        <d4p1:Message>Persona registrada exitosamente.</d4p1:Message>
        <d4p1:Success>true</d4p1:Success>
      </RegisterPersonResult>
    </RegisterPersonResponse>
  </s:Body>
</s:Envelope>
```

### Respuesta con error de validacion (SOAP Fault)

```xml
<s:Envelope xmlns:s="http://schemas.xmlsoap.org/soap/envelope/">
  <s:Body>
    <s:Fault>
      <faultcode>s:Client</faultcode>
      <faultstring xml:lang="es-CO">Validacion fallida.</faultstring>
      <detail>
        <PersonRegistrationFault xmlns="http://schemas.datacontract.org/2004/07/PersonRegistry.Service.Faults"
                                 xmlns:i="http://www.w3.org/2001/XMLSchema-instance">
          <Message>La solicitud contiene errores de validacion.</Message>
          <ValidationErrors>
            <string xmlns="http://schemas.microsoft.com/2003/10/Serialization/Arrays">El documento de identidad es obligatorio.</string>
            <string xmlns="http://schemas.microsoft.com/2003/10/Serialization/Arrays">Los nombres son obligatorios.</string>
          </ValidationErrors>
        </PersonRegistrationFault>
      </detail>
    </s:Fault>
  </s:Body>
</s:Envelope>
```

---

## Dependencias del Proyecto

### Referencias del Framework (.NET 4.8)

| Proyecto | Referencias clave |
|---|---|
| `PersonRegistry.Domain` | `System`, `System.Core` |
| `PersonRegistry.Application` | `System`, `System.Core` + referencia a `Domain` |
| `PersonRegistry.Infrastructure` | `System`, `System.Configuration`, `System.Data` + referencia a `Domain` |
| `PersonRegistry.Service` | `System.ServiceModel`, `System.Runtime.Serialization`, `System.Web`, `System.Configuration` + referencias a `Application`, `Domain`, `Infrastructure` |

### Paquetes NuGet (solo en Tests)

| Paquete | Version |
|---|---|
| MSTest.TestFramework | 2.2.10 |
| MSTest.TestAdapter | 2.2.10 |
| Microsoft.NET.Test.Sdk | 17.5.0 |
| Moq | 4.20.72 |
| Castle.Core | 5.1.1 |
| Microsoft.CodeCoverage | 17.5.0 |
| System.Runtime.CompilerServices.Unsafe | 4.5.3 |
| System.Threading.Tasks.Extensions | 4.5.4 |

---

## Guia de Contribucion

### Convenciones de codigo

- **Idioma del dominio:** Los mensajes de validacion, nombres de propiedades de dominio y documentacion interna estan en **espanol**, reflejando el contexto de negocio.
- **Idioma del codigo:** Nombres de clases, metodos, variables y namespaces estan en **ingles**.
- **Encapsulacion:** Todas las propiedades de entidades de dominio usan `private set`. Las colecciones internas se exponen como `IReadOnlyList<T>`.
- **Nomenclatura:** PascalCase para clases, metodos y propiedades publicas. Prefijo `_` (underscore) para campos privados (`_personRepository`, `_validator`).
- **Organizacion:** Cada clase en su propio archivo, agrupadas por responsabilidad en carpetas (`Entities`, `DTOs`, `Validators`, `Contracts`, `Faults`, `Repositories`, `Services`).

### Ejecutar pruebas

Las pruebas unitarias se ejecutan con el test runner de Visual Studio o desde la linea de comandos:

```bash
# Desde Visual Studio
Test > Run All Tests

# Desde la linea de comandos (requiere vstest.console.exe)
vstest.console.exe PersonRegistry.Tests\bin\Debug\PersonRegistry.Tests.dll
```

### Agregar nuevas funcionalidades

1. Definir la entidad o value object en `PersonRegistry.Domain`.
2. Actualizar o crear la interfaz de repositorio en `PersonRegistry.Domain/Interfaces`.
3. Crear/actualizar el DTO en `PersonRegistry.Application/DTOs`.
4. Implementar la logica de validacion en `PersonRegistry.Application/Validators`.
5. Actualizar el servicio de aplicacion en `PersonRegistry.Application/Services`.
6. Implementar el repositorio concreto en `PersonRegistry.Infrastructure/Repositories`.
7. Actualizar los contratos WCF y la implementacion del servicio en `PersonRegistry.Service`.
8. Escribir pruebas unitarias en `PersonRegistry.Tests`.
