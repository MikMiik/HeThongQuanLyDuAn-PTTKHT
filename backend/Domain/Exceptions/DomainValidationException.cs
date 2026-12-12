namespace QldaApi.Domain.Exceptions;

public class DomainValidationException : Exception
{
    public int StatusCode { get; }

    public DomainValidationException(string message, int statusCode = 400) : base(message)
    {
        StatusCode = statusCode;
    }
}
