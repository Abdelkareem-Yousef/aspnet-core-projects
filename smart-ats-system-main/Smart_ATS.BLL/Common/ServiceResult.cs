namespace Smart_ATS.BLL.Common
{
    /// <summary>
    /// Outcome of a business operation. Business-rule violations come back as Errors (shown to the
    /// user by the Web layer) instead of exceptions, so controllers can just do
    /// <c>if (!result.Succeeded) ModelState.AddModelError("", ...)</c>.
    /// </summary>
    public class ServiceResult
    {
        public bool Succeeded { get; protected init; }
        public IReadOnlyList<string> Errors { get; protected init; } = Array.Empty<string>();

        /// <summary>All errors joined into one line, handy for TempData messages.</summary>
        public string ErrorMessage => string.Join(" ", Errors);

        public static ServiceResult Success() => new() { Succeeded = true };

        public static ServiceResult Failure(params string[] errors) => new() { Succeeded = false, Errors = errors };

        public static ServiceResult Failure(IEnumerable<string> errors) => new() { Succeeded = false, Errors = errors.ToList() };
    }

    public class ServiceResult<T> : ServiceResult
    {
        public T? Data { get; private init; }

        public static ServiceResult<T> Success(T data) => new() { Succeeded = true, Data = data };

        public static new ServiceResult<T> Failure(params string[] errors) => new() { Succeeded = false, Errors = errors };

        public static new ServiceResult<T> Failure(IEnumerable<string> errors) => new() { Succeeded = false, Errors = errors.ToList() };
    }
}
