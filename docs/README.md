# PersonRegistry Service - Documentacion Tecnica

## Tabla de Contenidos

1. [Descripcion General del Proyecto](#1-descripcion-general-del-proyecto)
2. [Arquitectura del Sistema](#2-arquitectura-del-sistema)
3. [Estructura de la Solucion](#3-estructura-de-la-solucion)
4. [Capa de Dominio (PersonRegistry.Domain)](#4-capa-de-dominio-personregistrydomain)
5. [Capa de Aplicacion (PersonRegistry.Application)](#5-capa-de-aplicacion-personregistryapplication)
6. [Capa de Infraestructura (PersonRegistry.Infrastructure)](#6-capa-de-infraestructura-personregistryinfrastructure)
7. [Capa de Servicio (PersonRegistry.Service)](#7-capa-de-servicio-personregistryservice)
8. [Capa de Pruebas (PersonRegistry.Tests)](#8-capa-de-pruebas-personregistrytests)
9. [Modelo de Datos y Esquema de Base de Datos](#9-modelo-de-datos-y-esquema-de-base-de-datos)
10. [Reglas de Validacion](#10-reglas-de-validacion)
11. [Flujo de Registro de Persona](#11-flujo-de-registro-de-persona)
12. [Configuracion y Despliegue](#12-configuracion-y-despliegue)
13. [Dependencias y Paquetes NuGet](#13-dependencias-y-paquetes-nuget)
14. [Guia de Contribucion](#14-guia-de-contribucion)
15. [Glosario](#15-glosario)

---

## 1. Descripcion General del Proyecto

**PersonRegistry Service** es un servicio backend desarrollado en **.NET Framework 4.8** que implementa un sistema de registro de personas. El servicio permite registrar personas con su informacion personal, datos de contacto (numeros telefonicos, correos electronicos) y direcciones fisicas.

### Proposito

El sistema esta disenado para gestionar el ciclo de vida del registro de personas, garantizando:

- **Integridad de datos**: Validacion exhaustiva de todos los campos antes de la persistencia.
- **Unicidad de registros**: Prevencion de registros duplicados basada en el documento de identidad.
- **Consistencia transaccional**: Operaciones atomicas mediante transacciones SQL para garantizar la coherencia de los datos.
- **Separacion de responsabilidades**: Arquitectura limpia con capas bien definidas.

### Tecnologias Principales

| Componente         | Tecnologia                     |
|--------------------|--------------------------------|
| Framework          | .NET Framework 4.8             |
| Lenguaje           | C# 7.x                        |
| Base de Datos      | SQL Server (ADO.NET)           |
| Hosting            | IIS / IIS Express (WCF)       |
| Formato de Solucion| SLNX (Visual Studio)           |
| Pruebas Unitarias  | MSTest 2.2.10                  |
| Mocking            | Moq 4.20.72                    |

---

## 2. Arquitectura del Sistema

El proyecto sigue los principios de **Clean Architecture** (Arquitectura Limpia) con una clara separacion en capas concentricas, donde las dependencias fluyen hacia el interior.

### Diagrama de Capas

```
+----------------------------------------------------------+
|                  PersonRegistry.Service                   |
|              (Capa de Presentacion / Hosting)             |
|                  WCF Service + IIS                        |
+----------------------------------------------------------+
                          |
                          v
+----------------------------------------------------------+
|               PersonRegistry.Application                  |
|              (Capa de Aplicacion / Logica)                |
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

### Principios Arquitectonicos Aplicados

| Principio                             | Implementacion en el Proyecto                                                              |
|---------------------------------------|--------------------------------------------------------------------------------------------|
| **Dependency Inversion (DIP)**        | La capa de dominio define la interfaz `IPersonRepository`; la infraestructura la implementa |
| **Single Responsibility (SRP)**       | Cada clase tiene una unica responsabilidad: validacion, persistencia, orquestacion          |
| **Separation of Concerns**            | Las capas estan claramente separadas: dominio, aplicacion, infraestructura, servicio        |
| **Encapsulation**                     | Las entidades del dominio protegen su estado interno con setters privados                   |
| **Rich Domain Model**                 | Las entidades de dominio contienen comportamiento (metodos `Add*`)                          |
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

## 3. Estructura de la Solucion

### Archivo de Solucion (`PersonRegistry.slnx`)

```xml
<Solution>
  <Project Path="PersonRegistry.Application/PersonRegistry.Application.csproj" />
  <Project Path="PersonRegistry.Domain/PersonRegistry.Domain.csproj" />
  <Project Path="PersonRegistry.Infrastructure/PersonRegistry.Infrastructure.csproj" />
  <Project Path="PersonRegistry.Service/PersonRegistry.Service.csproj" />
  <Project Path="PersonRegistry.Tests/PersonRegistry.Tests.csproj" />
</Solution>
```

### Arbol de Directorios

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

La capa de dominio es el nucleo del sistema. Contiene las entidades del negocio y los contratos (interfaces) que definen las operaciones de persistencia. **No tiene dependencias externas** mas alla del framework base de .NET.

### 4.1 Entidad: `Person`

**Namespace**: `PersonRegistry.Domain.Entities`
**Archivo**: `PersonRegistry.Domain/Entities/Person.cs`

La entidad `Person` es el **Aggregate Root** del modelo de dominio. Encapsula la informacion personal de un individuo y sus colecciones de datos de contacto.

#### Propiedades

| Propiedad          | Tipo                              | Acceso Set   | Descripcion                                           |
|--------------------|-----------------------------------|--------------|-------------------------------------------------------|
| `PersonId`         | `int`                             | `private set`| Identificador unico generado por la base de datos     |
| `DocumentId`       | `string`                          | `private set`| Documento de identidad (cedula, DNI, pasaporte, etc.) |
| `FirstNames`       | `string`                          | `private set`| Nombres de la persona                                 |
| `LastNames`        | `string`                          | `private set`| Apellidos de la persona                               |
| `DateOfBirth`      | `DateTime`                        | `private set`| Fecha de nacimiento                                   |
| `CreatedAt`        | `DateTime`                        | `private set`| Fecha y hora de creacion del registro (UTC)           |
| `PhoneNumbers`     | `IReadOnlyList<PhoneNumber>`      | Solo lectura | Coleccion inmutable de numeros telefonicos            |
| `EmailAddresses`   | `IReadOnlyList<EmailAddress>`     | Solo lectura | Coleccion inmutable de correos electronicos           |
| `PhysicalAddresses`| `IReadOnlyList<PhysicalAddress>`  | Solo lectura | Coleccion inmutable de direcciones fisicas            |

#### Constructores

```csharp
// Constructor para creacion de nuevas personas
public Person(string documentId, string firstNames, string lastNames, DateTime dateOfBirth)

// Constructor para rehidratacion desde la base de datos
public Person(int personId, string documentId, string firstNames, string lastNames,
    DateTime dateOfBirth, DateTime createdAt)
```

**Patron de diseno**: El primer constructor se utiliza para crear nuevas instancias de persona (asigna `CreatedAt = DateTime.UtcNow` automaticamente). El segundo constructor es un **constructor de rehidratacion** que permite reconstruir la entidad desde datos persistidos en la base de datos, aceptando todos los campos incluyendo `PersonId` y `CreatedAt`.

#### Metodos de Comportamiento

| Metodo                                          | Descripcion                                                 |
|-------------------------------------------------|-------------------------------------------------------------|
| `AddPhoneNumber(PhoneNumber phoneNumber)`        | Agrega un numero telefonico a la coleccion interna          |
| `AddEmailAddress(EmailAddress emailAddress)`     | Agrega un correo electronico a la coleccion interna         |
| `AddPhysicalAddress(PhysicalAddress address)`    | Agrega una direccion fisica a la coleccion interna          |

**Encapsulamiento**: Las colecciones internas (`_phoneNumbers`, `_emailAddresses`, `_physicalAddresses`) son campos privados de tipo `List<T>`. Se exponen al exterior como `IReadOnlyList<T>` mediante `.AsReadOnly()`, impidiendo modificaciones externas directas.

---

### 4.2 Entidad: `PhoneNumber`

**Namespace**: `PersonRegistry.Domain.Entities`
**Archivo**: `PersonRegistry.Domain/Entities/PhoneNumber.cs`

Representa un numero telefonico asociado a una persona.

#### Propiedades

| Propiedad       | Tipo       | Acceso Set   | Descripcion                                       |
|-----------------|------------|--------------|---------------------------------------------------|
| `PhoneNumberId` | `int`      | `private set`| Identificador unico del numero telefonico         |
| `PersonId`      | `int`      | `private set`| Clave foranea hacia la persona propietaria        |
| `Number`        | `string`   | `private set`| Numero telefonico en formato libre                |
| `CreatedAt`     | `DateTime` | `private set`| Fecha y hora de creacion del registro (UTC)       |

#### Constructores

```csharp
// Constructor para creacion de nuevos numeros
public PhoneNumber(string number)

// Constructor para rehidratacion desde la base de datos
public PhoneNumber(int phoneNumberId, int personId, string number, DateTime createdAt)
```

---

### 4.3 Entidad: `EmailAddress`

**Namespace**: `PersonRegistry.Domain.Entities`
**Archivo**: `PersonRegistry.Domain/Entities/EmailAddress.cs`

Representa una direccion de correo electronico asociada a una persona.

#### Propiedades

| Propiedad        | Tipo       | Acceso Set   | Descripcion                                      |
|------------------|------------|--------------|--------------------------------------------------|
| `EmailAddressId` | `int`      | `private set`| Identificador unico del correo                  |
| `PersonId`       | `int`      | `private set`| Clave foranea hacia la persona propietaria       |
| `Address`        | `string`   | `private set`| Direccion de correo electronico                  |
| `CreatedAt`      | `DateTime` | `private set`| Fecha y hora de creacion del registro (UTC)      |

#### Constructores

```csharp
// Constructor para creacion de nuevos correos
public EmailAddress(string address)

// Constructor para rehidratacion desde la base de datos
public EmailAddress(int emailAddressId, int personId, string address, DateTime createdAt)
```

---

### 4.4 Entidad: `PhysicalAddress`

**Namespace**: `PersonRegistry.Domain.Entities`
**Archivo**: `PersonRegistry.Domain/Entities/PhysicalAddress.cs`

Representa una direccion fisica (domicilio) asociada a una persona.

#### Propiedades

| Propiedad           | Tipo       | Acceso Set   | Descripcion                                        |
|---------------------|------------|--------------|----------------------------------------------------|
| `PhysicalAddressId` | `int`      | `private set`| Identificador unico de la direccion                |
| `PersonId`          | `int`      | `private set`| Clave foranea hacia la persona propietaria         |
| `AddressLine`       | `string`   | `private set`| Linea de direccion principal (calle, numero, etc.) |
| `City`              | `string`   | `private set`| Ciudad                                             |
| `State`             | `string`   | `private set`| Estado o provincia                                 |
| `Country`           | `string`   | `private set`| Pais                                               |
| `CreatedAt`         | `DateTime` | `private set`| Fecha y hora de creacion del registro (UTC)        |

#### Constructores

```csharp
// Constructor para creacion de nuevas direcciones
public PhysicalAddress(string addressLine, string city, string state, string country)

// Constructor para rehidratacion desde la base de datos
public PhysicalAddress(int physicalAddressId, int personId, string addressLine,
    string city, string state, string country, DateTime createdAt)
```

---

### 4.5 Interfaz: `IPersonRepository`

**Namespace**: `PersonRegistry.Domain.Interfaces`
**Archivo**: `PersonRegistry.Domain/Interfaces/IPersonRepository.cs`

Define el contrato de persistencia para la entidad `Person`. Siguiendo el principio de **Dependency Inversion**, la interfaz reside en la capa de dominio, mientras que la implementacion concreta reside en la capa de infraestructura.

#### Metodos del Contrato

| Metodo                                       | Retorno | Descripcion                                                        |
|----------------------------------------------|---------|--------------------------------------------------------------------|
| `ExistsByDocumentId(string documentId)`      | `bool`  | Verifica si existe una persona con el documento de identidad dado   |
| `Register(Person person)`                    | `void`  | Persiste una nueva persona con todos sus datos de contacto asociados|

---

## 5. Capa de Aplicacion (PersonRegistry.Application)

La capa de aplicacion contiene la logica de negocio orquestada, los objetos de transferencia de datos (DTOs), y las reglas de validacion. Depende exclusivamente de la capa de dominio.

### 5.1 Servicio: `PersonService`

**Namespace**: `PersonRegistry.Application.Services`
**Archivo**: `PersonRegistry.Application/Services/PersonService.cs`

Es el servicio principal de la aplicacion que orquesta el flujo de registro de personas. Actua como intermediario entre la capa de presentacion y el dominio/infraestructura.

#### Dependencias (Inyectadas por Constructor)

| Dependencia             | Tipo               | Descripcion                                              |
|-------------------------|--------------------|----------------------------------------------------------|
| `_personRepository`     | `IPersonRepository`| Repositorio para operaciones de persistencia             |
| `_validator`            | `PersonValidator`  | Validador de datos de registro de personas               |

#### Constructor

```csharp
public PersonService(IPersonRepository personRepository, PersonValidator validator)
```

#### Metodo: `Register(PersonRegistrationDto dto)`

**Retorno**: `ValidationResult`

Orquesta el flujo completo de registro de una persona:

1. **Validacion de datos de entrada**: Ejecuta `_validator.Validate(dto)` para verificar la integridad y formato de los datos.
2. **Verificacion de duplicados**: Consulta `_personRepository.ExistsByDocumentId(dto.DocumentId)` para prevenir registros duplicados.
3. **Construccion de la entidad**: Invoca el metodo privado `BuildPerson(dto)` para transformar el DTO en una entidad de dominio.
4. **Persistencia**: Llama a `_personRepository.Register(person)` para almacenar los datos.

**Flujo de decision**:

```
Register(dto)
    |
    v
[Validar datos] ---(errores)---> Retornar ValidationResult con errores
    |
    (valido)
    v
[Existe DocumentId?] ---(si)---> Agregar error de duplicado y retornar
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

#### Metodo Privado: `BuildPerson(PersonRegistrationDto dto)`

**Retorno**: `Person`

Transforma un DTO de registro en una entidad de dominio `Person`, incluyendo:

- Creacion de la instancia `Person` con datos personales basicos.
- Iteracion y adicion de cada `PhoneNumber` desde la lista de numeros del DTO.
- Iteracion y adicion de cada `EmailAddress` desde la lista de correos del DTO.
- Iteracion y adicion de cada `PhysicalAddress` desde la lista de direcciones del DTO.

---

### 5.2 DTO: `PersonRegistrationDto`

**Namespace**: `PersonRegistry.Application.DTOs`
**Archivo**: `PersonRegistry.Application/DTOs/PersonRegistrationDto.cs`

Objeto de transferencia de datos utilizado para recibir la informacion de registro desde la capa de presentacion. Desacopla el modelo de dominio de los datos de entrada del cliente.

#### Propiedades

| Propiedad          | Tipo                         | Descripcion                                           |
|--------------------|------------------------------|-------------------------------------------------------|
| `DocumentId`       | `string`                     | Documento de identidad                                |
| `FirstNames`       | `string`                     | Nombres de la persona                                 |
| `LastNames`        | `string`                     | Apellidos de la persona                               |
| `DateOfBirth`      | `DateTime`                   | Fecha de nacimiento                                   |
| `PhoneNumbers`     | `List<string>`               | Lista de numeros telefonicos (maximo 2)               |
| `EmailAddresses`   | `List<string>`               | Lista de correos electronicos (maximo 2)              |
| `PhysicalAddresses`| `List<PhysicalAddressDto>`   | Lista de direcciones fisicas (maximo 2)               |

**Nota**: El constructor inicializa las listas como colecciones vacias para evitar `NullReferenceException`.

---

### 5.3 DTO: `PhysicalAddressDto`

**Namespace**: `PersonRegistry.Application.DTOs`
**Archivo**: `PersonRegistry.Application/DTOs/PhysicalAddressDto.cs`

Objeto de transferencia para los datos de direccion fisica.

#### Propiedades

| Propiedad    | Tipo     | Descripcion                                         |
|--------------|----------|-----------------------------------------------------|
| `AddressLine`| `string` | Linea de direccion principal (calle, numero, etc.)  |
| `City`       | `string` | Ciudad                                              |
| `State`      | `string` | Estado o provincia                                  |
| `Country`    | `string` | Pais                                                |

---

### 5.4 Validador: `PersonValidator`

**Namespace**: `PersonRegistry.Application.Validators`
**Archivo**: `PersonRegistry.Application/Validators/PersonValidator.cs`

Componente responsable de aplicar todas las reglas de validacion sobre los datos de registro de una persona. Implementa un enfoque de **validacion acumulativa**: no detiene la validacion al encontrar el primer error, sino que recopila todos los errores encontrados.

#### Constantes de Configuracion

| Constante                 | Valor                                          | Descripcion                                     |
|---------------------------|-------------------------------------------------|-------------------------------------------------|
| `MaxContactItemsPerType`  | `2`                                             | Cantidad maxima permitida por tipo de contacto  |
| `LatinAlphabetPattern`    | `^[a-zA-ZaeiouAEIOUuUn~N\s]+$`                 | Regex para caracteres del alfabeto latino       |
| `AlphanumericPattern`     | `^[a-zA-Z0-9]+$`                                | Regex para caracteres alfanumericos             |
| `EmailPattern`            | `^[^@\s]+@[^@\s]+\.[^@\s]+$`                   | Regex basica para validacion de email           |

#### Metodo Principal: `Validate(PersonRegistrationDto dto)`

**Retorno**: `ValidationResult`

Ejecuta tres fases de validacion en secuencia:

1. `ValidateRequiredFields(dto, result)` - Campos obligatorios
2. `ValidateFieldFormats(dto, result)` - Formatos de campos
3. `ValidateContactInfo(dto, result)` - Informacion de contacto

#### Detalle de Validaciones

Consulte la seccion [10. Reglas de Validacion](#10-reglas-de-validacion) para el detalle completo de todas las reglas aplicadas.

---

### 5.5 Clase: `ValidationResult`

**Namespace**: `PersonRegistry.Application.Validators`
**Archivo**: `PersonRegistry.Application/Validators/ValidationResult.cs`

Encapsula el resultado de un proceso de validacion, conteniendo la lista de errores encontrados y un indicador de validez.

#### Propiedades

| Propiedad | Tipo                   | Descripcion                                          |
|-----------|------------------------|------------------------------------------------------|
| `IsValid` | `bool`                 | `true` si no hay errores en la lista (evaluacion LINQ)|
| `Errors`  | `IReadOnlyList<string>`| Lista inmutable de mensajes de error                  |

#### Metodos

| Metodo                      | Descripcion                                         |
|-----------------------------|-----------------------------------------------------|
| `AddError(string error)`    | Agrega un mensaje de error a la lista interna       |

**Implementacion interna**: Utiliza un `List<string>` privado (`_errors`) expuesto como `IReadOnlyList<string>` mediante `.AsReadOnly()`.

---

## 6. Capa de Infraestructura (PersonRegistry.Infrastructure)

La capa de infraestructura contiene las implementaciones concretas de los contratos definidos en el dominio. En este caso, implementa el acceso a datos mediante **ADO.NET puro** contra SQL Server.

### 6.1 Repositorio: `SqlPersonRepository`

**Namespace**: `PersonRegistry.Infrastructure.Repositories`
**Archivo**: `PersonRegistry.Infrastructure/Repositories/SqlPersonRepository.cs`

Implementacion concreta de `IPersonRepository` que utiliza ADO.NET con consultas SQL parametrizadas para interactuar con SQL Server.

#### Cadena de Conexion

La cadena de conexion se obtiene desde el archivo de configuracion (`Web.config`) mediante `ConfigurationManager`:

```csharp
_connectionString = ConfigurationManager.ConnectionStrings["PersonRegistryConnection"].ConnectionString;
```

**Valor por defecto** (en `Web.config`):
```
Data Source=localhost;Initial Catalog=PersonRegistry;Integrated Security=True;
```

#### Metodo: `ExistsByDocumentId(string documentId)`

**Retorno**: `bool`

Verifica la existencia de una persona por su documento de identidad.

**Query SQL**:
```sql
SELECT COUNT(1) FROM registry.Persons WHERE DocumentId = @DocumentId
```

**Parametros**:

| Parametro      | Tipo SQL           | Tamano | Valor               |
|----------------|--------------------|--------|----------------------|
| `@DocumentId`  | `NVarChar`         | 50     | `documentId`         |

**Comportamiento**: Retorna `true` si el conteo es mayor a 0.

---

#### Metodo: `Register(Person person)`

**Retorno**: `void`

Registra una persona completa (datos personales + contactos) dentro de una **transaccion SQL** para garantizar atomicidad. Si ocurre cualquier excepcion, la transaccion se revierte completamente.

**Flujo transaccional**:

```
[Abrir conexion]
    |
    v
[Iniciar transaccion]
    |
    v
[INSERT Persona] --> Obtener PersonId (SCOPE_IDENTITY)
    |
    v
[INSERT Telefonos] (0..N registros)
    |
    v
[INSERT Emails] (0..N registros)
    |
    v
[INSERT Direcciones] (0..N registros)
    |
    v
[COMMIT transaccion]
```

**En caso de error**:
```
[CATCH excepcion]
    |
    v
[ROLLBACK transaccion]
    |
    v
[Re-throw excepcion]
```

---

#### Metodo Privado: `InsertPerson(Person, SqlConnection, SqlTransaction)`

**Retorno**: `int` (PersonId generado)

**Query SQL**:
```sql
INSERT INTO registry.Persons (DocumentId, FirstNames, LastNames, DateOfBirth)
VALUES (@DocumentId, @FirstNames, @LastNames, @DateOfBirth);
SELECT SCOPE_IDENTITY();
```

**Parametros**:

| Parametro      | Tipo SQL     | Tamano | Origen                |
|----------------|--------------|--------|-----------------------|
| `@DocumentId`  | `NVarChar`   | 50     | `person.DocumentId`   |
| `@FirstNames`  | `NVarChar`   | 150    | `person.FirstNames`   |
| `@LastNames`   | `NVarChar`   | 150    | `person.LastNames`    |
| `@DateOfBirth` | `Date`       | -      | `person.DateOfBirth`  |

---

#### Metodo Privado: `InsertPhoneNumbers(Person, int, SqlConnection, SqlTransaction)`

**Query SQL**:
```sql
INSERT INTO registry.PhoneNumbers (PersonId, Number)
VALUES (@PersonId, @Number)
```

**Parametros**:

| Parametro   | Tipo SQL    | Tamano | Origen          |
|-------------|-------------|--------|-----------------|
| `@PersonId` | `Int`       | -      | `personId`      |
| `@Number`   | `NVarChar`  | 20     | `phone.Number`  |

---

#### Metodo Privado: `InsertEmailAddresses(Person, int, SqlConnection, SqlTransaction)`

**Query SQL**:
```sql
INSERT INTO registry.EmailAddresses (PersonId, Address)
VALUES (@PersonId, @Address)
```

**Parametros**:

| Parametro   | Tipo SQL    | Tamano | Origen          |
|-------------|-------------|--------|-----------------|
| `@PersonId` | `Int`       | -      | `personId`      |
| `@Address`  | `NVarChar`  | 255    | `email.Address` |

---

#### Metodo Privado: `InsertPhysicalAddresses(Person, int, SqlConnection, SqlTransaction)`

**Query SQL**:
```sql
INSERT INTO registry.PhysicalAddresses (PersonId, AddressLine, City, State, Country)
VALUES (@PersonId, @AddressLine, @City, @State, @Country)
```

**Parametros**:

| Parametro      | Tipo SQL    | Tamano | Nullable | Origen               |
|----------------|-------------|--------|----------|----------------------|
| `@PersonId`    | `Int`       | -      | No       | `personId`           |
| `@AddressLine` | `NVarChar`  | 500    | No       | `address.AddressLine`|
| `@City`        | `NVarChar`  | 100    | Si       | `address.City`       |
| `@State`       | `NVarChar`  | 100    | Si       | `address.State`      |
| `@Country`     | `NVarChar`  | 100    | Si       | `address.Country`    |

**Nota**: Los campos `City`, `State` y `Country` admiten valores nulos. Se utiliza la expresion `(object)value ?? DBNull.Value` para manejar la conversion a `DBNull` cuando el valor es `null`.

---

## 7. Capa de Servicio (PersonRegistry.Service)

La capa de servicio actua como punto de entrada de la aplicacion. Es un proyecto **WCF (Windows Communication Foundation)** hospedado en **IIS/IIS Express**.

### 7.1 Configuracion del Proyecto

- **Tipo de proyecto**: ASP.NET Web Application (WCF Service)
- **Target Framework**: .NET Framework 4.8
- **Puerto de desarrollo**: 51683
- **URL de desarrollo**: `http://localhost:51683/`
- **WCF Configuration Validation**: Habilitada

### 7.2 Dependencias de Proyecto

| Proyecto Referenciado                    | Proposito                                    |
|------------------------------------------|----------------------------------------------|
| `PersonRegistry.Application`             | Acceso a servicios de aplicacion y DTOs       |
| `PersonRegistry.Infrastructure`          | Acceso a implementaciones de repositorios     |

### 7.3 Carpetas Reservadas

| Carpeta      | Proposito                                                     |
|--------------|---------------------------------------------------------------|
| `App_Data/`  | Almacenamiento de datos locales de la aplicacion ASP.NET      |
| `Contracts/` | Contratos WCF (interfaces de servicio)                        |
| `Faults/`    | Clases de fault contracts para manejo de errores WCF          |

### 7.4 Configuracion WCF (`Web.config`)

#### Comportamientos de Servicio

```xml
<serviceBehaviors>
  <behavior>
    <serviceMetadata httpGetEnabled="true" httpsGetEnabled="true"/>
    <serviceDebug includeExceptionDetailInFaults="false"/>
  </behavior>
</serviceBehaviors>
```

| Configuracion                         | Valor    | Descripcion                                          |
|---------------------------------------|----------|------------------------------------------------------|
| `serviceMetadata httpGetEnabled`      | `true`   | Habilita publicacion de metadatos WSDL via HTTP      |
| `serviceMetadata httpsGetEnabled`     | `true`   | Habilita publicacion de metadatos WSDL via HTTPS     |
| `serviceDebug includeExceptionDetail` | `false`  | Oculta detalles de excepcion en produccion           |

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
- **multipleSiteBindingsEnabled**: Permite multiples bindings de sitio en IIS.

#### Cadena de Conexion

```xml
<connectionStrings>
  <add name="PersonRegistryConnection"
       connectionString="Data Source=localhost;Initial Catalog=PersonRegistry;Integrated Security=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

| Parametro              | Valor                    | Descripcion                            |
|------------------------|--------------------------|----------------------------------------|
| `Data Source`          | `localhost`              | Servidor SQL Server                    |
| `Initial Catalog`     | `PersonRegistry`         | Nombre de la base de datos             |
| `Integrated Security` | `True`                   | Autenticacion Windows integrada        |
| `Provider`            | `System.Data.SqlClient`  | Proveedor de datos ADO.NET             |

### 7.5 Transformaciones de Configuracion

#### `Web.Debug.config`

No aplica transformaciones especificas. Configuracion de desarrollo base utilizada tal cual.

#### `Web.Release.config`

```xml
<compilation xdt:Transform="RemoveAttributes(debug)" />
```

Elimina el atributo `debug="true"` de la compilacion en el ambiente de produccion, optimizando el rendimiento.

---

## 8. Capa de Pruebas (PersonRegistry.Tests)

El proyecto de pruebas unitarias esta configurado con **MSTest** como framework de testing y **Moq** como libreria de mocking.

### 8.1 Configuracion del Proyecto

- **Framework de pruebas**: MSTest 2.2.10
- **Target Framework**: .NET Framework 4.8
- **Tipo de proyecto**: Unit Test Project

### 8.2 Dependencias de Pruebas

| Paquete NuGet                              | Version | Proposito                                    |
|--------------------------------------------|---------|----------------------------------------------|
| `MSTest.TestAdapter`                       | 2.2.10  | Adaptador para descubrimiento y ejecucion    |
| `MSTest.TestFramework`                     | 2.2.10  | Framework de aserciones y atributos de test   |
| `Moq`                                     | 4.20.72 | Creacion de mocks para interfaces             |
| `Castle.Core`                              | 5.1.1   | Dependencia de Moq (proxy dinamico)           |
| `System.Runtime.CompilerServices.Unsafe`   | 4.5.3   | Dependencia transitiva                        |
| `System.Threading.Tasks.Extensions`        | 4.5.4   | Dependencia transitiva                        |

### 8.3 Referencias de Proyecto

| Proyecto Referenciado                    | Proposito                                    |
|------------------------------------------|----------------------------------------------|
| `PersonRegistry.Application`             | Acceso a servicios y validadores para testing |
| `PersonRegistry.Domain`                  | Acceso a entidades e interfaces del dominio   |

### 8.4 Carpetas de Pruebas Planificadas

| Carpeta       | Proposito                                               |
|---------------|----------------------------------------------------------|
| `Services/`   | Pruebas unitarias para `PersonService`                   |
| `Validators/` | Pruebas unitarias para `PersonValidator`                 |

---

## 9. Modelo de Datos y Esquema de Base de Datos

### 9.1 Diagrama Entidad-Relacion

```
+---------------------+       +---------------------+
|  registry.Persons   |       | registry.PhoneNumbers|
|---------------------|       |---------------------|
| PersonId (PK, INT)  |<----->| PhoneNumberId (PK)  |
| DocumentId (NVARCHAR)|       | PersonId (FK, INT)  |
| FirstNames (NVARCHAR)|       | Number (NVARCHAR)   |
| LastNames (NVARCHAR) |       | CreatedAt (DATETIME)|
| DateOfBirth (DATE)   |       +---------------------+
| CreatedAt (DATETIME) |
+---------------------+       +----------------------+
        |                     | registry.EmailAddresses|
        |                     |----------------------|
        +-------------------->| EmailAddressId (PK)  |
        |                     | PersonId (FK, INT)   |
        |                     | Address (NVARCHAR)   |
        |                     | CreatedAt (DATETIME) |
        |                     +----------------------+
        |
        |                     +-------------------------+
        |                     | registry.PhysicalAddresses|
        +-------------------->|-------------------------|
                              | PhysicalAddressId (PK)  |
                              | PersonId (FK, INT)      |
                              | AddressLine (NVARCHAR)  |
                              | City (NVARCHAR, NULL)   |
                              | State (NVARCHAR, NULL)  |
                              | Country (NVARCHAR, NULL)|
                              | CreatedAt (DATETIME)    |
                              +-------------------------+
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

| Relacion                            | Tipo       | Cardinalidad | Descripcion                              |
|-------------------------------------|------------|--------------|------------------------------------------|
| `Persons` -> `PhoneNumbers`        | Uno a Muchos| 1:0..N       | Una persona puede tener 0 o mas telefonos|
| `Persons` -> `EmailAddresses`      | Uno a Muchos| 1:0..N       | Una persona puede tener 0 o mas correos  |
| `Persons` -> `PhysicalAddresses`   | Uno a Muchos| 1:0..N       | Una persona puede tener 0 o mas direcciones|

### 9.4 Esquema de Base de Datos

Todas las tablas residen bajo el esquema SQL `registry`, proporcionando una agrupacion logica y separacion de otros objetos de la base de datos.

---

## 10. Reglas de Validacion

El sistema implementa un conjunto exhaustivo de reglas de validacion organizadas en tres categorias.

### 10.1 Campos Obligatorios

| Campo          | Regla                                                       | Mensaje de Error                                            |
|----------------|-------------------------------------------------------------|-------------------------------------------------------------|
| `DocumentId`   | No puede ser nulo, vacio o solo espacios en blanco          | "El documento de identidad es obligatorio."                 |
| `FirstNames`   | No puede ser nulo, vacio o solo espacios en blanco          | "Los nombres son obligatorios."                             |
| `LastNames`    | No puede ser nulo, vacio o solo espacios en blanco          | "Los apellidos son obligatorios."                           |
| `DateOfBirth`  | No puede ser el valor por defecto de `DateTime`             | "La fecha de nacimiento es obligatoria."                    |
| `DateOfBirth`  | No puede ser una fecha futura (>= `DateTime.UtcNow.Date`)  | "La fecha de nacimiento no puede ser una fecha futura."     |

### 10.2 Formato de Campos

| Campo        | Patron Regex                              | Mensaje de Error                                                      |
|--------------|-------------------------------------------|-----------------------------------------------------------------------|
| `DocumentId` | `^[a-zA-Z0-9]+$`                          | "El documento de identidad solo acepta caracteres alfanumericos."     |
| `FirstNames` | `^[a-zA-ZaeiouAEIOUuUn~N\s]+$`            | "Los nombres solo aceptan letras del alfabeto."                       |
| `LastNames`  | `^[a-zA-ZaeiouAEIOUuUn~N\s]+$`            | "Los apellidos solo aceptan letras del alfabeto."                     |

**Nota**: El patron `LatinAlphabetPattern` acepta caracteres del alfabeto latino incluyendo vocales acentuadas (a, e, i, o, u), la dieresis (u) y la ene (n), tanto en mayusculas como minusculas, ademas de espacios.

### 10.3 Informacion de Contacto

| Regla                                          | Limite | Mensaje de Error                                                           |
|------------------------------------------------|--------|----------------------------------------------------------------------------|
| Maximo de numeros telefonicos por persona      | 2      | "No se pueden registrar mas de 2 numeros telefonicos."                     |
| Numero telefonico no puede estar vacio         | -      | "Un numero telefonico no puede estar vacio."                               |
| Maximo de correos electronicos por persona     | 2      | "No se pueden registrar mas de 2 correos electronicos."                    |
| Correo electronico no puede estar vacio        | -      | "Un correo electronico no puede estar vacio."                              |
| Formato de correo electronico valido           | -      | "El correo '{email}' no tiene un formato valido."                          |
| Maximo de direcciones fisicas por persona      | 2      | "No se pueden registrar mas de 2 direcciones."                             |
| Direccion fisica no puede estar vacia          | -      | "La direccion fisica no puede estar vacia."                                |
| Al menos un correo o direccion requerido       | 1+     | "Debe registrarse al menos un correo electronico o una direccion."         |

### 10.4 Validacion de Duplicados (en `PersonService`)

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
  |                      |<-- bool (existe?) ----------------------------|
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
  "LastNames": "Garcia Lopez",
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
      "Country": "Pais"
    }
  ]
}
```

### 11.3 Posibles Resultados

| Escenario                          | `IsValid` | `Errors`                                        |
|------------------------------------|-----------|--------------------------------------------------|
| Registro exitoso                   | `true`    | Lista vacia                                     |
| Datos faltantes                    | `false`   | Mensajes de campos obligatorios                 |
| Formato invalido                   | `false`   | Mensajes de formato incorrecto                  |
| Documento duplicado                | `false`   | Mensaje de persona ya registrada                |
| Multiples errores simultaneos      | `false`   | Lista con todos los errores encontrados         |

---

## 12. Configuracion y Despliegue

### 12.1 Requisitos Previos

| Requisito                    | Version Minima     | Descripcion                                     |
|------------------------------|--------------------|-------------------------------------------------|
| .NET Framework               | 4.8                | Framework de ejecucion                          |
| SQL Server                   | 2016+              | Motor de base de datos                          |
| IIS                          | 10+                | Servidor web para hosting WCF                   |
| Visual Studio                | 2017+              | IDE de desarrollo (soporte para `.slnx`)        |

### 12.2 Configuracion de Base de Datos

1. Crear la base de datos `PersonRegistry` en SQL Server.
2. Crear el esquema `registry`.
3. Ejecutar los scripts DDL de la seccion [9.2](#92-esquema-sql-inferido) para crear las tablas.
4. Configurar la cadena de conexion en `Web.config` segun el entorno.

### 12.3 Configuracion de IIS

1. Crear un nuevo sitio web o aplicacion virtual en IIS.
2. Apuntar al directorio fisico del proyecto `PersonRegistry.Service`.
3. Configurar el pool de aplicaciones con .NET Framework 4.8 y pipeline integrado.
4. Verificar que la autenticacion Windows integrada este habilitada si se usa `Integrated Security=True`.

### 12.4 Variables de Entorno por Ambiente

| Ambiente     | Archivo de Configuracion   | Consideraciones                                    |
|--------------|----------------------------|----------------------------------------------------|
| Desarrollo   | `Web.config`               | `debug="true"`, metadatos WSDL habilitados         |
| Debug        | `Web.Debug.config`         | Sin transformaciones especificas                   |
| Release      | `Web.Release.config`       | Eliminacion del atributo `debug` en compilacion    |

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
| `System.Configuration`              | Lectura de archivos de configuracion           |
| `System.ServiceModel`               | Framework WCF                                  |
| `System.ServiceModel.Web`           | Soporte para servicios REST en WCF             |
| `System.Runtime.Serialization`      | Serializacion de contratos de datos            |
| `System.Web`                        | Infraestructura ASP.NET                        |
| `System.Web.Extensions`             | AJAX y JSON en ASP.NET                         |
| `System.Web.Services`               | Servicios web ASP.NET                          |
| `System.Web.DynamicData`            | Scaffolding dinamico de datos                  |
| `System.Web.Entity`                 | Soporte Entity Framework en web                |
| `System.Web.ApplicationServices`    | Servicios de autenticacion y perfiles          |
| `System.EnterpriseServices`         | Servicios COM+                                 |
| `System.Drawing`                    | Graficos y procesamiento de imagenes           |

### 13.3 Paquetes NuGet (Proyecto de Pruebas)

| Paquete                                     | Version | Licencia  |
|---------------------------------------------|---------|-----------|
| `MSTest.TestAdapter`                        | 2.2.10  | MIT       |
| `MSTest.TestFramework`                      | 2.2.10  | MIT       |
| `Moq`                                      | 4.20.72 | BSD-3     |
| `Castle.Core`                               | 5.1.1   | Apache-2.0|
| `System.Runtime.CompilerServices.Unsafe`    | 4.5.3   | MIT       |
| `System.Threading.Tasks.Extensions`         | 4.5.4   | MIT       |

---

## 14. Guia de Contribucion

### 14.1 Convenciones de Codigo

- **Idioma del codigo**: Ingles para identificadores (nombres de clases, metodos, propiedades).
- **Idioma de mensajes de usuario**: Espanol (mensajes de validacion, errores de negocio).
- **Naming conventions**: PascalCase para clases, metodos y propiedades publicas. camelCase con prefijo `_` para campos privados.
- **Encapsulamiento**: Setters privados en entidades de dominio. Listas internas expuestas como `IReadOnlyList<T>`.

### 14.2 Patrones a Seguir

1. **Nuevas entidades**: Implementar dos constructores (creacion + rehidratacion).
2. **Nuevos repositorios**: Definir interfaz en `Domain/Interfaces`, implementar en `Infrastructure/Repositories`.
3. **Nuevos DTOs**: Crear en `Application/DTOs`, inicializar colecciones en el constructor.
4. **Nuevas validaciones**: Agregar metodos privados en `PersonValidator` y llamarlos desde `Validate()`.
5. **Nuevas queries SQL**: Utilizar siempre parametros tipados (`SqlDbType`) para prevenir SQL Injection.

### 14.3 Consideraciones de Seguridad

- **SQL Injection**: Todas las queries utilizan parametros tipados con `SqlDbType`. Nunca concatenar valores directamente en las queries SQL.
- **Manejo de nulos**: Utilizar `(object)value ?? DBNull.Value` para campos nullable en SQL.
- **Informacion de excepcion**: `includeExceptionDetailInFaults` debe permanecer `false` en produccion.
- **Metadatos WSDL**: Considerar deshabilitar `serviceMetadata` en produccion si no es necesario.

---

## 15. Glosario

| Termino                 | Definicion                                                                                     |
|-------------------------|------------------------------------------------------------------------------------------------|
| **Aggregate Root**      | Entidad principal que actua como punto de acceso a un conjunto de objetos relacionados          |
| **ADO.NET**             | Framework de acceso a datos de .NET que permite interaccion directa con bases de datos          |
| **Clean Architecture**  | Patron arquitectonico que separa el software en capas con dependencias hacia el centro          |
| **DTO**                 | Data Transfer Object - objeto para transportar datos entre capas sin logica de negocio          |
| **DIP**                 | Dependency Inversion Principle - las capas superiores no dependen de las inferiores             |
| **Rehidratacion**       | Proceso de reconstruir una entidad de dominio a partir de datos persistidos                     |
| **SCOPE_IDENTITY()**    | Funcion SQL Server que retorna el ultimo valor de identidad generado en el ambito actual       |
| **SRP**                 | Single Responsibility Principle - cada clase tiene una unica razon de cambio                   |
| **WCF**                 | Windows Communication Foundation - framework de Microsoft para construir servicios distribuidos |
| **WSDL**                | Web Services Description Language - lenguaje XML para describir servicios web                   |

---

> **Version del documento**: 1.0.0
> **Ultima actualizacion**: Abril 2026
> **Autores**: Equipo de Desarrollo PersonRegistry
