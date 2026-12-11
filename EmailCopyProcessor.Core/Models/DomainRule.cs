namespace EmailCopyProcessor.Core.Models;

public sealed class DomainRule
{
    public DomainRule(
        string domain,
        IEnumerable<string>? exceptions = null,
        IEnumerable<string>? substitutionAddresses = null)
    {
        Domain = domain ?? throw new ArgumentNullException(nameof(domain));
        Exceptions = (exceptions ?? []).ToArray();
        SubstitutionAddresses = (substitutionAddresses ?? []).ToArray();
    }

    public string Domain { get; }

    public IReadOnlyCollection<string> Exceptions { get; }

    public IReadOnlyCollection<string> SubstitutionAddresses { get; }
}
