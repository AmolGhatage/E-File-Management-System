namespace EFile.Application.Exceptions
{
    public class ConflictException : Exception
    {
        public ConflictException(string message) 
            : base(message)
        {

        }
    }
}
