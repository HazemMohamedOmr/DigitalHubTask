namespace DigitalHubTask.SharedKernel
{
    public record Error
    {
        public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure, null);
        public static readonly Error NullValue = new(
            "General.Null",
            "Null value was provided",
            ErrorType.Failure, null);

        public Error(string title, string description, ErrorType type, Object? errors)
        {
            Title = title;
            Description = description;
            Type = type;
            Errors = errors;
        }

        public string Title { get; }

        public string Description { get; }

        public ErrorType Type { get; }
        public Object? Errors { get; }

        public static Error Failure(string description) =>
            new(string.Empty, description, ErrorType.Failure, null);

        public static Error NotFound(string description) =>
            new(string.Empty, description, ErrorType.NotFound, null);

        public static Error Problem(string description, Object? errors = null) =>
            new(string.Empty, description, ErrorType.Problem, errors);

        public static Error Conflict(string description) =>
            new(string.Empty, description, ErrorType.Conflict, null);

        public static Error Unauthorized(string description) =>
            new(string.Empty, description, ErrorType.Unauthorized, null);
        public static Error Forbidden(string description) =>
            new(string.Empty, description, ErrorType.Forbidden, null);
    }
}
