namespace exam_system.Common.Exceptions
{
    public class EmailSendingException : Exception
    {
        public EmailSendingException(
            string message,
            Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
