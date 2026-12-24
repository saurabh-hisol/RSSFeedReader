using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public interface ISubscriptionStore
{
    Subscription Add(string url);

    IReadOnlyList<Subscription> GetAll();
}
