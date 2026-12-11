namespace EmailCopyProcessor.Core.Models;

public sealed class EmailProcessingOptions
{
    public EmailProcessingOptions(IEnumerable<DomainRule> rules)
    {
        Rules = (rules ?? throw new ArgumentNullException(nameof(rules))).ToArray();
    }

    public IReadOnlyCollection<DomainRule> Rules { get; }
}
