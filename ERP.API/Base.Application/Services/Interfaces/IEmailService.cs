namespace Base.Application.Services.Interfaces
{
    public interface IEmailService
    {
        public Task SendMail(
            List<string> recipientList,
            string subject,
            string body,
            bool isBodyHTML = false,
            List<string> ccList = null,
            List<string> bccList = null
        );
    }
}
