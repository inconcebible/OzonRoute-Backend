namespace DefaultSite.DAL.Data;

public class NotFoundExceptionException : Exception
{
    public NotFoundExceptionException() { }
    public NotFoundExceptionException(string message) : base(message) { }
    public NotFoundExceptionException(string message, Exception inner) : base(message, inner) { }
}