
using Test.Common.Domain;

namespace Test.Common.Application.Exceptions;

public sealed class TestException : Exception
{

    public TestException(string requestName, Error? error = default, Exception? innerException = default)
        : base("Application exception", innerException)
    {
        RequestName = requestName;
        Error = error;
    }

    public string RequestName { get; }

    public Error? Error { get; }
}
