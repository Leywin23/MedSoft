namespace MedSoftware.Common
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public string? Error { get; }
        public int StatusCode { get; }

        private Result(bool isSuccess, T? Value, string? error, int statusCode)
        {
            IsSuccess = isSuccess;
            this.Value = Value;
            Error = error;
            StatusCode = statusCode;
        }

        public static Result<T> Success(T value)
            => new(true, value, null, 200);
        public static Result<T> NotFound(string error)
           => new(false, default, error, 404);

        public static Result<T> BadRequest(string error)
            => new(false, default, error, 400);

        public static Result<T> Conflict(string error)
            => new(false, default, error, 409);

        public static Result<T> Failure(string error, int statusCode = 500)
            => new(false, default, error, statusCode);
    }

    public class Result
    {
        public bool IsSuccess { get; }
        public string? Error { get; }
        public int StatusCode { get; }

        private Result(bool isSuccess, string? error, int statusCode)
        {
            IsSuccess = isSuccess;
            Error = error;
            StatusCode = statusCode;
        }

        public static Result Success()
            => new(true, null, 200);

        public static Result NotFound(string error)
            => new(false, error, 404);

        public static Result BadRequest(string error)
            => new(false, error, 400);

        public static Result Failure(string error, int statusCode = 500)
            => new(false, error, statusCode);
        public static Result Conflict(string error)
            => new(false, error, 409);
    }

}
