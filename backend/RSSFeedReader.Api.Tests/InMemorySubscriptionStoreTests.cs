using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Tests;

public sealed class InMemorySubscriptionStoreTests
{
    [Fact]
    public void AddWithWhitespaceThrows()
    {
        var store = new InMemorySubscriptionStore();

        Assert.Throws<ArgumentException>(() => store.Add("   "));
    }

    [Fact]
    public void AddStoresTrimmedSubscriptionUrl()
    {
        var store = new InMemorySubscriptionStore();

        var subscription = store.Add("  https://example.com/feed  ");

        Assert.Equal("https://example.com/feed", subscription.Url);
    }

    [Fact]
    public void GetAllReturnsSubscriptionsAddedDuringSession()
    {
        var store = new InMemorySubscriptionStore();

        store.Add("https://example.com/feed");

        Assert.Single(store.GetAll());
    }
}
