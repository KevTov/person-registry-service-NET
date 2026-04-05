using System.Collections.Generic;
using System.Linq;

namespace PersonRegistry.Application.Validators
{
    public class ValidationResult
    {
        private readonly List<string> _errors;

        public bool IsValid => !_errors.Any();
        public IReadOnlyList<string> Errors => _errors.AsReadOnly();

        public ValidationResult()
        {
            _errors = new List<string>();
        }

        public void AddError(string error)
        {
            _errors.Add(error);
        }
    }
}
