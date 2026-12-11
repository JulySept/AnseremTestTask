using EmailCopyProcessor.Core.Configuration;
using EmailCopyProcessor.Core.Models;
using EmailCopyProcessor.Core.Services;

var service = new EmailCopyService(DefaultEmailProcessingOptions.Create());
var examples = new[]
{
    new EmailMessage
    {
        To = "q.qweshnikov@batut.com; w.petrov@alfa.com;",
        Copy = "f.patit@buisness.com;"
    },
    new EmailMessage
    {
        To = "t.kogni@acl.com",
        Copy = "i.ivanov@tbank.ru"
    },
    new EmailMessage
    {
        To = "t.kogni@acl.com; i.ivanov@tbank.ru",
        Copy = "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru"
    },
    new EmailMessage
    {
        To = "z.xcy@email.com",
        Copy = "p.rivet@email.com"
    }
};

for (var index = 0; index < examples.Length; index++)
{
    var email = examples[index];
    Console.WriteLine($"Пример {index + 1}");
    Console.WriteLine($"До:     Copy = {email.Copy}");
    service.Process(email);
    Console.WriteLine($"После:  Copy = {email.Copy}");
    Console.WriteLine();
}
