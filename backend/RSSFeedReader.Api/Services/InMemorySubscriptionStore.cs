using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class InMemorySubscriptionStore : ISubscriptionStore
{
    private readonly List<Subscription> subscriptions = [];

    public Subscription Add(string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);

        var subscription = new Subscription
        {
            Url = url.Trim()
        };

        subscriptions.Add(subscription);
        return subscription;
    }

    public IReadOnlyList<Subscription> GetAll()
    {
        return subscriptions.ToArray();
    }
}
