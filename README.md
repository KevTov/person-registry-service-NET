# PersonRegistry Service - Documentación Técnica

## Tabla de Contenidos

1. [Descripción General del Proyecto](#1-descripción-general-del-proyecto)
2. [Arquitectura del Sistema](#2-arquitectura-del-sistema)
3. [Estructura de la Solución](#3-estructura-de-la-solución)
4. [Capa de Dominio (PersonRegistry.Domain)](#4-capa-de-dominio-personregistrydomain)
5. [Capa de Aplicación (PersonRegistry.Application)](#5-capa-de-aplicación-personregistryapplication)
6. [Capa de Infraestructura (PersonRegistry.Infrastructure)](#6-capa-de-infraestructura-personregistryinfrastructure)
7. [Capa de Servicio (PersonRegistry.Service)](#7-capa-de-servicio-personregistryservice)
8. [Capa de Pruebas (PersonRegistry.Tests)](#8-capa-de-pruebas-personregistrytests)
9. [Modelo de Datos y Esquema de Base de Datos](#9-modelo-de-datos-y-esquema-de-base-de-datos)
10. [Reglas de Validación](#10-reglas-de-validación)
11. [Flujo de Registro de Persona](#11-flujo-de-registro-de-persona)
12. [Configuración y Despliegue](#12-configuración-y-despliegue)
13. [Dependencias y Paquetes NuGet](#13-dependencias-y-paquetes-nuget)
14. [Guía de Contribución](#14-guía-de-contribución)
15. [Glosario](#15-glosario)

---

## 1. Descripción General del Proyecto

**PersonRegistry Service** es un servicio backend desarrollado en **.NET Framework 4.8** que implementa un sistema de registro de personas. El servicio permite registrar personas con su información personal, datos de contacto (números telefónicos, correos electrónicos) y direcciones físicas.

### Propósito

El sistema está diseñado para gestionar el ciclo de vida del registro de personas, garantizando:

- **Integridad de datos**: Validación exhaustiva de todos los campos antes de la persistencia.
- **Unicidad de registros**: Prevención de registros duplicados basada en el documento de identidad.
- **Consistencia transaccional**: Operaciones atómicas mediante transacciones SQL para garantizar la coherencia de los datos.
- **Separación de responsabilidades**: Arquitectura limpia con capas bien definidas.

### Tecnologías Principales

| Componente         | Tecnología                     |
|--------------------|--------------------------------|
| Framework          | .NET Framework 4.8             |
| Lenguaje           | C# 7.x                        |
| Base de Datos      | SQL Server (ADO.NET)           |
| Hosting            | IIS / IIS Express (WCF)       |
| Formato de Solución| SLNX (Visual Studio)           |
| Pruebas Unitarias  | MSTest 2.2.10                  |
| Mocking            | Moq 4.20.72                    |

---

## 2. Arquitectura del Sistema

El proyecto sigue los principios de **Clean Architecture** (Arquitectura Limpia) con una clara separación en capas concéntricas, donde las dependencias fluyen hacia el interior.

### Diagrama de Capas

```
+----------------------------------------------------------+
|                  PersonRegistry.Service                   |
|              (Capa de Presentación / Hosting)             |
|                  WCF Service + IIS                        |
+----------------------------------------------------------+
                          |
                          v
+----------------------------------------------------------+
|               PersonRegistry.Application                  |
|              (Capa de Aplicación / Lógica)                |
|         Services, DTOs, Validators                        |
+----------------------------------------------------------+
                          |
                          v
+----------------------------------------------------------+
|                 PersonRegistry.Domain                     |
|                (Capa de Dominio / Core)                   |
|            Entities, Interfaces (Contracts)               |
+----------------------------------------------------------+
                          ^
                          |
+----------------------------------------------------------+
|             PersonRegistry.Infrastructure                 |
|           (Capa de Infraestructura / Datos)               |
|        Repositories (ADO.NET + SQL Server)                |
+----------------------------------------------------------+
```

### Principios Arquitectónicos Aplicados

| Principio                             | Implementación en el Proyecto                                                              |
|---------------------------------------|--------------------------------------------------------------------------------------------|
| **Dependency Inversion (DIP)**        | La capa de dominio define la interfaz `IPersonRepository`; la infraestructura la implementa |
| **Single Responsibility (SRP)**       | Cada clase tiene una única responsabilidad: validación, persistencia, orquestación          |
| **Separation of Concerns**            | Las capas están claramente separadas: dominio, aplicación, infraestructura, servicio        |
| **Encapsulation**                     | Las entidades del dominio protegen su estado interno con setters privados                   |
| **Rich Domain Model**                 | Las entidades de dominio contienen comportamiento (métodos `Add*`)                          |
| **DTO Pattern**                       | Objetos de transferencia de datos desacoplados del modelo de dominio                        |

### Flujo de Dependencias entre Proyectos

```
PersonRegistry.Service
    |---> PersonRegistry.Application
    |         |---> PersonRegistry.Domain
    |---> PersonRegistry.Infrastructure
              |---> PersonRegistry.Domain

PersonRegistry.Tests
    |---> PersonRegistry.Application
    |---> PersonRegistry.Domain
```

---

## 3. Estructura de la Solución

### Archivo de Solución (`PersonRegistry.slnx`)

```xml
<Solution>
  <Project Path="PersonRegistry.Application/PersonRegistry.Application.csproj" />
  <Project Path="PersonRegistry.Domain/PersonRegistry.Domain.csproj" />
  <Project Path="PersonRegistry.Infrastructure/PersonRegistry.Infrastructure.csproj" />
  <Project Path="PersonRegistry.Service/PersonRegistry.Service.csproj" />
  <Project Path="PersonRegistry.Tests/PersonRegistry.Tests.csproj" />
</Solution>
```

### Árbol de Directorios

```
PersonRegistry/
|-- PersonRegistry.slnx
|-- .gitignore
|
|-- PersonRegistry.Domain/
|   |-- PersonRegistry.Domain.csproj
|   |-- Properties/
|   |   +-- AssemblyInfo.cs
|   |-- Entities/
|   |   |-- Person.cs
|   |   |-- PhoneNumber.cs
|   |   |-- EmailAddress.cs
|   |   +-- PhysicalAddress.cs
|   +-- Interfaces/
|       +-- IPersonRepository.cs
|
|-- PersonRegistry.Application/
|   |-- PersonRegistry.Application.csproj
|   |-- Properties/
|   |   +-- AssemblyInfo.cs
|   |-- DTOs/
|   |   |-- PersonRegistrationDto.cs
|   |   +-- PhysicalAddressDto.cs
|   |-- Services/
|   |   +-- PersonService.cs
|   +-- Validators/
|       |-- PersonValidator.cs
|       +-- ValidationResult.cs
|
|-- PersonRegistry.Infrastructure/
|   |-- PersonRegistry.Infrastructure.csproj
|   |-- Properties/
|   |   +-- AssemblyInfo.cs
|   +-- Repositories/
|       +-- SqlPersonRepository.cs
|
|-- PersonRegistry.Service/
|   |-- PersonRegistry.Service.csproj
|   |-- Properties/
|   |   +-- AssemblyInfo.cs
|   |-- Web.config
|   |-- Web.Debug.config
|   +-- Web.Release.config
|
+-- PersonRegistry.Tests/
    |-- PersonRegistry.Tests.csproj
    |-- Properties/
    |   +-- AssemblyInfo.cs
    +-- packages.config
```

---

## 4. Capa de Dominio (PersonRegistry.Domain)

La capa de dominio es el núcleo del sistema. Contiene las entidades del negocio y los contratos (interfaces) que definen las operaciones de persistencia. **No tiene dependencias externas** más allá del framework base de .NET.

### 4.1 Entidad: `Person`

**Namespace**: `PersonRegistry.Domain.Entities`
**Archivo**: `PersonRegistry.Domain/Entities/Person.cs`

La entidad `Person` es el **Aggregate Root** del modelo de dominio. Encapsula la información personal de un individuo y sus colecciones de datos de contacto.

#### Propiedades

| Propiedad          | Tipo                              | Acceso Set   | Descripción                                           |
|--------------------|-----------------------------------|--------------|-------------------------------------------------------|
| `PersonId`         | `int`                             | `private set`| Identificador único generado por la base de datos     |
| `DocumentId`       | `string`                          | `private set`| Documento de identidad (cédula, DNI, pasaporte, etc.) |
| `FirstNames`       | `string`                          | `private set`| Nombres de la persona                                 |
| `LastNames`        | `string`                          | `private set`| Apellidos de la persona                               |
| `DateOfBirth`      | `DateTime`                        | `private set`| Fecha de nacimiento                                   |
| `CreatedAt`        | `DateTime`                        | `private set`| Fecha y hora de creación del registro (UTC)           |
| `PhoneNumbers`     | `IReadOnlyList<PhoneNumber>`      | Solo lectura | Colección inmutable de números telefónicos            |
| `EmailAddresses`   | `IReadOnlyList<EmailAddress>`     | Solo lectura | Colección inmutable de correos electrónicos           |
| `PhysicalAddresses`| `IReadOnlyList<PhysicalAddress>`  | Solo lectura | Colección inmutable de direcciones físicas            |

#### Constructores

```csharp
// Constructor para creación de nuevas personas
public Person(string documentId, string firstNames, string lastNames, DateTime dateOfBirth)

// Constructor para rehidratación desde la base de datos
public Person(int personId, string documentId, string firstNames, string lastNames,
    DateTime dateOfBirth, DateTime createdAt)
```

**Patrón de diseño**: El primer constructor se utiliza para crear nuevas instancias de persona (asigna `CreatedAt = DateTime.UtcNow` automáticamente). El segundo constructor es un **constructor de rehidratación** que permite reconstruir la entidad desde datos persistidos en la base de datos, aceptando todos los campos incluyendo `PersonId` y `CreatedAt`.

#### Métodos de Comportamiento

| Método                                          | Descripción                                                 |
|-------------------------------------------------|-------------------------------------------------------------|
| `AddPhoneNumber(PhoneNumber phoneNumber)`        | Agrega un número telefónico a la colección interna          |
| `AddEmailAddress(EmailAddress emailAddress)`     | Agrega un correo electrónico a la colección interna         |
| `AddPhysicalAddress(PhysicalAddress address)`    | Agrega una dirección física a la colección interna          |

**Encapsulamiento**: Las colecciones internas (`_phoneNumbers`, `_emailAddresses`, `_physicalAddresses`) son campos privados de tipo `List<T>`. Se exponen al exterior como `IReadOnlyList<T>` mediante `.AsReadOnly()`, impidiendo modificaciones externas directas.

---

### 4.2 Entidad: `PhoneNumber`

**Namespace**: `PersonRegistry.Domain.Entities`
**Archivo**: `PersonRegistry.Domain/Entities/PhoneNumber.cs`

Representa un número telefónico asociado a una persona.

#### Propiedades

| Propiedad       | Tipo       | Acceso Set   | Descripción                                       |
|-----------------|------------|--------------|---------------------------------------------------|
| `PhoneNumberId` | `int`      | `private set`| Identificador único del número telefónico         |
| `PersonId`      | `int`      | `private set`| Clave foránea hacia la persona propietaria        |
| `Number`        | `string`   | `private set`| Número telefónico en formato libre                |
| `CreatedAt`     | `DateTime` | `private set`| Fecha y hora de creación del registro (UTC)       |

#### Constructores

```csharp
// Constructor para creación de nuevos números
public PhoneNumber(string number)

// Constructor para rehidratación desde la base de datos
public PhoneNumber(int phoneNumberId, int personId, string number, DateTime createdAt)
```

---

### 4.3 Entidad: `EmailAddress`

**Namespace**: `PersonRegistry.Domain.Entities`
**Archivo**: `PersonRegistry.Domain/Entities/EmailAddress.cs`

Representa una dirección de correo electrónico asociada a una persona.

#### Propiedades

| Propiedad        | Tipo       | Acceso Set   | Descripción                                      |
|------------------|------------|--------------|--------------------------------------------------|
| `EmailAddressId` | `int`      | `private set`| Identificador único del correo                  |
| `PersonId`       | `int`      | `private set`| Clave foránea hacia la persona propietaria       |
| `Address`        | `string`   | `private set`| Dirección de correo electrónico                  |
| `CreatedAt`      | `DateTime` | `private set`| Fecha y hora de creación del registro (UTC)      |

#### Constructores

```csharp
// Constructor para creación de nuevos correos
public EmailAddress(string address)

// Constructor para rehidratación desde la base de datos
public EmailAddress(int emailAddressId, int personId, string address, DateTime createdAt)
```

---

### 4.4 Entidad: `PhysicalAddress`

**Namespace**: `PersonRegistry.Domain.Entities`
**Archivo**: `PersonRegistry.Domain/Entities/PhysicalAddress.cs`

Representa una dirección física (domicilio) asociada a una persona.

#### Propiedades

| Propiedad           | Tipo       | Acceso Set   | Descripción                                        |
|---------------------|------------|--------------|----------------------------------------------------|
| `PhysicalAddressId` | `int`      | `private set`| Identificador único de la dirección                |
| `PersonId`          | `int`      | `private set`| Clave foránea hacia la persona propietaria         |
| `AddressLine`       | `string`   | `private set`| Línea de dirección principal (calle, número, etc.) |
| `City`              | `string`   | `private set`| Ciudad                                             |
| `State`             | `string`   | `private set`| Estado o provincia                                 |
| `Country`           | `string`   | `private set`| País                                               |
| `CreatedAt`         | `DateTime` | `private set`| Fecha y hora de creación del registro (UTC)        |

#### Constructores

```csharp
// Constructor para creación de nuevas direcciones
public PhysicalAddress(string addressLine, string city, string state, string country)

// Constructor para rehidratación desde la base de datos
public PhysicalAddress(int physicalAddressId, int personId, string addressLine,
    string city, string state, string country, DateTime createdAt)
```

---

### 4.5 Interfaz: `IPersonRepository`

**Namespace**: `PersonRegistry.Domain.Interfaces`
**Archivo**: `PersonRegistry.Domain/Interfaces/IPersonRepository.cs`

Define el contrato de persistencia para la entidad `Person`. Siguiendo el principio de **Dependency Inversion**, la interfaz reside en la capa de dominio, mientras que la implementación concreta reside en la capa de infraestructura.

#### Métodos del Contrato

| Método                                       | Retorno | Descripción                                                        |
|----------------------------------------------|---------|--------------------------------------------------------------------|
| `ExistsByDocumentId(string documentId)`      | `bool`  | Verifica si existe una persona con el documento de identidad dado   |
| `Register(Person person)`                    | `void`  | Persiste una nueva persona con todos sus datos de contacto asociados|

---

## 5. Capa de Aplicación (PersonRegistry.Application)

La capa de aplicación contiene la lógica de negocio orquestada, los objetos de transferencia de datos (DTOs), y las reglas de validación. Depende exclusivamente de la capa de dominio.

### 5.1 Servicio: `PersonService`

**Namespace**: `PersonRegistry.Application.Services`
**Archivo**: `PersonRegistry.Application/Services/PersonService.cs`

Es el servicio principal de la aplicación que orquesta el flujo de registro de personas. Actúa como intermediario entre la capa de presentación y el dominio/infraestructura.

#### Dependencias (Inyectadas por Constructor)

| Dependencia             | Tipo               | Descripción                                              |
|-------------------------|--------------------|----------------------------------------------------------|
| `_personRepository`     | `IPersonRepository`| Repositorio para operaciones de persistencia             |
| `_validator`            | `PersonValidator`  | Validador de datos de registro de personas               |

#### Constructor

```csharp
public PersonService(IPersonRepository personRepository, PersonValidator validator)
```

#### Método: `Register(PersonRegistrationDto dto)`

**Retorno**: `ValidationResult`

Orquesta el flujo completo de registro de una persona:

1. **Validación de datos de entrada**: Ejecuta `_validator.Validate(dto)` para verificar la integridad y formato de los datos.
2. **Verificación de duplicados**: Consulta `_personRepository.ExistsByDocumentId(dto.DocumentId)` para prevenir registros duplicados.
3. **Construcción de la entidad**: Invoca el método privado `BuildPerson(dto)` para transformar el DTO en una entidad de dominio.
4. **Persistencia**: Llama a `_personRepository.Register(person)` para almacenar los datos.

**Flujo de decisión**:

```
Register(dto)
    |
    v
[Validar datos] ---(errores)---> Retornar ValidationResult con errores
    |
    (válido)
    v
[Existe DocumentId?] ---(sí)---> Agregar error de duplicado y retornar
    |
    (no)
    v
[Construir entidad Person]
    |
    v
[Persistir en repositorio]
    |
    v
[Retornar ValidationResult exitoso]
```

#### Método Privado: `BuildPerson(PersonRegistrationDto dto)`

**Retorno**: `Person`

Transforma un DTO de registro en una entidad de dominio `Person`, incluyendo:

- Creación de la instancia `Person` con datos personales básicos.
- Iteración y adición de cada `PhoneNumber` desde la lista de números del DTO.
- Iteración y adición de cada `EmailAddress` desde la lista de correos del DTO.
- Iteración y adición de cada `PhysicalAddress` desde la lista de direcciones del DTO.

---

### 5.2 DTO: `PersonRegistrationDto`

**Namespace**: `PersonRegistry.Application.DTOs`
**Archivo**: `PersonRegistry.Application/DTOs/PersonRegistrationDto.cs`

Objeto de transferencia de datos utilizado para recibir la información de registro desde la capa de presentación. Desacopla el modelo de dominio de los datos de entrada del cliente.

#### Propiedades

| Propiedad          | Tipo                         | Descripción                                           |
|--------------------|------------------------------|-------------------------------------------------------|
| `DocumentId`       | `string`                     | Documento de identidad                                |
| `FirstNames`       | `string`                     | Nombres de la persona                                 |
| `LastNames`        | `string`                     | Apellidos de la persona                               |
| `DateOfBirth`      | `DateTime`                   | Fecha de nacimiento                                   |
| `PhoneNumbers`     | `List<string>`               | Lista de números telefónicos (máximo 2)               |
| `EmailAddresses`   | `List<string>`               | Lista de correos electrónicos (máximo 2)              |
| `PhysicalAddresses`| `List<PhysicalAddressDto>`   | Lista de direcciones físicas (máximo 2)               |

**Nota**: El constructor inicializa las listas como colecciones vacías para evitar `NullReferenceException`.

---

### 5.3 DTO: `PhysicalAddressDto`

**Namespace**: `PersonRegistry.Application.DTOs`
**Archivo**: `PersonRegistry.Application/DTOs/PhysicalAddressDto.cs`

Objeto de transferencia para los datos de dirección física.

#### Propiedades

| Propiedad    | Tipo     | Descripción                                         |
|--------------|----------|-----------------------------------------------------|
| `AddressLine`| `string` | Línea de dirección principal (calle, número, etc.)  |
| `City`       | `string` | Ciudad                                              |
| `State`      | `string` | Estado o provincia                                  |
| `Country`    | `string` | País                                                |

---

### 5.4 Validador: `PersonValidator`

**Namespace**: `PersonRegistry.Application.Validators`
**Archivo**: `PersonRegistry.Application/Validators/PersonValidator.cs`

Componente responsable de aplicar todas las reglas de validación sobre los datos de registro de una persona. Implementa un enfoque de **validación acumulativa**: no detiene la validación al encontrar el primer error, sino que recopila todos los errores encontrados.

#### Constantes de Configuración

| Constante                 | Valor                                          | Descripción                                     |
|---------------------------|-------------------------------------------------|-------------------------------------------------|
| `MaxContactItemsPerType`  | `2`                                             | Cantidad máxima permitida por tipo de contacto  |
| `LatinAlphabetPattern`    | `^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ\s]+$`                 | Regex para caracteres del alfabeto latino       |
| `AlphanumericPattern`     | `^[a-zA-Z0-9]+$`                                | Regex para caracteres alfanuméricos             |
| `EmailPattern`            | `^[^@\s]+@[^@\s]+\.[^@\s]+$`                   | Regex básica para validación de email           |

#### Método Principal: `Validate(PersonRegistrationDto dto)`

**Retorno**: `ValidationResult`

Ejecuta tres fases de validación en secuencia:

1. `ValidateRequiredFields(dto, result)` - Campos obligatorios
2. `ValidateFieldFormats(dto, result)` - Formatos de campos
3. `ValidateContactInfo(dto, result)` - Información de contacto

#### Detalle de Validaciones

Consulte la sección [10. Reglas de Validación](#10-reglas-de-validación) para el detalle completo de todas las reglas aplicadas.

---

### 5.5 Clase: `ValidationResult`

**Namespace**: `PersonRegistry.Application.Validators`
**Archivo**: `PersonRegistry.Application/Validators/ValidationResult.cs`

Encapsula el resultado de un proceso de validación, conteniendo la lista de errores encontrados y un indicador de validez.

#### Propiedades

| Propiedad | Tipo                   | Descripción                                          |
|-----------|------------------------|------------------------------------------------------|
| `IsValid` | `bool`                 | `true` si no hay errores en la lista (evaluación LINQ)|
| `Errors`  | `IReadOnlyList<string>`| Lista inmutable de mensajes de error                  |

#### Métodos

| Método                      | Descripción                                         |
|-----------------------------|-----------------------------------------------------|
| `AddError(string error)`    | Agrega un mensaje de error a la lista interna       |

**Implementación interna**: Utiliza un `List<string>` privado (`_errors`) expuesto como `IReadOnlyList<string>` mediante `.AsReadOnly()`.

---

## 6. Capa de Infraestructura (PersonRegistry.Infrastructure)

La capa de infraestructura contiene las implementaciones concretas de los contratos definidos en el dominio. En este caso, implementa el acceso a datos mediante **ADO.NET puro** contra SQL Server.

### 6.1 Repositorio: `SqlPersonRepository`

**Namespace**: `PersonRegistry.Infrastructure.Repositories`
**Archivo**: `PersonRegistry.Infrastructure/Repositories/SqlPersonRepository.cs`

Implementación concreta de `IPersonRepository` que utiliza ADO.NET con consultas SQL parametrizadas para interactuar con SQL Server.

#### Cadena de Conexión

La cadena de conexión se obtiene desde el archivo de configuración (`Web.config`) mediante `ConfigurationManager`:

```csharp
_connectionString = ConfigurationManager.ConnectionStrings["PersonRegistryConnection"].ConnectionString;
```

**Valor por defecto** (en `Web.config`):
```
Data Source=localhost;Initial Catalog=PersonRegistry;Integrated Security=True;
```

#### Método: `ExistsByDocumentId(string documentId)`

**Retorno**: `bool`

Verifica la existencia de una persona por su documento de identidad.

**Query SQL**:
```sql
SELECT COUNT(1) FROM registry.Persons WHERE DocumentId = @DocumentId
```

**Parámetros**:

| Parámetro      | Tipo SQL           | Tamaño | Valor               |
|----------------|--------------------|--------|----------------------|
| `@DocumentId`  | `NVarChar`         | 50     | `documentId`         |

**Comportamiento**: Retorna `true` si el conteo es mayor a 0.

---

#### Método: `Register(Person person)`

**Retorno**: `void`

Registra una persona completa (datos personales + contactos) dentro de una **transacción SQL** para garantizar atomicidad. Si ocurre cualquier excepción, la transacción se revierte completamente.

**Flujo transaccional**:

```
[Abrir conexión]
    |
    v
[Iniciar transacción]
    |
    v
[INSERT Persona] --> Obtener PersonId (SCOPE_IDENTITY)
    |
    v
[INSERT Teléfonos] (0..N registros)
    |
    v
[INSERT Emails] (0..N registros)
    |
    v
[INSERT Direcciones] (0..N registros)
    |
    v
[COMMIT transacción]
```

**En caso de error**:
```
[CATCH excepción]
    |
    v
[ROLLBACK transacción]
    |
    v
[Re-throw excepción]
```

---

#### Método Privado: `InsertPerson(Person, SqlConnection, SqlTransaction)`

**Retorno**: `int` (PersonId generado)

**Query SQL**:
```sql
INSERT INTO registry.Persons (DocumentId, FirstNames, LastNames, DateOfBirth)
VALUES (@DocumentId, @FirstNames, @LastNames, @DateOfBirth);
SELECT SCOPE_IDENTITY();
```

**Parámetros**:

| Parámetro      | Tipo SQL     | Tamaño | Origen                |
|----------------|--------------|--------|-----------------------|
| `@DocumentId`  | `NVarChar`   | 50     | `person.DocumentId`   |
| `@FirstNames`  | `NVarChar`   | 150    | `person.FirstNames`   |
| `@LastNames`   | `NVarChar`   | 150    | `person.LastNames`    |
| `@DateOfBirth` | `Date`       | -      | `person.DateOfBirth`  |

---

#### Método Privado: `InsertPhoneNumbers(Person, int, SqlConnection, SqlTransaction)`

**Query SQL**:
```sql
INSERT INTO registry.PhoneNumbers (PersonId, Number)
VALUES (@PersonId, @Number)
```

**Parámetros**:

| Parámetro   | Tipo SQL    | Tamaño | Origen          |
|-------------|-------------|--------|-----------------|
| `@PersonId` | `Int`       | -      | `personId`      |
| `@Number`   | `NVarChar`  | 20     | `phone.Number`  |

---

#### Método Privado: `InsertEmailAddresses(Person, int, SqlConnection, SqlTransaction)`

**Query SQL**:
```sql
INSERT INTO registry.EmailAddresses (PersonId, Address)
VALUES (@PersonId, @Address)
```

**Parámetros**:

| Parámetro   | Tipo SQL    | Tamaño | Origen          |
|-------------|-------------|--------|-----------------|
| `@PersonId` | `Int`       | -      | `personId`      |
| `@Address`  | `NVarChar`  | 255    | `email.Address` |

---

#### Método Privado: `InsertPhysicalAddresses(Person, int, SqlConnection, SqlTransaction)`

**Query SQL**:
```sql
INSERT INTO registry.PhysicalAddresses (PersonId, AddressLine, City, State, Country)
VALUES (@PersonId, @AddressLine, @City, @State, @Country)
```

**Parámetros**:

| Parámetro      | Tipo SQL    | Tamaño | Nullable | Origen               |
|----------------|-------------|--------|----------|----------------------|
| `@PersonId`    | `Int`       | -      | No       | `personId`           |
| `@AddressLine` | `NVarChar`  | 500    | No       | `address.AddressLine`|
| `@City`        | `NVarChar`  | 100    | Sí       | `address.City`       |
| `@State`       | `NVarChar`  | 100    | Sí       | `address.State`      |
| `@Country`     | `NVarChar`  | 100    | Sí       | `address.Country`    |

**Nota**: Los campos `City`, `State` y `Country` admiten valores nulos. Se utiliza la expresión `(object)value ?? DBNull.Value` para manejar la conversión a `DBNull` cuando el valor es `null`.

---

## 7. Capa de Servicio (PersonRegistry.Service)

La capa de servicio actúa como punto de entrada de la aplicación. Es un proyecto **WCF (Windows Communication Foundation)** hospedado en **IIS/IIS Express**.

### 7.1 Configuración del Proyecto

- **Tipo de proyecto**: ASP.NET Web Application (WCF Service)
- **Target Framework**: .NET Framework 4.8
- **Puerto de desarrollo**: 51683
- **URL de desarrollo**: `http://localhost:51683/`
- **WCF Configuration Validation**: Habilitada

### 7.2 Dependencias de Proyecto

| Proyecto Referenciado                    | Propósito                                    |
|------------------------------------------|----------------------------------------------|
| `PersonRegistry.Application`             | Acceso a servicios de aplicación y DTOs       |
| `PersonRegistry.Infrastructure`          | Acceso a implementaciones de repositorios     |

### 7.3 Carpetas Reservadas

| Carpeta      | Propósito                                                     |
|--------------|---------------------------------------------------------------|
| `App_Data/`  | Almacenamiento de datos locales de la aplicación ASP.NET      |
| `Contracts/` | Contratos WCF (interfaces de servicio)                        |
| `Faults/`    | Clases de fault contracts para manejo de errores WCF          |

### 7.4 Configuración WCF (`Web.config`)

#### Comportamientos de Servicio

```xml
<serviceBehaviors>
  <behavior>
    <serviceMetadata httpGetEnabled="true" httpsGetEnabled="true"/>
    <serviceDebug includeExceptionDetailInFaults="false"/>
  </behavior>
</serviceBehaviors>
```

| Configuración                         | Valor    | Descripción                                          |
|---------------------------------------|----------|------------------------------------------------------|
| `serviceMetadata httpGetEnabled`      | `true`   | Habilita publicación de metadatos WSDL vía HTTP      |
| `serviceMetadata httpsGetEnabled`     | `true`   | Habilita publicación de metadatos WSDL vía HTTPS     |
| `serviceDebug includeExceptionDetail` | `false`  | Oculta detalles de excepción en producción           |

#### Protocolo de Enlace

```xml
<protocolMapping>
  <add binding="basicHttpsBinding" scheme="https" />
</protocolMapping>
```

Se configura `basicHttpsBinding` como binding predeterminado para el esquema HTTPS.

#### Compatibilidad ASP.NET

```xml
<serviceHostingEnvironment aspNetCompatibilityEnabled="true" multipleSiteBindingsEnabled="true" />
```

- **aspNetCompatibilityEnabled**: Permite que los servicios WCF accedan al pipeline de ASP.NET.
- **multipleSiteBindingsEnabled**: Permite múltiples bindings de sitio en IIS.

#### Cadena de Conexión

```xml
<connectionStrings>
  <add name="PersonRegistryConnection"
       connectionString="Data Source=localhost;Initial Catalog=PersonRegistry;Integrated Security=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

| Parámetro              | Valor                    | Descripción                            |
|------------------------|--------------------------|----------------------------------------|
| `Data Source`          | `localhost`              | Servidor SQL Server                    |
| `Initial Catalog`     | `PersonRegistry`         | Nombre de la base de datos             |
| `Integrated Security` | `True`                   | Autenticación Windows integrada        |
| `Provider`            | `System.Data.SqlClient`  | Proveedor de datos ADO.NET             |

### 7.5 Transformaciones de Configuración

#### `Web.Debug.config`

No aplica transformaciones específicas. Configuración de desarrollo base utilizada tal cual.

#### `Web.Release.config`

```xml
<compilation xdt:Transform="RemoveAttributes(debug)" />
```

Elimina el atributo `debug="true"` de la compilación en el ambiente de producción, optimizando el rendimiento.

---

## 8. Capa de Pruebas (PersonRegistry.Tests)

El proyecto de pruebas unitarias está configurado con **MSTest** como framework de testing y **Moq** como librería de mocking.

### 8.1 Configuración del Proyecto

- **Framework de pruebas**: MSTest 2.2.10
- **Target Framework**: .NET Framework 4.8
- **Tipo de proyecto**: Unit Test Project

### 8.2 Dependencias de Pruebas

| Paquete NuGet                              | Versión | Propósito                                    |
|--------------------------------------------|---------|----------------------------------------------|
| `MSTest.TestAdapter`                       | 2.2.10  | Adaptador para descubrimiento y ejecución    |
| `MSTest.TestFramework`                     | 2.2.10  | Framework de aserciones y atributos de test   |
| `Moq`                                     | 4.20.72 | Creación de mocks para interfaces             |
| `Castle.Core`                              | 5.1.1   | Dependencia de Moq (proxy dinámico)           |
| `System.Runtime.CompilerServices.Unsafe`   | 4.5.3   | Dependencia transitiva                        |
| `System.Threading.Tasks.Extensions`        | 4.5.4   | Dependencia transitiva                        |

### 8.3 Referencias de Proyecto

| Proyecto Referenciado                    | Propósito                                    |
|------------------------------------------|----------------------------------------------|
| `PersonRegistry.Application`             | Acceso a servicios y validadores para testing |
| `PersonRegistry.Domain`                  | Acceso a entidades e interfaces del dominio   |

### 8.4 Carpetas de Pruebas Planificadas

| Carpeta       | Propósito                                               |
|---------------|----------------------------------------------------------|
| `Services/`   | Pruebas unitarias para `PersonService`                   |
| `Validators/` | Pruebas unitarias para `PersonValidator`                 |

---

## 9. Modelo de Datos y Esquema de Base de Datos

### 9.1 Diagrama Entidad-Relación

```

<div id="erd" style="padding: 1rem 0;"></div>
<script type="module">
import mermaid from 'https://esm.sh/mermaid@11/dist/mermaid.esm.min.mjs';
const dark = matchMedia('(prefers-color-scheme: dark)').matches;
await document.fonts.ready;
mermaid.initialize({
  startOnLoad: false,
  theme: 'base',
  fontFamily: '"Anthropic Sans", sans-serif',
  themeVariables: {
    darkMode: dark,
    fontSize: '13px',
    fontFamily: '"Anthropic Sans", sans-serif',
    lineColor: dark ? '#9c9a92' : '#73726c',
    textColor: dark ? '#c2c0b6' : '#3d3d3a',
    primaryColor: dark ? '#2a2a40' : '#EEEDFE',
    primaryBorderColor: dark ? '#534AB7' : '#534AB7',
    primaryTextColor: dark ? '#c2c0b6' : '#26215C',
  },
});
const { svg } = await mermaid.render('erd-svg', `erDiagram
  Persons {
    int PersonId PK
    nvarchar DocumentId UK
    nvarchar FirstNames
    nvarchar LastNames
    date DateOfBirth
    datetime CreatedAt
  }
  PhoneNumbers {
    int PhoneNumberId PK
    int PersonId FK
    nvarchar Number
    datetime CreatedAt
  }
  EmailAddresses {
    int EmailAddressId PK
    int PersonId FK
    nvarchar Address
    datetime CreatedAt
  }
  PhysicalAddresses {
    int PhysicalAddressId PK
    int PersonId FK
    nvarchar AddressLine
    nvarchar City
    nvarchar State
    nvarchar Country
    datetime CreatedAt
  }
  Persons ||--o{ PhoneNumbers : "tiene (max 2)"
  Persons ||--o{ EmailAddresses : "tiene (max 2)"
  Persons ||--o{ PhysicalAddresses : "tiene (max 2)"
`);
document.getElementById('erd').innerHTML = svg;

document.querySelectorAll('#erd svg .node').forEach(node => {
  const firstPath = node.querySelector('path[d]');
  if (!firstPath) return;
  const d = firstPath.getAttribute('d');
  const nums = d.match(/-?[\d.]+/g)?.map(Number);
  if (!nums || nums.length < 8) return;
  const xs = [nums[0], nums[2], nums[4], nums[6]];
  const ys = [nums[1], nums[3], nums[5], nums[7]];
  const x = Math.min(...xs), y = Math.min(...ys);
  const w = Math.max(...xs) - x, h = Math.max(...ys) - y;
  const rect = document.createElementNS('http://www.w3.org/2000/svg', 'rect');
  rect.setAttribute('x', x); rect.setAttribute('y', y);
  rect.setAttribute('width', w); rect.setAttribute('height', h);
  rect.setAttribute('rx', '8');
  for (const a of ['fill', 'stroke', 'stroke-width', 'class', 'style']) {
    if (firstPath.hasAttribute(a)) rect.setAttribute(a, firstPath.getAttribute(a));
  }
  firstPath.replaceWith(rect);
});

document.querySelectorAll('#erd svg .row-rect-odd path, #erd svg .row-rect-even path').forEach(p => {
  p.setAttribute('stroke', 'none');
});
</script>

```

### 9.2 Esquema SQL Inferido

Basado en las queries del repositorio, el esquema SQL esperado es:

```sql
-- Esquema: registry
CREATE SCHEMA registry;
GO

-- Tabla: Persons
CREATE TABLE registry.Persons (
    PersonId     INT            IDENTITY(1,1) PRIMARY KEY,
    DocumentId   NVARCHAR(50)   NOT NULL UNIQUE,
    FirstNames   NVARCHAR(150)  NOT NULL,
    LastNames    NVARCHAR(150)  NOT NULL,
    DateOfBirth  DATE           NOT NULL,
    CreatedAt    DATETIME2      NOT NULL DEFAULT GETUTCDATE()
);

-- Tabla: PhoneNumbers
CREATE TABLE registry.PhoneNumbers (
    PhoneNumberId INT            IDENTITY(1,1) PRIMARY KEY,
    PersonId      INT            NOT NULL,
    Number        NVARCHAR(20)   NOT NULL,
    CreatedAt     DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_PhoneNumbers_Persons
        FOREIGN KEY (PersonId) REFERENCES registry.Persons(PersonId)
);

-- Tabla: EmailAddresses
CREATE TABLE registry.EmailAddresses (
    EmailAddressId INT            IDENTITY(1,1) PRIMARY KEY,
    PersonId       INT            NOT NULL,
    Address        NVARCHAR(255)  NOT NULL,
    CreatedAt      DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_EmailAddresses_Persons
        FOREIGN KEY (PersonId) REFERENCES registry.Persons(PersonId)
);

-- Tabla: PhysicalAddresses
CREATE TABLE registry.PhysicalAddresses (
    PhysicalAddressId INT            IDENTITY(1,1) PRIMARY KEY,
    PersonId          INT            NOT NULL,
    AddressLine       NVARCHAR(500)  NOT NULL,
    City              NVARCHAR(100)  NULL,
    State             NVARCHAR(100)  NULL,
    Country           NVARCHAR(100)  NULL,
    CreatedAt         DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_PhysicalAddresses_Persons
        FOREIGN KEY (PersonId) REFERENCES registry.Persons(PersonId)
);
```

### 9.3 Relaciones

| Relación                            | Tipo       | Cardinalidad | Descripción                              |
|-------------------------------------|------------|--------------|------------------------------------------|
| `Persons` -> `PhoneNumbers`        | Uno a Muchos| 1:0..N       | Una persona puede tener 0 o más teléfonos|
| `Persons` -> `EmailAddresses`      | Uno a Muchos| 1:0..N       | Una persona puede tener 0 o más correos  |
| `Persons` -> `PhysicalAddresses`   | Uno a Muchos| 1:0..N       | Una persona puede tener 0 o más direcciones|

### 9.4 Esquema de Base de Datos

Todas las tablas residen bajo el esquema SQL `registry`, proporcionando una agrupación lógica y separación de otros objetos de la base de datos.

---

## 10. Reglas de Validación

El sistema implementa un conjunto exhaustivo de reglas de validación organizadas en tres categorías.

### 10.1 Campos Obligatorios

| Campo          | Regla                                                       | Mensaje de Error                                            |
|----------------|-------------------------------------------------------------|-------------------------------------------------------------|
| `DocumentId`   | No puede ser nulo, vacío o solo espacios en blanco          | "El documento de identidad es obligatorio."                 |
| `FirstNames`   | No puede ser nulo, vacío o solo espacios en blanco          | "Los nombres son obligatorios."                             |
| `LastNames`    | No puede ser nulo, vacío o solo espacios en blanco          | "Los apellidos son obligatorios."                           |
| `DateOfBirth`  | No puede ser el valor por defecto de `DateTime`             | "La fecha de nacimiento es obligatoria."                    |
| `DateOfBirth`  | No puede ser una fecha futura (>= `DateTime.UtcNow.Date`)  | "La fecha de nacimiento no puede ser una fecha futura."     |

### 10.2 Formato de Campos

| Campo        | Patrón Regex                              | Mensaje de Error                                                      |
|--------------|-------------------------------------------|-----------------------------------------------------------------------|
| `DocumentId` | `^[a-zA-Z0-9]+$`                          | "El documento de identidad solo acepta caracteres alfanuméricos."     |
| `FirstNames` | `^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ\s]+$`            | "Los nombres solo aceptan letras del alfabeto."                       |
| `LastNames`  | `^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ\s]+$`            | "Los apellidos solo aceptan letras del alfabeto."                     |

**Nota**: El patrón `LatinAlphabetPattern` acepta caracteres del alfabeto latino incluyendo vocales acentuadas (á, é, í, ó, ú), la diéresis (ü) y la eñe (ñ), tanto en mayúsculas como minúsculas, además de espacios.

### 10.3 Información de Contacto

| Regla                                          | Límite | Mensaje de Error                                                           |
|------------------------------------------------|--------|----------------------------------------------------------------------------|
| Máximo de números telefónicos por persona      | 2      | "No se pueden registrar más de 2 números telefónicos."                     |
| Número telefónico no puede estar vacío         | -      | "Un número telefónico no puede estar vacío."                               |
| Máximo de correos electrónicos por persona     | 2      | "No se pueden registrar más de 2 correos electrónicos."                    |
| Correo electrónico no puede estar vacío        | -      | "Un correo electrónico no puede estar vacío."                              |
| Formato de correo electrónico válido           | -      | "El correo '{email}' no tiene un formato válido."                          |
| Máximo de direcciones físicas por persona      | 2      | "No se pueden registrar más de 2 direcciones."                             |
| Dirección física no puede estar vacía          | -      | "La dirección física no puede estar vacía."                                |
| Al menos un correo o dirección requerido       | 1+     | "Debe registrarse al menos un correo electrónico o una dirección."         |

### 10.4 Validación de Duplicados (en `PersonService`)

| Regla                                                | Mensaje de Error                                                          |
|------------------------------------------------------|---------------------------------------------------------------------------|
| No puede existir otra persona con el mismo documento | "Ya existe una persona registrada con el documento '{documentId}'."       |

---

## 11. Flujo de Registro de Persona

### 11.1 Diagrama de Secuencia

```
Cliente              PersonService        PersonValidator       IPersonRepository
  |                      |                      |                      |
  |--- Register(dto) --->|                      |                      |
  |                      |--- Validate(dto) --->|                      |
  |                      |                      |--- ValidateRequired  |
  |                      |                      |--- ValidateFormats   |
  |                      |                      |--- ValidateContacts  |
  |                      |<-- ValidationResult -|                      |
  |                      |                      |                      |
  |                      | [Si hay errores: retorna resultado]         |
  |                      |                      |                      |
  |                      |--- ExistsByDocumentId(docId) -------------->|
  |                      |<-- bool (¿existe?) ----------------------------|
  |                      |                      |                      |
  |                      | [Si existe: agrega error y retorna]         |
  |                      |                      |                      |
  |                      |--- BuildPerson(dto)  |                      |
  |                      |    (interno)         |                      |
  |                      |                      |                      |
  |                      |--- Register(person) ----------------------->|
  |                      |    [BEGIN TRANSACTION]                       |
  |                      |    [INSERT Person -> PersonId]               |
  |                      |    [INSERT PhoneNumbers]                     |
  |                      |    [INSERT EmailAddresses]                   |
  |                      |    [INSERT PhysicalAddresses]                |
  |                      |    [COMMIT]                                  |
  |                      |<-- void -----------------------------------|
  |                      |                      |                      |
  |<-- ValidationResult -|                      |                      |
```

### 11.2 Ejemplo de Payload de Entrada

```json
{
  "DocumentId": "ABC123456",
  "FirstNames": "Juan Carlos",
  "LastNames": "García López",
  "DateOfBirth": "1990-05-15",
  "PhoneNumbers": [
    "+1234567890",
    "+0987654321"
  ],
  "EmailAddresses": [
    "juan.garcia@ejemplo.com"
  ],
  "PhysicalAddresses": [
    {
      "AddressLine": "Calle Principal 123, Apto 4B",
      "City": "Ciudad Capital",
      "State": "Estado Central",
      "Country": "País"
    }
  ]
}
```

### 11.3 Posibles Resultados

| Escenario                          | `IsValid` | `Errors`                                        |
|------------------------------------|-----------|--------------------------------------------------|
| Registro exitoso                   | `true`    | Lista vacía                                     |
| Datos faltantes                    | `false`   | Mensajes de campos obligatorios                 |
| Formato inválido                   | `false`   | Mensajes de formato incorrecto                  |
| Documento duplicado                | `false`   | Mensaje de persona ya registrada                |
| Múltiples errores simultáneos      | `false`   | Lista con todos los errores encontrados         |

---

## 12. Configuración y Despliegue

### 12.1 Requisitos Previos

| Requisito                    | Versión Mínima     | Descripción                                     |
|------------------------------|--------------------|-------------------------------------------------|
| .NET Framework               | 4.8                | Framework de ejecución                          |
| SQL Server                   | 2016+              | Motor de base de datos                          |
| IIS                          | 10+                | Servidor web para hosting WCF                   |
| Visual Studio                | 2017+              | IDE de desarrollo (soporte para `.slnx`)        |

### 12.2 Configuración de Base de Datos

1. Crear la base de datos `PersonRegistry` en SQL Server.
2. Crear el esquema `registry`.
3. Ejecutar los scripts DDL de la sección [9.2](#92-esquema-sql-inferido) para crear las tablas.
4. Configurar la cadena de conexión en `Web.config` según el entorno.

### 12.3 Configuración de IIS

1. Crear un nuevo sitio web o aplicación virtual en IIS.
2. Apuntar al directorio físico del proyecto `PersonRegistry.Service`.
3. Configurar el pool de aplicaciones con .NET Framework 4.8 y pipeline integrado.
4. Verificar que la autenticación Windows integrada esté habilitada si se usa `Integrated Security=True`.

### 12.4 Variables de Entorno por Ambiente

| Ambiente     | Archivo de Configuración   | Consideraciones                                    |
|--------------|----------------------------|----------------------------------------------------|
| Desarrollo   | `Web.config`               | `debug="true"`, metadatos WSDL habilitados         |
| Debug        | `Web.Debug.config`         | Sin transformaciones específicas                   |
| Release      | `Web.Release.config`       | Eliminación del atributo `debug` en compilación    |

---

## 13. Dependencias y Paquetes NuGet

### 13.1 Dependencias del Framework (.NET Framework 4.8)

Todos los proyectos comparten las siguientes referencias del framework:

| Referencia                         | Uso Principal                                     |
|------------------------------------|---------------------------------------------------|
| `System`                           | Tipos base y funcionalidades fundamentales        |
| `System.Core`                      | LINQ, expresiones lambda                          |
| `System.Data`                      | ADO.NET para acceso a datos                       |
| `System.Xml`                       | Procesamiento XML                                 |
| `System.Xml.Linq`                  | LINQ to XML                                       |
| `System.Net.Http`                  | Clientes HTTP                                     |
| `Microsoft.CSharp`                 | Soporte para dynamic y late binding               |
| `System.Data.DataSetExtensions`    | Extensiones para DataSet/DataTable                |

### 13.2 Dependencias Adicionales del Proyecto Service

| Referencia                           | Uso Principal                                  |
|--------------------------------------|------------------------------------------------|
| `System.Configuration`              | Lectura de archivos de configuración           |
| `System.ServiceModel`               | Framework WCF                                  |
| `System.ServiceModel.Web`           | Soporte para servicios REST en WCF             |
| `System.Runtime.Serialization`      | Serialización de contratos de datos            |
| `System.Web`                        | Infraestructura ASP.NET                        |
| `System.Web.Extensions`             | AJAX y JSON en ASP.NET                         |
| `System.Web.Services`               | Servicios web ASP.NET                          |
| `System.Web.DynamicData`            | Scaffolding dinámico de datos                  |
| `System.Web.Entity`                 | Soporte Entity Framework en web                |
| `System.Web.ApplicationServices`    | Servicios de autenticación y perfiles          |
| `System.EnterpriseServices`         | Servicios COM+                                 |
| `System.Drawing`                    | Gráficos y procesamiento de imágenes           |

### 13.3 Paquetes NuGet (Proyecto de Pruebas)

| Paquete                                     | Versión | Licencia  |
|---------------------------------------------|---------|-----------|
| `MSTest.TestAdapter`                        | 2.2.10  | MIT       |
| `MSTest.TestFramework`                      | 2.2.10  | MIT       |
| `Moq`                                      | 4.20.72 | BSD-3     |
| `Castle.Core`                               | 5.1.1   | Apache-2.0|
| `System.Runtime.CompilerServices.Unsafe`    | 4.5.3   | MIT       |
| `System.Threading.Tasks.Extensions`         | 4.5.4   | MIT       |

---

## 14. Guía de Contribución

### 14.1 Convenciones de Código

- **Idioma del código**: Inglés para identificadores (nombres de clases, métodos, propiedades).
- **Idioma de mensajes de usuario**: Español (mensajes de validación, errores de negocio).
- **Naming conventions**: PascalCase para clases, métodos y propiedades públicas. camelCase con prefijo `_` para campos privados.
- **Encapsulamiento**: Setters privados en entidades de dominio. Listas internas expuestas como `IReadOnlyList<T>`.

### 14.2 Patrones a Seguir

1. **Nuevas entidades**: Implementar dos constructores (creación + rehidratación).
2. **Nuevos repositorios**: Definir interfaz en `Domain/Interfaces`, implementar en `Infrastructure/Repositories`.
3. **Nuevos DTOs**: Crear en `Application/DTOs`, inicializar colecciones en el constructor.
4. **Nuevas validaciones**: Agregar métodos privados en `PersonValidator` y llamarlos desde `Validate()`.
5. **Nuevas queries SQL**: Utilizar siempre parámetros tipados (`SqlDbType`) para prevenir SQL Injection.

### 14.3 Consideraciones de Seguridad

- **SQL Injection**: Todas las queries utilizan parámetros tipados con `SqlDbType`. Nunca concatenar valores directamente en las queries SQL.
- **Manejo de nulos**: Utilizar `(object)value ?? DBNull.Value` para campos nullable en SQL.
- **Información de excepción**: `includeExceptionDetailInFaults` debe permanecer `false` en producción.
- **Metadatos WSDL**: Considerar deshabilitar `serviceMetadata` en producción si no es necesario.

---

## 15. Glosario

| Término                 | Definición                                                                                     |
|-------------------------|------------------------------------------------------------------------------------------------|
| **Aggregate Root**      | Entidad principal que actúa como punto de acceso a un conjunto de objetos relacionados          |
| **ADO.NET**             | Framework de acceso a datos de .NET que permite interacción directa con bases de datos          |
| **Clean Architecture**  | Patrón arquitectónico que separa el software en capas con dependencias hacia el centro          |
| **DTO**                 | Data Transfer Object - objeto para transportar datos entre capas sin lógica de negocio          |
| **DIP**                 | Dependency Inversion Principle - las capas superiores no dependen de las inferiores             |
| **Rehidratación**       | Proceso de reconstruir una entidad de dominio a partir de datos persistidos                     |
| **SCOPE_IDENTITY()**    | Función SQL Server que retorna el último valor de identidad generado en el ámbito actual       |
| **SRP**                 | Single Responsibility Principle - cada clase tiene una única razón de cambio                   |
| **WCF**                 | Windows Communication Foundation - framework de Microsoft para construir servicios distribuidos |
| **WSDL**                | Web Services Description Language - lenguaje XML para describir servicios web                   |

---

> **Versión del documento**: 1.0.0
> **Última actualización**: Abril 2026
> **Autor**: Kevin H. Tovar L.
> 
