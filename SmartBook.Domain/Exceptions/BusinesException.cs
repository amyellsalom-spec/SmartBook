namespace SmartBook.Domain.Exceptions
{
    public class BusinesException : Exception
    {
        public BusinesException(string message) : base(message)
        {
        }

        public BusinesException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}