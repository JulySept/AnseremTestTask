using EmailCopyProcessor.Core.Models;

namespace EmailCopyProcessor.Core.Configuration;

public static class DefaultEmailProcessingOptions
{
    public static EmailProcessingOptions Create() => new(
    [
        new DomainRule(
            "tbank.ru",
            ["i.ivanov@tbank.ru"],
            ["t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"]),
        new DomainRule(
            "alfa.com",
            ["s.sergeev@alfa.com", "a.andreev@alfa.com"],
            ["v.vladislavovich@alfa.com"]),
        new DomainRule(
            "vtb.ru",
            [],
            ["a.aleksandrov@vtb.ru"])
    ]);
}
