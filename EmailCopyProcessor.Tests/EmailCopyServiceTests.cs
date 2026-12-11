using EmailCopyProcessor.Core.Configuration;
using EmailCopyProcessor.Core.Models;
using EmailCopyProcessor.Core.Services;

namespace EmailCopyProcessor.Tests;

public sealed class EmailCopyServiceTests
{
    private readonly EmailCopyService _service = new(DefaultEmailProcessingOptions.Create());

    [Test]
    public void Example1_AddsAlfaSubstitution()
    {
        var email = new EmailMessage
        {
            To = "q.qweshnikov@batut.com; w.petrov@alfa.com;",
            Copy = "f.patit@buisness.com;"
        };

        _service.Process(email);

        Assert.That(email.Copy, Is.EqualTo("f.patit@buisness.com; v.vladislavovich@alfa.com"));
    }

    [Test]
    public void Example2_ExceptionInCopy_PreventsSubstitution()
    {
        var email = new EmailMessage { To = "t.kogni@acl.com", Copy = "i.ivanov@tbank.ru" };

        _service.Process(email);

        Assert.That(email.Copy, Is.EqualTo("i.ivanov@tbank.ru"));
    }

    [Test]
    public void Example3_ExceptionInTo_RemovesSubstitutionsFromCopy()
    {
        var email = new EmailMessage
        {
            To = "t.kogni@acl.com; i.ivanov@tbank.ru",
            Copy = "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru"
        };

        _service.Process(email);

        Assert.That(email.Copy, Is.EqualTo("e.gras@tbank.ru"));
    }

    [Test]
    public void Example4_WithoutTargetDomain_LeavesCopyUnchanged()
    {
        var email = new EmailMessage { To = "z.xcy@email.com", Copy = "p.rivet@email.com" };

        _service.Process(email);

        Assert.That(email.Copy, Is.EqualTo("p.rivet@email.com"));
    }

    [Test]
    public void SubstitutionAlreadyInTo_IsNotAddedToCopy()
    {
        var email = new EmailMessage
        {
            To = "w.petrov@alfa.com; v.vladislavovich@alfa.com",
            Copy = string.Empty
        };

        _service.Process(email);

        Assert.That(email.Copy, Is.Empty);
    }

    [Test]
    public void SubstitutionAlreadyInCopy_IsNotDuplicated()
    {
        var email = new EmailMessage
        {
            To = "w.petrov@alfa.com",
            Copy = "v.vladislavovich@alfa.com"
        };

        _service.Process(email);

        Assert.That(email.Copy, Is.EqualTo("v.vladislavovich@alfa.com"));
    }

    [Test]
    public void DuplicateCopyAddresses_AreRemoved()
    {
        var email = new EmailMessage
        {
            To = "z.xcy@email.com",
            Copy = "p.rivet@email.com; P.RIVET@EMAIL.COM"
        };

        _service.Process(email);

        Assert.That(email.Copy, Is.EqualTo("p.rivet@email.com"));
    }

    [Test]
    public void EmptyCopy_FormatsOneOrMoreAddedAddresses()
    {
        var oneAddressEmail = new EmailMessage { To = "w.petrov@alfa.com" };
        var twoAddressEmail = new EmailMessage { To = "user@tbank.ru" };

        _service.Process(oneAddressEmail);
        _service.Process(twoAddressEmail);

        Assert.That(oneAddressEmail.Copy, Is.EqualTo("v.vladislavovich@alfa.com"));
        Assert.That(twoAddressEmail.Copy, Is.EqualTo("t.tbankovich@tbank.ru; v.veronickovna@tbank.ru"));
    }

    [Test]
    public void ExceptionRemovingOnlyCopyAddress_ReturnsEmptyString()
    {
        var email = new EmailMessage
        {
            To = "i.ivanov@tbank.ru",
            Copy = "t.tbankovich@tbank.ru"
        };

        _service.Process(email);

        Assert.That(email.Copy, Is.Empty);
    }

    [Test]
    public void ComparisonIsCaseInsensitive_ButAddressCaseIsPreserved()
    {
        var email = new EmailMessage
        {
            To = "USER@TBANK.RU",
            Copy = "T.TBANKOVICH@TBANK.RU"
        };

        _service.Process(email);

        Assert.That(email.Copy, Is.EqualTo("T.TBANKOVICH@TBANK.RU; v.veronickovna@tbank.ru"));
    }

    [Test]
    public void SimilarDomain_DoesNotTriggerRule()
    {
        var email = new EmailMessage { To = "user@mytbank.ru", Copy = string.Empty };

        _service.Process(email);

        Assert.That(email.Copy, Is.Empty);
    }

    [Test]
    public void MultipleDomains_AreProcessedIndependently()
    {
        var email = new EmailMessage
        {
            To = "w.petrov@alfa.com; i.ivanov@tbank.ru",
            Copy = "t.tbankovich@tbank.ru; existing@example.com"
        };

        _service.Process(email);

        Assert.That(email.Copy, Is.EqualTo("existing@example.com; v.vladislavovich@alfa.com"));
    }

    [Test]
    public void OtherFieldsRemainUnchanged()
    {
        var email = new EmailMessage
        {
            From = "sender@example.com",
            To = "w.petrov@alfa.com",
            Copy = "old@example.com",
            BlindCopy = "hidden@example.com",
            Title = "Title",
            Body = "Body"
        };

        _service.Process(email);

        Assert.Multiple(() =>
        {
            Assert.That(email.From, Is.EqualTo("sender@example.com"));
            Assert.That(email.To, Is.EqualTo("w.petrov@alfa.com"));
            Assert.That(email.BlindCopy, Is.EqualTo("hidden@example.com"));
            Assert.That(email.Title, Is.EqualTo("Title"));
            Assert.That(email.Body, Is.EqualTo("Body"));
        });
    }
}
