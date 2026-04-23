using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Application.Common.Exceptions
{
    public class ValidationExceptionCustom : Exception
    {
        public IEnumerable<BaseValidationError> Errors { get; }

        public ValidationExceptionCustom()
            : base("One or more validation failures have occured.")
        {
            Errors = new List<BaseValidationError>();
        }

        public ValidationExceptionCustom(IEnumerable<BaseValidationError> errors)
            : this()
        {
            Errors = errors;
        }
    }
}
