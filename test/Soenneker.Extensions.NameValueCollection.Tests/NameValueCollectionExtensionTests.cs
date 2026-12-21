using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.NameValueCollection.Tests;

public class NameValueCollectionExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task SkipsEmptyEntriesAndPreservesOrdinalKeys()
    {
        var source = new System.Collections.Specialized.NameValueCollection { { "empty", "" }, { null, "ignored" } };
        await Assert.That(source.ToDictionary().EnsureCapacity(0)).IsEqualTo(0);
        source.Add("Key", "one");
        var result = source.ToDictionary();
        await Assert.That(result["Key"]).IsEqualTo("one");
        await Assert.That(result.ContainsKey("key")).IsFalse();
    }
}
