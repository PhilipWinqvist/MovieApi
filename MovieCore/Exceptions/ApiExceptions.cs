namespace MovieCore.Exceptions
{
    public abstract class ApiException : Exception
    {
        public int StatusCode { get; }
        public string Title { get; }

        protected ApiException(int statusCode, string title, string message) : base(message)
        {
            StatusCode = statusCode;
            Title = title;
        }
    }

    public class NotFoundException : ApiException
    {
        public NotFoundException(string message) : base(404, "Not Found", message) { }
    }

    public class BadRequestException : ApiException
    {
        public BadRequestException(string message) : base(400, "Bad Request", message) { }
    }

    public class ConflictException : ApiException
    {
        public ConflictException(string message) : base(409, "Conflict", message) { }
    }
}