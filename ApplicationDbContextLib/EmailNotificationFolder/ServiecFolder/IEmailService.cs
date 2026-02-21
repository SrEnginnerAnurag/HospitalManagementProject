namespace HospitalApplicationAPIProject.ApplicationRepoFolder.EmailNotificationFolder.ServiecFolder
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }
}
