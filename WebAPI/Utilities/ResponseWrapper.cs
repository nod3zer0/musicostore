namespace MusicoStore.Utilities
{
    /// <summary>
    /// Generic response wrapper for consistent API responses in both JSON and XML formats.
    /// </summary>
    public class ResponseWrapper<T>
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; } = default!;
        public bool Success { get; set; }
        public DateTime Timestamp { get; set; }

        public ResponseWrapper()
        {
            Timestamp = DateTime.UtcNow;
        }

        public ResponseWrapper(T data, string message = "Success")
        {
            Data = data;
            Message = message;
            Success = true;
            StatusCode = 200;
            Timestamp = DateTime.UtcNow;
        }

        public ResponseWrapper(int statusCode, string message, T data = default!, bool success = true)
        {
            StatusCode = statusCode;
            Message = message;
            Data = data;
            Success = success;
            Timestamp = DateTime.UtcNow;
        }

        public static ResponseWrapper<T> SuccessResponse(T data, string message = "Success", int statusCode = 200)
        {
            return new ResponseWrapper<T>
            {
                StatusCode = statusCode,
                Message = message,
                Data = data,
                Success = true,
                Timestamp = DateTime.UtcNow
            };
        }

        public static ResponseWrapper<T> ErrorResponse(string message, int statusCode = 400)
        {
            return new ResponseWrapper<T>
            {
                StatusCode = statusCode,
                Message = message,
                Data = default!,
                Success = false,
                Timestamp = DateTime.UtcNow
            };
        }
    }

    /// <summary>
    /// Simple response wrapper without generic data type.
    /// </summary>
    public class SimpleResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool Success { get; set; }
        public DateTime Timestamp { get; set; }

        public SimpleResponse()
        {
            Timestamp = DateTime.UtcNow;
        }

        public SimpleResponse(int statusCode, string message, bool success = true)
        {
            StatusCode = statusCode;
            Message = message;
            Success = success;
            Timestamp = DateTime.UtcNow;
        }

        public static SimpleResponse SuccessResponse(string message = "Success", int statusCode = 200)
        {
            return new SimpleResponse(statusCode, message, true);
        }

        public static SimpleResponse ErrorResponse(string message, int statusCode = 400)
        {
            return new SimpleResponse(statusCode, message, false);
        }
    }
}
