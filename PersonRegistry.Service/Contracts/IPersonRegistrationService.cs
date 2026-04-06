using System.ServiceModel;
using PersonRegistry.Service.Contracts;
using PersonRegistry.Service.Faults;

namespace PersonRegistry.Service.Contracts
{
    [ServiceContract]
    public interface IPersonRegistrationService
    {
        [OperationContract]
        [FaultContract(typeof(PersonRegistrationFault))]
        PersonRegistrationResponse RegisterPerson(PersonRegistrationRequest request);
    }
}
