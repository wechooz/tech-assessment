namespace WeChooz.TechAssessment.Domain.Exceptions
{
    public class DuplicateItemException : Exception
    {
        private readonly string _message;

        public DuplicateItemException(string message)
        {
            _message = message;
        }

        public override string Message => _message;
    }
}
