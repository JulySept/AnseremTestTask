using EmailCopyProcessor.Core.Models;

namespace EmailCopyProcessor.Core.Services;

public sealed class EmailCopyService : IEmailCopyService
{
    private static readonly StringComparer AddressComparer = StringComparer.OrdinalIgnoreCase;
    private readonly EmailProcessingOptions _options;

    public EmailCopyService(EmailProcessingOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public void Process(EmailMessage email)
    {
        ArgumentNullException.ThrowIfNull(email);

        var toAddresses = ParseAddresses(email.To);
        var copyAddresses = ParseAddresses(email.Copy);

        foreach (var rule in _options.Rules)
        {
            var allRecipients = new HashSet<string>(toAddresses, AddressComparer);
            allRecipients.UnionWith(copyAddresses);

            if (!allRecipients.Any(address => HasDomain(address, rule.Domain)))
            {
                continue;
            }

            var exceptions = rule.Exceptions
                .Select(exception => exception.Trim())
                .ToHashSet(AddressComparer);

            if (allRecipients.Overlaps(exceptions))
            {
                var substitutions = rule.SubstitutionAddresses
                    .Select(address => address.Trim())
                    .ToHashSet(AddressComparer);
                copyAddresses.RemoveAll(substitutions.Contains);
                continue;
            }

            foreach (var substitution in rule.SubstitutionAddresses)
            {
                var normalizedSubstitution = substitution.Trim();
                if (allRecipients.Add(normalizedSubstitution))
                {
                    copyAddresses.Add(normalizedSubstitution);
                }
            }
        }

        email.Copy = SerializeAddresses(copyAddresses);
    }

    private static List<string> ParseAddresses(string? addresses) =>
        (addresses ?? string.Empty)
        .Split(';', StringSplitOptions.RemoveEmptyEntries)
        .Select(address => address.Trim())
        .Where(address => address.Length > 0)
        .Distinct(AddressComparer)
        .ToList();

    private static string SerializeAddresses(IReadOnlyCollection<string> addresses) =>
        string.Join("; ", addresses);

    private static bool HasDomain(string address, string domain)
    {
        var atIndex = address.LastIndexOf('@');
        return atIndex >= 0 &&
               atIndex < address.Length - 1 &&
               AddressComparer.Equals(address[(atIndex + 1)..], domain.Trim());
    }
}
