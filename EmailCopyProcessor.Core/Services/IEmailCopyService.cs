using EmailCopyProcessor.Core.Models;

namespace EmailCopyProcessor.Core.Services;

public interface IEmailCopyService
{
    void Process(EmailMessage email);
}
