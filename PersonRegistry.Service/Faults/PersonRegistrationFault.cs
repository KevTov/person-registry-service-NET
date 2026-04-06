using System.Collections.Generic;
using System.Runtime.Serialization;

namespace PersonRegistry.Service.Faults
{
    [DataContract]
    public class PersonRegistrationFault
    {
        [DataMember]
        public string Message { get; set; }

        [DataMember]
        public List<string> ValidationErrors { get; set; }

        public PersonRegistrationFault(string message, List<string> validationErrors)
        {
            Message = message;
            ValidationErrors = validationErrors ?? new List<string>();
        }
    }
}
