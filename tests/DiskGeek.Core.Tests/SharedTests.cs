using Xunit;
namespace DiskGeek.Core.Tests;

public class SharedTests
{
    [Fact]
    public void Website_links_and_whats_new() =>
        Assert.All(SharedChecks.All(), c => Assert.True(c.Ok, c.Name));
}
